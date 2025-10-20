-- Create table
create table FR_SUNC_PUB_DETAIL
(
  id                INTEGER,
  id_register       INTEGER,
  nature            VARCHAR2(4000),
  nom               VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_SUNC_PUB_DETAIL_I1 on FR_SUNC_PUB_DETAIL (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_ADRESSE
(
  id_register       INTEGER,
  adresse           VARCHAR2(4000),
  pays              VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_ADRESSE_I1 on FR_ADRESSE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_ALIAS
(
  id_register       INTEGER,
  alias             VARCHAR2(4000),
  commentaire       VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_ALIAS_I1 on FR_ALIAS (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_AUTRE_IDENTITE
(
  id_register       INTEGER,
  numero_carte      VARCHAR2(4000),
  commentaire       VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_AUTRE_IDENTITE_I1 on FR_AUTRE_IDENTITE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_COURRIEL
(
  id_register       INTEGER,
  courriel          VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_COURRIEL_I1 on FR_COURRIEL (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_DATE_DE_NAISSANCE
(
  id_register       VARCHAR2(4000),
  jour              VARCHAR2(4000),
  mois              VARCHAR2(4000),
  annee             VARCHAR2(4000),
  commentaire       VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_DATE_DE_NAISSANCE_I1 on FR_DATE_DE_NAISSANCE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 167
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_FONDEMENT_JURIDIQUE
(
  id_register               INTEGER,
  fondement_juridique       VARCHAR2(4000),
  fondement_juridique_label VARCHAR2(4000),
  load_file_name            VARCHAR2(4000),
  load_file_hash            VARCHAR2(4000),
  load_sys_username         VARCHAR2(4000) default user,
  load_sysdate              DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_FONDEMENT_JURIDIQUE_I1 on FR_FONDEMENT_JURIDIQUE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_IDENTIFICATION
(
  id_register       INTEGER,
  identification    VARCHAR2(4000),
  commentaire       VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_IDENTIFICATION_I1 on FR_IDENTIFICATION (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_LIEU_DE_NAISSANCE
(
  id_register       INTEGER,
  lieu              VARCHAR2(4000),
  pays              VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_LIEU_DE_NAISSANCE_I1 on FR_LIEU_DE_NAISSANCE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_MOTIFS
(
  id_register       INTEGER,
  motifs            CLOB,
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_MOTIFS_I1 on FR_MOTIFS (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_NATIONALITE
(
  id_register       INTEGER,
  pays              VARCHAR2(4000),
  commentaire       VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_NATIONALITE_I1 on FR_NATIONALITE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_NATIONALITE
(
  id_register       INTEGER,
  pays              VARCHAR2(4000),
  commentaire       VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_NATIONALITE_I1 on FR_NATIONALITE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_PRENOM
(
  id_register       INTEGER,
  prenom            VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_PRENOM_I1 on FR_PRENOM (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_REFERENCE_ONU
(
  id_register       INTEGER,
  reference_onu     VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_REFERENCE_ONU_I1 on FR_REFERENCE_ONU (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_REFERENCE_UE
(
  id_register       INTEGER,
  reference_ue      VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_REFERENCE_UE_I1 on FR_REFERENCE_UE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_SANCTION_LIST
(
  id_register         VARCHAR2(4000),
  type_de_client      NUMBER(1),
  prenom              VARCHAR2(4000),
  alias               VARCHAR2(4000),
  commentaire         VARCHAR2(4000),
  sexe                VARCHAR2(4000),
  date_de_naissance   DATE,
  lieu_de_naissance   VARCHAR2(4000),
  nationalite         VARCHAR2(4000),
  titre               VARCHAR2(4000),
  adresse             VARCHAR2(4000),
  autre_identite      VARCHAR2(4000),
  passeport           VARCHAR2(4000),
  fondement_juridique VARCHAR2(4000),
  identification      VARCHAR2(4000),
  telephone           VARCHAR2(4000),
  site_internet       VARCHAR2(4000),
  courriel            VARCHAR2(4000),
  references_onu      VARCHAR2(4000),
  load_file_name      VARCHAR2(4000),
  load_file_hash      VARCHAR2(4000),
  load_sys_username   VARCHAR2(4000) default 'AML_LISTS_KMF',
  load_sysdate        DATE default SYSDATE,
  references_eu       VARCHAR2(4000),
  motifs              CLOB
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Add comments to the table 
comment on table FR_SANCTION_LIST
  is 'Сводный санкционный перечень Французской Республики (ФР)';
-- Add comments to the columns 
comment on column FR_SANCTION_LIST.id_register
  is 'id';
comment on column FR_SANCTION_LIST.type_de_client
  is 'Тип клиента';
comment on column FR_SANCTION_LIST.prenom
  is 'ФИО';
comment on column FR_SANCTION_LIST.alias
  is 'Псевдоним';
comment on column FR_SANCTION_LIST.commentaire
  is 'Коммент';
comment on column FR_SANCTION_LIST.sexe
  is 'Пол';
comment on column FR_SANCTION_LIST.date_de_naissance
  is 'Дата рождения';
comment on column FR_SANCTION_LIST.lieu_de_naissance
  is 'Место рождения';
comment on column FR_SANCTION_LIST.nationalite
  is 'Гражданство';
comment on column FR_SANCTION_LIST.titre
  is 'Должность';
comment on column FR_SANCTION_LIST.adresse
  is 'Адрес';
comment on column FR_SANCTION_LIST.autre_identite
  is 'Иная идентичность';
comment on column FR_SANCTION_LIST.passeport
  is 'Паспорт';
comment on column FR_SANCTION_LIST.fondement_juridique
  is 'Правовое основание';
comment on column FR_SANCTION_LIST.identification
  is 'Идентификационный данные';
comment on column FR_SANCTION_LIST.telephone
  is 'Номер телефона';
comment on column FR_SANCTION_LIST.site_internet
  is 'Сайт';
comment on column FR_SANCTION_LIST.courriel
  is 'Электронная почта';
comment on column FR_SANCTION_LIST.references_onu
  is 'Ссылки на списки ООН и ЕС';
-- Create/Recreate indexes 
create index FR_SANCTION_LIST_I1 on FR_SANCTION_LIST (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 167
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_SEXE
(
  id_register       INTEGER,
  sexe              VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_SEXE_I1 on FR_SEXE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_SITE_INTERNET
(
  id_register       INTEGER,
  site_internet     VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_SITE_INTERNET_I1 on FR_SITE_INTERNET (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;


-- Create table
create table FR_TELEPHONE
(
  id_register       INTEGER,
  telephone         VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_TELEPHONE_I1 on FR_TELEPHONE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
COMMIT;

-- Create table
create table FR_TITRE
(
  id_register       INTEGER,
  titre             VARCHAR2(4000),
  load_file_name    VARCHAR2(4000),
  load_file_hash    VARCHAR2(4000),
  load_sys_username VARCHAR2(4000) default user,
  load_sysdate      DATE default sysdate
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
-- Create/Recreate indexes 
create index FR_TITRE_I1 on FR_TITRE (ID_REGISTER)
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );

COMMIT;
