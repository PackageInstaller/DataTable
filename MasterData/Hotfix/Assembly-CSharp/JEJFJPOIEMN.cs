using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using MiniGames.TpsShoot;
using UnityEngine;

public class JEJFJPOIEMN : Singleton<JEJFJPOIEMN>
{
	private uint FHIJJKLFAHG;

	public uint LMCKFHOGJDO;

	private MapField<uint, HILFKKKNJLI> HPOFMLPILJM;

	private RepeatedField<uint> JFLKDCCLDFF;

	private RepeatedField<uint> IGGMDFIFEJF;

	private List<uint> OEACFCPECHE;

	private Dictionary<int, List<DEPHOBFOHLE>> HNAPKJDICOP = new Dictionary<int, List<DEPHOBFOHLE>>();

	private Dictionary<int, DEPHOBFOHLE> FOBMLJOLBPK = new Dictionary<int, DEPHOBFOHLE>();

	private Dictionary<int, int> ADGLLNOOJID = new Dictionary<int, int>();

	private Dictionary<int, uint> PBFFLPBPMPN = new Dictionary<int, uint>();

	public static string AGCJINFDHHH = "_TpsSettingOpenFireModelkey";

	public static string NLKOPHIIJKD = "_TpsSettingCasterSkillModelModelKey";

	public static string PFNGBGPNIJC = "_TpsSettingCasterSceneModelKey";

	public static string EBDFECNCGNH = "_TpsSettingAutoPlayModelkey";

	public static string IDCBMLHGLMD = "_TpsSettingCrosshairMoveSpeedKey";

	public int NNAEFHOJEJJ
	{
		get
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(AGCJINFDHHH, 0);
		}
		set
		{
			PGCDLFJOLEL.JLMFMPLFJFL(AGCJINFDHHH, value);
		}
	}

	public int AFPHFKPJJGH
	{
		get
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(NLKOPHIIJKD, 1);
		}
		set
		{
			PGCDLFJOLEL.JLMFMPLFJFL(NLKOPHIIJKD, value);
		}
	}

	public int JGHOKAJKIJA
	{
		get
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(PFNGBGPNIJC, 0);
		}
		set
		{
			PGCDLFJOLEL.JLMFMPLFJFL(PFNGBGPNIJC, value);
		}
	}

	public int CLONOENCNFM
	{
		get
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(EBDFECNCGNH, 1);
		}
		set
		{
			PGCDLFJOLEL.JLMFMPLFJFL(EBDFECNCGNH, value);
		}
	}

	public float BBOFOKJLDJD
	{
		get
		{
			return PGCDLFJOLEL.EMNDFIBKDBE(IDCBMLHGLMD, 0.5f);
		}
		set
		{
			PGCDLFJOLEL.MGHDDJJGMBG(IDCBMLHGLMD, value);
		}
	}

	public List<DEPHOBFOHLE> HKFMGHEMMND(int OIALAHJEHLH)
	{
		if (HNAPKJDICOP.TryGetValue(OIALAHJEHLH, out var value))
		{
			return value;
		}
		return null;
	}

	public int FLMKGJKCFIM(int OIALAHJEHLH)
	{
		if (ADGLLNOOJID.TryGetValue(OIALAHJEHLH, out var value))
		{
			return value;
		}
		return -1;
	}

	public uint HPGBMBOMGND(uint PAPNJOHELJJ)
	{
		if (HPOFMLPILJM != null && HPOFMLPILJM.TryGetValue(PAPNJOHELJJ, out var value))
		{
			return value.FHGFCABIMMN;
		}
		return 0u;
	}

	public uint AJAMDKIGBBK()
	{
		return LKPKEOCIFAI.APBJCIINAHP.GetDataById(LMCKFHOGJDO)?.MELEPGJIGHO ?? 0;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CADEFBNLODC>(AFKDMDMGOAJ.MsgScTpsShootInfo, HLOFIHMOGFH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LHIMIDKJAOB>(AFKDMDMGOAJ.MsgScTpsShootStart, NKNJMCOHGHL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IFBBGGDGMMG>(AFKDMDMGOAJ.MsgScTpsShootFinish, NDOHEHLLJLA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PBKPNOMILEP>(AFKDMDMGOAJ.MsgScTpsShootRank, AIEOMEKAAIM);
	}

	public uint BNMAPLELHNL(uint PAPNJOHELJJ)
	{
		if (HPOFMLPILJM != null && HPOFMLPILJM.TryGetValue(PAPNJOHELJJ, out var value))
		{
			return value.OOPCDMFNNIE;
		}
		return 0u;
	}

	public bool JBCLJKHDFHI(uint NAJIIMOICOE)
	{
		if (HPOFMLPILJM == null)
		{
			return false;
		}
		if (HPOFMLPILJM.TryGetValue(NAJIIMOICOE, out var value))
		{
			return value.IDHNKHMOEHN;
		}
		return false;
	}

	private void HNDCNNNLHFK(CADEFBNLODC IHIJNGMLPPK)
	{
		OEACFCPECHE = new List<uint>();
		foreach (uint item in LKPKEOCIFAI.DAFALLGBCHO.GetDataById(LMCKFHOGJDO).BJHIGAPDGBP)
		{
			BDLEHLFJDAA dataById = LKPKEOCIFAI.PBEKBBCINNP.GetDataById(item);
			if (dataById.LNEDAIBACKJ == 0 || FNHILKKAINB(dataById.LNEDAIBACKJ))
			{
				OEACFCPECHE.Add(item);
			}
		}
	}

	private void HLOFIHMOGFH(CADEFBNLODC IHIJNGMLPPK)
	{
		FHIJJKLFAHG = IHIJNGMLPPK.FHIJJKLFAHG;
		HPOFMLPILJM = IHIJNGMLPPK.HPOFMLPILJM;
		JFLKDCCLDFF = IHIJNGMLPPK.IGGMDFIFEJF;
		IGGMDFIFEJF = IHIJNGMLPPK.GFCBODPNPKI;
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(FHIJJKLFAHG);
		if (dataById == null)
		{
			return;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null || LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.HOADMGEFGNP[TpsShootGameManager.moduleId]) == null)
		{
			return;
		}
		LMCKFHOGJDO = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById2.IHKPHLFBMKJ)
		{
			if (item.Key == TpsShootGameManager.moduleId)
			{
				LMCKFHOGJDO = item.Value;
				break;
			}
		}
		HNDCNNNLHFK(IHIJNGMLPPK);
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnReceiveTpsShootInfo, null, IHIJNGMLPPK);
	}

	public List<uint> LEMNFDIBBBH()
	{
		string[] array = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockChar").Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		List<uint> list2 = new List<uint>();
		if (JFLKDCCLDFF != null)
		{
			for (int j = 0; j < JFLKDCCLDFF.Count; j++)
			{
				uint num = JFLKDCCLDFF[j];
				if (!list.Contains(num))
				{
					BEMGCGEFLBP dataById = LKPKEOCIFAI.KCOFINJGOFI.GetDataById(num);
					if (dataById != null && dataById.LNEDAIBACKJ != 0)
					{
						list2.Add(num);
					}
				}
			}
		}
		return list2;
	}

	public void CFDGEBCHHAC(uint LCHBIFICKIB, uint PAPNJOHELJJ, uint MKLGCENPBKL, uint LLHOLOLDGHL, uint LEEPAILGEFG, uint CFPDINLKEEA, bool OMLFDMBPECE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EOAHFNJKGBB eOAHFNJKGBB = new EOAHFNJKGBB();
		eOAHFNJKGBB.FHIJJKLFAHG = LCHBIFICKIB;
		eOAHFNJKGBB.GICFPAGICGE = PAPNJOHELJJ;
		eOAHFNJKGBB.FHGFCABIMMN = MKLGCENPBKL;
		eOAHFNJKGBB.IILPPJKCLIO = LLHOLOLDGHL;
		eOAHFNJKGBB.KMJFHKHIHJC = (OMLFDMBPECE ? 1u : 2u);
		eOAHFNJKGBB.MMEEKIOMPOL = LEEPAILGEFG;
		eOAHFNJKGBB.OOPCDMFNNIE = CFPDINLKEEA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eOAHFNJKGBB, JJKNCOLEFOO);
	}

	public void ENOCFDDPMIC()
	{
		string text = "";
		for (int i = 0; i < IGGMDFIFEJF.Count; i++)
		{
			text += IGGMDFIFEJF[i];
			if (i < IGGMDFIFEJF.Count - 1)
			{
				text += ",";
			}
		}
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockGun", text);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CADEFBNLODC>(AFKDMDMGOAJ.MsgScTpsShootInfo, HLOFIHMOGFH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LHIMIDKJAOB>(AFKDMDMGOAJ.MsgScTpsShootStart, NKNJMCOHGHL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFBBGGDGMMG>(AFKDMDMGOAJ.MsgScTpsShootFinish, NDOHEHLLJLA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PBKPNOMILEP>(AFKDMDMGOAJ.MsgScTpsShootRank, AIEOMEKAAIM);
	}

	private void NDOHEHLLJLA(IFBBGGDGMMG IHIJNGMLPPK)
	{
		if (HPOFMLPILJM != null && HPOFMLPILJM.TryGetValue(IHIJNGMLPPK.GICFPAGICGE, out var value))
		{
			value.IILPPJKCLIO = IHIJNGMLPPK.IILPPJKCLIO;
			value.FHGFCABIMMN = IHIJNGMLPPK.FHGFCABIMMN;
			foreach (uint item in IHIJNGMLPPK.IGGMDFIFEJF)
			{
				if (!JFLKDCCLDFF.Contains(item))
				{
					JFLKDCCLDFF.Add(item);
				}
			}
			foreach (uint item2 in IHIJNGMLPPK.GFCBODPNPKI)
			{
				if (!IGGMDFIFEJF.Contains(item2))
				{
					IGGMDFIFEJF.Add(item2);
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnReceiveTpsShootFinish, null, IHIJNGMLPPK);
	}

	public List<uint> CNNAMJAPEIC()
	{
		string[] array = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockSkill").Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		List<uint> list2 = new List<uint>();
		if (OEACFCPECHE != null)
		{
			for (int j = 0; j < OEACFCPECHE.Count; j++)
			{
				uint num = OEACFCPECHE.get_Item(j);
				if (LKPKEOCIFAI.PBEKBBCINNP.GetDataById(num).LNEDAIBACKJ != 0 && !list.Contains(num))
				{
					list2.Add(num);
				}
			}
		}
		return list2;
	}

	public bool CGNLFBIEPBE(uint JGCHJNDCACB)
	{
		if (JGCHJNDCACB == 0)
		{
			return true;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("TpsShootLookAvg_" + JGCHJNDCACB, 0) == 0)
		{
			return false;
		}
		return true;
	}

	public void HIEEPMPIBJD()
	{
	}

	public List<string> MIEBEFNFFNJ(uint EMOAEIIAJCD)
	{
		List<string> list = new List<string>();
		HABJNDEDFKO dataById = LKPKEOCIFAI.APBJCIINAHP.GetDataById(LMCKFHOGJDO);
		foreach (uint item in LKPKEOCIFAI.BNGMEKGEIOH.GetDataById(dataById.ENDBPGBOKFL).BJHIGAPDGBP)
		{
			BEMGCGEFLBP dataById2 = LKPKEOCIFAI.KCOFINJGOFI.GetDataById(item);
			if (dataById2.LNEDAIBACKJ == EMOAEIIAJCD)
			{
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(596026, dataById2.PIDFFHNKGKK.EFBNCCHMFCE));
			}
		}
		foreach (uint item2 in LKPKEOCIFAI.DAFALLGBCHO.GetDataById(LMCKFHOGJDO).BJHIGAPDGBP)
		{
			BDLEHLFJDAA dataById3 = LKPKEOCIFAI.PBEKBBCINNP.GetDataById(item2);
			if (dataById3.LNEDAIBACKJ == EMOAEIIAJCD)
			{
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(596027, dataById3.LOFOELMBDBM.EFBNCCHMFCE, HOMJKCMHFCE.OEFJKLGKDEC(596023, dataById3.JJDBINEHHEK)));
			}
		}
		if (EMOAEIIAJCD == AJAMDKIGBBK())
		{
			list.Add(HOMJKCMHFCE.OEFJKLGKDEC(596028));
		}
		return list;
	}

	public void FKGEHFDBBKF(uint LCHBIFICKIB, int OIALAHJEHLH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BKNKDMLOOGG bKNKDMLOOGG = new BKNKDMLOOGG();
		bKNKDMLOOGG.FHIJJKLFAHG = LCHBIFICKIB;
		bKNKDMLOOGG.AHLAFIEFBED = (BKNKDMLOOGG.IBJDIIMLHAF.EPGKLMFIBMC)OIALAHJEHLH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKNKDMLOOGG, JJKNCOLEFOO);
	}

	public void ODNCMCPINML()
	{
		string text = "";
		for (int i = 0; i < JFLKDCCLDFF.Count; i++)
		{
			text += JFLKDCCLDFF[i];
			if (i < JFLKDCCLDFF.Count - 1)
			{
				text += ",";
			}
		}
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockChar", text);
	}

	public bool FNHILKKAINB(uint NAJIIMOICOE)
	{
		if (NAJIIMOICOE == 0)
		{
			return true;
		}
		bool flag = JBCLJKHDFHI(NAJIIMOICOE);
		uint num = LOOPDJFGLIH(NAJIIMOICOE);
		if (flag)
		{
			return num != 0;
		}
		return false;
	}

	public uint LOOPDJFGLIH(uint PAPNJOHELJJ)
	{
		if (HPOFMLPILJM != null && HPOFMLPILJM.TryGetValue(PAPNJOHELJJ, out var value))
		{
			return value.IILPPJKCLIO;
		}
		return 0u;
	}

	public void ACBFPOJLLHP(uint JGCHJNDCACB)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("TpsShootLookAvg_" + JGCHJNDCACB, 1);
	}

	public bool JABCHPAGOMH(uint DLCAAJHOCGI)
	{
		if (JFLKDCCLDFF == null)
		{
			return false;
		}
		foreach (uint item in JFLKDCCLDFF)
		{
			if (item == DLCAAJHOCGI)
			{
				return true;
			}
		}
		return false;
	}

	public void GCNFJGKLMDE(uint LCHBIFICKIB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PJNLIDGGFNB pJNLIDGGFNB = new PJNLIDGGFNB();
		pJNLIDGGFNB.FHIJJKLFAHG = LCHBIFICKIB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pJNLIDGGFNB, JJKNCOLEFOO);
	}

	public void PNPOAHMHDCN(uint KDABBICNPDJ)
	{
		if (FHIJJKLFAHG != KDABBICNPDJ)
		{
			return;
		}
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			return;
		}
		FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.HOADMGEFGNP[TpsShootGameManager.moduleId]);
		if (dataById3 == null)
		{
			return;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById2.IHKPHLFBMKJ)
		{
			if (item.Key == TpsShootGameManager.moduleId)
			{
				num = item.Value;
				break;
			}
		}
		HABJNDEDFKO dataById4 = LKPKEOCIFAI.APBJCIINAHP.GetDataById(num);
		if (dataById4 == null)
		{
			return;
		}
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - dataById3.EFEEKGFGNAF();
		DIHIALLHDGM dataById5 = LKPKEOCIFAI.PEAMPKAICME.GetDataById(dataById4.KGGMGNODPBD);
		if (dataById5 == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (uint item2 in dataById5.BJHIGAPDGBP)
		{
			ECBFEHIABAI dataById6 = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(item2);
			if (dataById6 != null)
			{
				uint num3 = dataById6.AONOBFFFPFK * 60;
				bool num4 = num2 >= 0 && num2 >= num3;
				bool flag = JBCLJKHDFHI(item2);
				if (num4 & flag)
				{
					list.Add(item2);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (uint item3 in list)
		{
			stringBuilder.Append(item3);
			if (item3 != list.Last())
			{
				stringBuilder.Append(",");
			}
		}
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockLevel", stringBuilder.ToString());
	}

	public void OAAFNHIJOHH(uint LCHBIFICKIB, int OIALAHJEHLH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!PBFFLPBPMPN.ContainsKey(OIALAHJEHLH))
		{
			PBFFLPBPMPN.Add(OIALAHJEHLH, 0u);
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - PBFFLPBPMPN.get_Item(OIALAHJEHLH) <= 5)
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnRefreshTpsShootRank, null, null);
			return;
		}
		if (OIALAHJEHLH == 1)
		{
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
		}
		FKGEHFDBBKF(LCHBIFICKIB, OIALAHJEHLH, JJKNCOLEFOO);
		PBFFLPBPMPN.set_Item(OIALAHJEHLH, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public void LHKOMFLIKBP()
	{
		string text = "";
		for (int i = 0; i < OEACFCPECHE.Count; i++)
		{
			text += OEACFCPECHE.get_Item(i);
			if (i < OEACFCPECHE.Count - 1)
			{
				text += ",";
			}
		}
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockSkill", text);
	}

	public void IINMACEKNAC(uint LCHBIFICKIB, uint PAPNJOHELJJ, uint GLMHFKJLMDP, uint EICKOKPLAJM, uint BBHAPEJAOMN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HCIFKFABBPK hCIFKFABBPK = new HCIFKFABBPK();
		hCIFKFABBPK.FHIJJKLFAHG = LCHBIFICKIB;
		hCIFKFABBPK.GICFPAGICGE = PAPNJOHELJJ;
		hCIFKFABBPK.OMPKIALFHKL = GLMHFKJLMDP;
		hCIFKFABBPK.HOHEFNPLCLH = EICKOKPLAJM;
		hCIFKFABBPK.NENFJMJLMHJ = BBHAPEJAOMN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hCIFKFABBPK, JJKNCOLEFOO);
	}

	public bool MIKGLDMEJFD(uint GLMHFKJLMDP)
	{
		return true;
	}

	public bool KCNBAOONAFK(uint KDABBICNPDJ)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return false;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			return false;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById2.IHKPHLFBMKJ)
		{
			if (item.Key == 21001)
			{
				num = item.Value;
				break;
			}
		}
		if (num == 0)
		{
			return false;
		}
		HABJNDEDFKO dataById3 = LKPKEOCIFAI.APBJCIINAHP.GetDataById(num);
		if (dataById3 == null)
		{
			return false;
		}
		foreach (uint item2 in LKPKEOCIFAI.DFFIBKLMPDK.GetDataById(dataById3.OLJNLKIMMFB).BJHIGAPDGBP)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.TpsShoot, item2) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public int CHJIFOGNFDH()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockTag", 0);
	}

	private void NKNJMCOHGHL(LHIMIDKJAOB IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnReceiveTpsShootStart, null, IHIJNGMLPPK);
	}

	public uint BFDGBFLMHAF(uint PAPNJOHELJJ)
	{
		if (HPOFMLPILJM != null && HPOFMLPILJM.TryGetValue(PAPNJOHELJJ, out var value))
		{
			return value.MMEEKIOMPOL;
		}
		return 0u;
	}

	public void GDDCGCJNKML(int OMDNLCPDFAB)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockTag", OMDNLCPDFAB);
	}

	private void AIEOMEKAAIM(PBKPNOMILEP IHIJNGMLPPK)
	{
		int key = (int)IHIJNGMLPPK.AHLAFIEFBED;
		if (!HNAPKJDICOP.ContainsKey(key))
		{
			HNAPKJDICOP.Add(key, new List<DEPHOBFOHLE>());
		}
		else
		{
			HNAPKJDICOP.get_Item(key).Clear();
		}
		for (int i = 0; i < IHIJNGMLPPK.NGBCLNIBILH.Count; i++)
		{
			if (IHIJNGMLPPK.NGBCLNIBILH[i].OOPCDMFNNIE != 0)
			{
				HNAPKJDICOP.get_Item(key).Add(IHIJNGMLPPK.NGBCLNIBILH[i]);
			}
		}
		HNAPKJDICOP.get_Item(key).Sort((DEPHOBFOHLE x, DEPHOBFOHLE y) => (x.OOPCDMFNNIE == y.OOPCDMFNNIE) ? x.PMBNHFBBLDJ.CompareTo(y.PMBNHFBBLDJ) : (-x.OOPCDMFNNIE.CompareTo(y.OOPCDMFNNIE)));
		int num = HNAPKJDICOP.get_Item(key).FindIndex((DEPHOBFOHLE dEPHOBFOHLE) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		ADGLLNOOJID.set_Item(key, num);
		if (num >= 0)
		{
			FOBMLJOLBPK.set_Item(key, HNAPKJDICOP.get_Item(key).get_Item(num));
		}
		else
		{
			FOBMLJOLBPK.set_Item(key, (DEPHOBFOHLE)null);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnReceiveTpsShootRank, null, IHIJNGMLPPK);
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnRefreshTpsShootRank, null, null);
	}

	public void CDIEOMKPJKJ(bool OMLFDMBPECE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime);
		string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
		uint num = 0u;
		if (OMLFDMBPECE)
		{
			LCEEHEILKCH lCEEHEILKCH = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.DHEDBNHHBBA(out var _);
			if (lCEEHEILKCH != null)
			{
				num = lCEEHEILKCH.LLHOLOLDGHL;
			}
		}
		uint levelId = TpsShootGameManager.levelId;
		uint charId = TpsShootGameManager.charId;
		uint gunId = TpsShootGameManager.gunId;
		uint oGMIPHFHEIA = ((TpsShootGameManager.FJBIJPPMPLK != PNDMODLPAKP.AutoFire) ? 1u : 0u);
		uint bHPGBPCEBHD = (uint)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.BHPGBPCEBHD;
		string mFEDIPDEJIO = num.ToString();
		string fHFMNAEKKIL = text;
		uint hKGBCBIHPFL = (uint)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.HKGBCBIHPFL;
		uint fHHHHHIMABG = ((MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal) ? 1u : 2u);
		uint nHHIPDPGILN = ((MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Battle) ? 1u : 2u);
		uint fOMFAONJJPG = 0u;
		if (Application.platform == RuntimePlatform.Android)
		{
			fOMFAONJJPG = 1u;
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			fOMFAONJJPG = 2u;
		}
		else if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			fOMFAONJJPG = 3u;
		}
		uint eBHEGGGJGBJ = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MADNJMAPIHA()?.JJDBINEHHEK ?? 0;
		uint pLDNADKNAIA = (OMLFDMBPECE ? 1u : 2u);
		uint totalDamagePlayerToEnemy = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.totalDamagePlayerToEnemy;
		uint lEEPAILGEFG = (uint)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HMAGKDKDAEM();
		uint cBJDHFJAMCL = (uint)Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL();
		uint cFPDINLKEEA = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OAHCNFKCEAL;
		uint nHNDALPJBOG = ((TpsShootGameManager.BAPGFLCAHDL == MEJCKPFBHIL.ManualFire) ? 1u : 2u);
		uint curDefenseHp = (uint)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curDefenseHp;
		uint jDIOPLGDMBD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillData.IHCHOJFOAAJ;
		MMMCPJLELDJ mMMCPJLELDJ = new MMMCPJLELDJ(levelId, charId, gunId, oGMIPHFHEIA, bHPGBPCEBHD, mFEDIPDEJIO, fHFMNAEKKIL, hKGBCBIHPFL, fHHHHHIMABG, nHHIPDPGILN, fOMFAONJJPG, eBHEGGGJGBJ, pLDNADKNAIA, totalDamagePlayerToEnemy, lEEPAILGEFG, cBJDHFJAMCL, cFPDINLKEEA, nHNDALPJBOG, curDefenseHp, jDIOPLGDMBD);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.TpsShootMiniGamesLog, null, mMMCPJLELDJ);
	}

	public DEPHOBFOHLE JJDPKHDIBEP(int OIALAHJEHLH)
	{
		if (FOBMLJOLBPK.TryGetValue(OIALAHJEHLH, out var value))
		{
			return value;
		}
		return null;
	}

	public List<uint> DPADONIHPJJ()
	{
		string[] array = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockGun").Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		List<uint> list2 = new List<uint>();
		if (IGGMDFIFEJF != null)
		{
			for (int j = 0; j < IGGMDFIFEJF.Count; j++)
			{
				uint num = IGGMDFIFEJF[j];
				if (!list.Contains(num) && LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(num) != null)
				{
					list2.Add(num);
				}
			}
		}
		return list2;
	}

	public bool DGFOCJLKJCL(uint KDABBICNPDJ)
	{
		if (FHIJJKLFAHG != KDABBICNPDJ)
		{
			return false;
		}
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return false;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			return false;
		}
		FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.HOADMGEFGNP[TpsShootGameManager.moduleId]);
		if (dataById3 == null)
		{
			return false;
		}
		if (HPOFMLPILJM != null)
		{
			string[] array = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_TpsShootUnlockLevel").Split(',');
			List<uint> list = new List<uint>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (uint.TryParse(array2[i], out var result))
				{
					list.Add(result);
				}
			}
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - dataById3.EFEEKGFGNAF();
			foreach (KeyValuePair<uint, HILFKKKNJLI> item in HPOFMLPILJM)
			{
				uint key = item.Key;
				HILFKKKNJLI value = item.Value;
				ECBFEHIABAI dataById4 = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(key);
				if (dataById4 != null)
				{
					uint num2 = dataById4.AONOBFFFPFK * 60;
					bool num3 = num >= 0 && num >= num2;
					bool flag = value.IDHNKHMOEHN;
					if ((num3 & flag) && !list.Contains(key))
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
