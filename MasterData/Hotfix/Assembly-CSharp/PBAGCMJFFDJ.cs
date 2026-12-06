using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;

public class PBAGCMJFFDJ
{
	public Action FLENMJFHPKK;

	public readonly Action APMIGDHILLE;

	public readonly Action GJNCJNCJIGG;

	public readonly bool JCCBMHOONKC;

	public readonly bool HDOBFDBCADK;

	public List<CPCHHGOFGPK.DFADGOHHMJC> NBGJBKAKGMN;

	public List<PGCEMCDNEJI> AIHNOHMJAKL;

	public readonly KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB EMJFPDEDCPB;

	public uint IAAOJEJAHFN;

	public List<uint> JCHAGNCBHFJ;

	public List<uint> KGFHFMONKJF;

	public List<uint> HAJGHKCJBOO;

	public List<KGMAHEHMOFI> HNCAAGMAKBM;

	public int HDELJFCBLNC;

	public HOFJDJDNLAN LHDBHFGNLEJ;

	public bool AGNDHMKHCAB;

	public bool BCANGKEJOAA;

	public bool FEMADMMMNOC;

	public Action<Action> DMOKPDBFEEI;

	public readonly List<uint> POHJOGGAIMF = new List<uint>();

	public bool OICEGJEPLNB;

	public uint JIPCCPADALL = 1u;

	public void CEKCHDFLCKG(RepeatedField<PGCEMCDNEJI> CAHGFMMDNCF)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HJEOEEHIBHG.HODICPMNCEB;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>();
		foreach (PGCEMCDNEJI item in CAHGFMMDNCF)
		{
			uint num = item.HFECNFHCGGM;
			uint num2 = item.MBDABOECGJH;
			if (num == 200 || (num == 201 && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null))
			{
				IAAOJEJAHFN += num2;
				continue;
			}
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
			int num3 = oIJFLKHENML.PAPJDGEPNMB;
			GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(num3);
			if (item.MDDFBDBEDLO != 0 && !dictionary2.ContainsKey(oIJFLKHENML.PAPJDGEPNMB))
			{
				dictionary2.set_Item(oIJFLKHENML.PAPJDGEPNMB, item.HFECNFHCGGM);
				POHJOGGAIMF.Add(item.HFECNFHCGGM);
			}
			if ((item.MDDFBDBEDLO != 0 && item.MBDABOECGJH == 0) || repeatedField.Contains((uint)num3))
			{
				continue;
			}
			bool flag = num3 == LGKMAACCKOO.WeaponSkin.GetHashCode() || num3 == LGKMAACCKOO.WeaponModSkin.GetHashCode();
			if (((num3 == LGKMAACCKOO.Gun.GetHashCode()) | flag) && num2 == 0)
			{
				if (LHDBHFGNLEJ == HOFJDJDNLAN.SkinGacha)
				{
					CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC = new CPCHHGOFGPK.DFADGOHHMJC();
					dFADGOHHMJC.FFHELMIJJNE = item;
					NBGJBKAKGMN.Add(dFADGOHHMJC);
				}
				else
				{
					foreach (KeyValuePair<uint, uint> item2 in item.MHKEFAALEGD)
					{
						uint key = item2.Key;
						uint value = item2.Value;
						if (dictionary.ContainsKey(key))
						{
							dictionary.get_Item(key) += value;
						}
						else
						{
							dictionary.set_Item(key, value);
						}
					}
				}
				if (flag && item.MHKEFAALEGD.Count > 0)
				{
					if (JCHAGNCBHFJ == null)
					{
						JCHAGNCBHFJ = new List<uint>();
					}
					JCHAGNCBHFJ.Add(num);
				}
			}
			else if (flag)
			{
				if (KGFHFMONKJF == null)
				{
					KGFHFMONKJF = new List<uint>();
				}
				KGFHFMONKJF.Add(num);
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC2 = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC2.FFHELMIJJNE = item;
				NBGJBKAKGMN.Add(dFADGOHHMJC2);
			}
			else if (num3 == LGKMAACCKOO.ClothesPart.GetHashCode())
			{
				if (HAJGHKCJBOO == null)
				{
					HAJGHKCJBOO = new List<uint>();
				}
				HAJGHKCJBOO.Add(num);
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC3 = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC3.FFHELMIJJNE = item;
				NBGJBKAKGMN.Add(dFADGOHHMJC3);
			}
			else if (item.EMFJIGCCBJK.Count > 0)
			{
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC4 = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC4.FFHELMIJJNE = item;
				NBGJBKAKGMN.Add(dFADGOHHMJC4);
			}
			else if (num3 == LGKMAACCKOO.SupportTeam.GetHashCode() && (item?.MHKEFAALEGD?.Count ?? 0) > 0)
			{
				foreach (KeyValuePair<uint, uint> item3 in item.MHKEFAALEGD)
				{
					uint key2 = item3.Key;
					uint value2 = item3.Value;
					if (dictionary.ContainsKey(key2))
					{
						dictionary.get_Item(key2) += value2;
					}
					else
					{
						dictionary.set_Item(key2, value2);
					}
				}
			}
			else if (JCCBMHOONKC && dataById.HIOLAOAHEHF != 0)
			{
				if (dictionary.ContainsKey(num))
				{
					dictionary.get_Item(num) += num2;
				}
				else
				{
					dictionary.set_Item(num, num2);
				}
			}
			else
			{
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC5 = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC5.FFHELMIJJNE = item;
				NBGJBKAKGMN.Add(dFADGOHHMJC5);
			}
		}
		foreach (KeyValuePair<uint, uint> item4 in dictionary)
		{
			CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC6 = new CPCHHGOFGPK.DFADGOHHMJC();
			PGCEMCDNEJI pGCEMCDNEJI = new PGCEMCDNEJI();
			pGCEMCDNEJI.HFECNFHCGGM = item4.Key;
			pGCEMCDNEJI.MBDABOECGJH = item4.Value;
			pGCEMCDNEJI.DADPFNOEOJC = 0uL;
			dFADGOHHMJC6.FFHELMIJJNE = pGCEMCDNEJI;
			NBGJBKAKGMN.Add(dFADGOHHMJC6);
		}
		NBGJBKAKGMN.Sort((CPCHHGOFGPK.DFADGOHHMJC itemData1, CPCHHGOFGPK.DFADGOHHMJC itemData2) => CPCHHGOFGPK.AOJFGOANAMF(itemData1, itemData2));
	}

	public static void MGBCKPDDFNP(List<CPCHHGOFGPK.DFADGOHHMJC> NBGJBKAKGMN, List<uint> POHJOGGAIMF, Dictionary<CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD, RepeatedField<PGCEMCDNEJI>> IBPHEKBGENA, PKNEJOIFPNG AJCAMMJOKLA = null)
	{
		foreach (KeyValuePair<CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD, RepeatedField<PGCEMCDNEJI>> item in IBPHEKBGENA)
		{
			foreach (PGCEMCDNEJI item2 in item.Value)
			{
				if (item2.MDDFBDBEDLO != 0)
				{
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.HFECNFHCGGM);
					LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.PAPJDGEPNMB);
					if (item2.MDDFBDBEDLO != 0)
					{
						POHJOGGAIMF.Add(item2.MDDFBDBEDLO);
					}
				}
			}
		}
		List<CPCHHGOFGPK.DFADGOHHMJC> list = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		foreach (KeyValuePair<CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD, RepeatedField<PGCEMCDNEJI>> item3 in IBPHEKBGENA)
		{
			CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD key = item3.Key;
			foreach (PGCEMCDNEJI item4 in item3.Value)
			{
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC.FFHELMIJJNE = new PGCEMCDNEJI(item4);
				dFADGOHHMJC.PGCIBMAGMCI = key;
				dFADGOHHMJC.CLKKKGMFCLD = key == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraCoin || key == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraExpBook || key == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraDropPackage;
				list.Add(dFADGOHHMJC);
			}
		}
		IBPHEKBGENA.Clear();
		Dictionary<uint, CPCHHGOFGPK.DFADGOHHMJC> dictionary = new Dictionary<uint, CPCHHGOFGPK.DFADGOHHMJC>();
		Dictionary<uint, CPCHHGOFGPK.DFADGOHHMJC> dictionary2 = new Dictionary<uint, CPCHHGOFGPK.DFADGOHHMJC>();
		Dictionary<uint, CPCHHGOFGPK.DFADGOHHMJC> dictionary3 = new Dictionary<uint, CPCHHGOFGPK.DFADGOHHMJC>();
		foreach (CPCHHGOFGPK.DFADGOHHMJC item5 in list)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item5.FFHELMIJJNE.HFECNFHCGGM);
			GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB, ignoreEmpty: true);
			if (dataById2 != null && dataById2.HIOLAOAHEHF == 0)
			{
				NBGJBKAKGMN.Add(item5);
			}
			else if (item5.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtralUpAct)
			{
				if (dictionary2.ContainsKey(item5.FFHELMIJJNE.HFECNFHCGGM))
				{
					dictionary2.get_Item(item5.FFHELMIJJNE.HFECNFHCGGM).FFHELMIJJNE.MBDABOECGJH += item5.FFHELMIJJNE.MBDABOECGJH;
				}
				else
				{
					dictionary2.set_Item(item5.FFHELMIJJNE.HFECNFHCGGM, item5);
				}
			}
			else if (item5.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.LobbyStaminaTransfer)
			{
				if (dictionary3.ContainsKey(item5.FFHELMIJJNE.HFECNFHCGGM))
				{
					dictionary3.get_Item(item5.FFHELMIJJNE.HFECNFHCGGM).FFHELMIJJNE.MBDABOECGJH += item5.FFHELMIJJNE.MBDABOECGJH;
				}
				else
				{
					dictionary3.set_Item(item5.FFHELMIJJNE.HFECNFHCGGM, item5);
				}
			}
			else if (dictionary.ContainsKey(item5.FFHELMIJJNE.HFECNFHCGGM))
			{
				dictionary.get_Item(item5.FFHELMIJJNE.HFECNFHCGGM).FFHELMIJJNE.MBDABOECGJH += item5.FFHELMIJJNE.MBDABOECGJH;
			}
			else
			{
				dictionary.set_Item(item5.FFHELMIJJNE.HFECNFHCGGM, item5);
			}
		}
		foreach (KeyValuePair<uint, CPCHHGOFGPK.DFADGOHHMJC> item6 in dictionary)
		{
			NBGJBKAKGMN.Add(item6.Value);
		}
		foreach (KeyValuePair<uint, CPCHHGOFGPK.DFADGOHHMJC> item7 in dictionary2)
		{
			NBGJBKAKGMN.Add(item7.Value);
		}
		foreach (KeyValuePair<uint, CPCHHGOFGPK.DFADGOHHMJC> item8 in dictionary3)
		{
			NBGJBKAKGMN.Add(item8.Value);
		}
		FGFAMDNEEPK fGFAMDNEEPK = ((AJCAMMJOKLA == null) ? Singleton<MCBNKCBKKMC>.Instance.AKACCIHPIME.GGGKHFFLNAH : AJCAMMJOKLA.GGGKHFFLNAH);
		if (fGFAMDNEEPK != null)
		{
			foreach (GCEHAIOGOMN item9 in fGFAMDNEEPK.BGOBEEDFHOL)
			{
				uint oCIDOHDCKOC = item9.FGEKFKPFBBB;
				foreach (PGCEMCDNEJI item10 in item9.HKHNLAKKMGC)
				{
					CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC2 = new CPCHHGOFGPK.DFADGOHHMJC();
					dFADGOHHMJC2.FFHELMIJJNE = new PGCEMCDNEJI(item10);
					dFADGOHHMJC2.OCIDOHDCKOC = (int)oCIDOHDCKOC;
					NBGJBKAKGMN.Add(dFADGOHHMJC2);
				}
			}
			fGFAMDNEEPK.BGOBEEDFHOL.Clear();
		}
		NBGJBKAKGMN.Sort((CPCHHGOFGPK.DFADGOHHMJC itemData1, CPCHHGOFGPK.DFADGOHHMJC itemData2) => CPCHHGOFGPK.AOJFGOANAMF(itemData1, itemData2));
	}

	public void NJLKOLJPEPD()
	{
		Dictionary<CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD, RepeatedField<PGCEMCDNEJI>> oJMFDCDMILN = Singleton<MCBNKCBKKMC>.Instance.AKACCIHPIME.OJMFDCDMILN;
		if (oJMFDCDMILN.Count == 0)
		{
			oJMFDCDMILN = Singleton<KILGDGPEMBF>.Instance.OJMFDCDMILN;
		}
		MGBCKPDDFNP(NBGJBKAKGMN, POHJOGGAIMF, oJMFDCDMILN);
		IAAOJEJAHFN = Singleton<KMGAMKPNMOB>.Instance.OCMLNBLEIBA.KAHJDEJDDFL();
	}

	public PBAGCMJFFDJ(Action GABHIJJKEOE = null, Action ECAOBGBFAAL = null, bool EGNEOBEKBEO = false, bool KGLOKKNMGBF = false, List<Dictionary<string, uint>> NMADCNHILHG = null, List<PGCEMCDNEJI> DGENDJHBAOM = null, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB MJEDOEIJGNA = KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Dialog, Action DIPLCCLANAI = null)
	{
		FLENMJFHPKK = GABHIJJKEOE;
		APMIGDHILLE = ECAOBGBFAAL;
		JCCBMHOONKC = EGNEOBEKBEO;
		HDOBFDBCADK = KGLOKKNMGBF;
		NBGJBKAKGMN = CPCHHGOFGPK.BCBEIHHDMBH(NMADCNHILHG);
		AIHNOHMJAKL = DGENDJHBAOM;
		EMJFPDEDCPB = MJEDOEIJGNA;
		GJNCJNCJIGG = DIPLCCLANAI;
	}
}
