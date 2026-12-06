using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Lenna.MiniGame.AIBehaviorTree;
using GF2.Message;
using UnityEngine;

public class IAEHKHOJJGL : Singleton<IAEHKHOJJGL>
{
	[CompilerGenerated]
	private sealed class MKMNJCKHNJK
	{
		public IAEHKHOJJGL _003C_003E4__this;

		public uint score;

		public MKMNJCKHNJK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IKPLOLIAGOC(int o)
		{
			_003C_003E4__this.EABALHLIAKL(o, (int)score);
		}
	}

	[CompilerGenerated]
	private sealed class PMKDFOAMBOL
	{
		public long tmpCloseTime;

		public IAEHKHOJJGL _003C_003E4__this;

		public PMKDFOAMBOL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void ONFOJBMNLDK(object o)
		{
			tmpCloseTime--;
			_003C_003E4__this.OEOFKGCJEMN(tmpCloseTime);
		}
	}

	private Dictionary<uint, GameObject> NNADKKIKKMM;

	private GameObject JBCCBDHNEMF;

	private GameObject NPLDGDKLJCO;

	private GameObject ACGCHFEMGDF;

	private GameObject APCGCEBKPND;

	private GameObject NGJPDEBFCBI;

	private GameObject MJNGGOPCHLI;

	private GameObject BDADFOGMDCG;

	private GameController KAJNJMNGCPN;

	private UserController PDFMCCDFEDB;

	private MainController CEPMNGFALNC;

	private PlayerComponents NEPABNBMBCC;

	public GFSpine ANKAOONOMAO;

	private int FOFHCECDCCL;

	private int BKKMFJFHNJI;

	public bool DEIKMOAGIAN;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private long HAKHMKADMOO;

	public MonsterPoint IDHFENCOJHO;

	public GameObject OKPIFHHGFAN;

	public GameObject OKHJPJJMGPH;

	public GameObject HJKDMHAMMLH;

	public GameObject MAJOPFONAAI;

	public GameObject OOPDAMMIEGG;

	private List<GameObject> ODMJAMNPOKF;

	public GameObject GCNBKBOGDID;

	public JHPCIBIEANF IOMJJOIODFH;

	public IMHLGEGFGFM NKLOIHCAJOG;

	public MiniShootBTHelper CAPFEJMBMHK;

	public PIEGPGMPLMB OPDFGKGJILJ;

	public Camera MGKHHCLFKHN;

	public OGFIOFDELNG IJAGHEHGLDI;

	public OGFIOFDELNG IADBBMPHDHP;

	public int GALDBAJOGLN = 500;

	public int BEFFDLDLLHA;

	public bool HIKOFGJBMLK;

	public List<uint> CKNHLMJMCCO;

	public List<uint> HHOKFNBAFLP;

	public List<uint> FHJHMMMKMJL;

	public Transform LMJLCJPLEBA(Transform HDABPEEJGPC, string LOFOELMBDBM)
	{
		Transform[] componentsInChildren = HDABPEEJGPC.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].name == LOFOELMBDBM)
			{
				return componentsInChildren[i];
			}
		}
		return null;
	}

	public void MPCNKJNKGOL(IMHLGEGFGFM PHECHJACMGP)
	{
		CKNHLMJMCCO = new List<uint>();
		HHOKFNBAFLP = new List<uint>();
		FHJHMMMKMJL = new List<uint>();
		HIKOFGJBMLK = false;
		ODMJAMNPOKF = new List<GameObject>();
		DEIKMOAGIAN = false;
		FOFHCECDCCL = 0;
		BKKMFJFHNJI = 0;
		IADBBMPHDHP = OGFIOFDELNG.Running;
		NKLOIHCAJOG = PHECHJACMGP;
		CAPFEJMBMHK = global::MHBIAGNFBKD<MiniShootBTHelper>.EEHDNOKMDPB();
		NNADKKIKKMM = new Dictionary<uint, GameObject>();
		MGKHHCLFKHN = NKLOIHCAJOG.IDIFDAKBCOE.GetComponent<Camera>();
		MonsterPointCenter.curMonsterNum = 0;
		HOJOMELOMOC();
		IHGEKADOPPF();
		OPDFGKGJILJ = new PIEGPGMPLMB(MGKHHCLFKHN);
	}

	[CompilerGenerated]
	private void OGCIIAMBPCM(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		OKHJPJJMGPH = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(OKHJPJJMGPH, (GameObject)BPHHALPPCME);
	}

	public void PILFGDCHEAF(long HAKHMKADMOO)
	{
		this.HAKHMKADMOO = HAKHMKADMOO;
	}

	[CompilerGenerated]
	private void MAMJAFOLKAF(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		MAJOPFONAAI = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(MAJOPFONAAI, (GameObject)BPHHALPPCME);
	}

	public void GDKBEOLHNMC()
	{
		ANKAOONOMAO.JPFIFHHICAB(1f);
		Singleton<KDKFCFONNNI>.Instance.HAMEMBJNMJB();
		OPDFGKGJILJ.MHEEICBDOEE();
		PoolManager.IMEHFOJFKKB.HAJMDLEBEEF();
		HIKOFGJBMLK = false;
		SingleTon<GameController>.IMEHFOJFKKB.FLAEACGDFGL();
		SingleTon<GameController>.IMEHFOJFKKB.CKPLAPNHCJK();
		MonsterPointCenter.IMEHFOJFKKB.HBGHGKJEBNF();
		SingleTon<PlayerComponents>.IMEHFOJFKKB.HBGHGKJEBNF();
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.RestartMiniShootGame, null, null);
		Singleton<KDKFCFONNNI>.Instance.EKELMLFAEFL();
		IADBBMPHDHP = OGFIOFDELNG.Running;
	}

	public void HIEEPMPIBJD()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.ClearData, null, null);
		Singleton<KDKFCFONNNI>.Instance.EKELMLFAEFL();
		Singleton<KDKFCFONNNI>.Instance.HAMEMBJNMJB();
		OPDFGKGJILJ.MHEEICBDOEE();
		PoolManager.IMEHFOJFKKB.HAJMDLEBEEF();
	}

	public void DHIAAJDBJLA()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
	}

	public void GCOIBHGFMOC()
	{
		HIEEPMPIBJD();
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.ReleaseSpine, null, null);
		foreach (KeyValuePair<uint, GameObject> item in NNADKKIKKMM)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
			}
		}
		NNADKKIKKMM.Clear();
		DEAGFOOGAHP();
		CAPFEJMBMHK.UnloadAssets();
		Singleton<KDKFCFONNNI>.Instance.EKELMLFAEFL();
	}

	public void OOJJNGECGII()
	{
		BDADFOGMDCG.name = JPKBLHJDOAI.MEKONCAOKFG(IOMJJOIODFH.LOFOELMBDBM);
		BDADFOGMDCG.transform.SetParent(MJNGGOPCHLI.transform, worldPositionStays: false);
		BDADFOGMDCG.transform.localPosition = Vector3.zero;
		ANKAOONOMAO = BDADFOGMDCG.GetComponent<GFSpine>();
		ANKAOONOMAO.CJGPGBEDFBF = 40;
		ANKAOONOMAO.GetComponent<Collider>().enabled = false;
		ANKAOONOMAO.PADJHECFOCO("wait02", EIJJJNEBLLN: true);
		ANKAOONOMAO.DFGBMGNIAOB(NMBFAHLNFFF: true);
		SingleTon<PlayerComponents>.IMEHFOJFKKB.ShootPos = LMJLCJPLEBA(BDADFOGMDCG.transform, "Attack");
		if (GCNBKBOGDID != null)
		{
			GCNBKBOGDID.SetActive(value: true);
			GCNBKBOGDID.transform.SetParent(MJNGGOPCHLI.transform);
			SingleTon<PlayerComponents>.IMEHFOJFKKB.PlayerFireParticle = GCNBKBOGDID.GetComponentInChildren<ParticleSystem>();
		}
	}

	private void DEAGFOOGAHP()
	{
		for (int i = 0; i < ODMJAMNPOKF.Count; i++)
		{
			if (ODMJAMNPOKF.get_Item(i) != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ODMJAMNPOKF.get_Item(i));
			}
		}
		ODMJAMNPOKF.Clear();
	}

	public void FLAHPFAKOPO(uint PLDNADKNAIA)
	{
		MKMNJCKHNJK CS_0024_003C_003E8__locals6 = new MKMNJCKHNJK();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.score = (uint)SingleTon<PlayerComponents>.IMEHFOJFKKB.GANLJOHABEL();
		DEEMAOPDKAE dEEMAOPDKAE = new DEEMAOPDKAE(IOMJJOIODFH.BJHIGAPDGBP, CS_0024_003C_003E8__locals6.score, PLDNADKNAIA, BEFFDLDLLHA, CKNHLMJMCCO, HHOKFNBAFLP, FHJHMMMKMJL, MonsterBase.KillNum);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.DanmuMiniGamesLog, null, dEEMAOPDKAE);
		OEBNOHPPILG oEBNOHPPILG = Singleton<DKLFMKBIOFE>.Instance.IKIHKKACMDA();
		Singleton<DKLFMKBIOFE>.Instance.ICGFLMPONGC(oEBNOHPPILG.BJHIGAPDGBP, CS_0024_003C_003E8__locals6.score, (int o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EABALHLIAKL(o, (int)CS_0024_003C_003E8__locals6.score);
		});
		OCIHNAIAEFH();
	}

	private void IHGEKADOPPF()
	{
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.DPMPGCOKPEE("Monster/MonsterPoint/MonsterPoint.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object KBPOAHCNKOE) =>
		{
			IDHFENCOJHO = ((GameObject)BPHHALPPCME).GetComponent<MonsterPoint>();
			IDHFENCOJHO.gameObject.SetActive(value: false);
			OAPCJDHIOIG(IDHFENCOJHO.gameObject, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.MINDDDKNBDM("playerShoot.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			MJNGGOPCHLI = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(MJNGGOPCHLI, (GameObject)BPHHALPPCME);
			MJNGGOPCHLI.SetActive(value: true);
			MJNGGOPCHLI.transform.position = Vector3.zero;
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.PFMDGGCDKJF("PoolManager.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			NGJPDEBFCBI = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(NGJPDEBFCBI, (GameObject)BPHHALPPCME);
			NGJPDEBFCBI.SetActive(value: true);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.FHDKOEPEEDI("BulletEffect.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			OKPIFHHGFAN = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(OKPIFHHGFAN, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.FHDKOEPEEDI("BulletEnemyEffect.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			OKHJPJJMGPH = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(OKHJPJJMGPH, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.FHDKOEPEEDI("EnemyRunEffect.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			HJKDMHAMMLH = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(HJKDMHAMMLH, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.FHDKOEPEEDI("PlayerDeath.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			OOPDAMMIEGG = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(OOPDAMMIEGG, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.FHDKOEPEEDI("EnemyHitEffect.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			MAJOPFONAAI = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(MAJOPFONAAI, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
		global::MHBIAGNFBKD<DFLDENDCKDD>.EEHDNOKMDPB().GAJCAICABIB<GameObject>(Singleton<JIHMNDGPNMF>.Instance.FHDKOEPEEDI("PlayerFire.prefab"), (string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN) =>
		{
			GCNBKBOGDID = Object.Instantiate((GameObject)BPHHALPPCME);
			OAPCJDHIOIG(GCNBKBOGDID, (GameObject)BPHHALPPCME);
		});
		BKKMFJFHNJI++;
	}

	[CompilerGenerated]
	private void GPDKBOAGHJP(string ILNNHDBMNMF, object BPHHALPPCME, object KBPOAHCNKOE)
	{
		IDHFENCOJHO = ((GameObject)BPHHALPPCME).GetComponent<MonsterPoint>();
		IDHFENCOJHO.gameObject.SetActive(value: false);
		OAPCJDHIOIG(IDHFENCOJHO.gameObject, (GameObject)BPHHALPPCME);
	}

	[CompilerGenerated]
	private void HIJJPHDGKGD(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		OOPDAMMIEGG = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(OOPDAMMIEGG, (GameObject)BPHHALPPCME);
	}

	public void OAPCJDHIOIG(GameObject BPNAMLNEDMJ, GameObject LDODPLIDHMB)
	{
		BPNAMLNEDMJ.SetActive(value: false);
		ODMJAMNPOKF.Add(LDODPLIDHMB);
		FOFHCECDCCL++;
		if (FOFHCECDCCL == BKKMFJFHNJI)
		{
			CBELBFJJCPJ();
		}
	}

	private void HOJOMELOMOC()
	{
		GameObject gameObject = new GameObject("Controllers");
		JBCCBDHNEMF = new GameObject("GameController");
		NPLDGDKLJCO = new GameObject("UserController");
		ACGCHFEMGDF = new GameObject("LoadController");
		APCGCEBKPND = new GameObject("MainController");
		JBCCBDHNEMF.transform.SetParent(gameObject.transform);
		NPLDGDKLJCO.transform.SetParent(gameObject.transform);
		ACGCHFEMGDF.transform.SetParent(gameObject.transform);
		APCGCEBKPND.transform.SetParent(gameObject.transform);
		KAJNJMNGCPN = JBCCBDHNEMF.AddComponent<GameController>();
		PDFMCCDFEDB = NPLDGDKLJCO.AddComponent<UserController>();
		CEPMNGFALNC = APCGCEBKPND.AddComponent<MainController>();
		SingleTon<GameController>.IMEHFOJFKKB.MPCNKJNKGOL();
		CAPFEJMBMHK.InitData();
	}

	public void KFFLGAFACJG()
	{
		PMKDFOAMBOL CS_0024_003C_003E8__locals5 = new PMKDFOAMBOL();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		DHIAAJDBJLA();
		long num = HAKHMKADMOO - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + 1;
		CS_0024_003C_003E8__locals5.tmpCloseTime = HAKHMKADMOO;
		IGGJIGCDGHA = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals5.tmpCloseTime--;
			CS_0024_003C_003E8__locals5._003C_003E4__this.OEOFKGCJEMN(CS_0024_003C_003E8__locals5.tmpCloseTime);
		}, null, (int)num);
	}

	public bool OEOFKGCJEMN(long HAKHMKADMOO)
	{
		if (HAKHMKADMOO <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(320022), null, (object GLMFLEDLPEK) =>
			{
				BIBPEPABPKO(OGFIOFDELNG.Running);
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
			BIBPEPABPKO(OGFIOFDELNG.Pause);
			DHIAAJDBJLA();
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void KBGDKLGMKIH(object GLMFLEDLPEK)
	{
		BIBPEPABPKO(OGFIOFDELNG.Running);
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	[CompilerGenerated]
	private void LKGILPCNKKA(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		NGJPDEBFCBI = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(NGJPDEBFCBI, (GameObject)BPHHALPPCME);
		NGJPDEBFCBI.SetActive(value: true);
	}

	[CompilerGenerated]
	private void BLDLLDOGCGE(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		OKPIFHHGFAN = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(OKPIFHHGFAN, (GameObject)BPHHALPPCME);
	}

	[CompilerGenerated]
	private void LNCMONNDKCL(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		HJKDMHAMMLH = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(HJKDMHAMMLH, (GameObject)BPHHALPPCME);
	}

	public void OCIHNAIAEFH()
	{
		CKNHLMJMCCO?.Clear();
		HHOKFNBAFLP?.Clear();
		FHJHMMMKMJL?.Clear();
		MonsterBase.KillNum = 0u;
	}

	public void EABALHLIAKL(int FCJHAGOADKF, int CFPDINLKEEA)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootSettingmentDialog, CFPDINLKEEA);
	}

	public void NLGBHHOOAMK()
	{
		NKLOIHCAJOG.FOKGLOKJCJL.Follow = MJNGGOPCHLI.transform;
		NKLOIHCAJOG.FOKGLOKJCJL.LookAt = MJNGGOPCHLI.transform;
	}

	public void PAHKIGOFAGM(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		BDADFOGMDCG = (GameObject)BPHHALPPCME;
		if (!(BDADFOGMDCG == null))
		{
			NNADKKIKKMM.Add(IOMJJOIODFH.IHCHOJFOAAJ, BDADFOGMDCG);
			OOJJNGECGII();
		}
	}

	[CompilerGenerated]
	private void JFNNFAMDACJ(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		GCNBKBOGDID = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(GCNBKBOGDID, (GameObject)BPHHALPPCME);
	}

	public void CBELBFJJCPJ()
	{
		if (NNADKKIKKMM.TryGetValue(IOMJJOIODFH.IHCHOJFOAAJ, out var value))
		{
			BDADFOGMDCG = value;
			OOJJNGECGII();
		}
		else
		{
			Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(IOMJJOIODFH.ENLMGGLOEFO, PAHKIGOFAGM);
		}
		PoolManager.IMEHFOJFKKB.LFODNPFGMBD();
		MonsterPointCenter.IMEHFOJFKKB.LFODNPFGMBD();
		NLGBHHOOAMK();
		DEIKMOAGIAN = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.LoadFinish, null, null);
		OEOFKGCJEMN(HAKHMKADMOO);
	}

	public bool IIIDFOGAPEP()
	{
		if (IADBBMPHDHP == OGFIOFDELNG.Pause)
		{
			return true;
		}
		return false;
	}

	public long DMOHGDOLALP()
	{
		return HAKHMKADMOO;
	}

	public void LCAEGEEMKII(GameObject BPNAMLNEDMJ)
	{
		Renderer[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingOrder = 100;
		}
	}

	public void BIBPEPABPKO(OGFIOFDELNG DCNCKLOKFJM)
	{
		IJAGHEHGLDI = IADBBMPHDHP;
		IADBBMPHDHP = DCNCKLOKFJM;
		if (IIIDFOGAPEP())
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
		}
		else
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: false);
		}
	}

	public void FDOKKMFIPAD(GameObject BPNAMLNEDMJ)
	{
		Renderer[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingOrder += 100;
		}
	}

	[CompilerGenerated]
	private void ODOJKMMLKEE(string ILNNHDBMNMF, object BPHHALPPCME, object OPNPOKNIPPN)
	{
		MJNGGOPCHLI = Object.Instantiate((GameObject)BPHHALPPCME);
		OAPCJDHIOIG(MJNGGOPCHLI, (GameObject)BPHHALPPCME);
		MJNGGOPCHLI.SetActive(value: true);
		MJNGGOPCHLI.transform.position = Vector3.zero;
	}
}
