using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafeModelManager : ActivityKittyCafeManagerBase
{
	private GameObject JLHGJDKCEDO;

	private uint IECLCAKIKLI;

	private List<FFMJLJNIILJ> BLFEAOKCKNH;

	public Vector3 KittyCafeBirthPointSceneData;

	private Dictionary<uint, FFMJLJNIILJ> OPMPCDAIOCE;

	private Dictionary<int, List<uint>> PPGHJHCCEFF;

	private List<FNMBMMLEPIP> ADODBGJFILM;

	private Dictionary<uint, ActivityKittyCafeModel> EHBEPDIFOPH = new Dictionary<uint, ActivityKittyCafeModel>();

	private Dictionary<uint, ActivityKittycafe2ArticleModel> HDBOPHEINLC = new Dictionary<uint, ActivityKittycafe2ArticleModel>();

	private List<ELFHGMIKNKC> HAOILLLCJAA;

	private bool GIPIEKABMIK;

	private ActivityKittyCafePlayer JBHBEHHBHAC;

	private ActivityKittyCafeModelHelper GILGNMFNNEP;

	private Dictionary<uint, List<uint>> CBIAJKPAMKB;

	private Dictionary<uint, int> JPJPHOEJGNC;

	private List<uint> KPNKBLMMNJJ = new List<uint>();

	private List<uint> KKGLBFFHPPD = new List<uint>();

	private bool JJDGMKFDFAK;

	private List<uint> EHGJMKPIIEO = new List<uint>();

	private List<uint> MAHGADECKPE = new List<uint>();

	[KLHOELNDKEP]
	public uint TestAvatarId;

	private Dictionary<MFACDEPEBID.OGMIKHBPENG, List<CEKIEEDOGNM>> LIEOLJGMINH = new Dictionary<MFACDEPEBID.OGMIKHBPENG, List<CEKIEEDOGNM>>();

	private Dictionary<MFACDEPEBID.OGMIKHBPENG, List<uint>> DDPMLEMGOIP = new Dictionary<MFACDEPEBID.OGMIKHBPENG, List<uint>>();

	private const int MJHHLKICGEE = 3;

	private Dictionary<uint, List<uint>> NHBGEOHKGPO = new Dictionary<uint, List<uint>>();

	private static List<BPDKAGECMHA> DKNJKKHLDJO = new List<BPDKAGECMHA>();

	private List<BPDKAGECMHA> IJMLPLJEMDP = new List<BPDKAGECMHA>();

	private static HashSet<BPDKAGECMHA> DDJGPFOHJGO = new HashSet<BPDKAGECMHA>();

	private HashSet<BPDKAGECMHA> KBAPDKFGJOE = new HashSet<BPDKAGECMHA>();

	public GameObject DOGCCMHHLIM => JLHGJDKCEDO;

	public uint LNNFHHAFDLN => IECLCAKIKLI;

	public string KFCHNKNGHCO
	{
		get
		{
			if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
			{
				return "Player_M";
			}
			_ = Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD;
			_ = 1;
			return "Player_F";
		}
	}

	public ActivityKittyCafePlayer IOJEAFJFLEL => JBHBEHHBHAC;

	private List<APBHBAGHJCD> PCAJKENHOGE => Singleton<LMAIIFAKIDH>.Instance.HHEGHHFBKLM;

	private Dictionary<uint, APBHBAGHJCD> IBCLDECCBIF => Singleton<LMAIIFAKIDH>.Instance.GNHNAIBHAEL;

	private Dictionary<uint, APBHBAGHJCD> POHGEMFGFNM => Singleton<LMAIIFAKIDH>.Instance.FCOONLEKODP;

	private void JGHOHKADAFJ()
	{
		ADODBGJFILM.Clear();
		for (int i = 1; i < 7; i++)
		{
			if (LIEOLJGMINH.ContainsKey((MFACDEPEBID.OGMIKHBPENG)i))
			{
				JLNCHBDIEOJ dataById = LKPKEOCIFAI.AJAAOICDDAG.GetDataById(i);
				List<FNMBMMLEPIP> collection = DPBMBJEKDFN(LIEOLJGMINH.get_Item((MFACDEPEBID.OGMIKHBPENG)i), dataById.LAHLKNPGAEJ);
				ADODBGJFILM.AddRange(collection);
			}
		}
	}

	public void KPKLHJOAEHN(Vector3 IGPEAMDAAAF, bool CAIHPBAGPOP = true, Action<bool> IIEIHNFDAEC = null, bool HHDAJADNEMG = false)
	{
		if (!(null == JBHBEHHBHAC))
		{
			JBHBEHHBHAC.ENAOHNBNLNG(IGPEAMDAAAF.x, IGPEAMDAAAF.y, IGPEAMDAAAF.z, CAIHPBAGPOP, IIEIHNFDAEC, HHDAJADNEMG);
		}
	}

	protected void CNFGIIALCEB(FNMBMMLEPIP DOKKKLCAACH)
	{
		if (DOKKKLCAACH != null)
		{
			ActivityKittyCafeModel activityKittyCafeModel = IOOEPIHMDFP(DOKKKLCAACH.BAIDFAAKMIN, DOKKKLCAACH.OBLCBPDOBOI, MFACDEPEBID.IKBIGNDINKH.Npc, DOKKKLCAACH.GNIDCNLIIBE);
			if (null != activityKittyCafeModel)
			{
				activityKittyCafeModel.JBPKCNEDHAC(DOKKKLCAACH);
			}
		}
	}

	private BPDKAGECMHA LJHJMJIKGEN(uint DMOLFPGOGGI)
	{
		BPDKAGECMHA result = null;
		if (DMOLFPGOGGI == 0 || !DDPMLEMGOIP.ContainsKey((MFACDEPEBID.OGMIKHBPENG)DMOLFPGOGGI) || DDPMLEMGOIP.get_Item((MFACDEPEBID.OGMIKHBPENG)DMOLFPGOGGI).Count == 0)
		{
			Debug.LogError($"mylog:avatarType:{(MFACDEPEBID.OGMIKHBPENG)DMOLFPGOGGI}的动线池子为空");
			return result;
		}
		int count = DDPMLEMGOIP.get_Item((MFACDEPEBID.OGMIKHBPENG)DMOLFPGOGGI).Count;
		int index = HAOBKFPHLIJ.IOGPPMLPBDE(0, count);
		result = LKPKEOCIFAI.HCNLNMOHMLB.GetDataById(DDPMLEMGOIP.get_Item((MFACDEPEBID.OGMIKHBPENG)DMOLFPGOGGI).get_Item(index));
		DDPMLEMGOIP.get_Item((MFACDEPEBID.OGMIKHBPENG)DMOLFPGOGGI).RemoveAt(index);
		return result;
	}

	private void JHNEDKCMMAB()
	{
		NJPOOHHLPJE();
		PKAAOKDJKMN();
		for (int i = 1; i < 5; i++)
		{
			int jKGKBGCPPDN = (int)LKPKEOCIFAI.AJAAOICDDAG.GetDataById(i).LAHLKNPGAEJ;
			List<FNMBMMLEPIP> collection = DPBMBJEKDFN(PPGHJHCCEFF.get_Item(i), jKGKBGCPPDN);
			ADODBGJFILM.AddRange(collection);
		}
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		BNNALCDFIBA();
		JEOHPOOHDIA();
		MODICEEOPPK();
		KBAPDKFGJOE.Clear();
		IJMLPLJEMDP.Clear();
		NHBGEOHKGPO.Clear();
	}

	public Vector3 GCNGFIMPMDE(float ONGOCIIFDHH, float JCAIANEHFOD, float BEDDOOOLFAG)
	{
		return new Vector3(ONGOCIIFDHH, JCAIANEHFOD, BEDDOOOLFAG);
	}

	private List<FNMBMMLEPIP> DPBMBJEKDFN(List<uint> NPAEBGHJFLM, int JKGKBGCPPDN)
	{
		List<FNMBMMLEPIP> list = new List<FNMBMMLEPIP>();
		int num = NPAEBGHJFLM.Count;
		for (int i = 0; i < JKGKBGCPPDN; i++)
		{
			if (num == 0)
			{
				break;
			}
			int index = HAOBKFPHLIJ.IOGPPMLPBDE(0, num);
			uint num2 = NPAEBGHJFLM.get_Item(index);
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(num2);
			list.Add(dataById);
			num--;
		}
		return list;
	}

	public override void HDHBPLBCFEH()
	{
		base.HDHBPLBCFEH();
		BKLNOBHICGJ();
		IECLCAKIKLI = Singleton<LMAIIFAKIDH>.Instance.LNNFHHAFDLN;
		JIMMALJLCPG();
		JEOHPOOHDIA();
		HAOILLLCJAA = new List<ELFHGMIKNKC>();
		ELFHGMIKNKC item = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			HKPMBJJJGPG();
		});
		HAOILLLCJAA.Add(item);
		ELFHGMIKNKC item2 = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object BPHHALPPCME) =>
		{
			KJNGJNPHEMI();
			IJHPGEBMBPF();
		});
		HAOILLLCJAA.Add(item2);
	}

	private void PKAAOKDJKMN()
	{
		PPGHJHCCEFF = new Dictionary<int, List<uint>>();
		for (int i = 1; i <= 5; i++)
		{
			List<uint> list = new List<uint>();
			foreach (uint item in LKPKEOCIFAI.OKIEKJGFNIO.GetDataById(i).OMAPAFHFMIK)
			{
				list.Add(item);
			}
			PPGHJHCCEFF.Add(i, list);
		}
	}

	private BPDKAGECMHA MFFGOHLHPNF()
	{
		if (DDJGPFOHJGO == null || DDJGPFOHJGO.Count == 0)
		{
			HDHHGHADCGA();
		}
		if (KBAPDKFGJOE == null)
		{
			KBAPDKFGJOE = new HashSet<BPDKAGECMHA>();
		}
		HashSet<BPDKAGECMHA> hashSet = new HashSet<BPDKAGECMHA>(DDJGPFOHJGO);
		hashSet.ExceptWith(KBAPDKFGJOE);
		if (hashSet.Count > 0)
		{
			BPDKAGECMHA bPDKAGECMHA = hashSet.First();
			KBAPDKFGJOE.Add(bPDKAGECMHA);
			return bPDKAGECMHA;
		}
		return null;
	}

	private BPDKAGECMHA BKDEOKIFHKJ(uint GFHNAHCPKBN)
	{
		BPDKAGECMHA result = null;
		if (GFHNAHCPKBN == 0 || !CBIAJKPAMKB.ContainsKey(GFHNAHCPKBN) || CBIAJKPAMKB.get_Item(GFHNAHCPKBN).Count == 0)
		{
			Debug.LogError($"mylog:avatarType:{GFHNAHCPKBN}的动线池子为空");
			return result;
		}
		if (JPJPHOEJGNC.ContainsKey(GFHNAHCPKBN))
		{
			JPJPHOEJGNC.get_Item(GFHNAHCPKBN)++;
			if (JPJPHOEJGNC.get_Item(GFHNAHCPKBN) >= CBIAJKPAMKB.get_Item(GFHNAHCPKBN).Count)
			{
				JPJPHOEJGNC.set_Item(GFHNAHCPKBN, 0);
			}
			return LKPKEOCIFAI.HCNLNMOHMLB.GetDataById(CBIAJKPAMKB.get_Item(GFHNAHCPKBN).get_Item(JPJPHOEJGNC.get_Item(GFHNAHCPKBN)), ignoreEmpty: true);
		}
		return result;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
		uint oNKDJCNNNMK = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
		if (num == 58)
		{
			JICDFIHKMMC(oNKDJCNNNMK);
		}
	}

	public void EEABLDAGAPA(ActivityKittyCafeModelHelper NNIOCICCCAG)
	{
		GILGNMFNNEP = NNIOCICCCAG;
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.ModeFirstlLoadEnd, AEEFONLMNMB);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.ArticleLoadEnd, FECCJIHMMMN);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnKittyCafeUpgrade, BMEGMOIFNIP);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.UpdateNpcPools, LEDHEFMOGOB);
			Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
			KPNKBLMMNJJ.Clear();
			KKGLBFFHPPD.Clear();
			JJDGMKFDFAK = false;
		}
	}

	private bool CIONJHMCONI(FFMJLJNIILJ CKFMHOJOMIH)
	{
		if (CKFMHOJOMIH == null)
		{
			Debug.LogError("mylog:activitySimSceneData空");
			return false;
		}
		if (CKFMHOJOMIH.MEADJEFAKLH == 0)
		{
			Debug.LogError($"mylog:activitySimSceneData:{CKFMHOJOMIH.IHCHOJFOAAJ} article_group为0");
			return false;
		}
		POJJAPLJFGN dataById = LKPKEOCIFAI.NFKCCCEGIBN.GetDataById(CKFMHOJOMIH.MEADJEFAKLH);
		if (dataById == null)
		{
			Debug.LogError($"mylog:articleData空 activitySimSceneData.article_group{CKFMHOJOMIH.MEADJEFAKLH}");
			return false;
		}
		if (dataById.KJDGFOJPJCL == null || dataById.KJDGFOJPJCL.Length == 0)
		{
			Debug.LogError($"mylog:articleData.ArticleId {dataById.KJDGFOJPJCL} articleData.ArticleId错误");
			return false;
		}
		JAJFPFMAKBI jAJFPFMAKBI = null;
		foreach (uint item in dataById.KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById2 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(dataById2.OAECAMNLCID))
			{
				jAJFPFMAKBI = dataById2;
			}
		}
		if (jAJFPFMAKBI == null)
		{
			return false;
		}
		if (IOOEPIHMDFP(jAJFPFMAKBI.EKEGCFLMJLD, CKFMHOJOMIH.MEADJEFAKLH, MFACDEPEBID.IKBIGNDINKH.Article) is ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel)
		{
			activityKittycafe2ArticleModel.PCNOOPIDPKH(CKFMHOJOMIH);
			HDBOPHEINLC.Add(CKFMHOJOMIH.IHCHOJFOAAJ, activityKittycafe2ArticleModel);
			return true;
		}
		return false;
	}

	private void JEOHPOOHDIA()
	{
		if (HAOILLLCJAA == null || HAOILLLCJAA.Count <= 0)
		{
			return;
		}
		foreach (ELFHGMIKNKC item in HAOILLLCJAA)
		{
			item.OFCHJEBIIKP();
		}
	}

	public bool NIFMJACDKLN(uint DGADOBFGFNM)
	{
		if (PCAJKENHOGE == null)
		{
			return true;
		}
		foreach (APBHBAGHJCD item in PCAJKENHOGE)
		{
			for (int i = 0; i < item.OBLCBPDOBOI.Count; i++)
			{
				if (item.OBLCBPDOBOI[i] == DGADOBFGFNM)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void OCFJCMDNDEF()
	{
	}

	public override void CNPBKPOBKKB()
	{
		base.CNPBKPOBKKB();
	}

	private void GDDCOHBADCA()
	{
		if (!(null != JLHGJDKCEDO))
		{
			JLHGJDKCEDO = new GameObject("[LevelGroup]");
			JLHGJDKCEDO.transform.SetParent(MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCEKBPNMLMO.transform);
		}
	}

	public APBHBAGHJCD LOHIBMKGICM(uint DGADOBFGFNM)
	{
		if (POHGEMFGFNM == null || POHGEMFGFNM.Count == 0)
		{
			return null;
		}
		foreach (KeyValuePair<uint, APBHBAGHJCD> item in POHGEMFGFNM)
		{
			foreach (uint item2 in item.Value.OBLCBPDOBOI)
			{
				if (item2 == DGADOBFGFNM)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public void GFMKKDMDFEF(uint MOHNBHMBGNK, bool AHEMGBEDCLM = false)
	{
		if (POHGEMFGFNM == null)
		{
			return;
		}
		if (POHGEMFGFNM.ContainsKey(MOHNBHMBGNK))
		{
			APBHBAGHJCD aPBHBAGHJCD = POHGEMFGFNM.get_Item(MOHNBHMBGNK);
			if (!AHEMGBEDCLM)
			{
				PCAJKENHOGE.Remove(aPBHBAGHJCD);
			}
			POHGEMFGFNM.Remove(MOHNBHMBGNK);
			foreach (uint item in aPBHBAGHJCD.OBLCBPDOBOI)
			{
				ActivityKittyCafeModel activityKittyCafeModel = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IHLMGPCNGDN(item);
				if (activityKittyCafeModel != null)
				{
					activityKittyCafeModel.ABJNLJNMGAG(HAGLNLAFGNA: false);
				}
			}
		}
		Singleton<LMAIIFAKIDH>.Instance.DBHCCHFBLCP();
		MDOBLDEBPFK();
	}

	public void CNFGIIALCEB(uint JPKACAJIEPK)
	{
		if (JPKACAJIEPK != 0)
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(JPKACAJIEPK);
			CNFGIIALCEB(dataById);
		}
	}

	public void IJHPGEBMBPF()
	{
		KPNKBLMMNJJ = new List<uint>();
		foreach (FNMBMMLEPIP item in ADODBGJFILM)
		{
			CNFGIIALCEB(item);
		}
	}

	[CompilerGenerated]
	private void DKLEMKHNLIC(object BPHHALPPCME)
	{
		HKPMBJJJGPG();
	}

	public ActivityKittyCafeModel IHLMGPCNGDN(uint IMMJDDPMPDO)
	{
		if (IMMJDDPMPDO == 0)
		{
			return null;
		}
		EHBEPDIFOPH.TryGetValue(IMMJDDPMPDO, out var value);
		if (null != value)
		{
			return value;
		}
		return null;
	}

	[CompilerGenerated]
	private void HNHKJGJPCFN(object BPHHALPPCME)
	{
		KJNGJNPHEMI();
		IJHPGEBMBPF();
	}

	public FFMJLJNIILJ FPGCGIIPGLI(uint MJLLEPHPENL)
	{
		if (OPMPCDAIOCE.ContainsKey(MJLLEPHPENL))
		{
			return OPMPCDAIOCE.get_Item(MJLLEPHPENL);
		}
		return null;
	}

	private BPDKAGECMHA BMMGIGNPOHE()
	{
		if (DKNJKKHLDJO == null || DKNJKKHLDJO.Count == 0)
		{
			FCJKHHBLBED();
		}
		foreach (BPDKAGECMHA item in DKNJKKHLDJO)
		{
			if (!IJMLPLJEMDP.Contains(item))
			{
				IJMLPLJEMDP.Add(item);
				return LKPKEOCIFAI.HCNLNMOHMLB.GetDataById(item.LCHMEGGPHNH, ignoreEmpty: true);
			}
		}
		return null;
	}

	public void JIMMALJLCPG()
	{
		BLFEAOKCKNH = new List<FFMJLJNIILJ>();
		OPMPCDAIOCE = new Dictionary<uint, FFMJLJNIILJ>();
		foreach (uint item in LKPKEOCIFAI.INELHHBDMMC.GetDataById(IECLCAKIKLI, ignoreEmpty: true).BJHIGAPDGBP)
		{
			FFMJLJNIILJ dataById = LKPKEOCIFAI.HHGKFDHCNHC.GetDataById(item);
			if (dataById != null)
			{
				BLFEAOKCKNH.Add(dataById);
				if (dataById.MEADJEFAKLH != 0 && !OPMPCDAIOCE.ContainsKey(dataById.MEADJEFAKLH))
				{
					OPMPCDAIOCE.Add(dataById.MEADJEFAKLH, dataById);
				}
			}
		}
		string[] array = LKPKEOCIFAI.MEMFGCNAAMO.DFFNLNLKALD.Split(',');
		if (array.Length != 3)
		{
			Debug.LogError("mylog:Kittycafe2ParamData.PlayerBirth数据错误:" + LKPKEOCIFAI.MEMFGCNAAMO.DFFNLNLKALD);
			KittyCafeBirthPointSceneData = Vector3.zero;
		}
		else
		{
			KittyCafeBirthPointSceneData = new Vector3(array[0].PEJFEFKAJNC(), array[1].PEJFEFKAJNC(), array[2].PEJFEFKAJNC());
		}
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.ABCOMEGCLHL(KittyCafeBirthPointSceneData);
		ADODBGJFILM = new List<FNMBMMLEPIP>();
		FGNCNPNILJF();
		IFBCBOENJFN();
		JGHOHKADAFJ();
	}

	private void FCJKHHBLBED()
	{
		DKNJKKHLDJO = new List<BPDKAGECMHA>();
		foreach (uint item in LKPKEOCIFAI.HAGIAALOLCJ.GetDataById(3L, ignoreEmpty: true).BJHIGAPDGBP)
		{
			MLEKBFPMGGD dataById = LKPKEOCIFAI.ACFKOIGPHFE.GetDataById(item);
			if (dataById.DCNCKLOKFJM == 1)
			{
				BPDKAGECMHA dataById2 = LKPKEOCIFAI.HCNLNMOHMLB.GetDataById(dataById.LCHMEGGPHNH, ignoreEmpty: true);
				DKNJKKHLDJO.Add(dataById2);
			}
		}
	}

	private void FECCJIHMMMN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HDBOPHEINLC.ContainsKey(num))
		{
			KKGLBFFHPPD.Add(num);
			MAHGADECKPE.Add(num);
			if (HDBOPHEINLC.Count == KKGLBFFHPPD.Count)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.AllArticleLoadEnd, null, null);
			}
			if (EHGJMKPIIEO.Count == MAHGADECKPE.Count)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnArticleUpgraded, num, null);
			}
		}
	}

	public void HPIAPGKEMON()
	{
		if (!HDBOPHEINLC.ContainsKey(NLAEDIPELKB.EEIJBBIAIAE()))
		{
			return;
		}
		MCBADPAOMJF mCBADPAOMJF = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MFKJNBOIMGL();
		if (mCBADPAOMJF != null)
		{
			HDBOPHEINLC.get_Item(NLAEDIPELKB.EEIJBBIAIAE()).LBGDADCCFDI(mCBADPAOMJF.FAJOABKODDO);
			return;
		}
		uint num = Singleton<LMAIIFAKIDH>.Instance.HKNHADGECON;
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			HDBOPHEINLC.get_Item(NLAEDIPELKB.EEIJBBIAIAE()).LBGDADCCFDI(dataById.FAJOABKODDO);
		}
		else
		{
			Debug.LogError($"mylog:当前咖啡节等级{num}数据错误");
		}
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.ModeFirstlLoadEnd, AEEFONLMNMB);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.ArticleLoadEnd, FECCJIHMMMN);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnKittyCafeUpgrade, BMEGMOIFNIP);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.UpdateNpcPools, LEDHEFMOGOB);
			Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		}
	}

	private void FGNCNPNILJF()
	{
		LIEOLJGMINH.Clear();
		KGONNANCBFG dataById = LKPKEOCIFAI.OKIEKJGFNIO.GetDataById(1L);
		List<CEKIEEDOGNM> list = new List<CEKIEEDOGNM>();
		foreach (uint item in dataById.OMAPAFHFMIK)
		{
			if (LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item).OCJHLDHJBDC == Singleton<LMAIIFAKIDH>.Instance.OLFLMDKKLEL)
			{
				list.Add(new CEKIEEDOGNM(item));
			}
		}
		if (list.Count > 0)
		{
			LIEOLJGMINH.Add(MFACDEPEBID.OGMIKHBPENG.ResidentNpc, list);
		}
		KGONNANCBFG dataById2 = LKPKEOCIFAI.OKIEKJGFNIO.GetDataById(6L);
		List<CEKIEEDOGNM> list2 = new List<CEKIEEDOGNM>();
		foreach (uint item2 in dataById2.OMAPAFHFMIK)
		{
			if (LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item2).OCJHLDHJBDC == Singleton<LMAIIFAKIDH>.Instance.OLFLMDKKLEL)
			{
				list2.Add(new CEKIEEDOGNM(item2));
			}
		}
		if (list2.Count > 0)
		{
			LIEOLJGMINH.Add(MFACDEPEBID.OGMIKHBPENG.ResidentCatNpc, list2);
		}
		List<CEKIEEDOGNM> list3 = new List<CEKIEEDOGNM>();
		foreach (AODFIJKINIM item3 in Singleton<LMAIIFAKIDH>.Instance.PICIEEPDBKE)
		{
			if (item3.JMPIDLEGGNB == 0)
			{
				list3.Add(new CEKIEEDOGNM(item3.ODOOGKNMLHD));
			}
		}
		if (list3.Count > 0)
		{
			LIEOLJGMINH.Add(MFACDEPEBID.OGMIKHBPENG.CatNpc, list3);
		}
		List<CEKIEEDOGNM> list4 = new List<CEKIEEDOGNM>();
		List<CEKIEEDOGNM> value = new List<CEKIEEDOGNM>();
		List<CEKIEEDOGNM> value2 = new List<CEKIEEDOGNM>();
		foreach (uint item4 in LKPKEOCIFAI.OKIEKJGFNIO.GetDataById(3L).OMAPAFHFMIK)
		{
			if (Singleton<LMAIIFAKIDH>.Instance.EFNHEMDLPMK(item4))
			{
				list4.Add(new CEKIEEDOGNM(item4));
			}
		}
		if (list4.Count > 0)
		{
			LIEOLJGMINH.Add(MFACDEPEBID.OGMIKHBPENG.CafeNpc, list4);
		}
		LIEOLJGMINH.Add(MFACDEPEBID.OGMIKHBPENG.DialogNpc, value);
		LIEOLJGMINH.Add(MFACDEPEBID.OGMIKHBPENG.SecretNpc, value2);
		foreach (KeyValuePair<uint, APBHBAGHJCD> item5 in Singleton<LMAIIFAKIDH>.Instance.FCOONLEKODP)
		{
			APBHBAGHJCD value3 = item5.Value;
			if (value3 == null)
			{
				continue;
			}
			foreach (uint item6 in value3.OBLCBPDOBOI)
			{
				FNMBMMLEPIP dataById3 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item6);
				if (dataById3 == null || (dataById3.GNIDCNLIIBE != 4 && dataById3.GNIDCNLIIBE != 5) || !LIEOLJGMINH.ContainsKey((MFACDEPEBID.OGMIKHBPENG)dataById3.GNIDCNLIIBE))
				{
					continue;
				}
				bool flag = false;
				foreach (CEKIEEDOGNM item7 in LIEOLJGMINH.get_Item((MFACDEPEBID.OGMIKHBPENG)dataById3.GNIDCNLIIBE))
				{
					if (item7.FIPHOADBMOM == item6)
					{
						item7.LBLMIEAAGLH = 3u;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					LIEOLJGMINH.get_Item((MFACDEPEBID.OGMIKHBPENG)dataById3.GNIDCNLIIBE).Add(new CEKIEEDOGNM(item6, 3u));
				}
			}
		}
	}

	public void MDOBLDEBPFK()
	{
		if (POHGEMFGFNM == null || POHGEMFGFNM.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, APBHBAGHJCD> item in POHGEMFGFNM)
		{
			foreach (uint item2 in item.Value.OBLCBPDOBOI)
			{
				ActivityKittyCafeModel activityKittyCafeModel = BOOABKHDFOE(item2);
				if (null != activityKittyCafeModel)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.LoadModelUI, activityKittyCafeModel, item.Value);
					continue;
				}
				KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.LPNPICPBPKB(item2);
				if (kAFBGFFKCBA != null)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.LoadModelUI, kAFBGFFKCBA, item.Value);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.UpdateNpcPools, null, null);
				}
			}
		}
	}

	public void GHFEOGOGHIH()
	{
	}

	private void AEEFONLMNMB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (EHBEPDIFOPH.TryGetValue(num, out var value))
		{
			KPNKBLMMNJJ.Add(num);
			value.NLCMKBKGNCI();
			value.FAGMBBLGAGD(value);
			value.AHBAGKNPJFN(value);
		}
		else
		{
			if (num != 99999)
			{
				return;
			}
			JBHBEHHBHAC.NLCMKBKGNCI();
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.ELOIOHGEOKB(JBHBEHHBHAC.transform);
			JJDGMKFDFAK = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (KPNKBLMMNJJ.Count != EHBEPDIFOPH.Count || !JJDGMKFDFAK)
		{
			if (KPNKBLMMNJJ.Count == EHBEPDIFOPH.Count)
			{
				return;
			}
			foreach (ActivityKittyCafeModel value2 in EHBEPDIFOPH.Values)
			{
				if (!KPNKBLMMNJJ.Contains(value2.FFBPLOIDHDG))
				{
					stringBuilder.Append("--" + value2.FFBPLOIDHDG);
				}
			}
			Debug.Log("mylog:未加载" + stringBuilder.ToString());
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.AllActorLoadEnd, null, null);
		}
	}

	public ActivityKittycafe2ArticleModel FDNIBPPDOOK(uint IMMJDDPMPDO)
	{
		foreach (KeyValuePair<uint, ActivityKittycafe2ArticleModel> item in HDBOPHEINLC)
		{
			if (item.Value.FFBPLOIDHDG == IMMJDDPMPDO)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void MCDLIOMCBGP(BPDKAGECMHA AINKOCBOGHP)
	{
		KBAPDKFGJOE.Remove(AINKOCBOGHP);
	}

	public ActivityKittyCafeModel BOOABKHDFOE(uint IMMJDDPMPDO)
	{
		foreach (KeyValuePair<uint, ActivityKittyCafeModel> item in EHBEPDIFOPH)
		{
			if (item.Value.FFBPLOIDHDG == IMMJDDPMPDO)
			{
				return item.Value;
			}
		}
		return null;
	}

	private void LEDHEFMOGOB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FGNCNPNILJF();
		IFBCBOENJFN();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelInteractManager.CJDAGIKFFBL();
		foreach (KeyValuePair<uint, ActivityKittyCafeModel> item in EHBEPDIFOPH)
		{
			item.Value.BGEOHDGJPOC();
		}
		EHBEPDIFOPH.Clear();
		JGHOHKADAFJ();
		IJHPGEBMBPF();
	}

	public void GENJAPLEAPK(ActivityKittyCafeModel GIPMCPJCEIM)
	{
		if (EHBEPDIFOPH.ContainsValue(GIPMCPJCEIM))
		{
			GIPMCPJCEIM.BGEOHDGJPOC();
			EHBEPDIFOPH.Remove(GIPMCPJCEIM.FFBPLOIDHDG);
			KPNKBLMMNJJ.Remove(GIPMCPJCEIM.FFBPLOIDHDG);
		}
	}

	public void OABJOFLNJEB(uint LJBINOGLNBO)
	{
		NNEAOFHNIFA dataById = LKPKEOCIFAI.HADNDHIOPOM.GetDataById(LJBINOGLNBO);
		if (dataById != null)
		{
			HACEMDCCOIE(dataById.OBLCBPDOBOI);
		}
	}

	private void JICDFIHKMMC(uint ONKDJCNNNMK)
	{
		APBHBAGHJCD dataById = LKPKEOCIFAI.GCOKLNHBLMP.GetDataById(ONKDJCNNNMK);
		if (dataById != null && dataById.OCFFOEAMHPL == IECLCAKIKLI && dataById.IHNJPCIMJAN != 1)
		{
			PCAJKENHOGE.Add(dataById);
			Singleton<LMAIIFAKIDH>.Instance.DBHCCHFBLCP();
			MDOBLDEBPFK();
		}
	}

	private void BMEGMOIFNIP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EHGJMKPIIEO.Clear();
		MAHGADECKPE.Clear();
		uint jJDBINEHHEK = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HDBOPHEINLC != null && HDBOPHEINLC.Count > 0)
		{
			foreach (KeyValuePair<uint, ActivityKittycafe2ArticleModel> item in HDBOPHEINLC)
			{
				item.Value.HIGOIAFEJHA(jJDBINEHHEK);
				if (item.Value.IsUpdateLevel)
				{
					EHGJMKPIIEO.Add(item.Key);
				}
			}
		}
		List<FFMJLJNIILJ> list = new List<FFMJLJNIILJ>(BLFEAOKCKNH);
		foreach (KeyValuePair<uint, ActivityKittycafe2ArticleModel> item2 in HDBOPHEINLC)
		{
			if (BLFEAOKCKNH.Contains(item2.Value.BFEGBEDCDDC))
			{
				list.Remove(item2.Value.BFEGBEDCDDC);
			}
		}
		foreach (FFMJLJNIILJ item3 in list)
		{
			if (item3.MEADJEFAKLH != 0 && CIONJHMCONI(item3))
			{
				EHGJMKPIIEO.Add(item3.BJHIGAPDGBP);
			}
		}
		OCFJCMDNDEF();
	}

	public List<FFMJLJNIILJ> AJKMJMBDALC()
	{
		return BLFEAOKCKNH;
	}

	private void HDHHGHADCGA()
	{
		DDJGPFOHJGO = new HashSet<BPDKAGECMHA>();
		foreach (uint item in LKPKEOCIFAI.HAGIAALOLCJ.GetDataById(3L, ignoreEmpty: true).BJHIGAPDGBP)
		{
			MLEKBFPMGGD dataById = LKPKEOCIFAI.ACFKOIGPHFE.GetDataById(item);
			if (dataById.DCNCKLOKFJM == 2)
			{
				BPDKAGECMHA dataById2 = LKPKEOCIFAI.HCNLNMOHMLB.GetDataById(dataById.LCHMEGGPHNH, ignoreEmpty: true);
				DDJGPFOHJGO.Add(dataById2);
			}
		}
	}

	public uint FFGGFJLFBDN(uint DGADOBFGFNM)
	{
		if (Singleton<LMAIIFAKIDH>.Instance.DCACEPOKFOJ(DGADOBFGFNM))
		{
			return uint.MaxValue;
		}
		if (PCAJKENHOGE == null)
		{
			return uint.MaxValue;
		}
		foreach (APBHBAGHJCD value in POHGEMFGFNM.Values)
		{
			for (int i = 0; i < value.OBLCBPDOBOI.Count; i++)
			{
				if (value.OBLCBPDOBOI[i] == DGADOBFGFNM)
				{
					return 0u;
				}
			}
		}
		return uint.MaxValue;
	}

	private void KJNGJNPHEMI()
	{
		JBHBEHHBHAC = new GameObject().AddComponent<ActivityKittyCafePlayer>();
		JBHBEHHBHAC.LPGJJLFBFHO(MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.IAGBMBEDEGG.transform);
	}

	private void FIOPDGDLACB(BPDKAGECMHA KPNEOMBKADJ)
	{
		if (!IJMLPLJEMDP.Contains(KPNEOMBKADJ))
		{
			Debug.Log("mylog:错误的重置位置");
		}
		else
		{
			IJMLPLJEMDP.Remove(KPNEOMBKADJ);
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		if (!PFMHPPDIINL)
		{
			return;
		}
		foreach (KeyValuePair<uint, ActivityKittyCafeModel> item in EHBEPDIFOPH)
		{
			item.Value.PMPJAAFGOCC();
		}
	}

	private void IFBCBOENJFN()
	{
		DDPMLEMGOIP.Clear();
		for (int i = 1; i < 7; i++)
		{
			JLNCHBDIEOJ dataById = LKPKEOCIFAI.AJAAOICDDAG.GetDataById(i);
			List<uint> list = new List<uint>();
			for (int j = 0; j < dataById.LCHMEGGPHNH.Count; j++)
			{
				if (LKPKEOCIFAI.HCNLNMOHMLB.GetDataById(dataById.LCHMEGGPHNH[j]).JPDDDFABMGH == Singleton<LMAIIFAKIDH>.Instance.PJCGOBCOMAA)
				{
					list.Add(dataById.LCHMEGGPHNH[j]);
				}
			}
			DDPMLEMGOIP.Add((MFACDEPEBID.OGMIKHBPENG)i, list);
		}
	}

	public void KPEMGGOPIAG()
	{
	}

	public void OHGCDGODBKN(uint IMMJDDPMPDO)
	{
		ActivityKittyCafeModel activityKittyCafeModel = IHLMGPCNGDN(IMMJDDPMPDO);
		if (null != activityKittyCafeModel)
		{
			activityKittyCafeModel.BGEOHDGJPOC();
			EHBEPDIFOPH.Remove(IMMJDDPMPDO);
			KPNKBLMMNJJ.Remove(activityKittyCafeModel.FFBPLOIDHDG);
		}
	}

	private List<FNMBMMLEPIP> DPBMBJEKDFN(List<CEKIEEDOGNM> NPAEBGHJFLM, uint JKGKBGCPPDN)
	{
		List<FNMBMMLEPIP> list = new List<FNMBMMLEPIP>();
		for (int num = 3; num >= 0; num--)
		{
			List<CEKIEEDOGNM> list2 = new List<CEKIEEDOGNM>();
			foreach (CEKIEEDOGNM item in NPAEBGHJFLM)
			{
				if (item.LBLMIEAAGLH == num)
				{
					list2.Add(item);
				}
			}
			int num2 = list2.Count;
			long num3 = JKGKBGCPPDN - list.Count;
			for (int i = 0; i < num3; i++)
			{
				if (num2 == 0)
				{
					break;
				}
				int index = HAOBKFPHLIJ.IOGPPMLPBDE(0, num2);
				CEKIEEDOGNM cEKIEEDOGNM = list2.get_Item(index);
				FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(cEKIEEDOGNM.FIPHOADBMOM);
				list.Add(dataById);
				list2.RemoveAt(index);
				num2--;
			}
		}
		return list;
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		GDDCOHBADCA();
	}

	public void BNNALCDFIBA()
	{
		foreach (KeyValuePair<uint, ActivityKittyCafeModel> item in EHBEPDIFOPH)
		{
			item.Value.BGEOHDGJPOC();
		}
		EHBEPDIFOPH.Clear();
		foreach (KeyValuePair<uint, ActivityKittycafe2ArticleModel> item2 in HDBOPHEINLC)
		{
			item2.Value.BGEOHDGJPOC();
		}
		if (null != JBHBEHHBHAC)
		{
			JBHBEHHBHAC.BGEOHDGJPOC();
			JBHBEHHBHAC = null;
		}
		HDBOPHEINLC.Clear();
		KKGLBFFHPPD.Clear();
		EHGJMKPIIEO.Clear();
	}

	public ActivityKittyCafeModel IOOEPIHMDFP(string KPOKGLGFBGN, uint CPEBBANEDIO, MFACDEPEBID.IKBIGNDINKH HDDLHNJCCEO, uint GFHNAHCPKBN = 0u)
	{
		if (EHBEPDIFOPH.TryGetValue(CPEBBANEDIO, out var value))
		{
			return value;
		}
		ActivityKittyCafeModel activityKittyCafeModel = null;
		if (HDDLHNJCCEO == MFACDEPEBID.IKBIGNDINKH.Article)
		{
			activityKittyCafeModel = new GameObject().AddComponent<ActivityKittycafe2ArticleModel>();
			activityKittyCafeModel.NLACPMCGIJD(KPOKGLGFBGN, CPEBBANEDIO, HDDLHNJCCEO, MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCEKBPNMLMO.transform);
		}
		else
		{
			activityKittyCafeModel = new GameObject().AddComponent<ActivityKittyCafeModel>();
			activityKittyCafeModel.NLACPMCGIJD(KPOKGLGFBGN, CPEBBANEDIO, HDDLHNJCCEO, MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.IAGBMBEDEGG.transform, GFHNAHCPKBN);
			if (Singleton<LMAIIFAKIDH>.Instance.JOFMDJDMOMI(CPEBBANEDIO))
			{
				activityKittyCafeModel.PDMDGBFBFPF(null);
				activityKittyCafeModel.IKFEKJOELCN(MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.KLGAAIEIPLK(CPEBBANEDIO));
			}
			else
			{
				BPDKAGECMHA bNOBEGGPOEG = LJHJMJIKGEN(GFHNAHCPKBN);
				activityKittyCafeModel.PDMDGBFBFPF(bNOBEGGPOEG);
			}
			EHBEPDIFOPH.Add(CPEBBANEDIO, activityKittyCafeModel);
		}
		return activityKittyCafeModel;
	}

	public List<ActivityKittyCafeModel> FFNDCAFJNGH(uint MAPBNAFHLBB)
	{
		List<ActivityKittyCafeModel> list = new List<ActivityKittyCafeModel>();
		foreach (KeyValuePair<uint, ActivityKittyCafeModel> item in EHBEPDIFOPH)
		{
			if (item.Value.KCADMHNBEHF(MAPBNAFHLBB))
			{
				list.Add(item.Value);
			}
		}
		ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = MBEHCHAOHPK(MAPBNAFHLBB);
		if (null != activityKittycafe2ArticleModel)
		{
			list.Add(activityKittycafe2ArticleModel);
		}
		return list;
	}

	public ActivityKittycafe2ArticleModel MBEHCHAOHPK(uint MAPBNAFHLBB)
	{
		if (MAPBNAFHLBB == 0)
		{
			return null;
		}
		HDBOPHEINLC.TryGetValue(MAPBNAFHLBB, out var value);
		if (null != value)
		{
			return value;
		}
		return null;
	}

	public void ODCKMMBPBNK()
	{
		foreach (KeyValuePair<uint, ActivityKittycafe2ArticleModel> item in HDBOPHEINLC)
		{
			item.Value.MACBHLPMPPL();
		}
	}

	private void FDGMJHJKEBA(bool MAIMINDFNBD = false)
	{
		foreach (uint item in Singleton<LMAIIFAKIDH>.Instance.DFNPBBMMBIL())
		{
			NNEAOFHNIFA dataById = LKPKEOCIFAI.HADNDHIOPOM.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(dataById.OBLCBPDOBOI);
			if (dataById2 == null || dataById2.GNIDCNLIIBE != 3 || ADODBGJFILM.Contains(dataById2))
			{
				continue;
			}
			if (!NHBGEOHKGPO.ContainsKey(1u))
			{
				NHBGEOHKGPO.Add(1u, new List<uint>());
			}
			if (!NHBGEOHKGPO.ContainsKey(2u))
			{
				NHBGEOHKGPO.Add(2u, new List<uint>());
			}
			if (NHBGEOHKGPO.ContainsKey(1u) && NHBGEOHKGPO.get_Item(1u).Count >= 4)
			{
				NHBGEOHKGPO.get_Item(2u).Add(dataById2.OBLCBPDOBOI);
			}
			else if (!NHBGEOHKGPO.get_Item(1u).Contains(dataById2.OBLCBPDOBOI))
			{
				NHBGEOHKGPO.get_Item(1u).Add(dataById2.OBLCBPDOBOI);
				if (MAIMINDFNBD)
				{
					CNFGIIALCEB(dataById2);
				}
				else
				{
					ADODBGJFILM.Add(dataById2);
				}
			}
		}
	}

	private void HACEMDCCOIE(uint LOFLACBIOLH)
	{
		ActivityKittyCafeModel activityKittyCafeModel = IHLMGPCNGDN(LOFLACBIOLH);
		if (null == activityKittyCafeModel)
		{
			return;
		}
		FIOPDGDLACB(activityKittyCafeModel.NBGBMEBFKEK);
		BPDKAGECMHA bPDKAGECMHA = MFFGOHLHPNF();
		if (bPDKAGECMHA == null)
		{
			GENJAPLEAPK(activityKittyCafeModel);
		}
		else
		{
			activityKittyCafeModel.PDMDGBFBFPF(bPDKAGECMHA);
			activityKittyCafeModel.LHAABGPAGPO();
		}
		if (NHBGEOHKGPO.ContainsKey(1u) && NHBGEOHKGPO.get_Item(1u).Count != 0 && NHBGEOHKGPO.get_Item(1u).Contains(LOFLACBIOLH))
		{
			NHBGEOHKGPO.get_Item(1u).Remove(LOFLACBIOLH);
			if (NHBGEOHKGPO.ContainsKey(2u) && NHBGEOHKGPO.get_Item(2u).Count != 0)
			{
				uint num = NHBGEOHKGPO.get_Item(2u).First();
				NHBGEOHKGPO.get_Item(1u).Add(num);
				NHBGEOHKGPO.get_Item(2u).Remove(num);
				CNFGIIALCEB(num);
			}
		}
	}

	public void HKPMBJJJGPG()
	{
		KKGLBFFHPPD = new List<uint>();
		foreach (FFMJLJNIILJ item in BLFEAOKCKNH)
		{
			if (item.MEADJEFAKLH != 0)
			{
				CIONJHMCONI(item);
			}
		}
	}

	private void NJPOOHHLPJE()
	{
	}
}
