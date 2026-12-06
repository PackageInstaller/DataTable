using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using FireLineOut.Logic;
using GF2.Lenna.MiniGame.AIBehaviorTree;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Spine;
using Spine.Unity;
using UnityEngine;

public class LLDABKLNGOM : Singleton<LLDABKLNGOM>
{
	public static bool MEKFBNKOIPG;

	public GameObject DEFMPOCMDKC;

	[CompilerGenerated]
	private DILDPKDBBIP KMPAOJLDLCI__BackingField;

	public List<string> OHHGLPGEPHP = new List<string>();

	private BHBIIJMJMKO ENHCGEONBEE;

	private Dictionary<string, GameObject> CKJMBOMLIPM = new Dictionary<string, GameObject>();

	private Dictionary<string, GameObject> OGPBJOACPDH = new Dictionary<string, GameObject>();

	private Dictionary<string, GameObject> LBNFPAGJPCG = new Dictionary<string, GameObject>();

	private GameObject KNPDHGCAOKC;

	private GameObject KKEHMLBJCOH;

	private MiniShootBTHelper CAPFEJMBMHK;

	private List<GameObject> AGPKFHCIIGL = new List<GameObject>();

	private AJKNCHEJGEA GNFLLNNLBBG;

	public int BEFFDLDLLHA;

	private uint KPDJHMBKCEM;

	private long HAKHMKADMOO;

	private uint KMPBKMIAMAM;

	public bool HIKOFGJBMLK;

	public int MKPNBMJNFIL;

	public List<uint> FBKEOILLGCB = new List<uint>();

	[CompilerGenerated]
	private int ELECNCKKKND__BackingField;

	[CompilerGenerated]
	private int JENIHEBJDEL__BackingField;

	[CompilerGenerated]
	private int CABJPJBBJIL__BackingField = 1;

	[CompilerGenerated]
	private int OBFEDPPELEE__BackingField;

	[CompilerGenerated]
	private int JIJAPJGLOGE__BackingField;

	private uint NNBEGAPDBKC;

	public bool ANCCLNOCFGF;

	private List<uint> DMNBDADAAMH = new List<uint>();

	private Transform EKEDOPFCBKF;

	private Transform LDLIDDLBMEF;

	private Transform[] MKCCLHCHMED;

	private Dictionary<string, Queue<Transform>> LCNBGEJEKNE = new Dictionary<string, Queue<Transform>>();

	private List<uint> AADMPGHNDID = new List<uint>();

	private List<uint> DPFFNKDEIAA = new List<uint> { 1u, 11u, 2u, 3u, 10291u, 10292u, 10293u, 10294u };

	private List<uint> OJOELIIENJI = new List<uint> { 1u, 11u, 2u, 3u };

	public DILDPKDBBIP AHKDAIECCMM
	{
		[CompilerGenerated]
		get
		{
			return KMPAOJLDLCI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KMPAOJLDLCI__BackingField = value;
		}
	}

	public int GALDBAJOGLN => (int)(LKPKEOCIFAI.EBHOKKADIEN.GetDataById(KPDJHMBKCEM)?.PHGPIAOJIEN ?? 1);

	public uint DCMDGJBDAFI
	{
		get
		{
			return KPDJHMBKCEM;
		}
		set
		{
			KPDJHMBKCEM = value;
			JBHMEOLFPDG dataById = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(KPDJHMBKCEM);
			if (dataById != null)
			{
				KMPBKMIAMAM = dataById.MKFKIGOPDGB;
			}
		}
	}

	public uint DBAOJAMOMGC => KMPBKMIAMAM;

	public int NNLCPNPGPOO
	{
		[CompilerGenerated]
		get
		{
			return ELECNCKKKND__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ELECNCKKKND__BackingField = value;
		}
	}

	public int FNKJCGMFGLF
	{
		[CompilerGenerated]
		get
		{
			return JENIHEBJDEL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JENIHEBJDEL__BackingField = value;
		}
	}

	public int ABHPKLOCFDF
	{
		[CompilerGenerated]
		get
		{
			return CABJPJBBJIL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CABJPJBBJIL__BackingField = value;
		}
	}

	public int NOLFPLKOHNM
	{
		[CompilerGenerated]
		get
		{
			return OBFEDPPELEE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OBFEDPPELEE__BackingField = value;
		}
	}

	public int GLLJGALMNPL
	{
		[CompilerGenerated]
		get
		{
			return JIJAPJGLOGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JIJAPJGLOGE__BackingField = value;
		}
	}

	public Transform[] NIPHDPGGOBM()
	{
		return MKCCLHCHMED;
	}

	private void DIDANOEGHCF(string KABMNOLANPI)
	{
		if (!LBNFPAGJPCG.TryGetValue(KABMNOLANPI, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.LAJNFHJMGNL(KABMNOLANPI);
			LBNFPAGJPCG.Add(KABMNOLANPI, value);
		}
	}

	public void FLAHPFAKOPO(uint AMOHAPGEAIM)
	{
		ANCCLNOCFGF = true;
		NNBEGAPDBKC = AMOHAPGEAIM;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		RepeatedField<uint> repeatedField = Singleton<OMJKCNPMLBH>.Instance.DFDPHAEAPJB.OLDCFFCHHMK;
		int hDICLLGJLHK = 0;
		if (repeatedField.Count > 0)
		{
			uint num = repeatedField[0];
			dictionary.Add(num, (uint)FNKJCGMFGLF);
			hDICLLGJLHK = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) + FNKJCGMFGLF;
		}
		int num2 = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
		int num3 = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
		string cFJEFFEMCNH = num2.ToString("00") + ":" + num3.ToString("00");
		int count = Singleton<OMJKCNPMLBH>.Instance.DNDNKIGPCDN.Count;
		EPKEJGEMLCF ePKEJGEMLCF = new EPKEJGEMLCF(Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO, KMPBKMIAMAM, KPDJHMBKCEM, AMOHAPGEAIM, (uint)NNLCPNPGPOO, cFJEFFEMCNH, (uint)NOLFPLKOHNM, (uint)FNKJCGMFGLF, (uint)GLLJGALMNPL, (uint)count, (uint)hDICLLGJLHK, (uint)ABHPKLOCFDF, Singleton<OMJKCNPMLBH>.Instance.CPNLJKGNMAK() ? 1u : 0u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.FireMiniGamesLog, null, ePKEJGEMLCF);
		if (MEKFBNKOIPG)
		{
			JCJGGHMLEJM(-1000001);
			return;
		}
		if (NNLCPNPGPOO > Singleton<OMJKCNPMLBH>.Instance.DFDPHAEAPJB.CFPDINLKEEA)
		{
			JCJGGHMLEJM(-1000001);
			return;
		}
		if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA <= 0)
		{
			Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = 1;
		}
		if (Singleton<OMJKCNPMLBH>.Instance.CPNLJKGNMAK())
		{
			Singleton<BMDIPEFJKEB>.Instance.CCPHNNADJCM(DCMDGJBDAFI, (uint)Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA, (uint)NNLCPNPGPOO, dictionary, GECNIGDFLJL().LPDJFDAAJIK.AFKGFPOKECN, (uint)ABHPKLOCFDF, JCJGGHMLEJM);
		}
		else
		{
			Singleton<BDFHNBHCONP>.Instance.NMDEOFIAHDL(DCMDGJBDAFI, (uint)Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA, (uint)NNLCPNPGPOO, dictionary, GECNIGDFLJL().LPDJFDAAJIK.AFKGFPOKECN, JCJGGHMLEJM);
		}
		GNFLLNNLBBG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPNAMLNEDMJ) =>
		{
			JCJGGHMLEJM(-1000001);
		});
	}

	public BHBIIJMJMKO GECNIGDFLJL()
	{
		return ENHCGEONBEE;
	}

	public int KCIBKGAIBFH(string CHLDNALBNJM, GameObject LPADLIFMBAM)
	{
		return KCIBKGAIBFH(LPADLIFMBAM);
	}

	public void KHMAIMMKMDE(int CLJAGNNBCDP)
	{
		switch (CLJAGNNBCDP)
		{
		case 1:
			GKPHMLGGGFI();
			break;
		case 2:
			ELMLMPENOHK();
			break;
		case 3:
			LLKOINDIAFP();
			break;
		case 4:
			GAOONHLIJAB();
			break;
		}
	}

	private void MAGALKNMLEJ(string OBPFFNOFNIO)
	{
		if (!OGPBJOACPDH.TryGetValue(OBPFFNOFNIO, out var value))
		{
			value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(Singleton<JIHMNDGPNMF>.Instance.JPPDPPLDBFK(OBPFFNOFNIO));
			OGPBJOACPDH.Add(OBPFFNOFNIO, value);
		}
	}

	public bool BJOCDONIKOC()
	{
		if (ENHCGEONBEE == null || ENHCGEONBEE.FDMGGOHBIHH == null)
		{
			return true;
		}
		return ENHCGEONBEE.FDMGGOHBIHH.PJINJLBBEKI();
	}

	private void JCJGGHMLEJM(int MKMECBCAONH)
	{
		GNFLLNNLBBG?.OFCHJEBIIKP();
		GNFLLNNLBBG = null;
		if (MKMECBCAONH == -1000001)
		{
			if (NNBEGAPDBKC == IKALDPNAOPP.AMOHAPGEAIM)
			{
				if (Singleton<OMJKCNPMLBH>.Instance.CPNLJKGNMAK())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyStspShootSettingmentWinDialog);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootSettingmentWinDialog);
				}
			}
			else if (Singleton<OMJKCNPMLBH>.Instance.CPNLJKGNMAK())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyStspShootSettingmentDialog);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootSettingmentDialog);
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	public Transform JILNDNMMGFK()
	{
		return LDLIDDLBMEF;
	}

	public GameObject KBDKKIBILPH(string KABMNOLANPI)
	{
		if (CKJMBOMLIPM.TryGetValue(KABMNOLANPI, out var value))
		{
			return value;
		}
		return null;
	}

	private void KPBIKNNMJHF(uint JDIOPLGDMBD, List<uint> HMCKGIABEOB)
	{
		AADMPGHNDID.Add(JDIOPLGDMBD);
		OBMCHEEFBLL dataById = LKPKEOCIFAI.GFCOCIHAIKB.GetDataById(JDIOPLGDMBD);
		RepeatedField<int> repeatedField = LKPKEOCIFAI.LJOGMPKBAPP.GetDataById(dataById.NLNIODAMACF).BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			LKBAIMDPCLA dataById2 = LKPKEOCIFAI.OFBFHBKKPCA.GetDataById(repeatedField[i]);
			for (int j = 0; j < dataById2.AOILIMPLLND.Count; j++)
			{
				if (dataById2.AOILIMPLLND[j] > 0)
				{
					HMCKGIABEOB.Add((uint)dataById2.AOILIMPLLND[j]);
				}
			}
			for (int k = 0; k < dataById2.FFKJGOCOIIE.Count; k++)
			{
				uint num = (uint)dataById2.FFKJGOCOIIE[k] / OPBJLPKHLLO.FHLAKKLAHNB;
				if (AADMPGHNDID.IndexOf((uint)dataById2.FFKJGOCOIIE[k]) <= -1)
				{
					switch (num)
					{
					case 2u:
						GIELDOCLFNH((uint)dataById2.FFKJGOCOIIE[k], HMCKGIABEOB);
						break;
					case 3u:
						KPBIKNNMJHF((uint)dataById2.FFKJGOCOIIE[k], HMCKGIABEOB);
						break;
					case 4u:
						BFPPAMLFPHO((uint)dataById2.FFKJGOCOIIE[k], HMCKGIABEOB);
						break;
					case 6u:
						HMCKGIABEOB.Add((uint)dataById2.FFKJGOCOIIE[k]);
						break;
					}
				}
			}
		}
	}

	public void ABDOKEBKDLK(DILDPKDBBIP MFDJDMGHNPB, PIEGPGMPLMB KGLNMNDOJAM)
	{
		AHKDAIECCMM = MFDJDMGHNPB;
		ENHCGEONBEE.ABDOKEBKDLK(MFDJDMGHNPB, KGLNMNDOJAM);
	}

	public List<GBKHJPLILON> JJMDLNPKPOJ()
	{
		return ENHCGEONBEE.DBLGDPELFAF.JJMDLNPKPOJ();
	}

	public List<uint> JALIJKLJJOA()
	{
		return DMNBDADAAMH;
	}

	public GameObject AGGOFMKAOHP()
	{
		return Object.Instantiate(KKEHMLBJCOH, MKCCLHCHMED[6]);
	}

	public long DMOHGDOLALP()
	{
		return HAKHMKADMOO;
	}

	public Transform FCPOBCCKNMM()
	{
		return EKEDOPFCBKF;
	}

	public GameObject HAEPNOFIONM(Transform NMMILDIJDLE, string KABMNOLANPI, string IPHKEPIABKB, string IJANCPEJPBA, int GLCBMGPOPDH)
	{
		GameObject gameObject = Object.Instantiate(NPIHJIFKOEH(IPHKEPIABKB), NMMILDIJDLE);
		GameObject gameObject2 = KBDKKIBILPH(KABMNOLANPI);
		if (gameObject2 == null)
		{
			return gameObject;
		}
		Transform parent = gameObject.transform.Find("Spine");
		Object.Instantiate(gameObject2, parent).GetComponent<MeshRenderer>().sortingOrder = GLCBMGPOPDH;
		return gameObject;
	}

	private HBAMGKLDMEB HKMENJLNOKN()
	{
		return new HBAMGKLDMEB
		{
			HFFANBPOHJN = Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO,
			GICFPAGICGE = Singleton<OMJKCNPMLBH>.Instance.DBAOJAMOMGC
		};
	}

	public void GCOIBHGFMOC()
	{
		if (ENHCGEONBEE.FDMGGOHBIHH.BPPHOEHBHEO())
		{
			PPBOFMPEBEC()?.EKELMLFAEFL();
		}
		BEFFDLDLLHA = 0;
		Singleton<OMJKCNPMLBH>.Instance.GCOIBHGFMOC();
		NPFGHIPIOCD();
		if (ENHCGEONBEE != null)
		{
			ENHCGEONBEE.GCOIBHGFMOC();
		}
		ENHCGEONBEE = null;
		OHHGLPGEPHP.Clear();
		LCNBGEJEKNE.Clear();
	}

	public void CGOHGBMEDLN(KKGNCKOGBJP CIHIDFIEHMI, bool IMBDBDFDNLH)
	{
		if (ENHCGEONBEE != null && ENHCGEONBEE.FDMGGOHBIHH != null)
		{
			ENHCGEONBEE.FDMGGOHBIHH.CGOHGBMEDLN(CIHIDFIEHMI, IMBDBDFDNLH);
			if (ENHCGEONBEE.FDMGGOHBIHH.PJINJLBBEKI())
			{
				Singleton<KDKFCFONNNI>.Instance.FANBMNGPLKC();
				BIJNACHLGGF.AJDMBKIKIJL(JMIBAFKJDJF: true);
				PPBOFMPEBEC().EBNJLFAAEIF(HMGDPNIFNOI: true);
			}
			else
			{
				Singleton<KDKFCFONNNI>.Instance.EKELMLFAEFL();
				BIJNACHLGGF.AJDMBKIKIJL(JMIBAFKJDJF: false);
				PPBOFMPEBEC().EBNJLFAAEIF(HMGDPNIFNOI: false);
			}
			if (ENHCGEONBEE.FDMGGOHBIHH.BPPHOEHBHEO())
			{
				PPBOFMPEBEC()?.FANBMNGPLKC();
			}
			else
			{
				PPBOFMPEBEC()?.EKELMLFAEFL();
			}
		}
	}

	public GameObject NPIHJIFKOEH(string IPHKEPIABKB)
	{
		if (LBNFPAGJPCG.TryGetValue(IPHKEPIABKB, out var value))
		{
			return value;
		}
		DIDANOEGHCF(IPHKEPIABKB);
		if (LBNFPAGJPCG.TryGetValue(IPHKEPIABKB, out value))
		{
			return value;
		}
		LoggerHelper.Error("没有这个" + IPHKEPIABKB + "怪物啊！！");
		return null;
	}

	public bool DDIILPHBEBC()
	{
		if (ENHCGEONBEE == null || ENHCGEONBEE.FDMGGOHBIHH == null)
		{
			return false;
		}
		return ENHCGEONBEE.FDMGGOHBIHH.BPPHOEHBHEO();
	}

	[CompilerGenerated]
	private void BLHICOBJAMK(object BPNAMLNEDMJ)
	{
		JCJGGHMLEJM(-1000001);
	}

	private void NMEIFNEFHCN()
	{
		AADMPGHNDID.Clear();
		List<uint> list = new List<uint>();
		RepeatedField<int> repeatedField = LKPKEOCIFAI.JGBHLFNJEIA.GetDataById(Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO)?.BJHIGAPDGBP;
		RepeatedField<int> repeatedField2 = LKPKEOCIFAI.JGBHLFNJEIA.GetDataById(0L).BJHIGAPDGBP;
		RepeatedField<int> repeatedField3 = new RepeatedField<int>();
		if (repeatedField != null)
		{
			repeatedField3.AddRange(repeatedField);
		}
		if (repeatedField2 != null)
		{
			repeatedField3.AddRange(repeatedField2);
		}
		if (repeatedField3 != null)
		{
			for (int i = 0; i < repeatedField3.Count; i++)
			{
				FMAJOMGLFGL dataById = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(repeatedField3[i]);
				for (int j = 0; j < dataById.KFHOOKCDIGK.Count; j++)
				{
					uint num = dataById.KFHOOKCDIGK[j] / OPBJLPKHLLO.FHLAKKLAHNB;
					if (AADMPGHNDID.IndexOf(dataById.KFHOOKCDIGK[j]) <= -1)
					{
						switch (num)
						{
						case 2u:
							GIELDOCLFNH(dataById.KFHOOKCDIGK[j], list);
							break;
						case 3u:
							KPBIKNNMJHF(dataById.KFHOOKCDIGK[j], list);
							break;
						case 6u:
							list.Add(dataById.KFHOOKCDIGK[j]);
							break;
						}
					}
				}
			}
		}
		List<string> list2 = new List<string> { "Stsp_Common_Fix_MonsterAttack", "Stsp_SK_Fix_Week" };
		MAILIGGMICF dataById2 = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO);
		list2.Add(dataById2.ILGFLKKFKNF);
		list2.Add(dataById2.MGJLJKLIMKA);
		list2.Add(dataById2.BCGFPLDADIK);
		if (Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO == 1064)
		{
			list2.Add("Stsp_SK_Region_PinkPoison");
			list2.Add("Stsp_SK_Fix_Boom");
			list2.Add("Stsp_SK_BottleBoom");
			list2.Add("Stsp_BF_PinkPoison");
		}
		list = list.Distinct().ToList();
		for (int k = 0; k < list.Count; k++)
		{
			JMINGAJMBJK dataById3 = LKPKEOCIFAI.LAFFDIAKNKF.GetDataById(list.get_Item(k));
			list2.Add(dataById3.DHFDLIIJLKP);
		}
		for (int l = 0; l < list2.Count; l++)
		{
			if (!LCNBGEJEKNE.TryGetValue(list2.get_Item(l), out var value))
			{
				value = new Queue<Transform>();
				LCNBGEJEKNE.Add(list2.get_Item(l), value);
			}
			GameObject gameObject = IDOCLMMMDFD(list2.get_Item(l));
			if (gameObject != null)
			{
				for (int m = 0; m < 50; m++)
				{
					GameObject gameObject2 = Object.Instantiate(gameObject, EKEDOPFCBKF);
					IAMGAKNPEMB(gameObject2.transform, PIODBEFPPLA.Effect);
					Transform transform = gameObject2.transform;
					value.Enqueue(transform);
				}
			}
		}
	}

	private void CAPIDGJJPMG()
	{
		List<HHEEANJILKM> list = new List<HHEEANJILKM>();
		for (int i = 0; i < 200; i++)
		{
			GameObject gameObject = Object.Instantiate(KKEHMLBJCOH, MKCCLHCHMED[6]);
			HHEEANJILKM hHEEANJILKM = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<HHEEANJILKM>();
			hHEEANJILKM.AHPPCKAIMPI(gameObject.transform);
			list.Add(hHEEANJILKM);
		}
		for (int j = 0; j < list.Count; j++)
		{
			Singleton<FOIODEOPAEC>.Instance.GBCNPCHKCBF(list.get_Item(j));
		}
	}

	private void LLKOINDIAFP()
	{
		KKEHMLBJCOH = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(OMJKCNPMLBH.KCALJGFEMDP);
		AGPKFHCIIGL.Add(KKEHMLBJCOH);
	}

	public GameObject IDOCLMMMDFD(string OBPFFNOFNIO)
	{
		if (OGPBJOACPDH.TryGetValue(OBPFFNOFNIO, out var value))
		{
			return value;
		}
		MAGALKNMLEJ(OBPFFNOFNIO);
		return IDOCLMMMDFD(OBPFFNOFNIO);
	}

	public void GDKBEOLHNMC()
	{
		MPOMLKHNGGG();
		HIEEPMPIBJD();
		Singleton<MessageSystemEx>.Instance.SendMessage(FICLBMKLCJH.RestartMiniShootGame, null, null);
		LNCKJOIKFML();
	}

	private void MPOMLKHNGGG()
	{
		DMNBDADAAMH.Clear();
		RepeatedField<uint> repeatedField = Singleton<OMJKCNPMLBH>.Instance.DNDNKIGPCDN;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			GDDMMOAOICO dataById = LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(repeatedField[i]);
			if (dataById.OGMGGKHICJH != 0)
			{
				DMNBDADAAMH.Add(dataById.OGMGGKHICJH);
			}
		}
	}

	private void BFPPAMLFPHO(uint KKJMLHJPFPP, List<uint> HMCKGIABEOB)
	{
		AADMPGHNDID.Add(KKJMLHJPFPP);
		GECFJGCHJLE dataById = LKPKEOCIFAI.GHKNGIIIPCM.GetDataById(KKJMLHJPFPP);
		for (int i = 0; i < dataById.AOILIMPLLND.Count; i++)
		{
			if (dataById.AOILIMPLLND[i] > 0)
			{
				HMCKGIABEOB.Add((uint)dataById.AOILIMPLLND[i]);
			}
		}
		List<uint> list = new List<uint>();
		uint num = MIPLLHONIIO(dataById.EPBBMCCFDON);
		if (num != 0)
		{
			list.Add(num);
		}
		uint num2 = MIPLLHONIIO(dataById.HFBKGJHHGFC);
		if (num2 != 0)
		{
			list.Add(num2);
		}
		uint num3 = MIPLLHONIIO(dataById.HCMLGPDLCEM);
		if (num3 != 0)
		{
			list.Add(num3);
		}
		uint num4 = MIPLLHONIIO(dataById.DILBAJHEAFJ);
		if (num4 != 0)
		{
			list.Add(num4);
		}
		uint num5 = MIPLLHONIIO(dataById.ELAJKLEAGLL);
		if (num5 != 0)
		{
			list.Add(num5);
		}
		uint num6 = MIPLLHONIIO(dataById.PAHDEFHOGFN);
		if (num6 != 0)
		{
			list.Add(num6);
		}
		uint num7 = MIPLLHONIIO(dataById.CMFBPDCAHBF);
		if (num7 != 0)
		{
			list.Add(num7);
		}
		uint num8 = MIPLLHONIIO(dataById.IFPPNDCPEPJ);
		if (num8 != 0)
		{
			list.Add(num8);
		}
		uint num9 = MIPLLHONIIO(dataById.OOHFDOMHNLI);
		if (num9 != 0)
		{
			list.Add(num9);
		}
		uint num10 = MIPLLHONIIO(dataById.OAODGFPAFMG);
		if (num10 != 0)
		{
			list.Add(num10);
		}
		for (int j = 0; j < list.Count; j++)
		{
			uint num11 = list.get_Item(j) / OPBJLPKHLLO.FHLAKKLAHNB;
			if (AADMPGHNDID.IndexOf(list.get_Item(j)) <= -1)
			{
				switch (num11)
				{
				case 2u:
					GIELDOCLFNH(list.get_Item(j), HMCKGIABEOB);
					break;
				case 3u:
					KPBIKNNMJHF(list.get_Item(j), HMCKGIABEOB);
					break;
				case 4u:
					BFPPAMLFPHO(list.get_Item(j), HMCKGIABEOB);
					break;
				case 6u:
					HMCKGIABEOB.Add(list.get_Item(j));
					break;
				}
			}
		}
	}

	private void LNCKJOIKFML()
	{
		Singleton<OMJKCNPMLBH>.Instance.PEFPIKNIMCM();
		ENHCGEONBEE.HBGHGKJEBNF();
	}

	public HJDPJCKOKIB MENPFCFJJJD(Transform NMMILDIJDLE, string KABMNOLANPI, string OAJMKJOAHPO, int GLCBMGPOPDH)
	{
		HJDPJCKOKIB hJDPJCKOKIB = new HJDPJCKOKIB();
		GameObject gameObject = (hJDPJCKOKIB.IIHMKDNGOAA = Object.Instantiate(KNPDHGCAOKC, NMMILDIJDLE));
		GameObject gameObject2 = KBDKKIBILPH(KABMNOLANPI);
		if (gameObject2 == null)
		{
			return hJDPJCKOKIB;
		}
		Transform parent = gameObject.transform.Find("Player_Spine");
		int num = KCIBKGAIBFH(KABMNOLANPI, gameObject2);
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject3 = Object.Instantiate(gameObject2, parent);
			Collider[] componentsInChildren = gameObject3.GetComponentsInChildren<Collider>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].enabled = false;
			}
			gameObject3.GetComponent<MeshRenderer>().sortingOrder = GLCBMGPOPDH;
			SkeletonAnimation component = gameObject3.GetComponent<SkeletonAnimation>();
			component.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(OAJMKJOAHPO) ? "default" : OAJMKJOAHPO);
			component.Initialize(overwrite: true);
			hJDPJCKOKIB.BCDMOBAMDKK.Add(gameObject3);
		}
		return hJDPJCKOKIB;
	}

	public int NNKEKLCGGAF(PIODBEFPPLA ILCOFNCEADH, int GIIODPHINJI = 0)
	{
		//IL_0020: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xC5*/;
		}
		if ((int)/*Error near IL_0025: Stack underflow*/ <= 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ <= /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (int)/*Error near IL_0028: Stack underflow*/;
		/*Error near IL_0028: Read out of bounds.*/;
	}

	private void GIELDOCLFNH(uint FKOKEAEMJJB, List<uint> HMCKGIABEOB)
	{
		AADMPGHNDID.Add(FKOKEAEMJJB);
		NIGLDFLIHPB dataById = LKPKEOCIFAI.AMNOEIHONJA.GetDataById(FKOKEAEMJJB);
		for (int i = 0; i < dataById.AOILIMPLLND.Count; i++)
		{
			if (dataById.AOILIMPLLND[i] > 0)
			{
				HMCKGIABEOB.Add((uint)dataById.AOILIMPLLND[i]);
			}
		}
		List<uint> list = new List<uint>();
		uint num = MIPLLHONIIO(dataById.CGILCPPPKBF);
		if (num != 0)
		{
			list.Add(num);
		}
		uint num2 = MIPLLHONIIO(dataById.BNMBCPNJIIP);
		if (num2 != 0)
		{
			list.Add(num2);
		}
		uint num3 = MIPLLHONIIO(dataById.IFCHCHCEKFN);
		if (num3 != 0)
		{
			list.Add(num3);
		}
		uint num4 = MIPLLHONIIO(dataById.PAGELEIIEHP);
		if (num4 != 0)
		{
			list.Add(num4);
		}
		uint num5 = MIPLLHONIIO(dataById.AMEPEEJCFNH);
		if (num5 != 0)
		{
			list.Add(num5);
		}
		uint num6 = MIPLLHONIIO(dataById.ELJEIBMALDN);
		if (num6 != 0)
		{
			list.Add(num6);
		}
		uint num7 = MIPLLHONIIO(dataById.CIFMLHBFFGH);
		if (num7 != 0)
		{
			list.Add(num7);
		}
		uint num8 = MIPLLHONIIO(dataById.FOLDONGAPFN);
		if (num8 != 0)
		{
			list.Add(num8);
		}
		for (int j = 0; j < list.Count; j++)
		{
			uint num9 = list.get_Item(j) / OPBJLPKHLLO.FHLAKKLAHNB;
			if (AADMPGHNDID.IndexOf(list.get_Item(j)) <= -1)
			{
				switch (num9)
				{
				case 2u:
					GIELDOCLFNH(list.get_Item(j), HMCKGIABEOB);
					break;
				case 3u:
					KPBIKNNMJHF(list.get_Item(j), HMCKGIABEOB);
					break;
				case 4u:
					BFPPAMLFPHO(list.get_Item(j), HMCKGIABEOB);
					break;
				case 6u:
					HMCKGIABEOB.Add(list.get_Item(j));
					break;
				}
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		if (ENHCGEONBEE.FDMGGOHBIHH.BPPHOEHBHEO())
		{
			PPBOFMPEBEC()?.EKELMLFAEFL(DBAFOIJIEJH: true);
		}
		Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL = 0;
		Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF = 1;
		BEFFDLDLLHA = 0;
		NNLCPNPGPOO = 0;
		NOLFPLKOHNM = 0;
		Singleton<KDKFCFONNNI>.Instance.HAMEMBJNMJB();
		FBKEOILLGCB.Clear();
		GNFLLNNLBBG?.OFCHJEBIIKP();
		GNFLLNNLBBG = null;
		ANCCLNOCFGF = false;
	}

	public FDIJBEEJBBL PPBOFMPEBEC()
	{
		return ENHCGEONBEE?.DBLGDPELFAF;
	}

	private void GLBMLHKEKJN()
	{
		CAPFEJMBMHK = global::MHBIAGNFBKD<MiniShootBTHelper>.EEHDNOKMDPB();
		CAPFEJMBMHK.InitData();
	}

	public void JAAOFNCOEEA(uint CMIJCFHPPEM)
	{
		FBKEOILLGCB.Add(CMIJCFHPPEM);
		Singleton<OPBJLPKHLLO>.Instance.CDJJFMAHDBO(CMIJCFHPPEM, PPBOFMPEBEC().FLAEIHHNCPF);
	}

	private int KCIBKGAIBFH(GameObject LPADLIFMBAM)
	{
		int result = 1;
		GFSpine component = LPADLIFMBAM.GetComponent<GFSpine>();
		if (component == null)
		{
			return result;
		}
		result = 0;
		ExposedList<Spine.Animation> animations = component.KNGLGBNKODF.Data.Animations;
		string pattern = "_L[0-9]$";
		foreach (Spine.Animation item in animations)
		{
			if (Regex.IsMatch(item.Name, pattern))
			{
				int num = item.Name.get_Chars(item.Name.Length - 1) - 48;
				if (result < num)
				{
					result = num;
				}
			}
		}
		return result;
	}

	public void GADAEMMGMDC(Vector2 NFCIPBMPPDE, Vector2 PEHFLCOLBON)
	{
		ENHCGEONBEE.FDMGGOHBIHH.GADAEMMGMDC(NFCIPBMPPDE, PEHFLCOLBON);
	}

	public OCGAJBLMNAC CLEIDEGHNLA()
	{
		return ENHCGEONBEE.DBLGDPELFAF.FLAEIHHNCPF;
	}

	private void CKKDIJDDOGN()
	{
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(ENHCGEONBEE, ICICHNFCOBD: true);
	}

	private void MNAMMJKCHJO()
	{
		List<uint> list = null;
		list = ((Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO != 1029) ? OJOELIIENJI : DPFFNKDEIAA);
		for (int i = 0; i < list.Count; i++)
		{
			string text = LKPKEOCIFAI.FELJHGPEMLL.GetDataById(list.get_Item(i)).JIJPGBOJFIL;
			if (!LCNBGEJEKNE.TryGetValue(text, out var value))
			{
				value = new Queue<Transform>();
				LCNBGEJEKNE.Add(text, value);
			}
			for (int j = 0; j < 100; j++)
			{
				PIODBEFPPLA iLCOFNCEADH = PIODBEFPPLA.Drop;
				int num = NNKEKLCGGAF(iLCOFNCEADH, 10);
				GameObject gameObject = Object.Instantiate(EPJELCPHAHJ(), EKEDOPFCBKF);
				Object.Instantiate(Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(text), gameObject.transform.Find("effect"));
				Transform transform = gameObject.transform;
				ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					Renderer component = componentsInChildren[k].GetComponent<Renderer>();
					if (component != null)
					{
						component.sortingOrder += num;
					}
				}
				value.Enqueue(transform);
			}
		}
	}

	private void NPFGHIPIOCD()
	{
		for (int i = 0; i < AGPKFHCIIGL.Count; i++)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(AGPKFHCIIGL.get_Item(i));
		}
		AGPKFHCIIGL.Clear();
		foreach (KeyValuePair<string, GameObject> item in CKJMBOMLIPM)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		CKJMBOMLIPM.Clear();
		foreach (KeyValuePair<string, GameObject> item2 in OGPBJOACPDH)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Value);
		}
		OGPBJOACPDH.Clear();
		foreach (KeyValuePair<string, GameObject> item3 in LBNFPAGJPCG)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item3.Value);
		}
		LBNFPAGJPCG.Clear();
	}

	public Dictionary<string, Queue<Transform>> KIMPJCIGADG()
	{
		return LCNBGEJEKNE;
	}

	public void OELEHFLJJDP()
	{
		HLOFELBABKB.OELEHFLJJDP();
	}

	private void GKPHMLGGGFI()
	{
		string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.MAHBLGKJABK(OMJKCNPMLBH.KEIFMNIEBHI);
		KNPDHGCAOKC = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		AGPKFHCIIGL.Add(KNPDHGCAOKC);
		AGPKFHCIIGL.Add(Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(OMJKCNPMLBH.HNEPIGLLHEK));
		uint jCLGNBPDKJO = Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO;
		MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(jCLGNBPDKJO);
		MAGALKNMLEJ(dataById.CAGGMFGJFLJ);
		MAGALKNMLEJ(dataById.FHCFNGLAHCK);
		IMGACFHKPOP(dataById.PEJHJCMIFHL);
		LKPKEOCIFAI.LBEIMDHOCAH.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.LBEIMDHOCAH.Count; i++)
		{
			CHFHICGOMJD cHFHICGOMJD = LKPKEOCIFAI.LBEIMDHOCAH[i];
			if (cHFHICGOMJD.FIHGENMLNIJ == 4 && cHFHICGOMJD.EPLNKDOKDOD.Count >= 8)
			{
				string text = cHFHICGOMJD.EPLNKDOKDOD[7];
				if (!MFOJJCADFLK.FNGCCMMKDEK(text))
				{
					IMGACFHKPOP(text);
				}
			}
		}
	}

	private void ELMLMPENOHK()
	{
		CKPMLJPHPNA dataById = LKPKEOCIFAI.OHCLNJCLKFK.GetDataById(KMPBKMIAMAM);
		if (dataById == null)
		{
			LoggerHelper.Error("怪物加载异常找不到关卡id了");
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			ICDFCOGBEKM dataById2 = LKPKEOCIFAI.BJEKOIGPMDL.GetDataById(dataById.BJHIGAPDGBP[i]);
			JPODAEMLIHE dataById3 = LKPKEOCIFAI.BJJHKPBDEIA.GetDataById(dataById2.JMMBCAFFMFE);
			MGFNHKBDAGB(dataById3.PEJHJCMIFHL);
			DIDANOEGHCF(dataById3.BJPHPFFLPPA);
			if (OHHGLPGEPHP.IndexOf(dataById3.PEJHJCMIFHL) < 0)
			{
				OHHGLPGEPHP.Add(dataById3.PEJHJCMIFHL);
			}
		}
		GLBMLHKEKJN();
	}

	private void IFIOFADABNH()
	{
		GameObject gameObject = new GameObject("Pool");
		gameObject.transform.position = new Vector3(0f, 0f, 0f);
		gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EKEDOPFCBKF = gameObject.transform;
	}

	public GameObject EPJELCPHAHJ()
	{
		if (OGPBJOACPDH.TryGetValue("drop", out var value))
		{
			return value;
		}
		value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(Singleton<JIHMNDGPNMF>.Instance.ELDBKIMAAON(OMJKCNPMLBH.GFJAANONHPB));
		OGPBJOACPDH.Add("drop", value);
		return value;
	}

	public void LPGHBBNLIFA()
	{
		if (DEFMPOCMDKC == null)
		{
			DEFMPOCMDKC = new GameObject();
			DEFMPOCMDKC.name = "BehaviorTreeEffectTmp";
		}
		Singleton<DGECAIEOKKE>.Instance.HBADCEFODGB();
		HBAMGKLDMEB fJFBLIEHHMJ = HKMENJLNOKN();
		TickManager.LPGHBBNLIFA();
		ENHCGEONBEE = new BHBIIJMJMKO();
		ENHCGEONBEE.LPGHBBNLIFA(fJFBLIEHHMJ);
		CKKDIJDDOGN();
		MPOMLKHNGGG();
		Singleton<OMJKCNPMLBH>.Instance.AAENLLDDNON = 0u;
	}

	private uint MIPLLHONIIO(string COIDBKAFFGL)
	{
		//IL_0005: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_000a: Stack underflow*/ == checked((nint)/*Error near IL_0005: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Read out of bounds.*/;
	}

	private void GAOONHLIJAB()
	{
		FHNBEAJEFDG();
		IFIOFADABNH();
		CAPIDGJJPMG();
		NMEIFNEFHCN();
		MNAMMJKCHJO();
	}

	private void MGFNHKBDAGB(string KABMNOLANPI)
	{
		if (!CKJMBOMLIPM.TryGetValue(KABMNOLANPI, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.JBBBPIIOMNI(KABMNOLANPI);
			CKJMBOMLIPM.Add(KABMNOLANPI, value);
		}
	}

	private void FHNBEAJEFDG()
	{
		GameObject gameObject = new GameObject("GameRoot");
		gameObject.transform.position = new Vector3(0f, 0f, 0f);
		LDLIDDLBMEF = gameObject.transform;
		MKCCLHCHMED = new Transform[7];
		for (int i = 0; i < 7; i++)
		{
			PIODBEFPPLA pIODBEFPPLA = (PIODBEFPPLA)i;
			GameObject gameObject2 = new GameObject(pIODBEFPPLA.ToString());
			gameObject2.transform.position = new Vector3(0f, 0f, 0f);
			gameObject2.transform.parent = gameObject.transform;
			MKCCLHCHMED[i] = gameObject2.transform;
		}
	}

	public void MCIADIMHGMO()
	{
		HIEEPMPIBJD();
		AHKDAIECCMM = null;
	}

	public void PILFGDCHEAF(long HAKHMKADMOO)
	{
		this.HAKHMKADMOO = HAKHMKADMOO;
	}

	public bool OEOFKGCJEMN(long HAKHMKADMOO)
	{
		if (HAKHMKADMOO < 0)
		{
			return false;
		}
		if (HAKHMKADMOO <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(320022), null, (object d) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
			return true;
		}
		return false;
	}

	private void IAMGAKNPEMB(Transform OEHBJHOIKDN, PIODBEFPPLA ILCOFNCEADH)
	{
		int num = NNKEKLCGGAF(ILCOFNCEADH, 10);
		ParticleSystem[] componentsInChildren = OEHBJHOIKDN.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GetComponent<Renderer>().sortingOrder += num;
		}
	}

	private void IMGACFHKPOP(string KABMNOLANPI)
	{
		if (!CKJMBOMLIPM.TryGetValue(KABMNOLANPI, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.EIGJJNPGMIG(KABMNOLANPI);
			CKJMBOMLIPM.Add(KABMNOLANPI, value);
		}
	}
}
