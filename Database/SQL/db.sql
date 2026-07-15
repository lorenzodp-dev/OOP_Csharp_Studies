CREATE DATABASE IF NOT EXISTS habitdisc_db;
USE habitdisc_db;

-- TABELAS

CREATE TABLE usuarios (
    id BIGINT AUTO_INCREMENT,
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL,
    senha_hash VARCHAR(255) NOT NULL,
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_usuarios PRIMARY KEY (id),
    CONSTRAINT uq_usuarios_email UNIQUE (email)
);

CREATE TABLE categorias (
    id INT AUTO_INCREMENT,
    nome VARCHAR(50) NOT NULL,
    icone VARCHAR(50) NOT NULL,
    cor VARCHAR(7) NOT NULL,
    predefinida BOOLEAN DEFAULT FALSE,
    CONSTRAINT pk_categorias PRIMARY KEY (id)
);

CREATE TABLE usuario_categoria (
    id_usuario BIGINT,
    id_categoria INT,
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_usuario_categoria PRIMARY KEY (id_usuario, id_categoria),
    CONSTRAINT fk_usuario_categoria_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id) ON DELETE CASCADE,
    CONSTRAINT fk_usuario_categoria_categoria FOREIGN KEY (id_categoria) REFERENCES categorias(id) ON DELETE CASCADE
);

CREATE TABLE habitos (
    id BIGINT AUTO_INCREMENT,
    nome VARCHAR(100) NOT NULL,
    icone VARCHAR(50) NOT NULL,
    cor VARCHAR(7) NOT NULL,
    id_categoria INT NOT NULL,
    id_usuario BIGINT NOT NULL,
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    deletado_em TIMESTAMP NULL,
    CONSTRAINT pk_habitos PRIMARY KEY (id),
    CONSTRAINT fk_habitos_categoria FOREIGN KEY (id_categoria) REFERENCES categorias(id),
    CONSTRAINT fk_habitos_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id) ON DELETE CASCADE
);

CREATE TABLE checkins (
    id BIGINT AUTO_INCREMENT,
    id_habito BIGINT NOT NULL,
    data DATE NOT NULL,
    concluido BOOLEAN DEFAULT TRUE,
    CONSTRAINT pk_checkins PRIMARY KEY (id),
    CONSTRAINT fk_checkins_habito FOREIGN KEY (id_habito) REFERENCES habitos(id) ON DELETE CASCADE,
    CONSTRAINT uq_checkins_habito_data UNIQUE (id_habito, data)
);

CREATE TABLE humores (
    id BIGINT AUTO_INCREMENT,
    id_usuario BIGINT NOT NULL,
    data DATE NOT NULL,
    valor INT NOT NULL,
    observacao TEXT NULL,
    CONSTRAINT pk_humores PRIMARY KEY (id),
    CONSTRAINT fk_humores_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id) ON DELETE CASCADE,
    CONSTRAINT chk_humores_valor CHECK (valor BETWEEN 1 AND 5),
    CONSTRAINT uq_usuario_humor_diario UNIQUE (id_usuario, data)
);

CREATE TABLE lembretes (
    id BIGINT AUTO_INCREMENT,
    id_habito BIGINT NOT NULL,
    horario TIME NOT NULL,
    ativo BOOLEAN DEFAULT TRUE,
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_lembretes PRIMARY KEY (id),
    CONSTRAINT fk_lembretes_habito FOREIGN KEY (id_habito) REFERENCES habitos(id) ON DELETE CASCADE
);

CREATE TABLE preferencias_usuario (
    id_usuario BIGINT,
    tema VARCHAR(20) DEFAULT 'light',
    notificacoes_ativas BOOLEAN DEFAULT TRUE,
    idioma VARCHAR(10) DEFAULT 'pt-BR',
    atualizado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT pk_preferencias PRIMARY KEY (id_usuario),
    CONSTRAINT fk_preferencias_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id) ON DELETE CASCADE
);

CREATE TABLE auditoria_logs (
    id BIGINT AUTO_INCREMENT,
    tabela VARCHAR(50) NOT NULL,
    operacao ENUM('INSERT', 'UPDATE', 'DELETE') NOT NULL,
    registro_id BIGINT NOT NULL,
    dados_antigos JSON NULL,
    dados_novos JSON NULL,
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_auditoria_logs PRIMARY KEY (id)
);

-- ÍNDICES DE PERFORMANCE

CREATE INDEX idx_habitos_id_usuario ON habitos(id_usuario);
CREATE INDEX idx_habitos_id_categoria ON habitos(id_categoria);
CREATE INDEX idx_habitos_deletado_em ON habitos(deletado_em);
CREATE INDEX idx_checkins_id_habito ON checkins(id_habito);
CREATE INDEX idx_checkins_data ON checkins(data);
CREATE INDEX idx_humores_id_usuario ON humores(id_usuario);
CREATE INDEX idx_humores_data ON humores(data);
CREATE INDEX idx_usuario_categoria_id_usuario ON usuario_categoria(id_usuario);
CREATE INDEX idx_lembretes_id_habito ON lembretes(id_habito);
CREATE INDEX idx_auditoria_tabela_registro ON auditoria_logs(tabela, registro_id);
CREATE INDEX idx_auditoria_criado_em ON auditoria_logs(criado_em);

-- TRIGGERS DE INTEGRIDADE E AUDITORIA

DELIMITER $$

CREATE TRIGGER tg_categorias_novas_predefinidas
AFTER INSERT ON categorias
FOR EACH ROW
BEGIN
    IF NEW.predefinida = TRUE THEN
        INSERT INTO usuario_categoria (id_usuario, id_categoria)
        SELECT id, NEW.id
        FROM usuarios;
    END IF;
END$$

CREATE TRIGGER tg_log_habitos_update
AFTER UPDATE ON habitos
FOR EACH ROW
BEGIN
    INSERT INTO auditoria_logs (tabela, operacao, registro_id, dados_antigos, dados_novos)
    VALUES (
        'habitos',
        'UPDATE',
        NEW.id,
        JSON_OBJECT(
            'nome', OLD.nome, 
            'icone', OLD.icone, 
            'cor', OLD.cor, 
            'id_categoria', OLD.id_categoria,
            'deletado_em', OLD.deletado_em
        ),
        JSON_OBJECT(
            'nome', NEW.nome, 
            'icone', NEW.icone, 
            'cor', NEW.cor, 
            'id_categoria', NEW.id_categoria,
            'deletado_em', NEW.deletado_em
        )
    );
END$$

CREATE TRIGGER tg_log_habitos_delete
AFTER DELETE ON habitos
FOR EACH ROW
BEGIN
    INSERT INTO auditoria_logs (tabela, operacao, registro_id, dados_antigos)
    VALUES (
        'habitos',
        'DELETE',
        OLD.id,
        JSON_OBJECT(
            'nome', OLD.nome, 
            'id_categoria', OLD.id_categoria, 
            'id_usuario', OLD.id_usuario
        )
    );
END$$

CREATE TRIGGER tg_log_checkins_insert
AFTER INSERT ON checkins
FOR EACH ROW
BEGIN
    INSERT INTO auditoria_logs (tabela, operacao, registro_id, dados_novos)
    VALUES (
        'checkins',
        'INSERT',
        NEW.id,
        JSON_OBJECT('id_habito', NEW.id_habito, 'data', NEW.data, 'concluido', NEW.concluido)
    );
END$$

CREATE TRIGGER tg_log_checkins_update
AFTER UPDATE ON checkins
FOR EACH ROW
BEGIN
    INSERT INTO auditoria_logs (tabela, operacao, registro_id, dados_antigos, dados_novos)
    VALUES (
        'checkins',
        'UPDATE',
        NEW.id,
        JSON_OBJECT('concluido', OLD.concluido),
        JSON_OBJECT('concluido', NEW.concluido)
    );
END$$

CREATE TRIGGER tg_log_usuarios_update
AFTER UPDATE ON usuarios
FOR EACH ROW
BEGIN
    INSERT INTO auditoria_logs (tabela, operacao, registro_id, dados_antigos, dados_novos)
    VALUES (
        'usuarios',
        'UPDATE',
        NEW.id,
        JSON_OBJECT('nome', OLD.nome, 'email', OLD.email),
        JSON_OBJECT('nome', NEW.nome, 'email', NEW.email)
    );
END$$

DELIMITER ;