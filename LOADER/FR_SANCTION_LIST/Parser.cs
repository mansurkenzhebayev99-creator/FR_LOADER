

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

using System.IO;
using System.Globalization;
using FR_SANCTION_LIST.Model;

namespace FR_SANCTION_LIST
{
    class Parser
    {

        public void parse(string filePath, DB db, string fileHash)
        {
            LoggerUtils loggerUtils = new LoggerUtils();



            List<FR_SANCTION_LIST_RECORD> FR_SANCTION_LIST_RecordList = new List<FR_SANCTION_LIST_RECORD>();
            List<REG_DETAIL_ADRESSE_PM> FR_ADRESSE_PM_RecordList = new List<REG_DETAIL_ADRESSE_PM>();
            List<REG_DETAIL_ADRESSE_PP> FR_ADRESSE_PP_RecordList = new List<REG_DETAIL_ADRESSE_PP>();
            List<REG_DETAIL_ALIAS> FR_ALIAS_RecordList = new List<REG_DETAIL_ALIAS>();
            List<REG_DETAIL_AUTRE_IDENTITE> FR_AUTRE_IDENTITE_RecordList = new List<REG_DETAIL_AUTRE_IDENTITE>();
            List<REG_DETAIL_COURRIEL> FR_COURRIEL_RecordList = new List<REG_DETAIL_COURRIEL>();
            List<REG_DETAIL_DATE_DE_NAISSANCE> FR_DATE_DE_NAISSANCE_RecordList = new List<REG_DETAIL_DATE_DE_NAISSANCE>();
            List<REG_DETAIL_FONDEMENT_JURIDIQUE> FR_FONDEMENT_JURIDIQUE_RecordList = new List<REG_DETAIL_FONDEMENT_JURIDIQUE>();
            List<REG_DETAIL_IDENTIFICATION> FR_IDENTIFICATION_RecordList = new List<REG_DETAIL_IDENTIFICATION>();
            List<REG_DETAIL_LIEU_DE_NAISSANCE> FR_LIEU_DE_NAISSANCE_RecordList = new List<REG_DETAIL_LIEU_DE_NAISSANCE>();
            List<REG_DETAIL_MOTIFS> FR_MOTIFS_RecordList = new List<REG_DETAIL_MOTIFS>();
            List<REG_DETAIL_NATIONALITE> FR_NATIONALITE_RecordList = new List<REG_DETAIL_NATIONALITE>();
            List<REG_DETAIL_TELEPHONE> FR_TELEPHONE_RecordList = new List<REG_DETAIL_TELEPHONE>();
            List<REG_DETAIL_TITRE> FR_TITRE_RecordList = new List<REG_DETAIL_TITRE>();
            List<REG_DETAIL_PASSEPORT> FR_PASSEPORT_RecordList = new List<REG_DETAIL_PASSEPORT>();
            List<REG_DETAIL_PRENOM> FR_PRENOM_RecordList = new List<REG_DETAIL_PRENOM>();
            List<REG_DETAIL_REFERENCE_ONU> FR_REFERENCE_ONU_RecordList = new List<REG_DETAIL_REFERENCE_ONU>();
            List<REG_DETAIL_REFERENCE_UE> FR_REFERENCE_UE_RecordList = new List<REG_DETAIL_REFERENCE_UE>();
            List<REG_DETAIL_SEXE> FR_SEXE_RecordList = new List<REG_DETAIL_SEXE>();
            List<REG_DETAIL_SITE_INTERNET> FR_SITE_INTERNET_RecordList = new List<REG_DETAIL_SITE_INTERNET>();



            try
            {



                using (XmlReader xmlReader = XmlReader.Create(filePath))
                {
                    while (!xmlReader.EOF)
                    {
                        if (xmlReader.NodeType == XmlNodeType.Element)
                        {
                            if (xmlReader.Name == "PublicationDetail")
                            {
                                FR_SANCTION_LIST_RECORD FR_SANCTION_LISTRecord = new FR_SANCTION_LIST_RECORD();
                                REG_DETAIL_PRENOM FR_PRENOM_RECORD = new REG_DETAIL_PRENOM();
                                REG_DETAIL_SEXE FR_SEXE_RECORD = new REG_DETAIL_SEXE();
                                REG_DETAIL_ADRESSE_PM FR_ADRESSE_PM_RECORD = new REG_DETAIL_ADRESSE_PM();
                                REG_DETAIL_ADRESSE_PP FR_ADRESSE_PP_RECORD = new REG_DETAIL_ADRESSE_PP();
                                REG_DETAIL_ALIAS FR_ALIAS_RECORD = new REG_DETAIL_ALIAS();
                                REG_DETAIL_AUTRE_IDENTITE FR_AUTRE_IDENTITE_RECORD = new REG_DETAIL_AUTRE_IDENTITE();
                                REG_DETAIL_COURRIEL FR_COURRIEL_RECORD = new REG_DETAIL_COURRIEL();
                                REG_DETAIL_DATE_DE_NAISSANCE FR_DATE_DE_NAISSANCE_RECORD = new REG_DETAIL_DATE_DE_NAISSANCE();
                                REG_DETAIL_FONDEMENT_JURIDIQUE FR_FONDEMENT_RECORD = new REG_DETAIL_FONDEMENT_JURIDIQUE();
                                REG_DETAIL_IDENTIFICATION FR_IDENTIFICATION_RECORD = new REG_DETAIL_IDENTIFICATION();
                                REG_DETAIL_LIEU_DE_NAISSANCE FR_LIEU_DE_NAISSANCE_RECORD = new REG_DETAIL_LIEU_DE_NAISSANCE();
                                REG_DETAIL_MOTIFS FR_MOTIFS_RECORD = new REG_DETAIL_MOTIFS();
                                REG_DETAIL_NATIONALITE FR_NATIONALITE_RECORD = new REG_DETAIL_NATIONALITE(); 
                                REG_DETAIL_PASSEPORT FR_PASSEPORT_RECORD = new REG_DETAIL_PASSEPORT();
                                REG_DETAIL_REFERENCE_ONU FR_REFERENCE_ONU_RECORD = new REG_DETAIL_REFERENCE_ONU();
                                REG_DETAIL_REFERENCE_UE FR_REFERENCE_UE_RECORD = new REG_DETAIL_REFERENCE_UE();
                                REG_DETAIL_SITE_INTERNET FR_SITE_INTERNET_RECORD = new REG_DETAIL_SITE_INTERNET();
                                REG_DETAIL_TELEPHONE FR_TELEPHONE_RECORD = new REG_DETAIL_TELEPHONE();
                                REG_DETAIL_TITRE FR_TITRE_RECORD = new REG_DETAIL_TITRE();

                                FR_SANCTION_LISTRecord.recordType = "PublicationDetail";
                                FR_SANCTION_LISTRecord.loadFileName = filePath;
                                FR_SANCTION_LISTRecord.loadFileHash = fileHash;
                               
                              
                                string versionNum = "";
                                XElement el = XNode.ReadFrom(xmlReader) as XElement;
                                List<XElement> elements = el.Elements().ToList();
                                foreach (XElement element in elements)
                                {
                                    string elementName = element.Name.ToString();
                                    switch (elementName) { 
                                        case "IdRegistre":
                                            FR_SANCTION_LISTRecord.idregistre = Convert.ToDecimal(element.Value);
                                        break;

                                        case "Nature":
                                            FR_SANCTION_LISTRecord.nature = element.Value;
                                        break;

                                        case "Nom":
                                            FR_SANCTION_LISTRecord.nom = element.Value;
                                        break;

                                        case "RegistreDetail":
                                            XElement typeChampElement = element.Element("TypeChamp");
                                            if (typeChampElement != null)
                                            {
                                                string typeChampValue = typeChampElement.Value;
                                                switch (typeChampValue)
                                                {
                                                    case "PRENOM":
                                                        FR_PRENOM_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementPrenom = element.Element("Valeur");
                                                        if (valeurElementPrenom != null)
                                                        {
                                                            XElement prenomElement = valeurElementPrenom.Element("Prenom");
                                                            if (prenomElement != null)
                                                            {
                                                                FR_PRENOM_RECORD.prenom = prenomElement.Value;
                                                            }
                                                        }
                                                        FR_PRENOM_RECORD.loadFileName = filePath;
                                                        FR_PRENOM_RECORD.loadFileHash = fileHash;
                                                        FR_PRENOM_RecordList.Add(FR_PRENOM_RECORD);
                                                        break;

                                                    case "SEXE":
                                                        FR_SEXE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementSexe = element.Element("Valeur");
                                                        if (valeurElementSexe != null)
                                                        {
                                                            XElement sexeElement = valeurElementSexe.Element("Sexe");
                                                            if (sexeElement != null)
                                                            {
                                                                FR_SEXE_RECORD.sexe = sexeElement.Value;
                                                            }
                                                        }
                                                        FR_SEXE_RECORD.loadFileName = filePath;
                                                        FR_SEXE_RECORD.loadFileHash = fileHash;
                                                        FR_SEXE_RecordList.Add(FR_SEXE_RECORD);
                                                    break;

                                                    case "ADRESSE_PM":
                                                        IEnumerable<XElement> valeurElementsAdressePm = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementAdressePm in valeurElementsAdressePm)
                                                        {
                                                            REG_DETAIL_ADRESSE_PM current_FR_ADRESSE_PM_RECORD = new REG_DETAIL_ADRESSE_PM();
                                                            current_FR_ADRESSE_PM_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement adresseElementPm = currentValeurElementAdressePm.Element("Adresse");
                                                            if (adresseElementPm != null)
                                                            {
                                                                current_FR_ADRESSE_PM_RECORD.adresse = adresseElementPm.Value;
                                                            }

                                                            XElement paysElementPm = currentValeurElementAdressePm.Element("Pays");
                                                            if (paysElementPm != null)
                                                            {
                                                                current_FR_ADRESSE_PM_RECORD.pays = paysElementPm.Value;
                                                            }
                                                            current_FR_ADRESSE_PM_RECORD.loadFileName = filePath;
                                                            current_FR_ADRESSE_PM_RECORD.loadFileHash = fileHash;
                                                            FR_ADRESSE_PM_RecordList.Add(current_FR_ADRESSE_PM_RECORD);
                                                        }
                                                        break;


                                                    case "ADRESSE_PP":
                                                        IEnumerable<XElement> valeurElementsAdressePp = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementAdressePp in valeurElementsAdressePp)
                                                        {
                                                            REG_DETAIL_ADRESSE_PP current_FR_ADRESSE_PP_RECORD = new REG_DETAIL_ADRESSE_PP();
                                                            current_FR_ADRESSE_PP_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement adresseElementPp = currentValeurElementAdressePp.Element("Adresse");
                                                            if (adresseElementPp != null)
                                                            {
                                                                current_FR_ADRESSE_PP_RECORD.adresse = adresseElementPp.Value;
                                                            }

                                                            XElement paysElementPp = currentValeurElementAdressePp.Element("Pays");
                                                            if (paysElementPp != null)
                                                            {
                                                                current_FR_ADRESSE_PP_RECORD.pays = paysElementPp.Value;
                                                            }
                                                            current_FR_ADRESSE_PP_RECORD.loadFileName = filePath;
                                                            current_FR_ADRESSE_PP_RECORD.loadFileHash = fileHash;
                                                            FR_ADRESSE_PP_RecordList.Add(current_FR_ADRESSE_PP_RECORD);
                                                        }
                                                        break;


                                                    case "ALIAS":
                                                        IEnumerable<XElement> valeurElementsAlias = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementAlias in valeurElementsAlias)
                                                        {
                                                            REG_DETAIL_ALIAS current_FR_ALIAS_RECORD = new REG_DETAIL_ALIAS();
                                                            current_FR_ALIAS_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement AliasElement = currentValeurElementAlias.Element("Alias");
                                                            if (AliasElement != null)
                                                            {
                                                                current_FR_ALIAS_RECORD.alias = AliasElement.Value;
                                                            }

                                                            XElement commentaireElementAlias = currentValeurElementAlias.Element("Commentaire");
                                                            if (commentaireElementAlias != null)
                                                            {
                                                                current_FR_ALIAS_RECORD.commentaire = commentaireElementAlias.Value;
                                                            }
                                                            current_FR_ALIAS_RECORD.loadFileName = filePath;
                                                            current_FR_ALIAS_RECORD.loadFileHash = fileHash;
                                                            FR_ALIAS_RecordList.Add(current_FR_ALIAS_RECORD);
                                                        }
                                                        break;


                                                    case "AUTRE_IDENTITE":
                                                        IEnumerable<XElement> valeurElementsAutreIdentite = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementAutreIdentite in valeurElementsAutreIdentite)
                                                        {
                                                            REG_DETAIL_AUTRE_IDENTITE current_FR_AUTRE_IDENTITE_RECORD = new REG_DETAIL_AUTRE_IDENTITE();
                                                            current_FR_AUTRE_IDENTITE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement numeroCarteElement = currentValeurElementAutreIdentite.Element("NumeroCarte");
                                                            if (numeroCarteElement != null)
                                                            {
                                                                current_FR_AUTRE_IDENTITE_RECORD.numerocarte = numeroCarteElement.Value;
                                                            }

                                                            XElement commentaireElementAutreIdentite = currentValeurElementAutreIdentite.Element("Commentaire");
                                                            if (commentaireElementAutreIdentite != null)
                                                            {
                                                                current_FR_AUTRE_IDENTITE_RECORD.commentaire = commentaireElementAutreIdentite.Value;
                                                            }
                                                            current_FR_AUTRE_IDENTITE_RECORD.loadFileName = filePath;
                                                            current_FR_AUTRE_IDENTITE_RECORD.loadFileHash = fileHash;
                                                            FR_AUTRE_IDENTITE_RecordList.Add(current_FR_AUTRE_IDENTITE_RECORD);
                                                        }
                                                        break;

                                                    case "DATE_DE_NAISSANCE":
                                                        IEnumerable<XElement> valeurElementsDate = element.Elements("Valeur");
                                                        foreach (XElement currentValeurElementDate in valeurElementsDate)
                                                        {
                                                            REG_DETAIL_DATE_DE_NAISSANCE current_FR_DATE_DE_NAISSANCE_RECORD = new REG_DETAIL_DATE_DE_NAISSANCE();
                                                            current_FR_DATE_DE_NAISSANCE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement jourElement = currentValeurElementDate.Element("Jour");
                                                            if (jourElement != null)
                                                            {
                                                                current_FR_DATE_DE_NAISSANCE_RECORD.jour = jourElement.Value;
                                                            }

                                                            XElement moisElement = currentValeurElementDate.Element("Mois");
                                                            if (moisElement != null)
                                                            {
                                                                current_FR_DATE_DE_NAISSANCE_RECORD.mois = moisElement.Value;
                                                            }

                                                            XElement anneeElement = currentValeurElementDate.Element("Annee");
                                                            if (anneeElement != null)
                                                            {
                                                                current_FR_DATE_DE_NAISSANCE_RECORD.annee = anneeElement.Value;
                                                            }

                                                            XElement commentaireElementDate = currentValeurElementDate.Element("Commentaire");
                                                            if (commentaireElementDate != null)
                                                            {
                                                                current_FR_DATE_DE_NAISSANCE_RECORD.commentaire = commentaireElementDate.Value;
                                                            }
                                                            current_FR_DATE_DE_NAISSANCE_RECORD.loadFileName = filePath;
                                                            current_FR_DATE_DE_NAISSANCE_RECORD.loadFileHash = fileHash;
                                                            FR_DATE_DE_NAISSANCE_RecordList.Add(current_FR_DATE_DE_NAISSANCE_RECORD);
                                                        }
                                                        break;


                                                    case "COURRIEL":
                                                        IEnumerable<XElement> valeurElementsCourriel = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementCourriel in valeurElementsCourriel)
                                                        {
                                                            REG_DETAIL_COURRIEL current_FR_COURRIEL_RECORD = new REG_DETAIL_COURRIEL();
                                                            current_FR_COURRIEL_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement courrielElement = currentValeurElementCourriel.Element("Courriel");
                                                            if (courrielElement != null)
                                                            {
                                                                current_FR_COURRIEL_RECORD.courriel = courrielElement.Value;
                                                            }
                                                            current_FR_COURRIEL_RECORD.loadFileName = filePath;
                                                            current_FR_COURRIEL_RECORD.loadFileHash = fileHash;
                                                            FR_COURRIEL_RecordList.Add(current_FR_COURRIEL_RECORD);
                                                        }
                                                        break;

                                                    case "FONDEMENT_JURIDIQUE":
                                                        IEnumerable<XElement> valeurElementsFondement = element.Elements("Valeur");
                                                        foreach (XElement currentValeurElementFondement in valeurElementsFondement)
                                                        {
                                                            REG_DETAIL_FONDEMENT_JURIDIQUE current_FR_FONDEMENT_RECORD = new REG_DETAIL_FONDEMENT_JURIDIQUE();
                                                            current_FR_FONDEMENT_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement fondementElement = currentValeurElementFondement.Element("FondementJuridique");
                                                            if (fondementElement != null)
                                                            {
                                                                current_FR_FONDEMENT_RECORD.fondementjuridique = fondementElement.Value;
                                                            }

                                                            XElement fondementLabelElement = currentValeurElementFondement.Element("FondementJuridiqueLabel");
                                                            if (fondementLabelElement != null)
                                                            {
                                                                current_FR_FONDEMENT_RECORD.fondementjuridiquelabel = fondementLabelElement.Value;
                                                            }
                                                            current_FR_FONDEMENT_RECORD.loadFileName = filePath;
                                                            current_FR_FONDEMENT_RECORD.loadFileHash = fileHash;
                                                            FR_FONDEMENT_JURIDIQUE_RecordList.Add(current_FR_FONDEMENT_RECORD);
                                                        }
                                                        break;
                                               
                                                    case "IDENTIFICATION":
                                                        IEnumerable<XElement> valeurElementsIdent = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementIdent in valeurElementsIdent)
                                                        {
                                                            REG_DETAIL_IDENTIFICATION current_FR_IDENTIFICATION_RECORD = new REG_DETAIL_IDENTIFICATION();
                                                            current_FR_IDENTIFICATION_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement identElement = currentValeurElementIdent.Element("Identification");
                                                            if (identElement != null)
                                                            {
                                                                current_FR_IDENTIFICATION_RECORD.identification = identElement.Value;
                                                            }

                                                            XElement commentaireElementIdent = currentValeurElementIdent.Element("Commentaire");
                                                            if (commentaireElementIdent != null)
                                                            {
                                                                current_FR_IDENTIFICATION_RECORD.commentaire = commentaireElementIdent.Value;
                                                            }
                                                            current_FR_IDENTIFICATION_RECORD.loadFileName = filePath;
                                                            current_FR_IDENTIFICATION_RECORD.loadFileHash = fileHash;
                                                            FR_IDENTIFICATION_RecordList.Add(current_FR_IDENTIFICATION_RECORD);
                                                        }
                                                        break;

                                                    case "LIEU_DE_NAISSANCE":
                                                        FR_LIEU_DE_NAISSANCE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementLieu = element.Element("Valeur");
                                                        if (valeurElementLieu != null)
                                                        {
                                                            XElement lieuElement = valeurElementLieu.Element("Lieu");
                                                            if (lieuElement != null)
                                                            {
                                                                FR_LIEU_DE_NAISSANCE_RECORD.lieu = lieuElement.Value;
                                                            }
                                                            XElement paysElement = valeurElementLieu.Element("Pays");
                                                            if (paysElement != null)
                                                            {
                                                                FR_LIEU_DE_NAISSANCE_RECORD.pays = paysElement.Value;
                                                            }                                                            
                                                        }
                                                        FR_LIEU_DE_NAISSANCE_RECORD.loadFileName = filePath;
                                                        FR_LIEU_DE_NAISSANCE_RECORD.loadFileHash = fileHash;
                                                        FR_LIEU_DE_NAISSANCE_RecordList.Add(FR_LIEU_DE_NAISSANCE_RECORD);
                                                        
                                                        break;

                                                    case "MOTIFS":
                                                        FR_MOTIFS_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementMotifs = element.Element("Valeur");
                                                        if (valeurElementMotifs != null)
                                                        {
                                                            XElement motifsElement = valeurElementMotifs.Element("Motifs");
                                                            if (motifsElement != null)
                                                            {
                                                                FR_MOTIFS_RECORD.motifs = motifsElement.Value;
                                                            }                                                           
                                                        }
                                                        FR_MOTIFS_RecordList.Add(FR_MOTIFS_RECORD);
                                                    break;

                                                    case "NATIONALITE":
                                                        FR_NATIONALITE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementNat = element.Element("Valeur");
                                                        if (valeurElementNat != null)
                                                        {
                                                            XElement natElement = valeurElementNat.Element("Pays");
                                                            if (natElement != null)
                                                            {
                                                                FR_NATIONALITE_RECORD.pays = natElement.Value;
                                                            }
                                                            XElement commentaireElement = valeurElementNat.Element("Commentaire");
                                                            if (commentaireElement != null)
                                                            {
                                                                FR_NATIONALITE_RECORD.commentaire = commentaireElement.Value;
                                                            }
                                                        }
                                                        FR_NATIONALITE_RECORD.loadFileName = filePath;
                                                        FR_NATIONALITE_RECORD.loadFileHash = fileHash;
                                                        FR_NATIONALITE_RecordList.Add(FR_NATIONALITE_RECORD);
                                                    break;
                                                    
                                                    case "PASSEPORT":
                                                        IEnumerable<XElement> valeurElementsPasseport = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementPasseport in valeurElementsPasseport)
                                                        {
                                                            REG_DETAIL_PASSEPORT current_FR_PASSEPORT_RECORD = new REG_DETAIL_PASSEPORT();
                                                            current_FR_PASSEPORT_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement numeroElement = currentValeurElementPasseport.Element("NumeroPasseport");
                                                            if (numeroElement != null)
                                                            {
                                                                current_FR_PASSEPORT_RECORD.numeropasseport = numeroElement.Value;
                                                            }

                                                            XElement commentaireElementPasseport = currentValeurElementPasseport.Element("Commentaire");
                                                            if (commentaireElementPasseport != null)
                                                            {
                                                                current_FR_PASSEPORT_RECORD.commentaire = commentaireElementPasseport.Value;
                                                            }
                                                            current_FR_PASSEPORT_RECORD.loadFileName = filePath;
                                                            current_FR_PASSEPORT_RECORD.loadFileHash = fileHash;
                                                            FR_PASSEPORT_RecordList.Add(current_FR_PASSEPORT_RECORD);
                                                        }
                                                        break;

                                                    case "REFERENCE_ONU":
                                                        FR_REFERENCE_ONU_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementRefOnu = element.Element("Valeur");
                                                        if (valeurElementRefOnu != null)
                                                        {
                                                            XElement refOnuElement = valeurElementRefOnu.Element("ReferenceOnu");
                                                            if (refOnuElement != null)
                                                            {
                                                                FR_REFERENCE_ONU_RECORD.referenceonu = refOnuElement.Value;
                                                            }                                                           
                                                        }
                                                        FR_REFERENCE_ONU_RECORD.loadFileName = filePath;
                                                        FR_REFERENCE_ONU_RECORD.loadFileHash = fileHash;
                                                        FR_REFERENCE_ONU_RecordList.Add(FR_REFERENCE_ONU_RECORD);
                                                    break;

                                                    case "REFERENCE_UE":
                                                        FR_REFERENCE_UE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                        XElement valeurElementRefUe = element.Element("Valeur");
                                                        if (valeurElementRefUe != null)
                                                        {
                                                            XElement refUeElement = valeurElementRefUe.Element("ReferenceUe");
                                                            if (refUeElement != null)
                                                            {
                                                                FR_REFERENCE_UE_RECORD.referenceue = refUeElement.Value;
                                                            }
                                                        }
                                                        FR_REFERENCE_UE_RECORD.loadFileName = filePath;
                                                        FR_REFERENCE_UE_RECORD.loadFileHash = fileHash;
                                                        FR_REFERENCE_UE_RecordList.Add(FR_REFERENCE_UE_RECORD);
                                                    break;
                                                    
                                                    case "SITE_INTERNET":
                                                        IEnumerable<XElement> valeurElementsSiti = element.Elements("Valeur");

                                                        foreach (XElement currentValeurElementSiti in valeurElementsSiti)
                                                        {
                                                            REG_DETAIL_SITE_INTERNET current_FR_SITE_INTERNET_RECORD = new REG_DETAIL_SITE_INTERNET();
                                                            current_FR_SITE_INTERNET_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement sitiElement = currentValeurElementSiti.Element("SiteInternet");
                                                            if (sitiElement != null)
                                                            {
                                                                current_FR_SITE_INTERNET_RECORD.siteinternet = sitiElement.Value;
                                                            }
                                                            current_FR_SITE_INTERNET_RECORD.loadFileName = filePath;
                                                            current_FR_SITE_INTERNET_RECORD.loadFileHash = fileHash;
                                                            FR_SITE_INTERNET_RecordList.Add(current_FR_SITE_INTERNET_RECORD);
                                                        }
                                                        break;

                                                    case "TELEPHONE":
                                                        IEnumerable<XElement> valeurElementsTel = element.Elements("Valeur");
                                                        foreach (XElement currentValeurElementTel in valeurElementsTel)
                                                        {
                                                            REG_DETAIL_TELEPHONE current_FR_TELEPHONE_RECORD = new REG_DETAIL_TELEPHONE();
                                                            current_FR_TELEPHONE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;

                                                            XElement telElement = currentValeurElementTel.Element("Telephone");
                                                            if (telElement != null)
                                                            {
                                                                current_FR_TELEPHONE_RECORD.telephone = telElement.Value;
                                                            }
                                                            current_FR_TELEPHONE_RECORD.loadFileName = filePath;
                                                            current_FR_TELEPHONE_RECORD.loadFileHash = fileHash;
                                                            FR_TELEPHONE_RecordList.Add(current_FR_TELEPHONE_RECORD);
                                                        }
                                                        break;


                                                    case "TITRE":
                                                        IEnumerable<XElement> valeurElements = element.Elements("Valeur");
                                                        foreach (XElement currentValeurElement in valeurElements)
                                                        {
                                                            REG_DETAIL_TITRE current_FR_TITRE_RECORD = new REG_DETAIL_TITRE();
                                                            current_FR_TITRE_RECORD.idregistre = FR_SANCTION_LISTRecord.idregistre;
                                                            XElement titreElement = currentValeurElement.Element("Titre");
                                                            if (titreElement != null)
                                                            {
                                                                current_FR_TITRE_RECORD.titre = titreElement.Value;
                                                                current_FR_TITRE_RECORD.loadFileName = filePath;
                                                                current_FR_TITRE_RECORD.loadFileHash = fileHash;
                                                                FR_TITRE_RecordList.Add(current_FR_TITRE_RECORD);
                                                            }
                                                        }
                                                        break;







                                                }
                                            }
                                            break;
                                            ;

                                    }
                                }
                                FR_SANCTION_LIST_RecordList.Add(FR_SANCTION_LISTRecord);
                            }

                            else
                            {
                                xmlReader.Read();
                            }
                        }
                        else
                        {
                            xmlReader.Read();
                        }
                    }
                }


                loggerUtils.writeInfoLog("process", "Parsing is over. Truncating tables... ", db, fileHash, "fr_sanc.xml");

                string TruncateTables_status = db.TruncateTables();
                if (!TruncateTables_status.Equals("ERROR"))
                {
                    if (FR_SANCTION_LIST_RecordList.Count > 0)
                    { db.Insert_FR_SANCTION_LIST_record(FR_SANCTION_LIST_RecordList); }
                    if (FR_ADRESSE_PM_RecordList.Count > 0)
                    { db.Insert_FR_ADRESSE_PM(FR_ADRESSE_PM_RecordList); }
                    if (FR_ADRESSE_PP_RecordList.Count > 0)
                    { db.Insert_FR_ADRESSE_PP(FR_ADRESSE_PP_RecordList); }
                    if (FR_ALIAS_RecordList.Count > 0)
                    { db.Insert_FR_ALIAS(FR_ALIAS_RecordList); }
                    if (FR_AUTRE_IDENTITE_RecordList.Count > 0)
                    { db.Insert_FR_AUTRE_IDENTITE(FR_AUTRE_IDENTITE_RecordList); }
                    if (FR_COURRIEL_RecordList.Count > 0)
                    { db.Insert_FR_COURRIEL(FR_COURRIEL_RecordList); }
                    if (FR_DATE_DE_NAISSANCE_RecordList.Count > 0)
                    { db.Insert_FR_DATE_DE_NAISSANCE(FR_DATE_DE_NAISSANCE_RecordList); }
                    if (FR_FONDEMENT_JURIDIQUE_RecordList.Count > 0)
                    { db.Insert_FR_FONDEMENT_JURIDIQUE(FR_FONDEMENT_JURIDIQUE_RecordList); }
                    if (FR_IDENTIFICATION_RecordList.Count > 0)
                    { db.Insert_FR_IDENTIFICATION(FR_IDENTIFICATION_RecordList); }
                    if (FR_LIEU_DE_NAISSANCE_RecordList.Count > 0)
                    { db.Insert_FR_LIEU_DE_NAISSANCE(FR_LIEU_DE_NAISSANCE_RecordList); }
                    if (FR_MOTIFS_RecordList.Count > 0)
                    { db.Insert_FR_MOTIFS(FR_MOTIFS_RecordList); }
                    if (FR_NATIONALITE_RecordList.Count > 0)
                    { db.Insert_FR_NATIONALITE(FR_NATIONALITE_RecordList); }
                    if (FR_PASSEPORT_RecordList.Count > 0)
                    { db.Insert_FR_PASSEPORT(FR_PASSEPORT_RecordList); }
                    if (FR_PRENOM_RecordList.Count > 0)
                    { db.Insert_FR_PRENOM(FR_PRENOM_RecordList); }
                    if (FR_REFERENCE_ONU_RecordList.Count > 0)
                    { db.Insert_FR_REFERENCE_ONU(FR_REFERENCE_ONU_RecordList); }
                    if (FR_REFERENCE_UE_RecordList.Count > 0)
                    { db.Insert_FR_REFERENCE_UE(FR_REFERENCE_UE_RecordList); }
                    if (FR_SEXE_RecordList.Count > 0)
                    { db.Insert_FR_DETAIL_SEXE(FR_SEXE_RecordList); }
                    if (FR_SITE_INTERNET_RecordList.Count > 0)
                    { db.Insert_FR_SITE_INTERNET(FR_SITE_INTERNET_RecordList); }
                    if (FR_TELEPHONE_RecordList.Count > 0)
                    { db.Insert_FR_TELEPHONE(FR_TELEPHONE_RecordList); }
                    if (FR_TITRE_RecordList.Count > 0)
                    { db.Insert_FR_TITRE(FR_TITRE_RecordList); }

                }
                loggerUtils.writeInfoLog("process", "Finished inserting data.", db, fileHash, "fr_sanc.xml");

                loggerUtils.writeInfoLog("process", "Writing hash of new file into DB.", db, fileHash, "fr_sanc.xml");
                if (!db.InsertHash("FR_SANCTION_LIST", "fr_sanc.xml", fileHash, "MD5").Equals("SUCCESS"))
                {
                    loggerUtils.writeInfoLog("process", "Error writing hash to DB for file.", db, fileHash, "fr_sanc.xml");
                }
                
            }
            catch (Exception e)
            {
                loggerUtils.writeErrorLog(e.ToString());
            }
        }
    }


}
