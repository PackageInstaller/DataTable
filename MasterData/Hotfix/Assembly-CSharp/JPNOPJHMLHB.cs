using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DefaultNamespace;
using GF2.Logic.Oversea;
using GF2.Message;
using LogEngine;
using Logic.Ligthing;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class JPNOPJHMLHB : NNKPNGPMLDC
{
	[CompilerGenerated]
	private sealed class NBKPALEHNPC
	{
		public PFBGCEMMBHO data;

		public JPNOPJHMLHB _003C_003E4__this;

		internal void ONMFPNHFDML(string path, UnityEngine.Object obj, object userData)
		{
			if (obj != null)
			{
				_003C_003E4__this.NHGMIKACKBI(obj, data, Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == data.BJHIGAPDGBP);
			}
		}

		public NBKPALEHNPC()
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
	private sealed class DFBDMNAENKD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public JPNOPJHMLHB _003C_003E4__this;

		public Vector2 _touchPoint;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public DFBDMNAENKD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			JPNOPJHMLHB jPNOPJHMLHB = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (jPNOPJHMLHB.ANJFJAKPEOA)
				{
					if (Physics.Raycast(jPNOPJHMLHB.HKCJENBLAFI.ScreenPointToRay(_touchPoint), out var hitInfo, 1000f, KBEBLHEANKM.KAELPOHMDKC()))
					{
						_ = EventSystem.current.currentSelectedGameObject == null;
					}
					else
						_ = 0;
					if (hitInfo.collider != null && hitInfo.collider.gameObject.layer != KBEBLHEANKM.AHDDOCOOOEG())
					{
						if (hitInfo.collider.gameObject.name == "PuppyCollider")
						{
							LoggerHelper.Info($"[Tutorial] OnClickPuppy  Frame: {Time.frameCount}");
							if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD)
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(301061u, hitInfo.collider.gameObject);
							}
							else
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(1396u, null);
							}
						}
						if (hitInfo.collider.gameObject.name == "Dinergate_TipsIcon")
						{
							LoggerHelper.Info($"[Tutorial] OnClickTipsIcon  Frame: {Time.frameCount}");
							if (!POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD)
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(1395u, null);
							}
						}
					}
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class GBCALAGFNBC
	{
		public JPNOPJHMLHB _003C_003E4__this;

		public PFBGCEMMBHO bgData;

		internal void FIBGCGIDCHP(string path, UnityEngine.Object obj, object userData)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_0003: Unknown opcode: 0xC7*/;
		}

		public GBCALAGFNBC()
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

		internal void LIHPKMKIJEN(string path, UnityEngine.Object obj, object userData)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_0003: Unknown opcode: 0xC7*/;
		}
	}

	[CompilerGenerated]
	private sealed class BJBDPNHDBCC
	{
		public AJEKMOBGMKF timelineConfig;

		public GBCALAGFNBC CS_0024_003C_003E8__locals1;

		public BJBDPNHDBCC()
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

		internal void BPJCFNMCIAE(string path, UnityEngine.Object obj, object userData)
		{
			if (!(obj != null))
			{
				return;
			}
			GameObject gameObject = obj as GameObject;
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.DNOHFKDHMBE.Find(timelineConfig.PAPJDGEPNMB) == null)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.LFBBOJEONBN.Add(gameObject);
				gameObject.name = timelineConfig.PAPJDGEPNMB;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.SetParent(CS_0024_003C_003E8__locals1._003C_003E4__this.DNOHFKDHMBE);
				bool active = timelineConfig.FJOHFBDLKDH == "" || Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(uint.Parse(timelineConfig.FJOHFBDLKDH));
				gameObject.SetActive(active);
				GameObject gameObject2 = gameObject.transform.GetChild(0).gameObject;
				LODCustomGroup component = gameObject2.GetComponent<LODCustomGroup>();
				if (component != null)
				{
					component.FMIGCLBEFLP((!(gameObject2.name == "GrozaSR01")) ? 1 : 0, BOGLNCMNGGG: false);
					component.FOILKELLMPC((!(gameObject2.name == "GrozaSR01")) ? 1 : 0);
				}
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MEEAMHHGJMG
	{
		public JPNOPJHMLHB _003C_003E4__this;

		public AJKNCHEJGEA timer;

		public CriAtomExPlayback playback;

		internal void DLHOAHKNDIG(object _)
		{
			if (_003C_003E4__this.AFMGKGOEBEG != timer)
			{
				return;
			}
			if (_003C_003E4__this.ADNEDBIMCKD.HasValue)
			{
				if (!FHJOOHFIMEG(playback))
				{
					_003C_003E4__this.ADNEDBIMCKD = null;
				}
			}
			else
			{
				_003C_003E4__this.EJKLOEMGFIE();
			}
		}

		public MEEAMHHGJMG()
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

	public GameObject JEMEGBBHHLL;

	public GameObject[] HIAPCABPHKJ;

	private JFBGGDAMOEN[] DLHKHHGKLHE;

	public GameObject PFOFMJEPBMC;

	private GameObject FNLBEMFPOPB;

	private CriSimpleVideoPlayer3D ECGKPBCOOBP;

	private CriSimpleVideoPlayer KOIEIHDOLPP;

	public static bool EPDMNIHLPHF = true;

	public static KBAHJBOMBKH JEIGPHOMPEH = null;

	public List<GameObject> JICGDFOJLLG;

	private List<GameObject> LFBBOJEONBN = new List<GameObject>();

	private GameObject KLAEMKKOGHH;

	private Animator AHNPHIPPEBN;

	private Camera HKCJENBLAFI;

	private Camera CEMIDIOJCAI;

	private uint HLKIEOAPNKB;

	private uint GPCHFDHPHBC;

	private OOEDOMCFFAM AOFNJNOGPNC;

	private AJKNCHEJGEA KJMBEEBIMKD;

	private AJKNCHEJGEA FFPGKMEGHJN;

	private AJKNCHEJGEA FHHNCHEKKGI;

	private CharacterSelfShadowSettings IHLPNHIHODK;

	private bool EIJCJHIMPGE;

	private CriLipsShapeForAtomSource PIMJAHCIAME;

	private GameObject BLGOMJJNHBA;

	private PCODPEIDJAH MJIOEDAMNJH;

	private GKKGPDNIMGM NNCPPJGBFCE;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB JFFEKIGGHPG;

	private DNJBEJGCEKM CLDPCFJFIEC;

	private DNJBEJGCEKM DOBKPDGPIHG;

	public IAJNFMAHFDH POBDJENGCIB;

	private GameObject JEMHIDIDGLE;

	private CameraRotationController BCAOEICIBLI;

	private Quaternion JEEINAEGABK;

	private Vector3 KBILAAEOOCO;

	private Animator AGPDLKCOECG;

	private EventTriggerListener KMCNPLBDOMA;

	private bool PIPHJCNDIDE = true;

	private SkinnedMeshRenderer[] IFOGDIKFCPC;

	private Scene OGNNOLDOOGD;

	private JMONJFCHFJH JAOFCGBLHOO;

	private JMONJFCHFJH FFEFBPOFBJB;

	private JMONJFCHFJH DJJPIEMEJBD;

	private JMONJFCHFJH DDCIGGJGBAN;

	private JMONJFCHFJH MJIIMKDPOIL;

	private NJAHFIIIBEB.BFPBGKGEHGH AFKIIFIEHKP;

	private bool LDAOGCAOMCN;

	private bool JAHOPAPBMGE;

	private float NHDAMNHLDFA;

	private GameObject GCMJDPMOHGA;

	private PlanarReflectionsCaster DEFAPOEDHLB;

	private GameObject MHHHJGPHONL;

	private GameObject ILGLGHCEBCL;

	private SerializedLightProbes MEELODAOFLK;

	private GameObject IAMFIMKNFHI;

	private SceneGaussianBlur JDCGLENBKDM;

	private Transform DNOHFKDHMBE;

	public Animator FACKDBOOPBK;

	public CommandCenterPuppy ECCPOMHGNLK;

	public bool ANJFJAKPEOA;

	public int JLOFKCFJCIC;

	private float IHKAOGCLKAD = 0.4f;

	public PlayableDirector OPOELKGCFDB;

	private bool DMBEDAKMIFJ = true;

	private string PKEOMJIECGK = "";

	private Transform ANLDPACMLGM;

	private PFBGCEMMBHO NCJEEBPFGOJ;

	private TweenerCore<float, float, FloatOptions> OCODHNLDCFA;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF PHLHJKBPBIB;

	private ONEHDAKBKHM GDAHEKKBHNL;

	private AJKNCHEJGEA AFMGKGOEBEG;

	private CriAtomExPlayback? ADNEDBIMCKD;

	public override long JFMDIEFNDGG => KPLPHLOODND.APKEKEDDGKP;

	public CharacterSelfShadowSettings ODPIPHMCODE => IHLPNHIHODK;

	public void PMAKMCIMDGN()
	{
		if (ECGKPBCOOBP != null)
		{
			ECGKPBCOOBP.OFCHJEBIIKP();
		}
	}

	[IteratorStateMachine(typeof(DFBDMNAENKD))]
	private IEnumerator ONLIBCMPLIK(Vector2 CPJHPDGGNJK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DFBDMNAENKD(0)
		{
			_003C_003E4__this = this,
			_touchPoint = CPJHPDGGNJK
		};
	}

	public void ODFNCNLJBNL(bool CKAODLEJKLP)
	{
		float pBJNMIALFIJ = 0.5f;
		if (!ANJFJAKPEOA || !(FACKDBOOPBK != null))
		{
			return;
		}
		FACKDBOOPBK.transform.Find("root/Root_M/Dinergate_commendCenter_HUD/RedPoint/HudRedPoint/ImgRound3")?.gameObject.SetActive(!CKAODLEJKLP);
		FACKDBOOPBK.transform.Find("root/Root_M/Dinergate_commendCenter_HUD_Point (1)")?.gameObject.SetActive(!CKAODLEJKLP);
		FACKDBOOPBK.transform.Find("root/Root_M/EFF_Dinergate_Projection")?.gameObject.SetActive(CKAODLEJKLP);
		FACKDBOOPBK.transform.Find("root/Root_M/EFF_Dinergate_Projection")?.gameObject.SetActive(value: false);
		if (CKAODLEJKLP)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object DMLAAAJAFLL) =>
			{
				FACKDBOOPBK.transform.Find("root/Root_M/EFF_Dinergate_Projection")?.gameObject.SetActive(value: true);
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, FGIGFEIJEMG);
	}

	public unsafe override void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		if (ABPEIGBPJOP() == 2 || !(JDCGLENBKDM != null))
		{
			return;
		}
		if (IMBDBDFDNLH == 0f)
		{
			IAMFIMKNFHI.SetActive(value: true);
			if (JDCGLENBKDM.strength.value == 0f)
			{
				JDCGLENBKDM.isEnabled.value = false;
				return;
			}
			JDCGLENBKDM.isEnabled.value = true;
			if (OCODHNLDCFA != null)
			{
				OCODHNLDCFA.Kill();
			}
			OCODHNLDCFA = DOTween.To(() =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_0007: Invalid comparison between Unknown and I8
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0009: Stack underflow*/ < *(long*)(nint)/*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
				_ = null;
				/*Error near IL_000d: Read out of bounds.*/;
			}, (float MDLJCPCEJCM) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
			}, 0f, 0.7f);
			ECCPOMHGNLK.HHFIGAOBMCF(NCBKICPGAGB: false, 0.7f);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object BPHHALPPCME) =>
			{
				JDCGLENBKDM.isEnabled.value = false;
			});
		}
		else
		{
			if (IMBDBDFDNLH != 1f)
			{
				return;
			}
			IAMFIMKNFHI.SetActive(value: false);
			IAMFIMKNFHI.SetActive(value: true);
			JDCGLENBKDM.isEnabled.value = true;
			if (OCODHNLDCFA != null)
			{
				OCODHNLDCFA.Kill();
			}
			OCODHNLDCFA = DOTween.To(() =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_0007: Invalid comparison between Unknown and I8
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0009: Stack underflow*/ < *(long*)(nint)/*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
				_ = null;
				/*Error near IL_000d: Read out of bounds.*/;
			}, (float MDLJCPCEJCM) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
			}, 1f, 0.5f);
			ECCPOMHGNLK.HHFIGAOBMCF(NCBKICPGAGB: true, 0.5f);
		}
	}

	internal void LBGBGDOKEOL()
	{
		CriAtomExPlayback? aDNEDBIMCKD = ADNEDBIMCKD;
		EJKLOEMGFIE();
		if (aDNEDBIMCKD.HasValue && FHJOOHFIMEG(aDNEDBIMCKD.Value))
		{
			aDNEDBIMCKD.Value.Stop();
		}
	}

	public void JALOPHJCIOG()
	{
		if (PKEOMJIECGK != "")
		{
			CGBMGEDJEOK.KNIKIAHLHPM(PKEOMJIECGK);
			PKEOMJIECGK = "";
		}
	}

	private void KCNLKLHEGNI(Vector2 CPJHPDGGNJK, int CBGFDCIAHJH)
	{
		if (ANJFJAKPEOA)
		{
			GameRoot.Instance.StartCoroutine(ONLIBCMPLIK(CPJHPDGGNJK));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (GFInput.GetMouseButtonUp(0) && Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != null && Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG == 554)
		{
			KCNLKLHEGNI(GFInput.mousePosition, 1);
		}
	}

	private async void NHGMIKACKBI(UnityEngine.Object BPNAMLNEDMJ, PFBGCEMMBHO DMLAAAJAFLL, bool JLDANEKNAAH)
	{
		for (int i = 0; i < ILGLGHCEBCL.transform.childCount; i++)
		{
			GameObject gameObject = ILGLGHCEBCL.transform.GetChild(i).gameObject;
			if (!gameObject.name.Equals("_PostEffect"))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			}
		}
		GameObject go = (KLAEMKKOGHH = BPNAMLNEDMJ as GameObject);
		NCJEEBPFGOJ = DMLAAAJAFLL;
		go.name = DMLAAAJAFLL.BHCLGMLKKGF;
		go.transform.localPosition = Vector3.zero;
		go.transform.SetParent(ILGLGHCEBCL.transform);
		IBANCOMJNDP();
		go.SetActive(value: false);
		LODCustomGroup[] componentsInChildren = go.transform.GetComponentsInChildren<LODCustomGroup>();
		if (componentsInChildren != null)
		{
			LODCustomGroup[] array = componentsInChildren;
			foreach (LODCustomGroup lod in array)
			{
				await lod.OANIFNMHBIK(0, BOGLNCMNGGG: false);
				lod.MLMEEEDKBPA(DEGIKJNDPNE: true);
				lod.FOILKELLMPC(0, EEHMCOEDBDI: true);
				Animator component = lod.gameObject.GetComponent<Animator>();
				if (component != null)
				{
					component.Rebind();
				}
			}
		}
		if ((bool)go)
		{
			go.SetActive(JLDANEKNAAH);
			if (JLDANEKNAAH)
			{
				HKGNPFGDEPK(NMBFAHLNFFF: false);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1394u, null);
	}

	private void KMIBJPPOAPM(bool NMBFAHLNFFF)
	{
		HKCJENBLAFI.gameObject.SetActive(NMBFAHLNFFF);
		if (NMBFAHLNFFF && null != DEFAPOEDHLB)
		{
			DEFAPOEDHLB.enabled = true;
		}
	}

	public void BMEAMCFIEIB()
	{
		if (JEMEGBBHHLL != null)
		{
			JBILPAJPBCL();
		}
	}

	private void IBANCOMJNDP(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		if (!(KLAEMKKOGHH == null) && NCJEEBPFGOJ != null)
		{
			GunEffectSetting component = KLAEMKKOGHH.GetComponent<GunEffectSetting>();
			if (component != null)
			{
				component.GLNEKDDNEHC(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(NCJEEBPFGOJ.KOPEKKOAHAD)?.LLAAIHEOMDD ?? 0);
			}
		}
	}

	public void HKAHLGJKLJF()
	{
		PLDJEJPNAMB pLDJEJPNAMB = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<PLDJEJPNAMB>();
		if (pLDJEJPNAMB != null)
		{
			SceneManager.SetActiveScene(pLDJEJPNAMB.GAIJCGKOOKH);
		}
		else
		{
			SceneManager.SetActiveScene(OGNNOLDOOGD);
		}
	}

	[CompilerGenerated]
	private unsafe float IFHFIKMGMGI()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0007: Invalid comparison between Unknown and I8
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0009: Stack underflow*/ < *(long*)(nint)/*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
		_ = null;
		/*Error near IL_000d: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void HIJMMFAIGKK(object DMLAAAJAFLL)
	{
		FACKDBOOPBK.transform.Find("root/Root_M/EFF_Dinergate_Projection")?.gameObject.SetActive(value: true);
	}

	public override void EAFKOLJEMLL()
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	public void HOFDLAECBMP()
	{
		if (AFMGKGOEBEG == null)
		{
			ACDFLGJCIBK();
		}
	}

	public void DPPJNEOJGPJ()
	{
		if (ABPEIGBPJOP() == 2)
		{
			if (null != KOIEIHDOLPP)
			{
				KOIEIHDOLPP.gameObject.SetActive(value: false);
			}
			GCMJDPMOHGA?.gameObject.SetActive(value: false);
			ILGLGHCEBCL.SetActive(value: false);
		}
	}

	private void OMOHECOGPKL()
	{
	}

	public void JHIAJFBCONK(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			for (int i = 0; i < JICGDFOJLLG.Count; i++)
			{
				JICGDFOJLLG.get_Item(i).SetActive(NMBFAHLNFFF);
			}
			BMEAMCFIEIB();
		}
		else
		{
			if (AHNPHIPPEBN != null)
			{
				AHNPHIPPEBN.Play("idle");
				AHNPHIPPEBN.Update(6f);
			}
			for (int j = 0; j < JICGDFOJLLG.Count; j++)
			{
				JICGDFOJLLG.get_Item(j).SetActive(NMBFAHLNFFF);
			}
		}
		DHEEPDDFIEI(NMBFAHLNFFF);
	}

	public void PAFFFEENJIE(bool PAIPGHBKPIK)
	{
		JHIAJFBCONK(!PAIPGHBKPIK);
		Singleton<PCBKJGCNMHO>.Instance.NGDNMHLMPBN(!PAIPGHBKPIK);
	}

	[CompilerGenerated]
	private void GLGPOAEMBFP(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			GameObject gameObject = BPNAMLNEDMJ as GameObject;
			LFBBOJEONBN.Add(gameObject);
			gameObject.name = "Puppy";
			gameObject.transform.SetParent(DNOHFKDHMBE);
			gameObject.SetActive(value: true);
			FACKDBOOPBK = gameObject.GetComponent<Animator>();
			ECCPOMHGNLK = gameObject.GetComponent<CommandCenterPuppy>();
			gameObject.transform.localPosition = ECCPOMHGNLK.OriPos;
			gameObject.transform.localEulerAngles = ECCPOMHGNLK.OriEulerAngles;
			gameObject.transform.localScale = ECCPOMHGNLK.OriScale;
		}
	}

	[CompilerGenerated]
	private void FOGKBHDGKKM(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
	}

	private void IIAFKICOMAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			JLOFKCFJCIC = 0;
		}
		else
		{
			JLOFKCFJCIC = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		}
	}

	private void EENILFBDJNA()
	{
		KMIBJPPOAPM(ABPEIGBPJOP() != 3);
		ILGLGHCEBCL.SetActive(ABPEIGBPJOP() == 3);
		using List<PFBGCEMMBHO>.Enumerator enumerator = Singleton<EBENCENPCAO>.Instance.HJOHKENJFPK().GetEnumerator();
		while (enumerator.MoveNext())
		{
			NBKPALEHNPC CS_0024_003C_003E8__locals9 = new NBKPALEHNPC();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			CS_0024_003C_003E8__locals9.data = enumerator.Current;
			if (CS_0024_003C_003E8__locals9.data.NLCEOGLCJCH != 3 || !(ILGLGHCEBCL.transform.Find(CS_0024_003C_003E8__locals9.data.BHCLGMLKKGF) == null) || Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM != CS_0024_003C_003E8__locals9.data.BJHIGAPDGBP)
			{
				continue;
			}
			string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/CommandCenterBack/" + CS_0024_003C_003E8__locals9.data.BHCLGMLKKGF + ".prefab";
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string path, UnityEngine.Object obj, object userData) =>
			{
				if (obj != null)
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.NHGMIKACKBI(obj, CS_0024_003C_003E8__locals9.data, Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == CS_0024_003C_003E8__locals9.data.BJHIGAPDGBP);
				}
			});
		}
	}

	private void MMNMIOEPOME(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)IHIJNGMLPPK.PGLIFEADPLM;
		FFPGKMEGHJN?.OFCHJEBIIKP();
		if (AHNPHIPPEBN != null)
		{
			AHNPHIPPEBN.Play("idle");
		}
	}

	public override void ACDFLGJCIBK()
	{
		MEEAMHHGJMG CS_0024_003C_003E8__locals13 = new MEEAMHHGJMG();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (ABPEIGBPJOP() != 3)
		{
			return;
		}
		uint num = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.OMPKIALFHKL);
		if (dataById2 == null || dataById2.EPPGFNADOHI == 0)
		{
			return;
		}
		string[] array = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById2.EPPGFNADOHI)?.BBDOLBLPCNO?.Split('/');
		if (array == null || array.Length < 2)
		{
			return;
		}
		CS_0024_003C_003E8__locals13.playback = CriWareAudioController.CJGOHOHDGBO(array[0], array[1]);
		if (CS_0024_003C_003E8__locals13.playback.id == uint.MaxValue)
		{
			return;
		}
		LBGBGDOKEOL();
		ADNEDBIMCKD = CS_0024_003C_003E8__locals13.playback;
		CS_0024_003C_003E8__locals13.timer = null;
		CS_0024_003C_003E8__locals13.timer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)LKPKEOCIFAI.HJEOEEHIBHG.IDKNDBBNAAF / 1000f, (object _) =>
		{
			if (CS_0024_003C_003E8__locals13._003C_003E4__this.AFMGKGOEBEG == CS_0024_003C_003E8__locals13.timer)
			{
				if (CS_0024_003C_003E8__locals13._003C_003E4__this.ADNEDBIMCKD.HasValue)
				{
					if (!FHJOOHFIMEG(CS_0024_003C_003E8__locals13.playback))
					{
						CS_0024_003C_003E8__locals13._003C_003E4__this.ADNEDBIMCKD = null;
					}
				}
				else
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.EJKLOEMGFIE();
				}
			}
		}, null, -1);
		AFMGKGOEBEG = CS_0024_003C_003E8__locals13.timer;
	}

	public void HOBHEKDNGFF()
	{
		if (!KBILAAEOOCO.Equals(Vector3.zero))
		{
			AGPDLKCOECG.enabled = false;
			HKCJENBLAFI.transform.DOKill();
			HKCJENBLAFI.transform.localPosition = KBILAAEOOCO;
			HKCJENBLAFI.transform.rotation = JEEINAEGABK;
			BCAOEICIBLI.enabled = true;
		}
	}

	public override void NIFKNICFMKK()
	{
		CriWareAudioController.NIFKNICFMKK();
		EJKLOEMGFIE();
	}

	public void MMFGLCECOOJ()
	{
		if (!PIPHJCNDIDE)
		{
			PIPHJCNDIDE = true;
			AGPDLKCOECG?.SetTrigger("FadeIn");
		}
	}

	public void NPJHIOGNEFB()
	{
		LoggerHelper.Error("");
	}

	private static bool FHJOOHFIMEG(CriAtomExPlayback HLAIJFCOGBM)
	{
		if (!CriAtomPlugin.IsLibraryInitialized())
		{
			return false;
		}
		CriAtomExPlayback.Status status = HLAIJFCOGBM.status;
		if (status != CriAtomExPlayback.Status.Prep)
		{
			return status == CriAtomExPlayback.Status.Playing;
		}
		return true;
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!NODBLCLNAJG.EEJPNBJLEDL)
		{
			Singleton<NODBLCLNAJG>.Instance.LKHEEEJAMNP();
			LoggerHelper.Info("Start Re Request Login Proto");
		}
	}

	[CompilerGenerated]
	private void KADFBGNBIPL(object BPHHALPPCME)
	{
		JDCGLENBKDM.isEnabled.value = false;
	}

	public override void OGOCLLGKOKB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void EBMGPLEJGEA(bool NMBFAHLNFFF)
	{
		if (GDAHEKKBHNL != null)
		{
			GDAHEKKBHNL.MHHAIEKFFEC(NMBFAHLNFFF);
		}
		CEMIDIOJCAI.gameObject.SetActive(NMBFAHLNFFF);
	}

	public override void IDDOJLJBHFE()
	{
		base.IDDOJLJBHFE();
		EABKBIGJMEO(JDCGLENBKDM);
	}

	public override void BBFCNOCJFFF(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
		if (BBMNEBPFMPL != null && BBMNEBPFMPL.NLCEOGLCJCH == KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Panel && BBMNEBPFMPL.IFGEENAEJBN)
		{
			MMNMIOEPOME(new DNJBEJGCEKM(0u, BBMNEBPFMPL));
		}
		if (BBMNEBPFMPL != null && BBMNEBPFMPL.LLODOHKONNJ.DBGCAJNPJCA == "UICommandCenterPanelV4")
		{
			JALOPHJCIOG();
		}
	}

	internal static void NIGDOHHFOJD()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI cLGELBDAINI)
		{
			cLGELBDAINI.LBGBGDOKEOL();
		}
		else if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JPNOPJHMLHB jPNOPJHMLHB)
		{
			jPNOPJHMLHB.LBGBGDOKEOL();
		}
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (!KGLHBNLBMMA && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB == this)
		{
			LBGBGDOKEOL();
		}
		base.FCHGPGONDMM(KGLHBNLBMMA);
	}

	public void AOFLINGNDME()
	{
	}

	private void FGIOFPFICGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<FBMILMFLJFI>.Instance.KPKIGHFCJMA(IMHJBDDPHGM).KEFIJBLEDOJ.Count == 0 && Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG == 554)
		{
			JMONJFCHFJH nHIMADMIKGI = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(Singleton<NJAHFIIIBEB>.Instance, PHLHJKBPBIB.DCKJFOOFMOF, PHLHJKBPBIB.JDODBAOFDOD, null, null);
			Singleton<NJAHFIIIBEB>.Instance.KDOJKMKHMGB(nHIMADMIKGI);
		}
		Singleton<OverseaManager>.Instance.GFIGAHFPJON();
	}

	[CompilerGenerated]
	private unsafe float ECDDEMMNKCJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0007: Invalid comparison between Unknown and I8
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0009: Stack underflow*/ < *(long*)(nint)/*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
		_ = null;
		/*Error near IL_000d: Read out of bounds.*/;
	}

	public uint ABPEIGBPJOP()
	{
		uint num;
		if (Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH() != null)
		{
			num = ((Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH().LHAOLJFNDPD == 0) ? Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM : Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH().LHAOLJFNDPD);
		}
		else
		{
			num = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
		}
		return LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(num, ignoreEmpty: true)?.NLCEOGLCJCH ?? 1;
	}

	public void HMDDKPINEJH(bool JLDANEKNAAH)
	{
		if (FACKDBOOPBK != null && FACKDBOOPBK.transform.Find("root/Root_M/EFF_Dinergate_Projection") != null)
		{
			FACKDBOOPBK.transform.Find("root/Root_M/EFF_Dinergate_Projection").gameObject.KLCJCELOAKB(JLDANEKNAAH);
		}
	}

	private void EJKLOEMGFIE()
	{
		AFMGKGOEBEG?.OFCHJEBIIKP();
		AFMGKGOEBEG = null;
		ADNEDBIMCKD = null;
	}

	public void JBILPAJPBCL()
	{
	}

	[CompilerGenerated]
	private void IOHMGLNKIGI(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
	}

	public void HKGNPFGDEPK(bool NMBFAHLNFFF)
	{
		Singleton<PCBKJGCNMHO>.Instance.LLLBNLPPAKJ(!NMBFAHLNFFF);
		if (NMBFAHLNFFF && null != Singleton<PCBKJGCNMHO>.Instance.DACPLDFONFN)
		{
			Singleton<PCBKJGCNMHO>.Instance.DACPLDFONFN.gameObject.SetActive(value: false);
		}
		KMIBJPPOAPM(!NMBFAHLNFFF);
		if (BLGOMJJNHBA == null)
		{
			GameObject[] rootGameObjects = OGNNOLDOOGD.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject.name == "CharacterCanvas")
				{
					BLGOMJJNHBA = gameObject;
					break;
				}
			}
		}
		if (BLGOMJJNHBA != null)
		{
			BLGOMJJNHBA.gameObject.SetActive(!NMBFAHLNFFF);
		}
		if (GDAHEKKBHNL == null)
		{
			GDAHEKKBHNL = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<ONEHDAKBKHM>();
		}
		EBMGPLEJGEA(NMBFAHLNFFF: false);
	}

	protected override void GDFIIIIBNKO()
	{
		ILNFNOGCAIG(DOPNDNCHIAB: false);
		base.GDFIIIIBNKO();
		_ = Singleton<AccountNetCmdHandler>.Instance.GJFOIOJJPLG;
		PIPHJCNDIDE = false;
		CLDPCFJFIEC = new DNJBEJGCEKM(1005u, this);
		DOBKPDGPIHG = new DNJBEJGCEKM(1006u, this);
		LFBBOJEONBN.Clear();
		KLAEMKKOGHH = null;
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		OGNNOLDOOGD = SceneManager.GetSceneByName(name);
		GameObject[] rootGameObjects = OGNNOLDOOGD.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "Character_Point":
				PFOFMJEPBMC = gameObject;
				JEMEGBBHHLL = gameObject.transform.Find("Model_Point").gameObject;
				break;
			case "SceneCameraRoot":
				ANLDPACMLGM = gameObject.transform;
				break;
			case "_ArtNode":
				GCMJDPMOHGA = gameObject;
				break;
			case "_TimelineNode":
				ILGLGHCEBCL = gameObject;
				if (gameObject.transform.Find("_PostEffect") != null)
				{
					IAMFIMKNFHI = gameObject.transform.Find("_PostEffect").gameObject;
				}
				break;
			case "_LightSetting":
			{
				MHHHJGPHONL = gameObject;
				Transform transform = gameObject.transform.Find("_LightSetting_GFMB/_PostEffect");
				if (transform != null)
				{
					IAMFIMKNFHI = transform.gameObject;
				}
				Transform transform2 = gameObject.transform.Find("_LightSetting_GFPC/_PostEffect");
				if (transform2 != null)
				{
					IAMFIMKNFHI = transform2.gameObject;
				}
				break;
			}
			}
		}
		HKCJENBLAFI = ANLDPACMLGM.Find("MainCamera").GetComponent<Camera>();
		JEEINAEGABK = HKCJENBLAFI.transform.rotation;
		AGPDLKCOECG = HKCJENBLAFI.GetComponent<Animator>();
		AGPDLKCOECG.keepAnimatorControllerStateOnDisable = true;
		BCAOEICIBLI = HKCJENBLAFI.gameObject.GGIKAPJFCNL<CameraRotationController>();
		HKCJENBLAFI.gameObject.GGIKAPJFCNL<StreamingController>();
		CEMIDIOJCAI = ANLDPACMLGM.Find("VirtualCamera").GetComponent<Camera>();
		_ = ILGLGHCEBCL != null;
		DNOHFKDHMBE = GCMJDPMOHGA.transform.Find("Ani");
		if (DNOHFKDHMBE == null)
		{
			GameObject gameObject2 = new GameObject("Ani");
			DNOHFKDHMBE = gameObject2.transform;
			DNOHFKDHMBE.parent = GCMJDPMOHGA.transform;
		}
		ILHHNPBLIEK();
		MEELODAOFLK = GCMJDPMOHGA.GetComponent<SerializedLightProbes>();
		if (MEELODAOFLK != null)
		{
			MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
		}
		PlanarReflectionsCaster[] componentsInChildren = MHHHJGPHONL.GetComponentsInChildren<PlanarReflectionsCaster>();
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			DEFAPOEDHLB = componentsInChildren[0];
		}
		if (IAMFIMKNFHI != null)
		{
			Volume component = IAMFIMKNFHI.GetComponent<Volume>();
			if (component != null)
			{
				foreach (VolumeComponent component2 in component.profile.components)
				{
					if (component2 is SceneGaussianBlur jDCGLENBKDM)
					{
						JDCGLENBKDM = jDCGLENBKDM;
					}
				}
			}
		}
		Singleton<PCBKJGCNMHO>.Instance.HGDANMFGGKG();
		Singleton<PCBKJGCNMHO>.Instance.CCGDLDGJJIA(MHHHJGPHONL);
		IHLPNHIHODK = GameObject.Find("CharacterSelfShadowSettings").GetComponent<CharacterSelfShadowSettings>();
		IHLPNHIHODK.INDGFLELAAP(Singleton<PCBKJGCNMHO>.Instance.DACPLDFONFN);
		LDAOGCAOMCN = false;
		Singleton<IMPDNPHCNMH>.Instance.LPGHBBNLIFA();
		JICGDFOJLLG = new List<GameObject>();
		JICGDFOJLLG.Add(PFOFMJEPBMC);
		if (DebugCenter.Instance.DirectEnterStage)
		{
			DHEEPDDFIEI(KGLHBNLBMMA: false);
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DebugCenter.Instance.StageId);
			if (dataById != null)
			{
				Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(dataById);
			}
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.AddListener(5004u, MMNMIOEPOME);
			Singleton<MessageSystemEx>.Instance.AddListener(1127u, FGIOFPFICGN);
			Singleton<MessageSystemEx>.Instance.AddListener(1146u, IIAFKICOMAJ);
			DHEEPDDFIEI(KGLHBNLBMMA: true);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(301111u, IBANCOMJNDP);
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
		Singleton<KOOODOBOGBA>.Instance.NDAENNBGIOH(NMBFAHLNFFF: false);
	}

	public override void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
		GBCALAGFNBC CS_0024_003C_003E8__locals19 = new GBCALAGFNBC();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		uint num = OFCGONAHHGK;
		if (OFCGONAHHGK == 0)
		{
			num = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
		}
		CS_0024_003C_003E8__locals19.bgData = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(num);
		Singleton<EBENCENPCAO>.Instance.PCOBCCKECOO(CS_0024_003C_003E8__locals19.bgData.KOPEKKOAHAD);
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(CS_0024_003C_003E8__locals19.bgData.PPJGGGLALGK);
		if (dataById == null)
		{
			return;
		}
		if (PKEOMJIECGK != "" && PKEOMJIECGK != dataById.OALBLBHCHJH)
		{
			CGBMGEDJEOK.KNIKIAHLHPM(PKEOMJIECGK);
		}
		PKEOMJIECGK = dataById.OALBLBHCHJH;
		CGBMGEDJEOK.FKDEFLOOFDH(dataById.OALBLBHCHJH);
		ANJFJAKPEOA = CS_0024_003C_003E8__locals19.bgData.NLCEOGLCJCH == 1;
		GCMJDPMOHGA?.SetActive(ANJFJAKPEOA);
		MHHHJGPHONL?.SetActive(ANJFJAKPEOA);
		ILGLGHCEBCL.SetActive(!ANJFJAKPEOA);
		KMIBJPPOAPM(ANJFJAKPEOA);
		BCAOEICIBLI.enabled = ANJFJAKPEOA;
		if (OFCGONAHHGK != 0 && FACKDBOOPBK != null)
		{
			FACKDBOOPBK.transform.Find("root/Root_M/Dinergate_commendCenter_HUD_Point_RedPoint")?.gameObject.SetActive(value: false);
		}
		IAMFIMKNFHI.transform.SetParent(ANJFJAKPEOA ? MHHHJGPHONL.transform : ILGLGHCEBCL.transform);
		IAMFIMKNFHI?.SetActive(value: true);
		if (ANJFJAKPEOA)
		{
			if (DNOHFKDHMBE != null)
			{
				string[] array = CS_0024_003C_003E8__locals19.bgData.HKPFCJPBJHF.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				foreach (string s in array)
				{
					BJBDPNHDBCC CS_0024_003C_003E8__locals26 = new BJBDPNHDBCC();
					CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals19;
					int num2 = int.Parse(s);
					CS_0024_003C_003E8__locals26.timelineConfig = LKPKEOCIFAI.FLLIMFGNCBH.GetDataById(num2);
					if (CS_0024_003C_003E8__locals26.timelineConfig == null)
					{
						continue;
					}
					if (DNOHFKDHMBE.Find(CS_0024_003C_003E8__locals26.timelineConfig.PAPJDGEPNMB) == null)
					{
						string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/CommandCenter/" + CS_0024_003C_003E8__locals26.timelineConfig.PAPJDGEPNMB + ".prefab";
						Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string path, UnityEngine.Object obj, object userData) =>
						{
							if (obj != null)
							{
								GameObject gameObject3 = obj as GameObject;
								if (CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals1._003C_003E4__this.DNOHFKDHMBE.Find(CS_0024_003C_003E8__locals26.timelineConfig.PAPJDGEPNMB) == null)
								{
									CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals1._003C_003E4__this.LFBBOJEONBN.Add(gameObject3);
									gameObject3.name = CS_0024_003C_003E8__locals26.timelineConfig.PAPJDGEPNMB;
									gameObject3.transform.localPosition = Vector3.zero;
									gameObject3.transform.SetParent(CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals1._003C_003E4__this.DNOHFKDHMBE);
									bool active2 = CS_0024_003C_003E8__locals26.timelineConfig.FJOHFBDLKDH == "" || Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(uint.Parse(CS_0024_003C_003E8__locals26.timelineConfig.FJOHFBDLKDH));
									gameObject3.SetActive(active2);
									GameObject gameObject4 = gameObject3.transform.GetChild(0).gameObject;
									LODCustomGroup component = gameObject4.GetComponent<LODCustomGroup>();
									if (component != null)
									{
										component.FMIGCLBEFLP((!(gameObject4.name == "GrozaSR01")) ? 1 : 0, BOGLNCMNGGG: false);
										component.FOILKELLMPC((!(gameObject4.name == "GrozaSR01")) ? 1 : 0);
									}
								}
								else
								{
									Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject3);
								}
							}
						});
					}
					else
					{
						GameObject gameObject = DNOHFKDHMBE.Find(CS_0024_003C_003E8__locals26.timelineConfig.PAPJDGEPNMB).gameObject;
						bool active = CS_0024_003C_003E8__locals26.timelineConfig.FJOHFBDLKDH == "" || Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(uint.Parse(CS_0024_003C_003E8__locals26.timelineConfig.FJOHFBDLKDH));
						gameObject.SetActive(active);
					}
				}
			}
		}
		else if (ILGLGHCEBCL != null)
		{
			if (KLAEMKKOGHH != null && KLAEMKKOGHH.name != CS_0024_003C_003E8__locals19.bgData.BHCLGMLKKGF)
			{
				KLAEMKKOGHH.gameObject.SetActive(value: false);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KLAEMKKOGHH);
				KLAEMKKOGHH = null;
				string lJOKKHADJFE2 = "Assets/Cutscene/3D/Common/Timeline/CommandCenterBack/" + CS_0024_003C_003E8__locals19.bgData.BHCLGMLKKGF + ".prefab";
				Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE2, (string path, UnityEngine.Object obj, object userData) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 2;
					/*Error near IL_0003: Unknown opcode: 0xC7*/;
				});
			}
			else if (KLAEMKKOGHH == null)
			{
				string lJOKKHADJFE3 = "Assets/Cutscene/3D/Common/Timeline/CommandCenterBack/" + CS_0024_003C_003E8__locals19.bgData.BHCLGMLKKGF + ".prefab";
				Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE3, (string path, UnityEngine.Object obj, object userData) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 2;
					/*Error near IL_0003: Unknown opcode: 0xC7*/;
				});
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1394u, null);
			}
			IAMFIMKNFHI?.SetActive(value: true);
		}
		if (KOIEIHDOLPP == null)
		{
			GameObject gameObject2 = GameObject.Find("Canvas");
			KOIEIHDOLPP = gameObject2.transform.Find("BGVideo")?.GetComponent<CriSimpleVideoPlayer>();
		}
		if (null != KOIEIHDOLPP)
		{
			KOIEIHDOLPP.gameObject.SetActive(value: false);
		}
	}

	private void APJOGNOLODE(int FKIIPJDABHC)
	{
		if (EPDMNIHLPHF)
		{
			FMEBAMIBCNF.IMONNPPJILH();
			Singleton<MessageSystemEx>.Instance.SendMessage(260002u, null);
		}
		EPDMNIHLPHF = false;
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		HKGNPFGDEPK(NMBFAHLNFFF: false);
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(OGNNOLDOOGD);
		}
		uint num = ABPEIGBPJOP();
		if (!KGLHBNLBMMA)
		{
			BCAOEICIBLI.enabled = KGLHBNLBMMA && num != 3;
			JALOPHJCIOG();
		}
		GCMJDPMOHGA.SetActive(KGLHBNLBMMA && num != 3);
		MHHHJGPHONL.SetActive(KGLHBNLBMMA && num != 3);
		ILGLGHCEBCL.SetActive(KGLHBNLBMMA && num == 3);
		KMIBJPPOAPM(KGLHBNLBMMA && num != 3);
		PFOFMJEPBMC.SetActive(KGLHBNLBMMA);
		EBMGPLEJGEA(NMBFAHLNFFF: false);
	}

	public override void EGKKOMFFJDB(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
	}

	private void ILNFNOGCAIG(bool DOPNDNCHIAB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public void LIIHDBFEKJJ(bool IMBDBDFDNLH)
	{
		PIPHJCNDIDE = IMBDBDFDNLH;
	}

	private void ILHHNPBLIEK()
	{
		if (!(DNOHFKDHMBE.Find("Puppy") == null))
		{
			return;
		}
		string lJOKKHADJFE = "Assets/ConfigPrefab/CommandCenter/NPC/Dinergate/Dinergate_commendCenter.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (BPNAMLNEDMJ != null)
			{
				GameObject gameObject = BPNAMLNEDMJ as GameObject;
				LFBBOJEONBN.Add(gameObject);
				gameObject.name = "Puppy";
				gameObject.transform.SetParent(DNOHFKDHMBE);
				gameObject.SetActive(value: true);
				FACKDBOOPBK = gameObject.GetComponent<Animator>();
				ECCPOMHGNLK = gameObject.GetComponent<CommandCenterPuppy>();
				gameObject.transform.localPosition = ECCPOMHGNLK.OriPos;
				gameObject.transform.localEulerAngles = ECCPOMHGNLK.OriEulerAngles;
				gameObject.transform.localScale = ECCPOMHGNLK.OriScale;
			}
		});
	}

	protected override void MHEEICBDOEE()
	{
		LBGBGDOKEOL();
		ILNFNOGCAIG(DOPNDNCHIAB: true);
		base.MHEEICBDOEE();
		Singleton<IMPDNPHCNMH>.Instance.BCFPBHNMAOC();
		GPCHFDHPHBC = 0u;
		HLKIEOAPNKB = 0u;
		if (JICGDFOJLLG != null)
		{
			JICGDFOJLLG.Clear();
		}
		JICGDFOJLLG = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(5004u, MMNMIOEPOME);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1127u, FGIOFPFICGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, IIAFKICOMAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301111u, IBANCOMJNDP);
		KJMBEEBIMKD?.OFCHJEBIIKP();
		FFPGKMEGHJN?.OFCHJEBIIKP();
		FHHNCHEKKGI?.OFCHJEBIIKP();
		KJMBEEBIMKD = null;
		FFPGKMEGHJN = null;
		FHHNCHEKKGI = null;
		if (POBDJENGCIB != null)
		{
			POBDJENGCIB.BGEOHDGJPOC();
		}
		GDAHEKKBHNL = null;
		JFFEKIGGHPG = KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Panel;
		if (null != FNLBEMFPOPB)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FNLBEMFPOPB);
		}
		if (LFBBOJEONBN != null)
		{
			foreach (GameObject item in LFBBOJEONBN)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
			LFBBOJEONBN.Clear();
		}
		if (KLAEMKKOGHH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KLAEMKKOGHH);
			KLAEMKKOGHH = null;
		}
		Singleton<BBFGJIIADLF>.Instance.GCOIBHGFMOC();
		LDAOGCAOMCN = false;
	}

	private void EJCBDJOMDAD(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}
}
