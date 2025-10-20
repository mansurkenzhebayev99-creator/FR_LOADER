using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using FR_SANCTION_LIST.Model;

namespace FR_SANCTION_LIST
{
    class DB
    {
        private static Logger log = LogManager.GetCurrentClassLogger();
        private OracleConnection conn;
        private OracleCommand command;
        LoggerUtils loggerUtils;

        private string isEncrypted = ConfigurationManager.AppSettings["is_encrypted"].ToString();
        private string connectionString = ConfigurationManager.AppSettings["connection_string"].ToString();

        public DB()
        {
            loggerUtils = new LoggerUtils();
            if (isEncrypted == "1")
            {
                connectionString = Crypto.Decrypt(false);
            }
            conn = new OracleConnection(connectionString);
            conn.Open();
        }




        public string TruncateTables()
        {
            OracleParameter p_status = null;
            OracleParameter p_error_code = null;
            OracleParameter p_error_message = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_FR_SANC.truncate_tables", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;

                p_error_code = new OracleParameter("p_error_code", OracleDbType.Varchar2);
                p_error_code.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_error_code);
                command.Parameters["p_error_code"].Size = 255;

                p_error_message = new OracleParameter("p_error_message", OracleDbType.Varchar2);
                p_error_message.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_error_message);
                command.Parameters["p_error_message"].Size = 255;

                command.ExecuteNonQuery();

            }

            return p_status.Value.ToString();
        }

        public string CheckHash(string p_list_type, string p_load_file_hash, string p_load_file_hash_method)
        {
            OracleParameter p_status = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_main.check_hash", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("p_list_type", OracleDbType.Varchar2, p_list_type, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash", OracleDbType.Varchar2, p_load_file_hash, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash_method", OracleDbType.Varchar2, p_load_file_hash_method, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_id_no", OracleDbType.Decimal, System.Data.ParameterDirection.Output);
                command.Parameters.Add("p_load_sysdate", OracleDbType.Date, System.Data.ParameterDirection.Output);
                command.Parameters.Add("p_load_file_name", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_load_file_name"].Size = 255;

                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;

                command.Parameters.Add("p_error_code", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_code"].Size = 255;
                command.Parameters.Add("p_error_message", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_message"].Size = 255;

                command.ExecuteNonQuery();
            }

            return p_status.Value.ToString();
        }

        public string InsertHash(string p_list_type, string p_load_file_name, string p_load_file_hash, string p_load_file_hash_method)
        {
            OracleParameter p_status = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_main.ins_log_loaded_file", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.Add("p_list_type", OracleDbType.Varchar2, p_list_type, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_name", OracleDbType.Varchar2, p_load_file_name, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash", OracleDbType.Varchar2, p_load_file_hash, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash_method", OracleDbType.Varchar2, p_load_file_hash_method, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_id_no", OracleDbType.Decimal, System.Data.ParameterDirection.Output);

                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;

                command.Parameters.Add("p_error_code", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_code"].Size = 255;
                command.Parameters.Add("p_error_message", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_message"].Size = 255;
                command.ExecuteNonQuery();



            }

            return p_status.Value.ToString();
        }





        public void Insert_FR_SANCTION_LIST_record(List<FR_SANCTION_LIST_RECORD> FR_SANCTION_LIST_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_SUNC_PUB_DETAIL (ID_REGISTER,NATURE,NOM,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:nature,:nom,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_SANCTION_LIST_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("nature", FR_SANCTION_LIST_RecordList.Select(x => x.nature).ToArray());
                command.Parameters.Add("nom", FR_SANCTION_LIST_RecordList.Select(x => x.nom).ToArray());               
                command.Parameters.Add("load_file_name", FR_SANCTION_LIST_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_SANCTION_LIST_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_SANCTION_LIST_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_ADRESSE_PM(List<REG_DETAIL_ADRESSE_PM> FR_ADRESSE_PM_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_ADRESSE (ID_REGISTER,ADRESSE, PAYS,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:adresse, :pays,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_ADRESSE_PM_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("adresse", FR_ADRESSE_PM_RecordList.Select(x => x.adresse).ToArray());
                command.Parameters.Add("pays", FR_ADRESSE_PM_RecordList.Select(x => x.pays).ToArray());
                command.Parameters.Add("load_file_name", FR_ADRESSE_PM_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_ADRESSE_PM_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_ADRESSE_PM_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_ADRESSE_PP(List<REG_DETAIL_ADRESSE_PP> FR_ADRESSE_PP_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_ADRESSE (ID_REGISTER,ADRESSE, PAYS,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:adresse, :pays,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_ADRESSE_PP_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("adresse", FR_ADRESSE_PP_RecordList.Select(x => x.adresse).ToArray());
                command.Parameters.Add("pays", FR_ADRESSE_PP_RecordList.Select(x => x.pays).ToArray());
                command.Parameters.Add("load_file_name", FR_ADRESSE_PP_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_ADRESSE_PP_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_ADRESSE_PP_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_ALIAS(List<REG_DETAIL_ALIAS> FR_ALIAS_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_ALIAS (ID_REGISTER,ALIAS, COMMENTAIRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:alias, :commentaire,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_ALIAS_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("alias", FR_ALIAS_RecordList.Select(x => x.alias).ToArray());
                command.Parameters.Add("commentaire", FR_ALIAS_RecordList.Select(x => x.commentaire).ToArray());
                command.Parameters.Add("load_file_name", FR_ALIAS_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_ALIAS_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_ALIAS_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_AUTRE_IDENTITE(List<REG_DETAIL_AUTRE_IDENTITE> FR_AUTRE_IDENTITE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_AUTRE_IDENTITE (ID_REGISTER,NUMERO_CARTE, COMMENTAIRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:numerocarte, :commentaire,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_AUTRE_IDENTITE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("numerocarte", FR_AUTRE_IDENTITE_RecordList.Select(x => x.numerocarte).ToArray());
                command.Parameters.Add("commentaire", FR_AUTRE_IDENTITE_RecordList.Select(x => x.commentaire).ToArray());
                command.Parameters.Add("load_file_name", FR_AUTRE_IDENTITE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_AUTRE_IDENTITE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_AUTRE_IDENTITE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_COURRIEL(List<REG_DETAIL_COURRIEL> FR_COURRIEL_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_COURRIEL (ID_REGISTER,COURRIEL,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:courriel,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_COURRIEL_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("courriel", FR_COURRIEL_RecordList.Select(x => x.courriel).ToArray());
                command.Parameters.Add("load_file_name", FR_COURRIEL_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_COURRIEL_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_COURRIEL_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_DATE_DE_NAISSANCE(List<REG_DETAIL_DATE_DE_NAISSANCE> FR_DATE_DE_NAISSANCE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_DATE_DE_NAISSANCE (ID_REGISTER,JOUR,MOIS,ANNEE,COMMENTAIRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:jour,:mois,:annee,:commentaire,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("jour", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.jour).ToArray());
                command.Parameters.Add("mois", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.mois).ToArray());
                command.Parameters.Add("annee", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.annee).ToArray());
                command.Parameters.Add("commentaire", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.commentaire).ToArray());
                command.Parameters.Add("load_file_name", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_DATE_DE_NAISSANCE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_DATE_DE_NAISSANCE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_FONDEMENT_JURIDIQUE(List<REG_DETAIL_FONDEMENT_JURIDIQUE> FR_FONDEMENT_JURIDIQUE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_FONDEMENT_JURIDIQUE (ID_REGISTER,FONDEMENT_JURIDIQUE,FONDEMENT_JURIDIQUE_LABEL,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:fondementjuridique,:fondementjuridiquelabel,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_FONDEMENT_JURIDIQUE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("fondementjuridique", FR_FONDEMENT_JURIDIQUE_RecordList.Select(x => x.fondementjuridique).ToArray());
                command.Parameters.Add("fondementjuridiquelabel", FR_FONDEMENT_JURIDIQUE_RecordList.Select(x => x.fondementjuridiquelabel).ToArray());
                command.Parameters.Add("load_file_name", FR_FONDEMENT_JURIDIQUE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_FONDEMENT_JURIDIQUE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_FONDEMENT_JURIDIQUE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_IDENTIFICATION(List<REG_DETAIL_IDENTIFICATION> FR_IDENTIFICATION_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_IDENTIFICATION (ID_REGISTER,IDENTIFICATION,COMMENTAIRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:identification,:commentaire,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_IDENTIFICATION_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("identification", FR_IDENTIFICATION_RecordList.Select(x => x.identification).ToArray());
                command.Parameters.Add("commentaire", FR_IDENTIFICATION_RecordList.Select(x => x.commentaire).ToArray());
                command.Parameters.Add("load_file_name", FR_IDENTIFICATION_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_IDENTIFICATION_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_IDENTIFICATION_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_LIEU_DE_NAISSANCE(List<REG_DETAIL_LIEU_DE_NAISSANCE> FR_LIEU_DE_NAISSANCE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_LIEU_DE_NAISSANCE (ID_REGISTER,LIEU,PAYS,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:lieu,:pays,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_LIEU_DE_NAISSANCE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("lieu", FR_LIEU_DE_NAISSANCE_RecordList.Select(x => x.lieu).ToArray());
                command.Parameters.Add("pays", FR_LIEU_DE_NAISSANCE_RecordList.Select(x => x.pays).ToArray());
                command.Parameters.Add("load_file_name", FR_LIEU_DE_NAISSANCE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_LIEU_DE_NAISSANCE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_LIEU_DE_NAISSANCE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_MOTIFS(List<REG_DETAIL_MOTIFS> FR_MOTIFS_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_MOTIFS (ID_REGISTER,MOTIFS,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:lieu,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_MOTIFS_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("motifs", FR_MOTIFS_RecordList.Select(x => x.motifs).ToArray());
                command.Parameters.Add("load_file_name", FR_MOTIFS_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_MOTIFS_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_MOTIFS_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_NATIONALITE(List<REG_DETAIL_NATIONALITE> FR_NATIONALITE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_NATIONALITE (ID_REGISTER,PAYS,COMMENTAIRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:pays,:commentaire,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_NATIONALITE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("pays", FR_NATIONALITE_RecordList.Select(x => x.pays).ToArray());
                command.Parameters.Add("commentaire", FR_NATIONALITE_RecordList.Select(x => x.commentaire).ToArray());
                command.Parameters.Add("load_file_name", FR_NATIONALITE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_NATIONALITE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_NATIONALITE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_TELEPHONE(List<REG_DETAIL_TELEPHONE> FR_TELEPHONE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_TELEPHONE (ID_REGISTER,TELEPHONE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:telephone,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_TELEPHONE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("telephone", FR_TELEPHONE_RecordList.Select(x => x.telephone).ToArray());
                command.Parameters.Add("load_file_name", FR_TELEPHONE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_TELEPHONE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_TELEPHONE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }

        public void Insert_FR_TITRE(List<REG_DETAIL_TITRE> FR_TITRE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_TITRE (ID_REGISTER,TITRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:titre,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_TITRE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("titre", FR_TITRE_RecordList.Select(x => x.titre).ToArray());
                command.Parameters.Add("load_file_name", FR_TITRE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_TITRE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_TITRE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }
        public void Insert_FR_PASSEPORT(List<REG_DETAIL_PASSEPORT> FR_PASSEPORT_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_PASSEPORT (ID_REGISTER,NUMERO_PASSEPORT,COMMENTAIRE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:numeropasseport,:commentaire,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_PASSEPORT_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("numeropasseport", FR_PASSEPORT_RecordList.Select(x => x.numeropasseport).ToArray());
                command.Parameters.Add("commentaire", FR_PASSEPORT_RecordList.Select(x => x.commentaire).ToArray());
                command.Parameters.Add("load_file_name", FR_PASSEPORT_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_PASSEPORT_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_PASSEPORT_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }


        public void Insert_FR_PRENOM(List<REG_DETAIL_PRENOM> FR_PRENOM_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_PRENOM (ID_REGISTER,PRENOM,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:prenom,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_PRENOM_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("prenom", FR_PRENOM_RecordList.Select(x => x.prenom).ToArray());
                command.Parameters.Add("load_file_name", FR_PRENOM_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_PRENOM_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_PRENOM_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }



        public void Insert_FR_REFERENCE_ONU(List<REG_DETAIL_REFERENCE_ONU> FR_REFERENCE_ONU_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_REFERENCE_ONU (ID_REGISTER,REFERENCE_ONU,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:referenceonu,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_REFERENCE_ONU_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("referenceonu", FR_REFERENCE_ONU_RecordList.Select(x => x.referenceonu).ToArray());
                command.Parameters.Add("load_file_name", FR_REFERENCE_ONU_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_REFERENCE_ONU_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_REFERENCE_ONU_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }



        public void Insert_FR_REFERENCE_UE(List<REG_DETAIL_REFERENCE_UE> FR_REFERENCE_UE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_REFERENCE_UE (ID_REGISTER,REFERENCE_UE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:referenceue,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_REFERENCE_UE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("referenceue", FR_REFERENCE_UE_RecordList.Select(x => x.referenceue).ToArray());
                command.Parameters.Add("load_file_name", FR_REFERENCE_UE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_REFERENCE_UE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_REFERENCE_UE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }



        public void Insert_FR_DETAIL_SEXE(List<REG_DETAIL_SEXE> FR_SEXE_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_SEXE (ID_REGISTER,SEXE,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:sexe,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_SEXE_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("sexe", FR_SEXE_RecordList.Select(x => x.sexe).ToArray());
                command.Parameters.Add("load_file_name", FR_SEXE_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_SEXE_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_SEXE_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }




        public void Insert_FR_SITE_INTERNET(List<REG_DETAIL_SITE_INTERNET> FR_SITE_INTERNET_RecordList)
        {
            if (conn.State.ToString().Equals("Open"))
            {
                var commandText = "insert into FR_SITE_INTERNET (ID_REGISTER,SITE_INTERNET,LOAD_FILE_NAME,LOAD_FILE_HASH)" +
                                        "values (:idregistre,:siteinternet,:load_file_name,:load_file_hash)";


                command = new OracleCommand(commandText, conn);
                command.Parameters.Add("idregistre", FR_SITE_INTERNET_RecordList.Select(x => x.idregistre).ToArray());
                command.Parameters.Add("siteinternet", FR_SITE_INTERNET_RecordList.Select(x => x.siteinternet).ToArray());
                command.Parameters.Add("load_file_name", FR_SITE_INTERNET_RecordList.Select(x => x.loadFileName).ToArray());
                command.Parameters.Add("load_file_hash", FR_SITE_INTERNET_RecordList.Select(x => x.loadFileHash).ToArray());
                command.ArrayBindCount = FR_SITE_INTERNET_RecordList.Count;
                command.ExecuteNonQuery();
                command.Dispose();
            }
        }



        public string InsertLog(string process, string p_load_file_hash, string p_load_file_name, string comment)
        {
            OracleParameter p_status = null;
            OracleParameter p_error_message = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_main.ins_log_action", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("p_list_type", OracleDbType.Varchar2, "FR_SANCTION_LIST", System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_process", OracleDbType.Varchar2, process, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_comment", OracleDbType.Varchar2, comment, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_name", OracleDbType.Varchar2, p_load_file_name, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash", OracleDbType.Varchar2, p_load_file_hash, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_id_no", OracleDbType.Decimal, System.Data.ParameterDirection.Output);
                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;
                command.Parameters.Add("p_error_code", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_code"].Size = 255;
                p_error_message = new OracleParameter("p_error_message", OracleDbType.Varchar2);
                p_error_message.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_error_message);
                command.Parameters["p_error_message"].Size = 255;

                command.ExecuteNonQuery();
            }

            return p_status.Value.ToString();
        }

        public string GatherStatistics()
        {
            OracleParameter p_status = null;
            OracleParameter p_error_code = null;
            OracleParameter p_error_message = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_FR_SANC.gather_statistics", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;


                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;


                p_error_code = new OracleParameter("p_error_code", OracleDbType.Varchar2);
                p_error_code.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_error_code);
                command.Parameters["p_error_code"].Size = 255;

                p_error_message = new OracleParameter("p_error_message", OracleDbType.Varchar2);
                p_error_message.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_error_message);
                command.Parameters["p_error_message"].Size = 255;

                command.ExecuteNonQuery();
                if (p_status.Value.ToString() == "ERROR")

                { loggerUtils.writeInfoLog(p_status.Value.ToString() + "-" + p_error_code.Value.ToString() + p_error_message.Value.ToString()); }


            }

            return p_status.Value.ToString();
        }


        public string FinalizeLoading(string p_load_file_name, string p_load_file_hash)
        {
            OracleParameter p_status = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_FR_SANC.finalize_loading", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("p_load_file_name", OracleDbType.Varchar2, p_load_file_name, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash", OracleDbType.Varchar2, p_load_file_hash, System.Data.ParameterDirection.Input);

                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;



                command.Parameters.Add("p_error_code", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_code"].Size = 255;
                command.Parameters.Add("p_error_message", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_message"].Size = 255;

                command.ExecuteNonQuery();
            }

            return p_status.Value.ToString();
        }

        public string SendNotifications(string p_load_file_name, string p_load_file_hash)
        {
            OracleParameter p_status = null;

            if (conn.State.ToString().Equals("Open"))
            {
                command = new OracleCommand("pkg_FR_SANC.send_notifications", conn);
                command.BindByName = true;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("p_load_file_name", OracleDbType.Varchar2, p_load_file_name, System.Data.ParameterDirection.Input);
                command.Parameters.Add("p_load_file_hash", OracleDbType.Varchar2, p_load_file_hash, System.Data.ParameterDirection.Input);

                p_status = new OracleParameter("p_status", OracleDbType.Varchar2);
                p_status.Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add(p_status);
                command.Parameters["p_status"].Size = 255;



                command.Parameters.Add("p_error_code", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_code"].Size = 255;
                command.Parameters.Add("p_error_message", OracleDbType.Varchar2, System.Data.ParameterDirection.Output);
                command.Parameters["p_error_message"].Size = 255;

                command.ExecuteNonQuery();
            }

            return p_status.Value.ToString();
        }

        public void CloseDatabase()
        {
            conn.Close();
            conn.Dispose();
        }
    }
}

