using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LogEngine;
using RootMotion.FinalIK;
using UnityEngine;

public class DKNDONLGHBH : PAKFDMOIIFN
{
	public enum GADLAFKOCFF
	{
		Cloth_Idle,
		Cloth_Before,
		Cloth_After
	}

	private class PLACAOLHPEG
	{
		public string LOFOELMBDBM;

		public string JPEPFIOMPGL;

		public GameObject LLJMDMEOLKJ;

		public PLACAOLHPEG(string LOFOELMBDBM, string JPEPFIOMPGL)
		{
			this.LOFOELMBDBM = LOFOELMBDBM;
			this.JPEPFIOMPGL = JPEPFIOMPGL;
			LLJMDMEOLKJ = null;
		}
	}

	[CompilerGenerated]
	private sealed class FAJBOHNEFEA
	{
		public string triggerName;

		public Func<AnimatorControllerParameter, bool> _003C_003E9__0;

		public FAJBOHNEFEA()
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

		internal bool GHLLKIBOJDO(AnimatorControllerParameter parameter)
		{
			return parameter.name.Equals(triggerName);
		}
	}

	[CompilerGenerated]
	private sealed class KPJGOJDNBPL
	{
		public string triggerName;

		public Func<AnimatorControllerParameter, bool> _003C_003E9__0;

		public KPJGOJDNBPL()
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

		internal bool CMIKCNECBEC(AnimatorControllerParameter parameter)
		{
			return parameter.name.Equals(triggerName);
		}
	}

	[CompilerGenerated]
	private sealed class ENFKEJKFCHH
	{
		public LookAtIK lookAtIK;

		public LookAtIKFixer LookAtIKFixer;

		public DKNDONLGHBH _003C_003E4__this;

		internal void NMKPFHIPEJL()
		{
			LookAtIKFixer.MEPKDJMPKCO = false;
			_003C_003E4__this.DDPAKMNJFAI = null;
		}

		internal float NBCJNOJEHND()
		{
			return lookAtIK.solver.IKPositionWeight;
		}

		internal void GIIBGEIHGAO(float f)
		{
			lookAtIK.solver.IKPositionWeight = f;
		}

		public ENFKEJKFCHH()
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
	}

	[CompilerGenerated]
	private sealed class AHLNFDCEMKC
	{
		public GameObject itemGameObject;

		public AHLNFDCEMKC()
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

		internal bool HIEGPFMGACB(char c, int i)
		{
			if (c == 'P' && i + 1 < itemGameObject.name.Length && char.IsDigit(itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0)
			{
				return itemGameObject.name.get_Chars(i - 1) == '_';
			}
			return false;
		}
	}

	public uint IHDEHBOIMIK;

	[CompilerGenerated]
	private uint MDBFNKGFCFF__BackingField;

	private uint NMDAMEDEPHK;

	private string FBIHLBMACFJ = "";

	private bool KAGJJNEOJNH;

	private bool JFEMOADAKIG;

	private bool OLNJLCGMCGL;

	private GameObject LGOIFCPHGNC;

	private List<SkinnedMeshRenderer> PHMLHJAIJJA;

	private MorphController AKMIMAMAKBF;

	private HBNAENDIDKG CINJEKNFILK;

	private BDFHLHEJMNG FKFJGGJJNIP;

	private BLBBKFACMCG FHBPFDOKPOJ;

	private LHADPNKPPBN HMIOLKKNHNL;

	private EOICOPLMKAL HFFBNOLPGEK;

	private PBFHMIAFLMF KFLOCINDAAA;

	private Animator BFKLAAAEFGI;

	private List<Animator> LJBIAIBMMMD;

	private KAMKPIPINNP NNEFAAMIPBB;

	private ReplaceableModel HKMPOODINGH;

	[CompilerGenerated]
	private uint LHLHMPIGENF__BackingField;

	private DitherSetting AEJHHAONNCO;

	public bool HBDBPEHOLAP;

	private TweenerCore<float, float, FloatOptions> DDPAKMNJFAI;

	private System.Random BELBFACBIAH = new System.Random();

	private GunEffectSetting MODIIMMIKEJ;

	private bool IDKNAJOEMJJ;

	private TweenerCore<float, float, FloatOptions> PLDNPHILOJN;

	public Animator LGFMNPMFJMC => BFKLAAAEFGI;

	public uint GALMEHJOKJL => IHDEHBOIMIK;

	public uint CBINOKOIMKN
	{
		[CompilerGenerated]
		get
		{
			return MDBFNKGFCFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDBFNKGFCFF__BackingField = value;
		}
	}

	public bool GJJDJLHAFJP => NMDAMEDEPHK != 0;

	public OOEDOMCFFAM HNGFJEBBPGP => LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GALMEHJOKJL, ignoreEmpty: true);

	public HBNAENDIDKG EDFDBDADAGA
	{
		get
		{
			if (HNGFJEBBPGP == null)
			{
				if (HFFBNOLPGEK == null)
				{
					CINJEKNFILK = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), ignoreEmpty: true);
				}
				else
				{
					CINJEKNFILK = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(HFFBNOLPGEK.FFHKAFDGNAD.EIAGDLKHAPI, ignoreEmpty: true);
				}
			}
			else
			{
				CINJEKNFILK = HOMJKCMHFCE.NMLFEMACNPN(HNGFJEBBPGP.DHHOFLAJEIH);
			}
			return CINJEKNFILK;
		}
	}

	public EOICOPLMKAL EOICOPLMKAL => HFFBNOLPGEK;

	public ReplaceableModel EHAGMICJKNO => HKMPOODINGH;

	public uint MAIHPJHPLOI
	{
		[CompilerGenerated]
		get
		{
			return LHLHMPIGENF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LHLHMPIGENF__BackingField = value;
		}
	}

	public DitherSetting CLCKNOFMHBK => AEJHHAONNCO;

	public override bool HKIAHPPIIPP
	{
		get
		{
			if (KAGJJNEOJNH)
			{
				return JFEMOADAKIG;
			}
			return false;
		}
	}

	private DitherSetting DFFBOIHCIGP => LoungeHelper.IEKDAMDCGIC;

	public float JHIDADOAIIF()
	{
		return AEJHHAONNCO.holographicIntensity;
	}

	private void NFPDKHBBHCD()
	{
		if (!(null != LLJMDMEOLKJ))
		{
			return;
		}
		FJCKNDEFDKB(KGLHBNLBMMA: true);
		LLJMDMEOLKJ.transform.localEulerAngles = Vector3.zero;
		LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
		OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		SkinnedMeshRenderer[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].updateWhenOffscreen = true;
		}
		LoungeHelper.GMOEDEAPDJM.DPFICIBAILK(LLJMDMEOLKJ);
		LoungeHelper.JPDJAOLLJPE.PPKCFDFGECJ = 0u;
		ELJEPKGBGHM();
		Transform transform = LLJMDMEOLKJ.transform.Find("Weapon");
		if (transform != null)
		{
			Collider component = transform.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
		HDPIPHPJHBL(LHAKAMMMCHM: true);
	}

	public void GBKHGDPKADD(bool NMBFAHLNFFF)
	{
		if (!AKMIMAMAKBF)
		{
			LoggerHelper.Error(LLJMDMEOLKJ.name + " 人形缺少MorphController(眨眼睛)组件!");
		}
		else
		{
			AKMIMAMAKBF.EnableBlink = NMBFAHLNFFF;
		}
	}

	public BLBBKFACMCG HAOGCIKFIGP()
	{
		return FHBPFDOKPOJ;
	}

	private string KJDBGJAEOLP(uint OPOPAOCPOBN)
	{
		string result = "";
		for (int i = 0; i < LKPKEOCIFAI.DBHBPOIKAPB.Count; i++)
		{
			CLHFHGJABNF cLHFHGJABNF = LKPKEOCIFAI.DBHBPOIKAPB[i];
			if (cLHFHGJABNF.NMELFILMEOH.Count > 0 && cLHFHGJABNF.NMELFILMEOH[0] == OPOPAOCPOBN)
			{
				result = cLHFHGJABNF.KDOFGHLOOCC;
				break;
			}
		}
		return result;
	}

	public void DPOCMPJJCOK(string BJJOMCGHLOM)
	{
		foreach (Animator item in LJBIAIBMMMD)
		{
			if (null != item)
			{
				item.Play(BJJOMCGHLOM);
			}
		}
	}

	public void GJIEOKEBCDF(bool NMBFAHLNFFF)
	{
		LookAtIKFixer component = LLJMDMEOLKJ.GetComponent<LookAtIKFixer>();
		if (LLJMDMEOLKJ.GetComponent<LookAtIK>() == null)
		{
			LoggerHelper.Error("当前角色" + LLJMDMEOLKJ.name + "没有LookAtIK组件!");
		}
		else if (NMBFAHLNFFF)
		{
			if (null != component)
			{
				component.enabled = true;
			}
		}
		else if (null != component)
		{
			component.enabled = false;
		}
	}

	public void EHMDJBPDNHP(string ADFAFGDMBLM)
	{
		KPJGOJDNBPL CS_0024_003C_003E8__locals3 = new KPJGOJDNBPL();
		CS_0024_003C_003E8__locals3.triggerName = ADFAFGDMBLM;
		if (LJBIAIBMMMD == null)
		{
			return;
		}
		foreach (Animator item in LJBIAIBMMMD)
		{
			if (!(null == item) && item.parameters.Any((AnimatorControllerParameter parameter) => parameter.name.Equals(CS_0024_003C_003E8__locals3.triggerName)))
			{
				item.ResetTrigger(CS_0024_003C_003E8__locals3.triggerName);
			}
		}
	}

	public void KNIJAEIAICJ()
	{
		if (KFLOCINDAAA != null)
		{
			CGBMGEDJEOK.NPHMIBDANLB(KFLOCINDAAA.OALBLBHCHJH);
		}
	}

	private void HCEDNEPDCEE()
	{
		if (null != LLJMDMEOLKJ && null != MJKGBIBNEHC)
		{
			OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, MJKGBIBNEHC.gameObject.layer, DEGIKJNDPNE: true);
		}
	}

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		if (EDFDBDADAGA == null)
		{
			CINJEKNFILK = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), ignoreEmpty: true);
		}
		KAGJJNEOJNH = false;
		JFEMOADAKIG = false;
		LJBIAIBMMMD = new List<Animator>();
		GLGDGONNDCH();
		CBINOKOIMKN = GALMEHJOKJL;
	}

	public override void BGEOHDGJPOC()
	{
		IDKNAJOEMJJ = true;
		if (null != LLJMDMEOLKJ)
		{
			WeaponAssembler component = LLJMDMEOLKJ.GetComponent<WeaponAssembler>();
			if (null != component)
			{
				component.GCOIBHGFMOC();
			}
			LODCustomGroup component2 = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
			if (null != component2)
			{
				component2.GCOIBHGFMOC();
			}
			if (HKMPOODINGH != null)
			{
				HKMPOODINGH.GCOIBHGFMOC();
			}
		}
		if (MODIIMMIKEJ != null)
		{
			MODIIMMIKEJ.GCOIBHGFMOC();
			MODIIMMIKEJ = null;
		}
		base.BGEOHDGJPOC();
		if (LGOIFCPHGNC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LGOIFCPHGNC);
			LGOIFCPHGNC = null;
		}
		NNEFAAMIPBB = null;
		PLDNPHILOJN?.Kill();
	}

	public override void CIAEDPEJOJI(string ADFAFGDMBLM)
	{
		FAJBOHNEFEA CS_0024_003C_003E8__locals3 = new FAJBOHNEFEA();
		CS_0024_003C_003E8__locals3.triggerName = ADFAFGDMBLM;
		if (LJBIAIBMMMD == null)
		{
			return;
		}
		foreach (Animator item in LJBIAIBMMMD)
		{
			if (!(null == item) && item.parameters.Any((AnimatorControllerParameter parameter) => parameter.name.Equals(CS_0024_003C_003E8__locals3.triggerName)))
			{
				item.SetTrigger(CS_0024_003C_003E8__locals3.triggerName);
			}
		}
	}

	private void EEACFPBAJJP(GameObject BPNAMLNEDMJ)
	{
		if (null != MJKGBIBNEHC)
		{
			BPNAMLNEDMJ.transform.SetParent(MJKGBIBNEHC, worldPositionStays: false);
		}
		HCEDNEPDCEE();
	}

	private void NECEMOAABOB(float PPOHPBNCOJC)
	{
		AEJHHAONNCO.holographicIntensity = PPOHPBNCOJC;
		if (null != DFFBOIHCIGP)
		{
			DFFBOIHCIGP.holographicIntensity = PPOHPBNCOJC;
		}
	}

	[CompilerGenerated]
	private void NHDHEBECGPH()
	{
		CIFHPLOINLI.LMJEEKKJPBE(BFKLAAAEFGI);
	}

	public void AJGFBFODGPL(uint JACONMNICNN, Dictionary<uint, uint> EKMJMNDJLJF)
	{
		MAIHPJHPLOI = EKMJMNDJLJF.HFIOGCOCBPK(JACONMNICNN);
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
		if (HKMPOODINGH == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in EKMJMNDJLJF)
		{
			HKMPOODINGH.JJOOIEPLCCH(item.Key, item.Value);
		}
		HKMPOODINGH.BDOHFNHGIAF();
	}

	[CompilerGenerated]
	private void KMFMHDDICAE(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			base.LJOKKHADJFE = LJOKKHADJFE;
			LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
			if (!(null != LLJMDMEOLKJ.transform.parent))
			{
				UnityEngine.Object.Destroy(LLJMDMEOLKJ);
				return;
			}
			HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			BFKLAAAEFGI = LLJMDMEOLKJ.GetComponent<Animator>();
			AKMIMAMAKBF = LLJMDMEOLKJ.GetComponent<MorphController>();
			if (AKMIMAMAKBF != null)
			{
				AKMIMAMAKBF.enabled = false;
			}
			if (HFFBNOLPGEK == null)
			{
				HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH());
				if (HFFBNOLPGEK == null)
				{
					HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL.get_Item(0);
				}
			}
			if (HKMPOODINGH != null && HNGFJEBBPGP != null && HFFBNOLPGEK != null)
			{
				JDKOPFNMBLF(GALMEHJOKJL, ReplaceableModel.JGNODIPFEKB.Lounge, HFFBNOLPGEK.OMPKIALFHKL);
			}
			LJBIAIBMMMD.Add(BFKLAAAEFGI);
			OKDGDDLGOAH(OLNJLCGMCGL);
			GFAnimationEvent gFAnimationEvent = LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
			EBIOPCOGKMC eBIOPCOGKMC = new EBIOPCOGKMC(GALMEHJOKJL, 0u);
			if (eBIOPCOGKMC != null)
			{
				gFAnimationEvent.SetClothAudioId(eBIOPCOGKMC.FENBAALOJCE);
				gFAnimationEvent.SetFootAudioId(eBIOPCOGKMC.NBEKPNOJLFO);
			}
		}
		KAGJJNEOJNH = true;
		GHJFMBBELKG();
	}

	public void LFEGFGFACJN(bool DOPNDNCHIAB)
	{
		AEJHHAONNCO.shouldHolographic = DOPNDNCHIAB;
		AEJHHAONNCO.enableHolographicScanline = false;
		if (null != DFFBOIHCIGP)
		{
			DFFBOIHCIGP.shouldHolographic = DOPNDNCHIAB;
			DFFBOIHCIGP.enableHolographicScanline = false;
		}
	}

	public bool NABDDFLGIAJ()
	{
		if (!AKMIMAMAKBF)
		{
			LoggerHelper.Error(LLJMDMEOLKJ.name + " 人形缺少MorphController(眨眼睛)组件!");
			return false;
		}
		return AKMIMAMAKBF.EnableBlink;
	}

	public void LIFPHPNPADC(EOICOPLMKAL DMLAAAJAFLL, CCLIEPEBJPB GCJKPDLBMCJ = null)
	{
		GHOANJEJADK = DMLAAAJAFLL.OMPKIALFHKL;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DMLAAAJAFLL.OMPKIALFHKL, ignoreEmpty: true);
		if (dataById != null)
		{
			KFLOCINDAAA = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.FAOMLINJCDO, ignoreEmpty: true);
		}
		IHDEHBOIMIK = DMLAAAJAFLL.BHPPBAAOGMK;
		HFFBNOLPGEK = DMLAAAJAFLL;
	}

	private void ABNAIBNHLLO(uint JACONMNICNN)
	{
		if (!(LLJMDMEOLKJ == null))
		{
			HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (!(HKMPOODINGH == null))
			{
				OCPKOJOMJJE.AABFLHBICFC(LLJMDMEOLKJ, 0, DPAAPGDMIKK.NPLKIBKPGIP(JACONMNICNN, MAIHPJHPLOI));
			}
		}
	}

	public void AIGGCICNFIJ(uint NMDAMEDEPHK)
	{
		this.NMDAMEDEPHK = NMDAMEDEPHK;
	}

	public void HDPIPHPJHBL(bool LHAKAMMMCHM)
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		MODIIMMIKEJ = LLJMDMEOLKJ.GGIKAPJFCNL<GunEffectSetting>();
		if (MODIIMMIKEJ == null)
		{
			LoggerHelper.Error("LoungeModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
			return;
		}
		EOICOPLMKAL hFFBNOLPGEK = HFFBNOLPGEK;
		if (hFFBNOLPGEK == null || hFFBNOLPGEK.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
		{
			MODIIMMIKEJ.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
		}
		else
		{
			MODIIMMIKEJ.HDPIPHPJHBL(NMBFAHLNFFF: true, HFFBNOLPGEK?.OCKHIGMCDLE ?? 0);
		}
	}

	public void CMANGNJBCEG()
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		DormHideMeshInfo component = LLJMDMEOLKJ.GetComponent<DormHideMeshInfo>();
		if (!(component != null) || component.DormHideNodes == null || component.DormHideNodes.Count <= 0)
		{
			return;
		}
		foreach (Transform dormHideNode in component.DormHideNodes)
		{
			if (dormHideNode != null && dormHideNode.gameObject != null && !DFKNNHKDNHA(dormHideNode.gameObject))
			{
				dormHideNode.gameObject.SetActive(value: false);
			}
		}
	}

	public bool GNGMKOGKLGL(uint GLMHFKJLMDP, uint ELBLGJCPGHO)
	{
		CHEOINENOOM dataById = LKPKEOCIFAI.FIKKCDPHNOO.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		if (!dataById.CFPCCLPKFNF.ContainsKey(ELBLGJCPGHO))
		{
			return true;
		}
		uint iHCHOJFOAAJ = dataById.CFPCCLPKFNF[ELBLGJCPGHO];
		return Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(iHCHOJFOAAJ);
	}

	public void CKDHDGEKOMO(bool NMBFAHLNFFF)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private bool DFKNNHKDNHA(GameObject ELHJALOELPM)
	{
		AHLNFDCEMKC CS_0024_003C_003E8__locals5 = new AHLNFDCEMKC();
		CS_0024_003C_003E8__locals5.itemGameObject = ELHJALOELPM;
		return CS_0024_003C_003E8__locals5.itemGameObject.name.Where((char c, int i) => c == 'P' && i + 1 < CS_0024_003C_003E8__locals5.itemGameObject.name.Length && char.IsDigit(CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0 && CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i - 1) == '_').Any();
	}

	public double IOMCDIOJKEI(string EFGBOBEHCGC)
	{
		return HNPDKPBBNJF.JKJOPJLNFIP(BFKLAAAEFGI, EFGBOBEHCGC);
	}

	private void FOILKELLMPC(GameObject LLJMDMEOLKJ, int NJJONCGCLMK = 0)
	{
		Renderer[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<Renderer>(includeInactive: false);
		SortedDictionary<int, List<Renderer>> sortedDictionary = new SortedDictionary<int, List<Renderer>>(global::PEONAGIPHCL<int>.KFEPNBEHGIC);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			MatchCollection matchCollection = Regex.Matches(renderer.name.ToLower(), "_lod(\\d)");
			if (matchCollection.Count == 1)
			{
				int key = int.Parse(matchCollection.get_Item(0).Value.ToLower().Replace("_lod", ""));
				if (!sortedDictionary.ContainsKey(key))
				{
					sortedDictionary.Add(key, new List<Renderer>());
				}
				sortedDictionary.get_Item(key).Add(renderer);
			}
		}
		foreach (KeyValuePair<int, List<Renderer>> item in sortedDictionary)
		{
			if (item.Key.Equals(NJJONCGCLMK))
			{
				continue;
			}
			foreach (Renderer item2 in item.Value)
			{
				item2.gameObject.SetActive(value: false);
			}
		}
	}

	private void GLGDGONNDCH()
	{
		OCLFFAMLFHI();
		MAGALKNMLEJ();
	}

	private void FACHMNBODAC()
	{
		JBBIPFANPKH?.Invoke(this);
	}

	public void JHNNNIIGNCE(uint JACONMNICNN, ReplaceableModel.NCAMMDGGFNF IHPGBEIMPGG, ReplaceableModel.JGNODIPFEKB NAKOJHMLEDK, uint GLMHFKJLMDP = 0u)
	{
		MAIHPJHPLOI = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(JACONMNICNN, (uint)NAKOJHMLEDK, GLMHFKJLMDP);
		if (!(LLJMDMEOLKJ == null))
		{
			HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (!(HKMPOODINGH == null))
			{
				HKMPOODINGH.MOCDMEBFEFA(IHPGBEIMPGG, NAKOJHMLEDK, GLMHFKJLMDP);
			}
		}
	}

	public void ELJEPKGBGHM()
	{
		uint num = Singleton<CBKFICBBIIB>.Instance.MHEAOAACHEJ();
		bool flag = false;
		List<LNBJJEKLKHM> list = new List<LNBJJEKLKHM>();
		List<LNBJJEKLKHM> list2 = new List<LNBJJEKLKHM>();
		HGJGOLEJDJI dataById = LKPKEOCIFAI.EDPEDOKNIHC.GetDataById(EOICOPLMKAL.BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				LNBJJEKLKHM dataById2 = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
				if (dataById2.AKJFLNJEBCF == 1)
				{
					if (dataById2.GCGALJKGBCI != 0)
					{
						if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById2.GCGALJKGBCI) && (dataById2.LCGJGHODNLB == 0 || (dataById2.LCGJGHODNLB != 0 && dataById2.LCGJGHODNLB == Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.HFFBNOLPGEK.BHPPBAAOGMK)))
						{
							list.Add(dataById2);
							if (num == dataById2.IHCHOJFOAAJ)
							{
								flag = true;
							}
						}
					}
					else if (dataById2.LCGJGHODNLB == 0 || (dataById2.LCGJGHODNLB != 0 && dataById2.LCGJGHODNLB == Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.HFFBNOLPGEK.BHPPBAAOGMK))
					{
						list.Add(dataById2);
						if (dataById2.LCGJGHODNLB != 0)
						{
							list2.Add(dataById2);
						}
						if (num == dataById2.IHCHOJFOAAJ)
						{
							flag = true;
						}
					}
				}
				else if (Singleton<CBKFICBBIIB>.Instance.EBHCIGHNKMH(dataById2.IHCHOJFOAAJ) && (dataById2.LCGJGHODNLB == 0 || (dataById2.LCGJGHODNLB != 0 && dataById2.LCGJGHODNLB == Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.HFFBNOLPGEK.BHPPBAAOGMK)))
				{
					list.Add(dataById2);
					if (dataById2.LCGJGHODNLB != 0)
					{
						list2.Add(dataById2);
					}
					if (num == dataById2.IHCHOJFOAAJ)
					{
						flag = true;
					}
				}
			}
		}
		if (Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
		{
			if (list2.Count > 0)
			{
				list = list2;
			}
			else
			{
				LNBJJEKLKHM item = list.First();
				list.Clear();
				list.Add(item);
			}
			flag = false;
		}
		int num2 = BELBFACBIAH.Next(1, list.Count + 1);
		if (Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH() && Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC() && !Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH)
		{
			Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(Singleton<CBKFICBBIIB>.Instance.KDBIAGCGPFM());
			return;
		}
		Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
		Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
		if (Singleton<CBKFICBBIIB>.Instance.MGNJLPBGFIN != 0)
		{
			LNBJJEKLKHM dataById3 = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(Singleton<CBKFICBBIIB>.Instance.MGNJLPBGFIN, ignoreEmpty: true);
			if (list.IndexOf(dataById3) != -1)
			{
				Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(dataById3.IHCHOJFOAAJ);
				return;
			}
		}
		if (Singleton<CBKFICBBIIB>.Instance.KMGOFAIELJB)
		{
			Singleton<CBKFICBBIIB>.Instance.KMGOFAIELJB = false;
			Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(list.get_Item(num2 - 1).BJHIGAPDGBP);
		}
		else if (!flag)
		{
			Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(list.get_Item(num2 - 1).BJHIGAPDGBP);
		}
	}

	public bool AMJFNAGLFNM()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void GHJFMBBELKG()
	{
		try
		{
			if (!HKIAHPPIIPP)
			{
				return;
			}
			LODCustomGroup component = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
			if (null != component)
			{
				component.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
				{
					CIFHPLOINLI.LMJEEKKJPBE(BFKLAAAEFGI);
				});
				component.FOILKELLMPC(0);
			}
			DKHJHPCBNON();
			if (HBDBPEHOLAP)
			{
				HBDBPEHOLAP = false;
				BGEOHDGJPOC();
			}
			else
			{
				NFPDKHBBHCD();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("模型加载异常，提bug单请截图下一个报错");
			Debug.LogError("休息模型加载异常：" + ex);
		}
		finally
		{
			if (HKIAHPPIIPP)
			{
				FACHMNBODAC();
			}
		}
	}

	public void OLFPNOHCKNO(bool NMBFAHLNFFF)
	{
		ENFKEJKFCHH CS_0024_003C_003E8__locals10 = new ENFKEJKFCHH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (DDPAKMNJFAI != null)
		{
			DDPAKMNJFAI.Kill();
			DDPAKMNJFAI = null;
		}
		CS_0024_003C_003E8__locals10.LookAtIKFixer = LLJMDMEOLKJ.GetComponent<LookAtIKFixer>();
		CS_0024_003C_003E8__locals10.lookAtIK = LLJMDMEOLKJ.GetComponent<LookAtIK>();
		if (CS_0024_003C_003E8__locals10.lookAtIK == null)
		{
			LoggerHelper.Error("当前角色" + LLJMDMEOLKJ.name + "没有LookAtIK组件!");
			return;
		}
		if (NMBFAHLNFFF)
		{
			if (null != CS_0024_003C_003E8__locals10.LookAtIKFixer)
			{
				CS_0024_003C_003E8__locals10.LookAtIKFixer.MEPKDJMPKCO = true;
			}
			return;
		}
		DDPAKMNJFAI = DOTween.To(() => CS_0024_003C_003E8__locals10.lookAtIK.solver.IKPositionWeight, (float f) =>
		{
			CS_0024_003C_003E8__locals10.lookAtIK.solver.IKPositionWeight = f;
		}, 0f, 0.5f).OnComplete(() =>
		{
			CS_0024_003C_003E8__locals10.LookAtIKFixer.MEPKDJMPKCO = false;
			CS_0024_003C_003E8__locals10._003C_003E4__this.DDPAKMNJFAI = null;
		});
	}

	public void NHBMKIAAKNA(bool DOPNDNCHIAB)
	{
		PLDNPHILOJN?.Kill();
		if (!DOPNDNCHIAB)
		{
			PLDNPHILOJN = DOTween.To(JHIDADOAIIF, NECEMOAABOB, 0f, 0.2f);
		}
		else
		{
			PLDNPHILOJN = DOTween.To(JHIDADOAIIF, NECEMOAABOB, 1f, 0.2f);
		}
		AEJHHAONNCO.APNGOKOPEDD();
		if (null != DFFBOIHCIGP)
		{
			DFFBOIHCIGP.APNGOKOPEDD();
		}
	}

	private void OCLFFAMLFHI()
	{
		if (BFANDOFGJBP)
		{
			GameObject gameObject = Singleton<IMKEPHDNLPG>.Instance.FCFAMLIADFH;
			if (gameObject == null)
			{
				return;
			}
			EEACFPBAJJP(gameObject);
			gameObject.transform.position = Vector3.zero;
			Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(CINJEKNFILK.OIHEGFCFBPG, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				if (BPNAMLNEDMJ != null)
				{
					base.LJOKKHADJFE = LJOKKHADJFE;
					LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
					if (!(null != LLJMDMEOLKJ.transform.parent))
					{
						UnityEngine.Object.Destroy(LLJMDMEOLKJ);
						return;
					}
					HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
					BFKLAAAEFGI = LLJMDMEOLKJ.GetComponent<Animator>();
					AKMIMAMAKBF = LLJMDMEOLKJ.GetComponent<MorphController>();
					if (AKMIMAMAKBF != null)
					{
						AKMIMAMAKBF.enabled = false;
					}
					if (HFFBNOLPGEK == null)
					{
						HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH());
						if (HFFBNOLPGEK == null)
						{
							HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL.get_Item(0);
						}
					}
					if (HKMPOODINGH != null && HNGFJEBBPGP != null && HFFBNOLPGEK != null)
					{
						JDKOPFNMBLF(GALMEHJOKJL, ReplaceableModel.JGNODIPFEKB.Lounge, HFFBNOLPGEK.OMPKIALFHKL);
					}
					LJBIAIBMMMD.Add(BFKLAAAEFGI);
					OKDGDDLGOAH(OLNJLCGMCGL);
					GFAnimationEvent gFAnimationEvent = LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
					EBIOPCOGKMC eBIOPCOGKMC = new EBIOPCOGKMC(GALMEHJOKJL, 0u);
					if (eBIOPCOGKMC != null)
					{
						gFAnimationEvent.SetClothAudioId(eBIOPCOGKMC.FENBAALOJCE);
						gFAnimationEvent.SetFootAudioId(eBIOPCOGKMC.NBEKPNOJLFO);
					}
				}
				KAGJJNEOJNH = true;
				GHJFMBBELKG();
			}, null, gameObject.transform);
		}
		else
		{
			LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(CINJEKNFILK.OIHEGFCFBPG);
			if (LLJMDMEOLKJ != null)
			{
				BFKLAAAEFGI = LLJMDMEOLKJ.GetComponent<Animator>();
				LJBIAIBMMMD.Add(BFKLAAAEFGI);
				OKDGDDLGOAH(OLNJLCGMCGL);
			}
			KAGJJNEOJNH = true;
			GHJFMBBELKG();
		}
	}

	public override void FJCKNDEFDKB(bool KGLHBNLBMMA)
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		if (LLJMDMEOLKJ.activeSelf.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				HDPIPHPJHBL(LHAKAMMMCHM: true);
				CMANGNJBCEG();
			}
			return;
		}
		if (LGOIFCPHGNC != null)
		{
			LGOIFCPHGNC.SetActive(KGLHBNLBMMA);
		}
		LLJMDMEOLKJ.SetActive(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			if (null != MJKGBIBNEHC && LLJMDMEOLKJ.transform.parent != MJKGBIBNEHC)
			{
				Transform parent = LLJMDMEOLKJ.transform.parent;
				EEACFPBAJJP(LLJMDMEOLKJ);
				UnityEngine.Object.Destroy(parent.gameObject);
			}
			DKHJHPCBNON();
			HCEDNEPDCEE();
			HDPIPHPJHBL(LHAKAMMMCHM: true);
			CMANGNJBCEG();
		}
		else
		{
			KNIJAEIAICJ();
			HDPIPHPJHBL(LHAKAMMMCHM: false);
		}
		if (KFLOCINDAAA != null && !KGLHBNLBMMA)
		{
			KNIJAEIAICJ();
		}
	}

	private void MAGALKNMLEJ()
	{
		JFEMOADAKIG = true;
		GHJFMBBELKG();
	}

	private void DKHJHPCBNON()
	{
		if (KFLOCINDAAA != null)
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
			CGBMGEDJEOK.HOJGFFBKCPA((int)KFLOCINDAAA.IHCHOJFOAAJ);
		}
	}

	private new void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		if (!(null == LLJMDMEOLKJ))
		{
			AEJHHAONNCO = LLJMDMEOLKJ.GGIKAPJFCNL<DitherSetting>();
			if (OLNJLCGMCGL)
			{
				AEJHHAONNCO.shouldHolographic = true;
				AEJHHAONNCO.holographicIntensity = 0.33f;
				AEJHHAONNCO.holographicWidth = 10f;
			}
			else
			{
				AEJHHAONNCO.shouldHolographic = false;
				AEJHHAONNCO.holographicIntensity = 0f;
				AEJHHAONNCO.holographicWidth = 10f;
			}
			AEJHHAONNCO.APNGOKOPEDD();
		}
	}

	public void JDKOPFNMBLF(uint JACONMNICNN, ReplaceableModel.JGNODIPFEKB NAKOJHMLEDK, uint GLMHFKJLMDP = 0u)
	{
		MAIHPJHPLOI = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(JACONMNICNN, (uint)NAKOJHMLEDK, GLMHFKJLMDP);
		ABNAIBNHLLO(JACONMNICNN);
	}
}
