CREATE OR REPLACE NONEDITIONABLE PACKAGE pkg_fr_sanc IS

  /***********************************************************************
    Дата: 15/01/2024
    Модуль: Загрузки списков
    Назначение: Загрузка списка FR - функции, процедуры используемые в процессе загрузки.
    Описание: Процедура truncate_tables - очистка таблиц
              Процедура gather_statistics - сбор статистики после загрузки всех данных
              Процедура finalize_loading - после окончания загрузки и сбора статистики, перенос данных в общую таблицу
                                           или создает джоб которые занимается переносом данных
              Процедура send_notifications - рассылка нотификации
  ***********************************************************************/

  --Очистка таблиц
  procedure truncate_tables(
                            --In parameters
                            --Out parameters
                            p_status        out varchar2, --Статус. SUCCESS/ERROR.
                            p_error_code    out varchar2, --Код ошибки Oracle.
                            p_error_message out varchar2 --Сообщение ошибки Oracle.
                            );

  --Сбор статистики
  procedure gather_statistics(
                              --In parameters
                              --Out parameters
                              p_status        out varchar2, --Статус. SUCCESS/ERROR.
                              p_error_code    out varchar2, --Код ошибки Oracle.
                              p_error_message out varchar2 --Сообщение ошибки Oracle.
                              );

  --Завершение загрукзи. Перенос данных в общую таблицу или создание джоба
  procedure finalize_loading(
                             --In parameters
                             p_load_file_name in varchar2, --Файл.
                             p_load_file_hash in varchar2, --Хеш.
                             --Out parameters
                             p_status        out varchar2, --Статус. SUCCESS/ERROR.
                             p_error_code    out varchar2, --Код ошибки Oracle.
                             p_error_message out varchar2 --Сообщение ошибки Oracle.
                             );

  --Рассылка нотификации
  procedure send_notifications(
                               --In parameters
                               p_load_file_name in varchar2, --Файл.
                               p_load_file_hash in varchar2, --Хеш.
                               --Out parameters
                               p_status        out varchar2, --Статус. SUCCESS/ERROR.
                               p_error_code    out varchar2, --Код ошибки Oracle.
                               p_error_message out varchar2 --Сообщение ошибки Oracle.
                               );

end pkg_fr_sanc;


create or replace noneditionable package body pkg_fr_sanc is

    /***********************************************************************
      Дата: 03/01/2024
      Модуль: Загрузки списков
      Назначение: Загрузка списка UN (Consolidated) - функции, процедуры используемые в процессе загрузки.
      Описание: Процедура truncate_tables - очистка таблиц
                Процедура gather_statistics - сбор статистики после загрузки всех данных
                Процедура finalize_loading - после окончания загрузки и сбора статистики, перенос данных в общую таблицу
                                             или создает джоб которые занимается переносом данных
                Процедура send_notifications - рассылка нотификации
    ***********************************************************************/

    procedure truncate_tables(--In parameters
    --Out parameters
        p_status out varchar2, --Статус. SUCCESS/ERROR.
        p_error_code out varchar2, --Код ошибки Oracle.
        p_error_message out varchar2 --Сообщение ошибки Oracle.
    ) is
        l_object_name   varchar2(500 char) := 'PKG_FR_SANC.TRUNCATE_TABLES';
        l_error_code    varchar2(4000 char);
        l_error_message varchar2(4000 char);
    begin

        execute immediate 'truncate table FR_SANCTION_LIST';
        execute immediate 'truncate table FR_SUNC_PUB_DETAIL';
        execute immediate 'truncate table FR_PRENOM';
        execute immediate 'truncate table FR_ALIAS';
        execute immediate 'truncate table FR_SEXE';
        execute immediate 'truncate table FR_DATE_DE_NAISSANCE';
        execute immediate 'truncate table FR_LIEU_DE_NAISSANCE';
        execute immediate 'truncate table FR_NATIONALITE';
        execute immediate 'truncate table FR_TITRE';
        execute immediate 'truncate table FR_ADRESSE';
        execute immediate 'truncate table FR_AUTRE_IDENTITE';
        execute immediate 'truncate table FR_PASSEPORT';
        execute immediate 'truncate table FR_MOTIFS';
        execute immediate 'truncate table FR_FONDEMENT_JURIDIQUE';
        execute immediate 'truncate table FR_IDENTIFICATION';
        execute immediate 'truncate table FR_TELEPHONE';
        execute immediate 'truncate table FR_SITE_INTERNET';
        execute immediate 'truncate table FR_COURRIEL';
        execute immediate 'truncate table FR_REFERENCE_ONU';
        execute immediate 'truncate table FR_REFERENCE_UE';

        p_status := 'SUCCESS';
        p_error_code := l_error_code;
        p_error_message := l_error_message;

    exception
        when others then
            l_error_code := sqlcode;
            l_error_message := sqlerrm;

            pkg_main.ins_log_error(p_object_name => l_object_name,
                                   p_tag_1 => 'EXCEPTION WHEN OTHERS',
                                   p_tag_2 => null,
                                   p_code_error => l_error_code,
                                   p_message_error => l_error_message,
                                   p_format_error_backtrace => dbms_utility.format_error_backtrace,
                                   p_format_error_stack => dbms_utility.format_error_stack,
                                   p_format_call_stack => dbms_utility.format_call_stack,
                                   p_full_info => null);

            p_status := 'ERROR';
            p_error_code := l_error_code;
            p_error_message := l_error_message;
    end;

    --Сбор статистики
    procedure gather_statistics(--In parameters
    --Out parameters
        p_status out varchar2, --Статус. SUCCESS/ERROR.
        p_error_code out varchar2, --Код ошибки Oracle.
        p_error_message out varchar2 --Сообщение ошибки Oracle.
    ) is
        l_object_name   varchar2(500 char) := 'PKG_FR_SANC.GATHER_STATISTICS';
        l_error_code    varchar2(4000 char);
        l_error_message varchar2(4000 char);
    begin

        dbms_stats.gather_table_stats(ownname => user,
                                      tabname => 'FR_SANCTION_LIST',
                                      estimate_percent => dbms_stats.auto_sample_size,
                                      degree => dbms_stats.auto_degree,
                                      cascade => true);

        p_status := 'SUCCESS';
        p_error_code := l_error_code;
        p_error_message := l_error_message;

    exception
        when others then
            l_error_code := sqlcode;
            l_error_message := sqlerrm;

            pkg_main.ins_log_error(p_object_name => l_object_name,
                                   p_tag_1 => 'EXCEPTION WHEN OTHERS',
                                   p_tag_2 => null,
                                   p_code_error => l_error_code,
                                   p_message_error => l_error_message,
                                   p_format_error_backtrace => dbms_utility.format_error_backtrace,
                                   p_format_error_stack => dbms_utility.format_error_stack,
                                   p_format_call_stack => dbms_utility.format_call_stack,
                                   p_full_info => null);

            p_status := 'ERROR';
            p_error_code := l_error_code;
            p_error_message := l_error_message;
    end;

    --Завершение загрукзи. Перенос данных в общую таблицу или создание джоба
    procedure finalize_loading(
        --In parameters
        p_load_file_name in varchar2, --Файл.
        p_load_file_hash in varchar2, --Хеш.
        --Out parameters
        p_status out varchar2, --Статус. SUCCESS/ERROR.
        p_error_code out varchar2, --Код ошибки Oracle.
        p_error_message out varchar2 --Сообщение ошибки Oracle.
    ) is
        l_id_no                           number;
        l_status                          varchar2(4000 char);
        l_processed_count                 number;
        l_error_count                     number             := 0;
        l_object_name                     varchar2(500 char) := 'PKG_FR_SANC.FINALIZE_LOADING';
        l_error_code                      varchar2(4000 char);
        l_error_message                   varchar2(4000 char);
        v_type_de_client                  number;
        concatenation_comment             varchar2(4000)     := '';
        concatenation_date                date;
        concatenation_place_birth         varchar2(4000);
        concatenation_fondement_juridique varchar2(4000);
        concatenation_name                varchar2(4000);
        v_count                           number;
        v_flag                            boolean            := false ;
    begin

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Start FinalizeLoading',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.set_list_need_refresh(p_list_type => 'FR_SANC',
                                       p_need_refresh => 1,
                                       p_id_no => l_id_no,
                                       p_status => l_status,
                                       p_error_code => l_error_code,
                                       p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Start to cancel manual black list add|change|delete|deactivate requests',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        --Обнуляем переменную
        l_processed_count := 0;
-- Добавление записей в FR_SANCTION_LIST
        FOR rec IN (
            SELECT SD.ID_REGISTER,
                   SD.NATURE,
                   SD.NOM,
                   PRE.PRENOM,
                   AL.ALIAS,
                   AL.COMMENTAIRE               AS COMMENT_AL,
                   NAT.COMMENTAIRE              AS COMMENT_NAT,
                   AI.COMMENTAIRE               AS COMMENT_AI,
                   PAS.COMMENTAIRE              AS COMMENT_PAS,
                   IDT.COMMENTAIRE              AS COMMENT_IDT,
                   SX.SEXE,
                   DN.JOUR                      AS DAY_BIRTH,
                   DN.MOIS                      AS MOUTH_BIRTH,
                   DN.ANNEE                     AS YEAR_BIRTH,
                   LN.LIEU                      AS PLACE,
                   LN.PAYS                      AS COUNTRY,
                   NAT.PAYS                     AS NATIONALITY,
                   TR.TITRE                     AS TITLE,
                   AD.ADRESSE,
                   AI.NUMERO_CARTE              AS CARD_NUMBER,
                   PAS.NUMERO_PASSEPORT         AS PASSPORT_NUMBER,
                   MOT.MOTIFS, --CLOB
                   FJ.FONDEMENT_JURIDIQUE       AS LEGAL_BASIS,
                   FJ.FONDEMENT_JURIDIQUE_LABEL AS LEGAL_BASIS_LABEL,
                   IDT.IDENTIFICATION,
                   TL.TELEPHONE,
                   SI.SITE_INTERNET,
                   CO.COURRIEL                  AS MAIL,
                   RO.REFERENCE_ONU             AS LISTS_ONU,
                   RU.REFERENCE_UE              AS LISTS_UE,
                   SD.LOAD_FILE_NAME,
                   SD.LOAD_FILE_HASH,
                   SD.LOAD_SYS_USERNAME,
                   SD.LOAD_SYSDATE
            FROM FR_SUNC_PUB_DETAIL SD
                     LEFT JOIN FR_ADRESSE AD ON SD.ID_REGISTER = AD.ID_REGISTER
                     LEFT JOIN FR_ALIAS AL ON SD.ID_REGISTER = AL.ID_REGISTER
                     LEFT JOIN FR_AUTRE_IDENTITE AI ON SD.ID_REGISTER = AI.ID_REGISTER
                     LEFT JOIN FR_COURRIEL CO ON SD.ID_REGISTER = CO.ID_REGISTER
                     LEFT JOIN FR_DATE_DE_NAISSANCE DN ON SD.ID_REGISTER = DN.ID_REGISTER
                     LEFT JOIN FR_FONDEMENT_JURIDIQUE FJ ON SD.ID_REGISTER = FJ.ID_REGISTER
                     LEFT JOIN FR_IDENTIFICATION IDT ON SD.ID_REGISTER = IDT.ID_REGISTER
                     LEFT JOIN FR_LIEU_DE_NAISSANCE LN ON SD.ID_REGISTER = LN.ID_REGISTER
                     LEFT JOIN FR_MOTIFS MOT ON SD.ID_REGISTER = MOT.ID_REGISTER
                     LEFT JOIN FR_NATIONALITE NAT ON SD.ID_REGISTER = NAT.ID_REGISTER
                     LEFT JOIN FR_PASSEPORT PAS ON SD.ID_REGISTER = PAS.ID_REGISTER
                     LEFT JOIN FR_PRENOM PRE ON SD.ID_REGISTER = PRE.ID_REGISTER
                     LEFT JOIN FR_REFERENCE_ONU RO ON SD.ID_REGISTER = RO.ID_REGISTER
                     LEFT JOIN FR_REFERENCE_UE RU ON SD.ID_REGISTER = RU.ID_REGISTER
                     LEFT JOIN FR_SEXE SX ON SD.ID_REGISTER = SX.ID_REGISTER
                     LEFT JOIN FR_TITRE TR ON SD.ID_REGISTER = TR.ID_REGISTER
                     LEFT JOIN FR_TELEPHONE TL ON SD.ID_REGISTER = TL.ID_REGISTER
                     LEFT JOIN FR_SITE_INTERNET SI ON SD.ID_REGISTER = SI.ID_REGISTER
            )
            LOOP
                CASE rec.NATURE
                    WHEN 'Personne physique' THEN v_type_de_client := 1;
                    WHEN 'Personne morale' THEN v_type_de_client := 2;
                    WHEN 'Navire' THEN v_type_de_client := NULL;
                    END CASE;

                SELECT COUNT(*) INTO v_count FROM FR_DATE_DE_NAISSANCE WHERE ID_REGISTER = rec.ID_REGISTER;

                IF v_count > 1 THEN
                    FOR nam IN (
                        SELECT * FROM FR_DATE_DE_NAISSANCE DN WHERE DN.ID_REGISTER = rec.ID_REGISTER
                        )
                        LOOP
                            IF v_flag = false THEN
                                IF (rec.DAY_BIRTH IS NOT NULL AND rec.MOUTH_BIRTH IS NOT NULL AND
                                    rec.YEAR_BIRTH IS NOT NULL) THEN
                                    concatenation_date :=
                                            TO_DATE(
                                                        TO_CHAR(rec.DAY_BIRTH, 'FM00') || '.' ||
                                                        TO_CHAR(rec.MOUTH_BIRTH, 'FM00') || '.' ||
                                                        TO_CHAR(rec.YEAR_BIRTH, 'FM0000'),
                                                        'DD.MM.YYYY');
                                    v_flag := true;
                                ELSE
                                    IF (rec.DAY_BIRTH IS NULL AND rec.MOUTH_BIRTH IS NULL AND
                                        rec.YEAR_BIRTH IS NULL) THEN
                                        CONTINUE;
                                    ELSE
                                        concatenation_comment :=
                                                    concatenation_comment || 'Доп. дата -' || TO_CHAR(rec.YEAR_BIRTH) ||
                                                    '-' || TO_CHAR(rec.MOUTH_BIRTH) ||
                                                    '-' ||
                                                    TO_CHAR(rec.DAY_BIRTH);
                                    end if;
                                END IF;
                            end if;
                        end loop;
                ELSE
                    IF (rec.DAY_BIRTH IS NOT NULL AND rec.MOUTH_BIRTH IS NOT NULL AND
                        rec.YEAR_BIRTH IS NOT NULL) THEN
                        concatenation_date :=
                                TO_DATE(
                                            TO_CHAR(rec.DAY_BIRTH, 'FM00') || '.' ||
                                            TO_CHAR(rec.MOUTH_BIRTH, 'FM00') || '.' ||
                                            TO_CHAR(rec.YEAR_BIRTH, 'FM0000'),
                                            'DD.MM.YYYY');
                    ELSE
                        IF (rec.DAY_BIRTH IS NULL AND rec.MOUTH_BIRTH IS NULL AND
                            rec.YEAR_BIRTH IS NULL) THEN
                            CONTINUE;
                        ELSE
                            concatenation_comment :=
                                        'Доп. дата -' || TO_CHAR(rec.YEAR_BIRTH) ||
                                        '-' || TO_CHAR(rec.MOUTH_BIRTH) ||
                                        '-' ||
                                        TO_CHAR(rec.DAY_BIRTH);
                        end if;
                    END IF;
                end if;

                IF rec.ALIAS IS NULL THEN
                    --                     concatenation_comment :=
--                             (concatenation_comment || 'Commentaire: ' || rec.COMMENT_AL || ' ' || rec.COMMENT_NAT ||
--                              ' ' || rec.COMMENT_AI || ' ' ||
--                              rec.COMMENT_PAS ||
--                              ' ' || rec.COMMENT_IDT);
                    concatenation_place_birth := (rec.COUNTRY || rec.PLACE);
                    concatenation_fondement_juridique := (rec.LEGAL_BASIS || ', ' || rec.LEGAL_BASIS_LABEL);
                    concatenation_name := (rec.NOM || ' ' || rec.PRENOM);
                    INSERT INTO FR_SANCTION_LIST(ID_REGISTER,TYPE_DE_CLIENT, PRENOM, ALIAS, COMMENTAIRE, SEXE,
                                                 DATE_DE_NAISSANCE,
                                                 LIEU_DE_NAISSANCE, NATIONALITE, TITRE, ADRESSE, AUTRE_IDENTITE,
                                                 PASSEPORT,
                                                 MOTIFS, FONDEMENT_JURIDIQUE, IDENTIFICATION, TELEPHONE,
                                                 SITE_INTERNET,
                                                 COURRIEL, REFERENCES_ONU, REFERENCES_EU, LOAD_FILE_NAME,
                                                 LOAD_FILE_HASH)
                    VALUES (rec.id_register, v_type_de_client, concatenation_name, NULL, concatenation_comment, rec.SEXE,
                            concatenation_date,
                            concatenation_place_birth, rec.NATIONALITY, rec.TITLE, rec.ADRESSE, rec.CARD_NUMBER,
                            rec.PASSPORT_NUMBER, to_clob(rec.MOTIFS), concatenation_fondement_juridique,
                            rec.IDENTIFICATION,
                            rec.TELEPHONE, rec.SITE_INTERNET, rec.MAIL, rec.LISTS_ONU, rec.LISTS_UE,
                            rec.LOAD_FILE_NAME,
                            rec.LOAD_FILE_HASH);
                ELSE
                    concatenation_place_birth := (rec.COUNTRY || ' ' || rec.PLACE);
                    concatenation_fondement_juridique := (rec.LEGAL_BASIS || ', ' || rec.LEGAL_BASIS_LABEL);
                    concatenation_name := (rec.NOM || ' ' || rec.PRENOM);
                    INSERT INTO FR_SANCTION_LIST(ID_REGISTER, TYPE_DE_CLIENT, PRENOM, ALIAS, COMMENTAIRE, SEXE,
                                                 DATE_DE_NAISSANCE,
                                                 LIEU_DE_NAISSANCE, NATIONALITE, TITRE, ADRESSE, AUTRE_IDENTITE,
                                                 PASSEPORT,
                                                 MOTIFS, FONDEMENT_JURIDIQUE, IDENTIFICATION, TELEPHONE,
                                                 SITE_INTERNET,
                                                 COURRIEL, REFERENCES_ONU, REFERENCES_EU, LOAD_FILE_NAME,
                                                 LOAD_FILE_HASH)
                    VALUES (rec.id_register, v_type_de_client, concatenation_name, NULL, concatenation_comment, rec.SEXE,
                            concatenation_date,
                            concatenation_place_birth, rec.NATIONALITY, rec.TITLE, rec.ADRESSE, rec.CARD_NUMBER,
                            rec.PASSPORT_NUMBER, to_clob(rec.MOTIFS), concatenation_fondement_juridique,
                            rec.IDENTIFICATION,
                            rec.TELEPHONE, rec.SITE_INTERNET, rec.MAIL, rec.LISTS_ONU, rec.LISTS_UE,
                            rec.LOAD_FILE_NAME,
                            rec.LOAD_FILE_HASH);
                    INSERT INTO FR_SANCTION_LIST(ID_REGISTER, TYPE_DE_CLIENT, PRENOM, ALIAS, COMMENTAIRE, SEXE,
                                                 DATE_DE_NAISSANCE,
                                                 LIEU_DE_NAISSANCE, NATIONALITE, TITRE, ADRESSE, AUTRE_IDENTITE,
                                                 PASSEPORT,
                                                 MOTIFS, FONDEMENT_JURIDIQUE, IDENTIFICATION, TELEPHONE,
                                                 SITE_INTERNET,
                                                 COURRIEL, REFERENCES_ONU, REFERENCES_EU, LOAD_FILE_NAME,
                                                 LOAD_FILE_HASH)
                    VALUES (rec.id_register, v_type_de_client, rec.ALIAS, NULL, concatenation_comment, rec.SEXE,
                            concatenation_date,
                            concatenation_place_birth, rec.NATIONALITY, rec.TITLE, rec.ADRESSE, rec.CARD_NUMBER,
                            rec.PASSPORT_NUMBER, to_clob(rec.MOTIFS), concatenation_fondement_juridique,
                            rec.IDENTIFICATION,
                            rec.TELEPHONE, rec.SITE_INTERNET, rec.MAIL, rec.LISTS_ONU, rec.LISTS_UE,
                            rec.LOAD_FILE_NAME,
                            rec.LOAD_FILE_HASH);
                END IF;
                COMMIT;
                concatenation_comment := '';
            END LOOP;

        --Автоматический отменяем все неодобренные заявки
        for recin in (select id
                      from AML_CLIENTS_KMF.dict_black_list_action
                      where controller_user is null
                        and status in (1, 3, 5, 7)
                        and dict_id in
                            (select id
                             from AML_CLIENTS_KMF.directory_list
                             where table_name = 'FR_SANC'))
            loop

                l_processed_count := l_processed_count + 1;

                AML_CLIENTS_KMF.pkg_list.cancel_black_list(p_id => recin.id,
                                                           p_username => user,
                                                           p_username_comment => 'Автоматическая отмена заявок во время работы загрузчика',
                                                           p_status => l_status,
                                                           p_error_code => l_error_code,
                                                           p_error_message => l_error_message);

                if l_status = 'ERROR' then
                    pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                            p_load_process => 'error',
                                            p_load_comment =>
                                                    'Error occured at cancel manual black list add|change|delete|deactivate requests' ||
                                                    chr(10) || 'p_id: ' ||
                                                    recin.id || chr(10) ||
                                                    'l_status: ' || l_status ||
                                                    chr(10) ||
                                                    'l_error_code: ' ||
                                                    l_error_code || chr(10) ||
                                                    'l_error_message: ' ||
                                                    l_error_message,
                                            p_load_file_name => p_load_file_name,
                                            p_load_file_hash => p_load_file_hash,
                                            p_id_no => l_id_no,
                                            p_status => l_status,
                                            p_error_code => l_error_code,
                                            p_error_message => l_error_message);
                end if;
            end loop;

        commit;

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Processed: ' ||
                                                  l_processed_count,
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Finish to cancel manual black list add|change|delete|deactivate requests',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Start to load into black list absent rows',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        --Обнуляем переменную
        l_processed_count := 0;

        --Грузим в dict_black_list отсутствующие записи
        for recin in (select TRIM(PRENOM)                             AS                  origin_name,
                             AML_CLIENTS_KMF.del_opf_from_name(pkg_main.translit(PRENOM)) translit_name,
                             NULL                                     AS                  first_name,
                             NULL                                     AS                  middle_name,
                             NULL                                     AS                  last_name,
                             PASSEPORT                                AS                  client_id,
                             DATE_DE_NAISSANCE                        AS                  related_date,
                             NULL                                     AS                  bank_swift,
                             COMMENTAIRE                              AS                  note,
                             40                                       AS                  dict_id,
                             NULL                                     AS                  bank_bik,
                             TYPE_DE_CLIENT                           AS                  subject_type,
                             NULL                                     AS                  external_id,
                             TO_NUMBER(NULL)                          AS                  gender,
                             NATIONALITE                              AS                  citizenship
                      from AML_LISTS_KMF.FR_SANCTION_LIST
                      minus
                      select origin_name,
                             translit_name,
                             first_name,
                             middle_name,
                             last_name,
                             client_id,
                             related_date,
                             bank_swift,
                             note,
                             dict_id,
                             bank_bik,
                             subject_type,
                             external_id,
                             gender,
                             citizenship
                      from AML_CLIENTS_KMF.dict_black_list dbl,
                           AML_CLIENTS_KMF.directory_list dl
                      where dbl.dict_id = dl.id
                        and dl.table_name = 'FR_SANC')
            loop

                l_processed_count := l_processed_count + 1;

                --Если наименование не пустое (транслитирированное)
                if recin.translit_name is not null then
                    --Создаем запись
                    AML_CLIENTS_KMF.pkg_list.set_black_list_id(p_black_list_id => null,
                                                               p_origin_name => recin.origin_name,
                                                               p_first_name => recin.first_name,
                                                               p_middle_name => recin.middle_name,
                                                               p_last_name => recin.last_name,
                                                               p_client_id => recin.client_id,
                                                               p_related_date => recin.related_date,
                                                               p_bank_swift => recin.bank_swift,
                                                               p_note => recin.note,
                                                               p_dict_id => recin.dict_id,
                                                               p_bank_bik => recin.bank_bik,
                                                               p_subject_type => recin.subject_type,
                                                               p_gender => recin.gender,
                                                               p_citizenship => recin.citizenship,
                                                               p_file_hash => p_load_file_hash,
                                                               p_external_id => recin.external_id,
                                                               p_username => user,
                                                               p_username_comment => 'Запись добавлена автоматический загрузчиком',
                                                               p_id => l_id_no,
                                                               p_status => l_status,
                                                               p_error_code => l_error_code,
                                                               p_error_message => l_error_message);

                    if l_status = 'SUCCESS' then
                        --Одобряем запись
                        AML_CLIENTS_KMF.pkg_list.approve_black_list(p_id => l_id_no,
                                                                    p_username => user,
                                                                    p_username_comment => 'Запись одобрена автоматический загрузчиком',
                                                                    p_status => l_status,
                                                                    p_error_code => l_error_code,
                                                                    p_error_message => l_error_message);

                        if l_status = 'ERROR' then
                            l_error_count := l_error_count + 1;
                            pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                                    p_load_process => 'error',
                                                    p_load_comment =>
                                                            'Error occured at approving load into black list absent rows' ||
                                                            chr(10) ||
                                                            'l_id_no: ' ||
                                                            l_id_no || chr(10) ||
                                                            'l_status: ' ||
                                                            l_status || chr(10) ||
                                                            'l_error_code: ' ||
                                                            l_error_code ||
                                                            chr(10) ||
                                                            'l_error_message: ' ||
                                                            l_error_message,
                                                    p_load_file_name => p_load_file_name,
                                                    p_load_file_hash => p_load_file_hash,
                                                    p_id_no => l_id_no,
                                                    p_status => l_status,
                                                    p_error_code => l_error_code,
                                                    p_error_message => l_error_message);
                        end if;

                    elsif l_status = 'ERROR' then
                        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                                p_load_process => 'error',
                                                p_load_comment =>
                                                        'Error occured at load into black list absent rows' ||
                                                        chr(10) || 'l_id_no: ' ||
                                                        l_id_no || chr(10) ||
                                                        'l_status: ' ||
                                                        l_status || chr(10) ||
                                                        'l_error_code: ' ||
                                                        l_error_code ||
                                                        chr(10) ||
                                                        'l_error_message: ' ||
                                                        l_error_message ||
                                                        chr(10) ||
                                                        'origin_name: ' ||
                                                        recin.origin_name ||
                                                        chr(10) ||
                                                        'first_name: ' ||
                                                        recin.first_name ||
                                                        chr(10) ||
                                                        'middle_name: ' ||
                                                        recin.middle_name ||
                                                        chr(10) ||
                                                        'last_name: ' ||
                                                        recin.last_name ||
                                                        chr(10) ||
                                                        'client_id: ' ||
                                                        recin.client_id ||
                                                        chr(10) ||
                                                        'related_date: ' ||
                                                        to_char(recin.related_date,
                                                                'dd.mm.yyyy hh24:mi:ss') ||
                                                        chr(10) ||
                                                        'bank_swift: ' ||
                                                        recin.bank_swift ||
                                                        chr(10) || 'note: ' ||
                                                        recin.note || chr(10) ||
                                                        'dict_id: ' ||
                                                        recin.dict_id ||
                                                        chr(10) ||
                                                        'bank_bik: ' ||
                                                        recin.bank_bik ||
                                                        chr(10) ||
                                                        'subject_type: ' ||
                                                        recin.subject_type ||
                                                        chr(10) || 'gender: ' ||
                                                        recin.gender ||
                                                        chr(10) ||
                                                        'citizenship: ' ||
                                                        recin.citizenship ||
                                                        chr(10) ||
                                                        'p_load_file_hash: ' ||
                                                        p_load_file_hash ||
                                                        chr(10) ||
                                                        'external_id: ' ||
                                                        recin.external_id,
                                                p_load_file_name => p_load_file_name,
                                                p_load_file_hash => p_load_file_hash,
                                                p_id_no => l_id_no,
                                                p_status => l_status,
                                                p_error_code => l_error_code,
                                                p_error_message => l_error_message);
                    end if;
                end if;
            end loop;

        commit;

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Processed: ' ||
                                                  l_processed_count,
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Finish to load into black list absent rows',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Start to delete from black list absent rows',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);
        -- для нотификации
        AML_CLIENTS_KMF.black_list_log_ins(in_action_type => 'EMAIL_LOG',
                                           in_action => 'FR_SANC_ADD',
                                           in_user_name => 'SYSTEM',
                                           in_action_detail => l_processed_count - l_error_count,
                                           in_rec_id => null);

        AML_CLIENTS_KMF.black_list_log_ins(in_action_type => 'EMAIL_LOG',
                                           in_action => 'FR_SANC_ERROR',
                                           in_user_name => 'SYSTEM',
                                           in_action_detail => l_error_count,
                                           in_rec_id => null);
        -- для нотификации
        --Обнуляем переменную
        l_processed_count := 0;

        --Удаляем из dict_black_list отсутствующие записи
        for recin in (select id
                      from AML_CLIENTS_KMF.dict_black_list
                      where status = 0       --подтвержденные
                        and is_active = 1    --активные
                        and user_name = user --записи созданные загрузчиком
                        and (origin_name, translit_name,
                             nvl(first_name, 'EMPTY'), nvl(middle_name, 'EMPTY'),
                             nvl(last_name, 'EMPTY'), nvl(client_id, 'EMPTY'),
                             nvl(related_date,
                                 to_date('01.01.1900', 'dd.mm.yyyy')),
                             nvl(bank_swift, 'EMPTY'), nvl(note, 'EMPTY'),
                             dict_id, nvl(bank_bik, 'EMPTY'),
                             nvl(subject_type, -100), external_id,
                             nvl(gender, -100), nvl(citizenship, 'EMPTY')) in
                            (select origin_name,
                                    translit_name,
                                    nvl(first_name, 'EMPTY'),
                                    nvl(middle_name, 'EMPTY'),
                                    nvl(last_name, 'EMPTY'),
                                    nvl(client_id, 'EMPTY'),
                                    nvl(related_date,
                                        to_date('01.01.1900', 'dd.mm.yyyy')),
                                    nvl(bank_swift, 'EMPTY'),
                                    nvl(note, 'EMPTY'),
                                    dict_id,
                                    nvl(bank_bik, 'EMPTY'),
                                    nvl(subject_type, -100),
                                    external_id,
                                    nvl(gender, -100),
                                    nvl(citizenship, 'EMPTY')
                             from (select origin_name,
                                          translit_name,
                                          first_name,
                                          middle_name,
                                          last_name,
                                          client_id,
                                          related_date,
                                          bank_swift,
                                          note,
                                          dict_id,
                                          bank_bik,
                                          subject_type,
                                          external_id,
                                          gender,
                                          citizenship
                                   from AML_CLIENTS_KMF.dict_black_list dbl,
                                        AML_CLIENTS_KMF.directory_list dl
                                   where dbl.dict_id = dl.id
                                     and dl.table_name = 'FR_SANC'
                                   minus
                                   select TRIM(PRENOM)                             AS                  origin_name,
                                          AML_CLIENTS_KMF.del_opf_from_name(pkg_main.translit(PRENOM)) translit_name,
                                          NULL                                     AS                  first_name,
                                          NULL                                     AS                  middle_name,
                                          NULL                                     AS                  last_name,
                                          PASSEPORT                                AS                  client_id,
                                          DATE_DE_NAISSANCE                        AS                  related_date,
                                          NULL                                     AS                  bank_swift,
                                          NULL                                     AS                  note,
                                          40                                       AS                  dict_id,
                                          NULL                                     AS                  bank_bik,
                                          TYPE_DE_CLIENT                           AS                  subject_type,
                                          NULL                                     AS                  external_id,
                                          TO_NUMBER(NULL)                          AS                  gender,
                                          NATIONALITE                              AS                  citizenship
                                   from AML_LISTS_KMF.FR_SANCTION_LIST)))
            loop
                /*------------------------------------------*/

                l_processed_count := l_processed_count + 1;

                --Удаляем запись
                AML_CLIENTS_KMF.pkg_list.remove_black_list_id(p_black_list_id => recin.id,
                                                              p_username => user,
                                                              p_username_comment => 'Запись удалена автоматический загрузчиком',
                                                              p_id => l_id_no,
                                                              p_status => l_status,
                                                              p_error_code => l_error_code,
                                                              p_error_message => l_error_message);

                if l_status = 'SUCCESS' then
                    --Одобряем удаление
                    AML_CLIENTS_KMF.pkg_list.approve_black_list(p_id => l_id_no,
                                                                p_username => user,
                                                                p_username_comment => 'Запись одобрена автоматический загрузчиком',
                                                                p_status => l_status,
                                                                p_error_code => l_error_code,
                                                                p_error_message => l_error_message);

                    if l_status = 'ERROR' then
                        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                                p_load_process => 'error',
                                                p_load_comment =>
                                                        'Error occured at approving delete from black list absent rows' ||
                                                        chr(10) || 'l_id_no: ' ||
                                                        l_id_no || chr(10) ||
                                                        'l_status: ' ||
                                                        l_status || chr(10) ||
                                                        'l_error_code: ' ||
                                                        l_error_code ||
                                                        chr(10) ||
                                                        'l_error_message: ' ||
                                                        l_error_message,
                                                p_load_file_name => p_load_file_name,
                                                p_load_file_hash => p_load_file_hash,
                                                p_id_no => l_id_no,
                                                p_status => l_status,
                                                p_error_code => l_error_code,
                                                p_error_message => l_error_message);
                    end if;

                elsif l_status = 'ERROR' then
                    pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                            p_load_process => 'error',
                                            p_load_comment =>
                                                    'Error occured at delete from black list absent rows' ||
                                                    chr(10) || 'l_id_no: ' ||
                                                    l_id_no || chr(10) ||
                                                    'l_status: ' || l_status ||
                                                    chr(10) ||
                                                    'l_error_code: ' ||
                                                    l_error_code || chr(10) ||
                                                    'l_error_message: ' ||
                                                    l_error_message ||
                                                    chr(10) ||
                                                    'p_black_list_id: ' ||
                                                    recin.id,
                                            p_load_file_name => p_load_file_name,
                                            p_load_file_hash => p_load_file_hash,
                                            p_id_no => l_id_no,
                                            p_status => l_status,
                                            p_error_code => l_error_code,
                                            p_error_message => l_error_message);
                end if;

            end loop;

        commit;

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Processed: ' ||
                                                  l_processed_count,
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Finish to delete from black list absent rows',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Start to set hash file in black list',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);
        -- для нотификации
        AML_CLIENTS_KMF.black_list_log_ins(in_action_type => 'EMAIL_LOG',
                                           in_action => 'FR_SANC_DEL',
                                           in_user_name => 'SYSTEM',
                                           in_action_detail => l_processed_count,
                                           in_rec_id => null);
        --Обнуляем переменную
        l_processed_count := 0;

        --Вставим новый хеш во все подтвержденные/активные записи
        update AML_CLIENTS_KMF.dict_black_list
        set file_hash = p_load_file_hash
        where dict_id in (select id
                          from AML_CLIENTS_KMF.directory_list
                          where table_name = 'FR_SANC')
          and status = 0    --подтвержденные
          and is_active = 1 --активные
          and user_name = user; --записи созданные загрузчиком

        l_processed_count := sql%rowcount;

        commit;

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Processed: ' ||
                                                  l_processed_count,
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Finish to set hash file in black list',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.ins_log_action(p_list_type => 'FR_SANC',
                                p_load_process => 'process',
                                p_load_comment => 'Finish FinalizeLoading',
                                p_load_file_name => p_load_file_name,
                                p_load_file_hash => p_load_file_hash,
                                p_id_no => l_id_no,
                                p_status => l_status,
                                p_error_code => l_error_code,
                                p_error_message => l_error_message);

        pkg_main.set_list_need_refresh(p_list_type => 'FR_SANC',
                                       p_need_refresh => 0,
                                       p_id_no => l_id_no,
                                       p_status => l_status,
                                       p_error_code => l_error_code,
                                       p_error_message => l_error_message);

        p_status := l_status;
        p_error_code := l_error_code;
        p_error_message := l_error_message;

    exception
        when others then
            l_error_code := sqlcode;
            l_error_message := sqlerrm;

            pkg_main.ins_log_error(p_object_name => l_object_name,
                                   p_tag_1 => 'EXCEPTION WHEN OTHERS',
                                   p_tag_2 => null,
                                   p_code_error => l_error_code,
                                   p_message_error => l_error_message,
                                   p_format_error_backtrace => dbms_utility.format_error_backtrace,
                                   p_format_error_stack => dbms_utility.format_error_stack,
                                   p_format_call_stack => dbms_utility.format_call_stack,
                                   p_full_info => 'p_load_file_name: ' ||
                                                  p_load_file_name ||
                                                  chr(10) ||
                                                  'p_load_file_hash: ' ||
                                                  p_load_file_hash);

            p_status := 'ERROR';
            p_error_code := l_error_code;
            p_error_message := l_error_message;
    end;

    --Рассылка нотификации
    procedure
        send_notifications(
        --In parameters
        p_load_file_name in varchar2, --Файл.
        p_load_file_hash in varchar2, --Хеш.
        --Out parameters
        p_status out varchar2, --Статус. SUCCESS/ERROR.
        p_error_code out varchar2, --Код ошибки Oracle.
        p_error_message out varchar2 --Сообщение ошибки Oracle.
    ) is
        l_object_name   varchar2(500 char) := 'PKG_UN_CONS.SEND_NOTIFICATIONS';
        l_error_code    varchar2(4000 char);
        l_error_message varchar2(4000 char);
    begin

        p_status := 'SUCCESS';
        p_error_code := l_error_code;
        p_error_message := l_error_message;

    exception
        when others then
            l_error_code := sqlcode;
            l_error_message := sqlerrm;

            pkg_main.ins_log_error(p_object_name => l_object_name,
                                   p_tag_1 => 'EXCEPTION WHEN OTHERS',
                                   p_tag_2 => null,
                                   p_code_error => l_error_code,
                                   p_message_error => l_error_message,
                                   p_format_error_backtrace => dbms_utility.format_error_backtrace,
                                   p_format_error_stack => dbms_utility.format_error_stack,
                                   p_format_call_stack => dbms_utility.format_call_stack,
                                   p_full_info => 'p_load_file_name: ' ||
                                                  p_load_file_name ||
                                                  chr(10) ||
                                                  'p_load_file_hash: ' ||
                                                  p_load_file_hash);

            p_status := 'ERROR';
            p_error_code := l_error_code;
            p_error_message := l_error_message;
    end;
end pkg_fr_sanc;


COMMIT;