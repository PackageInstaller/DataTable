using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using LogEngine;
using RootMotion.FinalIK;
using UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;
using UnityEngine;

public class KIBBHKACAFD : PAKFDMOIIFN
{
	private class BLCJJMJLJOM
	{
		public string LOFOELMBDBM;

		public string JPEPFIOMPGL;

		public GameObject LLJMDMEOLKJ;

		public BLCJJMJLJOM(string LOFOELMBDBM, string JPEPFIOMPGL)
		{
			this.LOFOELMBDBM = LOFOELMBDBM;
			this.JPEPFIOMPGL = JPEPFIOMPGL;
			LLJMDMEOLKJ = null;
		}
	}

	[CompilerGenerated]
	private sealed class IOMDAHAKJIA
	{
		public KIBBHKACAFD _003C_003E4__this;

		public uint count;

		public IOMDAHAKJIA()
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
	private sealed class ACCFMFCLOPF
	{
		public BLCJJMJLJOM tempEffect;

		public IOMDAHAKJIA CS_0024_003C_003E8__locals1;

		internal void NDELELFLNGP(string path, UnityEngine.Object obj, object userData)
		{
			if (obj != null)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.LJOKKHADJFE = path;
				GameObject gameObject = obj as GameObject;
				tempEffect.LLJMDMEOLKJ = gameObject;
				tempEffect.LLJMDMEOLKJ.SetActive(value: false);
				Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
				if (null != componentInChildren)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.LJBIAIBMMMD.Add(componentInChildren);
				}
				gameObject.GGIKAPJFCNL<AutoCloseParticle>();
			}
			uint num = CS_0024_003C_003E8__locals1.count;
			CS_0024_003C_003E8__locals1.count = num + 1;
			CS_0024_003C_003E8__locals1._003C_003E4__this.APPGBLJHHDK = CS_0024_003C_003E8__locals1.count == CS_0024_003C_003E8__locals1._003C_003E4__this.IABJFEHMKOB.Count;
			CS_0024_003C_003E8__locals1._003C_003E4__this.GHJFMBBELKG();
		}

		public ACCFMFCLOPF()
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
	private sealed class EDDALOKFGIO
	{
		public string triggerName;

		public Func<AnimatorControllerParameter, bool> _003C_003E9__0;

		internal bool GHLLKIBOJDO(AnimatorControllerParameter parameter)
		{
			return parameter.name.Equals(triggerName);
		}

		public EDDALOKFGIO()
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
	private sealed class PKDECAHHDMH
	{
		public string triggerName;

		public Func<AnimatorControllerParameter, bool> _003C_003E9__0;

		internal bool CMIKCNECBEC(AnimatorControllerParameter parameter)
		{
			return parameter.name.Equals(triggerName);
		}

		public PKDECAHHDMH()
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
	private sealed class JMKECOCFBHP
	{
		public string path;

		public KIBBHKACAFD _003C_003E4__this;

		public JMKECOCFBHP()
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

		internal void LAHDINOMHHH(string s, UnityEngine.Object o, object arg3)
		{
			AnimationClip animationClip = o as AnimationClip;
			if (animationClip == null)
			{
				Debug.LogError("找不到对应的动画片段资源！！ path = " + path);
			}
			else
			{
				if (_003C_003E4__this.JAEHBJKCEBC == null)
				{
					_003C_003E4__this.JAEHBJKCEBC = new Dictionary<string, AnimationClip>();
				}
				_003C_003E4__this.JAEHBJKCEBC.set_Item(path, animationClip);
			}
			_003C_003E4__this.PBDNKIDOOBA.Remove(path);
			_003C_003E4__this.MKAFBBNDDIE();
		}
	}

	[CompilerGenerated]
	private sealed class IHEFLGPLCKK
	{
		public LookAtIK lookAtIK;

		public LookAtIKFixer LookAtIKFixer;

		public KIBBHKACAFD _003C_003E4__this;

		internal void GIIBGEIHGAO(float f)
		{
			lookAtIK.solver.IKPositionWeight = f;
		}

		internal float NBCJNOJEHND()
		{
			return lookAtIK.solver.IKPositionWeight;
		}

		internal void NMKPFHIPEJL()
		{
			LookAtIKFixer.MEPKDJMPKCO = false;
			_003C_003E4__this.DDPAKMNJFAI = null;
		}

		public IHEFLGPLCKK()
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

	private BarrackModelAnimatorStateMachineBehaviour ECLLHMBLGNL;

	private CriLipsDeformerForAtomSourceEx JOMEGEJBMBH;

	[CompilerGenerated]
	private bool DFAJFKNOPDJ__BackingField;

	private bool NOAAEKPCNBO;

	[CompilerGenerated]
	private uint EHBJCDJHGBE__BackingField;

	[CompilerGenerated]
	private uint LHLHMPIGENF__BackingField;

	[CompilerGenerated]
	private Action<bool> NHJDLHBHBLO__BackingField;

	private HIABMGLFBIG DMABPAPKDIN = new HIABMGLFBIG();

	private bool KAGJJNEOJNH;

	private bool APPGBLJHHDK;

	private bool PAJPIBNPHIL;

	private bool OLNJLCGMCGL;

	private uint NDJODELPCEN;

	private IReadOnlyList<SkinnedMeshRenderer> PHMLHJAIJJA;

	private List<BLCJJMJLJOM> IABJFEHMKOB;

	private MorphController AKMIMAMAKBF;

	private BDFHLHEJMNG FKFJGGJJNIP;

	private EOICOPLMKAL HFFBNOLPGEK;

	private PBFHMIAFLMF KFLOCINDAAA;

	private Animator BFKLAAAEFGI;

	private List<Animator> LJBIAIBMMMD;

	private KAMKPIPINNP NNEFAAMIPBB;

	private DitherSetting AEJHHAONNCO;

	private const string CLELCPBEEKE = "ChrScreenPanelV3_Lock_Mesh";

	private GameObject GNKDNMAAHDO;

	public bool HBDBPEHOLAP;

	private TweenerCore<float, float, FloatOptions> DDPAKMNJFAI;

	private Dictionary<string, AnimationClip> JAEHBJKCEBC;

	private List<string> PBDNKIDOOBA = new List<string>();

	private RuntimeAnimatorController NCIGPDJPCFM;

	private EBIOPCOGKMC BGIDGMOGDCC;

	private GunEffectSetting MODIIMMIKEJ;

	private ReplaceableModel HKMPOODINGH;

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	private bool IDKNAJOEMJJ;

	private bool GIPIEKABMIK;

	public Animator LGFMNPMFJMC => BFKLAAAEFGI;

	public bool OHDAOPDBDEJ
	{
		[CompilerGenerated]
		get
		{
			return DFAJFKNOPDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DFAJFKNOPDJ__BackingField = value;
		}
	}

	public BarrackModelAnimatorStateMachineBehaviour JNOKKNMOHOB
	{
		get
		{
			if (null == ECLLHMBLGNL && null != BFKLAAAEFGI)
			{
				ECLLHMBLGNL = BFKLAAAEFGI.GetBehaviour<BarrackModelAnimatorStateMachineBehaviour>();
			}
			return ECLLHMBLGNL;
		}
	}

	public uint LCGJGHODNLB
	{
		[CompilerGenerated]
		get
		{
			return EHBJCDJHGBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHBJCDJHGBE__BackingField = value;
		}
	}

	public OOEDOMCFFAM HNGFJEBBPGP => LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LCGJGHODNLB);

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

	public Action<bool> ENHCKKMNMLG
	{
		[CompilerGenerated]
		get
		{
			return NHJDLHBHBLO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NHJDLHBHBLO__BackingField = value;
		}
	}

	private HBNAENDIDKG CINJEKNFILK
	{
		get
		{
			if (HNGFJEBBPGP != null)
			{
				return HOMJKCMHFCE.NMLFEMACNPN(HNGFJEBBPGP.DHHOFLAJEIH);
			}
			return null;
		}
	}

	public EOICOPLMKAL EOICOPLMKAL => HFFBNOLPGEK;

	public override bool HKIAHPPIIPP
	{
		get
		{
			if (KAGJJNEOJNH && DMABPAPKDIN.EFPIIBJIGCB && APPGBLJHHDK && PAJPIBNPHIL)
			{
				return PBDNKIDOOBA.Count == 0;
			}
			return false;
		}
	}

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	private void IADDPCJADCE()
	{
		if (IAAAEGMENFH())
		{
			AnimatorStateInfo currentAnimatorStateInfo = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0);
			BFKLAAAEFGI.Play(currentAnimatorStateInfo.shortNameHash);
		}
	}

	public double IOMCDIOJKEI(string EFGBOBEHCGC)
	{
		return HNPDKPBBNJF.JKJOPJLNFIP(BFKLAAAEFGI, EFGBOBEHCGC);
	}

	public KIBBHKACAFD()
	{
		DMABPAPKDIN.HEOJINBAGIF.BKLNOBHICGJ(GHJFMBBELKG);
	}

	[CompilerGenerated]
	private void FAOFFINBNIN(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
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
			JOMEGEJBMBH = LLJMDMEOLKJ.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
			ALFGLEAFFCL(OHDAOPDBDEJ);
			MKAFBBNDDIE();
			GFAnimationEvent gFAnimationEvent = LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
			BGIDGMOGDCC = new EBIOPCOGKMC(LCGJGHODNLB, 0u);
			gFAnimationEvent.SetClothAudioId(BGIDGMOGDCC.FENBAALOJCE);
			gFAnimationEvent.SetFootAudioId(BGIDGMOGDCC.NBEKPNOJLFO);
			TransformConstraint componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<TransformConstraint>();
			if ((bool)componentInChildren)
			{
				componentInChildren.enabled = false;
			}
			if (!NOAAEKPCNBO && !HBDBPEHOLAP && !IDKNAJOEMJJ)
			{
				KELBFMKFKDG(KGLHBNLBMMA: true);
			}
			HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (HKMPOODINGH != null && HNGFJEBBPGP != null && HFFBNOLPGEK != null)
			{
				JDKOPFNMBLF(LCGJGHODNLB, ReplaceableModel.JGNODIPFEKB.Barrack, HFFBNOLPGEK.OMPKIALFHKL);
			}
		}
		KAGJJNEOJNH = true;
		GHJFMBBELKG();
	}

	public void OLFPNOHCKNO(bool NMBFAHLNFFF)
	{
		IHEFLGPLCKK CS_0024_003C_003E8__locals10 = new IHEFLGPLCKK();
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

	public void JDKOPFNMBLF(uint JACONMNICNN, ReplaceableModel.JGNODIPFEKB NAKOJHMLEDK, uint GLMHFKJLMDP = 0u)
	{
		MAIHPJHPLOI = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(JACONMNICNN, (uint)NAKOJHMLEDK, GLMHFKJLMDP);
		ABNAIBNHLLO(JACONMNICNN);
	}

	public bool JDMDPCBIMCL(string LBGDGHOBDOB)
	{
		if (null != JNOKKNMOHOB)
		{
			return JNOKKNMOHOB.JDMDPCBIMCL(LBGDGHOBDOB);
		}
		return false;
	}

	private void DKHJHPCBNON()
	{
		if (KFLOCINDAAA != null)
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
			if (!OHDAOPDBDEJ || !CGBMGEDJEOK.HEIPLFPIEDA((int)KFLOCINDAAA.IHCHOJFOAAJ, LLJMDMEOLKJ))
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)KFLOCINDAAA.IHCHOJFOAAJ);
			}
		}
	}

	private void GMJIIJNJNKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int shortNameHash = ((AnimatorStateInfo)DKMPBDOFJNA.PGLIFEADPLM).shortNameHash;
		int num = Animator.StringToHash(FFNJFLLKPJB.BarrackEntrance.ToString());
		int num2 = Animator.StringToHash(FFNJFLLKPJB.BarrackChangeClothes.ToString());
		bool hAGLNLAFGNA = shortNameHash == num || shortNameHash == num2;
		AEBPGIHNDFO(hAGLNLAFGNA);
	}

	public bool JDMDPCBIMCL(FFNJFLLKPJB JDELPHGDLDK)
	{
		return JDMDPCBIMCL(JDELPHGDLDK.ToString());
	}

	private void PKLICOKJLMJ(string NCICKKMEBBH, string MCIGEDGMPKK)
	{
		JMKECOCFBHP CS_0024_003C_003E8__locals11 = new JMKECOCFBHP();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.path = Singleton<JIHMNDGPNMF>.Instance.HHAJFINFCML(NCICKKMEBBH, MCIGEDGMPKK);
		PBDNKIDOOBA.Add(CS_0024_003C_003E8__locals11.path);
		Singleton<JIHMNDGPNMF>.Instance.OPCOLFCDCPA(NCICKKMEBBH, MCIGEDGMPKK, (string s, UnityEngine.Object o, object arg3) =>
		{
			AnimationClip animationClip = o as AnimationClip;
			if (animationClip == null)
			{
				Debug.LogError("找不到对应的动画片段资源！！ path = " + CS_0024_003C_003E8__locals11.path);
			}
			else
			{
				if (CS_0024_003C_003E8__locals11._003C_003E4__this.JAEHBJKCEBC == null)
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.JAEHBJKCEBC = new Dictionary<string, AnimationClip>();
				}
				CS_0024_003C_003E8__locals11._003C_003E4__this.JAEHBJKCEBC.set_Item(CS_0024_003C_003E8__locals11.path, animationClip);
			}
			CS_0024_003C_003E8__locals11._003C_003E4__this.PBDNKIDOOBA.Remove(CS_0024_003C_003E8__locals11.path);
			CS_0024_003C_003E8__locals11._003C_003E4__this.MKAFBBNDDIE();
		});
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(29019u, GMJIIJNJNKH);
			GIPIEKABMIK = false;
		}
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

	private void HDPIPHPJHBL(bool LHAKAMMMCHM = false)
	{
		if (!HKIAHPPIIPP)
		{
			return;
		}
		MODIIMMIKEJ = LLJMDMEOLKJ.GGIKAPJFCNL<GunEffectSetting>();
		if (MODIIMMIKEJ == null)
		{
			LoggerHelper.Error("BarrackModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
			return;
		}
		EOICOPLMKAL hFFBNOLPGEK = HFFBNOLPGEK;
		if (hFFBNOLPGEK == null || hFFBNOLPGEK.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
		{
			MODIIMMIKEJ.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
		}
		else
		{
			MODIIMMIKEJ.HDPIPHPJHBL(LHAKAMMMCHM, HFFBNOLPGEK?.OCKHIGMCDLE ?? 0);
		}
		MODIIMMIKEJ.MFAHLAKLAHL(LHAKAMMMCHM: true, HFFBNOLPGEK);
	}

	public override void FJCKNDEFDKB(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA && NOAAEKPCNBO && (HBDBPEHOLAP || IDKNAJOEMJJ))
		{
			return;
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (!KGLHBNLBMMA)
		{
			KELBFMKFKDG(KGLHBNLBMMA: false);
		}
		if (LLJMDMEOLKJ == null || !HKIAHPPIIPP)
		{
			return;
		}
		if (KGLHBNLBMMA)
		{
			GFAnimationEvent[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<GFAnimationEvent>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetVoiceOwner(LLJMDMEOLKJ, OHDAOPDBDEJ);
			}
		}
		if (LLJMDMEOLKJ.activeSelf.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				KELBFMKFKDG(KGLHBNLBMMA: true);
				EEACFPBAJJP(LLJMDMEOLKJ);
				HDPIPHPJHBL(LHAKAMMMCHM: true);
				EEACFPBAJJP(LLJMDMEOLKJ);
				if (Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF)
				{
					DKHJHPCBNON();
					CIAEDPEJOJI(FFNJFLLKPJB.BarrackEntrance.ToString());
					Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = false;
				}
			}
			return;
		}
		if (DMABPAPKDIN != null)
		{
			DMABPAPKDIN.FCHGPGONDMM(JMIBAFKJDJF: false);
		}
		LLJMDMEOLKJ.SetActive(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			KELBFMKFKDG(KGLHBNLBMMA: true);
			BKLNOBHICGJ();
			if (null != MJKGBIBNEHC && LLJMDMEOLKJ.transform.parent != MJKGBIBNEHC)
			{
				EEACFPBAJJP(LLJMDMEOLKJ);
			}
			if (Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF)
			{
				DKHJHPCBNON();
				CIAEDPEJOJI(FFNJFLLKPJB.BarrackEntrance.ToString());
				Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = false;
			}
			HCEDNEPDCEE();
			BarrackHelper.JPLAOKPLEJF.DPFICIBAILK(LLJMDMEOLKJ);
			OKDGDDLGOAH(OLNJLCGMCGL);
			HDPIPHPJHBL(LHAKAMMMCHM: true);
		}
		else
		{
			MODICEEOPPK();
			KNIJAEIAICJ();
			DBNCPILBMEF();
			AEBPGIHNDFO(HAGLNLAFGNA: false);
			HDPIPHPJHBL();
		}
		if (KFLOCINDAAA != null && !KGLHBNLBMMA)
		{
			KNIJAEIAICJ();
		}
		KELBFMKFKDG(KGLHBNLBMMA);
	}

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK == null)
		{
			LoggerHelper.Error("BarrackModel 尝试赋值 null!");
			return;
		}
		this.HFFBNOLPGEK = HFFBNOLPGEK;
		GHOANJEJADK = HFFBNOLPGEK.OMPKIALFHKL;
		bool flag = LCGJGHODNLB != HFFBNOLPGEK.BOHJCMEPBHO;
		LCGJGHODNLB = HFFBNOLPGEK.BOHJCMEPBHO;
		uint eICKOKPLAJM = HFFBNOLPGEK.GOOJKACKHMK?.CMJCEJMNODO ?? HFFBNOLPGEK.GOPBIHCCKAD.FBCJAAKEGHB;
		CCLIEPEBJPB gLJCEGGBFHC = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(HFFBNOLPGEK.HOHEFNPLCLH);
		DMABPAPKDIN.IBCBOAOGLLO(eICKOKPLAJM, gLJCEGGBFHC);
		if ((bool)Singleton<KPAPOJAFCEN>.Instance.OIKJKOAJIEK)
		{
			DMABPAPKDIN.KEPMKPPGGPA(Singleton<KPAPOJAFCEN>.Instance.OIKJKOAJIEK.transform);
		}
		if (flag)
		{
			EDJMOLGIDEP();
		}
	}

	public void BFGDLCJNHGK(EOICOPLMKAL HFFBNOLPGEK)
	{
		this.HFFBNOLPGEK = HFFBNOLPGEK;
	}

	private bool BANKGNLFBNH(string BJJOMCGHLOM, string NCICKKMEBBH, string MCIGEDGMPKK, AnimatorStateInfo DJKKFNLMAKK)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(MCIGEDGMPKK))
		{
			return false;
		}
		string key = Singleton<JIHMNDGPNMF>.Instance.HHAJFINFCML(NCICKKMEBBH, MCIGEDGMPKK);
		if (JAEHBJKCEBC != null && JAEHBJKCEBC.TryGetValue(key, out var value))
		{
			bool result = NNEFAAMIPBB.BKKMOGLLMNO(BJJOMCGHLOM, value);
			if (DJKKFNLMAKK.IsName(BJJOMCGHLOM))
			{
				return result;
			}
		}
		return false;
	}

	public void DBNCPILBMEF()
	{
		if (APPGBLJHHDK)
		{
			AEBPGIHNDFO(HAGLNLAFGNA: false);
		}
	}

	public void HGGCCKLJBIN(bool OLNJLCGMCGL)
	{
		this.OLNJLCGMCGL = OLNJLCGMCGL;
		if (null != GNKDNMAAHDO)
		{
			GameObject gameObject = Singleton<KPAPOJAFCEN>.Instance.OIKJKOAJIEK;
			if (null == GNKDNMAAHDO.transform.parent)
			{
				GNKDNMAAHDO.transform.SetParent(gameObject.transform);
			}
			GNKDNMAAHDO.SetActive(OLNJLCGMCGL);
		}
		OKDGDDLGOAH(OLNJLCGMCGL);
	}

	public void KNIJAEIAICJ()
	{
		if (KFLOCINDAAA != null)
		{
			if (OHDAOPDBDEJ && CGBMGEDJEOK.BIKDKDKMMAF((int)KFLOCINDAAA.IHCHOJFOAAJ, out var BEBFPFAFNNB) && BEBFPFAFNNB == PIHHLFFNOCK.Voice)
			{
				CriWareAudioController.JDJAIPDKAJB(LLJMDMEOLKJ);
			}
			else
			{
				CGBMGEDJEOK.NPHMIBDANLB(KFLOCINDAAA.OALBLBHCHJH);
			}
		}
	}

	public void PHHMOJGLJPA()
	{
		FJCKNDEFDKB(NFPCBJLKFBL);
	}

	private void NFPDKHBBHCD()
	{
		if (null != LLJMDMEOLKJ)
		{
			FJCKNDEFDKB(KGLHBNLBMMA: false);
			LLJMDMEOLKJ.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			BarrackHelper.JPLAOKPLEJF.OMMNFFANBKE();
			OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			SkinnedMeshRenderer[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].updateWhenOffscreen = true;
			}
			HDPIPHPJHBL();
			ENHCKKMNMLG?.Invoke(obj: true);
		}
	}

	public override void BGEOHDGJPOC()
	{
		MODICEEOPPK();
		DMABPAPKDIN.HEOJINBAGIF.MODICEEOPPK(GHJFMBBELKG);
		IDKNAJOEMJJ = true;
		KELBFMKFKDG(KGLHBNLBMMA: false);
		if (NOAAEKPCNBO)
		{
			CriWareAudioController.GJCJCBFIKPF(LLJMDMEOLKJ);
		}
		if (null != LLJMDMEOLKJ)
		{
			LLJMDMEOLKJ.SetActive(value: false);
			PPJGFEAOAKE.SetParent(null);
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
		DMABPAPKDIN.GENJAPLEAPK();
		if (null != GNKDNMAAHDO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GNKDNMAAHDO);
			GNKDNMAAHDO = null;
		}
		if (IABJFEHMKOB != null)
		{
			foreach (BLCJJMJLJOM item in IABJFEHMKOB)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.LLJMDMEOLKJ);
			}
			IABJFEHMKOB.Clear();
		}
		NNEFAAMIPBB?.MHEEICBDOEE();
		NNEFAAMIPBB = null;
		if (JAEHBJKCEBC != null)
		{
			foreach (KeyValuePair<string, AnimationClip> item2 in JAEHBJKCEBC)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Value);
			}
		}
		JAEHBJKCEBC = null;
		if (null != NCIGPDJPCFM)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(NCIGPDJPCFM);
		}
		NCIGPDJPCFM = null;
		if (JOMEGEJBMBH != null)
		{
			JOMEGEJBMBH.FPPCFDJLJFN = false;
		}
		JOMEGEJBMBH = null;
	}

	private void HNALDKEKEBL()
	{
		foreach (BLCJJMJLJOM item in IABJFEHMKOB)
		{
			if (LLJMDMEOLKJ != null && item.LLJMDMEOLKJ != null)
			{
				Transform transform = LLJMDMEOLKJ.transform.Find(item.JPEPFIOMPGL);
				if (transform != null)
				{
					item.LLJMDMEOLKJ.transform.SetParent(transform);
					item.LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
					item.LLJMDMEOLKJ.transform.localEulerAngles = Vector3.zero;
					item.LLJMDMEOLKJ.transform.localScale = Vector3.one;
				}
				else
				{
					LoggerHelper.Error("骨骼点不存在！path:" + item.JPEPFIOMPGL);
				}
			}
		}
	}

	public override void CIAEDPEJOJI(string ADFAFGDMBLM)
	{
		EDDALOKFGIO CS_0024_003C_003E8__locals3 = new EDDALOKFGIO();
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

	public BLBBKFACMCG HAOGCIKFIGP()
	{
		/*Error: Read out of bounds.*/;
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

	public bool AMJFNAGLFNM()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void MKAFBBNDDIE()
	{
		if (PBDNKIDOOBA.Count == 0 && LLJMDMEOLKJ != null)
		{
			BFKLAAAEFGI = LLJMDMEOLKJ.GetComponent<Animator>();
			AKMIMAMAKBF = LLJMDMEOLKJ.GetComponent<MorphController>();
			RuntimeAnimatorController runtimeAnimatorController = (NCIGPDJPCFM = Singleton<JIHMNDGPNMF>.Instance.KMMENLEPBOP());
			if (BFKLAAAEFGI != null && runtimeAnimatorController != null)
			{
				NNEFAAMIPBB = new KAMKPIPINNP(BFKLAAAEFGI);
				NNEFAAMIPBB.FPKOPEDKJBM(runtimeAnimatorController);
				IAAAEGMENFH();
			}
			else
			{
				LoggerHelper.Error("载入动画资源 错误！");
			}
			ECLLHMBLGNL = BFKLAAAEFGI.GetBehaviour<BarrackModelAnimatorStateMachineBehaviour>();
			LJBIAIBMMMD.Add(BFKLAAAEFGI);
			GHJFMBBELKG();
		}
	}

	public bool GNLFHNKLIOE()
	{
		LookAtIKFixer component = LLJMDMEOLKJ.GetComponent<LookAtIKFixer>();
		if (component != null)
		{
			return component.AFMOMHOKFHJ;
		}
		return false;
	}

	private void FACHMNBODAC()
	{
		if (GHOANJEJADK == Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP || Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP == 0L)
		{
			JBBIPFANPKH?.Invoke(this);
			JBBIPFANPKH = null;
		}
	}

	private void HCEDNEPDCEE()
	{
		if (null != LLJMDMEOLKJ && null != MJKGBIBNEHC)
		{
			OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, MJKGBIBNEHC.gameObject.layer, DEGIKJNDPNE: true);
		}
	}

	public void CKDHDGEKOMO(bool NMBFAHLNFFF)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	public void PFLFKMFFHJP(ulong EICKOKPLAJM, CCLIEPEBJPB GCJKPDLBMCJ = null, bool AGMBJAFGOMF = false)
	{
		if ((DMABPAPKDIN.KJFHHKPMFLH != GCJKPDLBMCJ) | AGMBJAFGOMF)
		{
			if (GCJKPDLBMCJ == null)
			{
				GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(EICKOKPLAJM);
			}
			if (GCJKPDLBMCJ != null)
			{
				DMABPAPKDIN.IBCBOAOGLLO(GCJKPDLBMCJ.CMJCEJMNODO, GCJKPDLBMCJ);
				DMABPAPKDIN.MJPFBJJGMND();
				IADDPCJADCE();
			}
		}
	}

	private void KELBFMKFKDG(bool KGLHBNLBMMA)
	{
		if (JOMEGEJBMBH != null && JOMEGEJBMBH.FPPCFDJLJFN != KGLHBNLBMMA)
		{
			JOMEGEJBMBH.FPPCFDJLJFN = KGLHBNLBMMA;
		}
		else if (!KGLHBNLBMMA && JOMEGEJBMBH != null && JOMEGEJBMBH.waitForAttachWrapper != null)
		{
			CriWareAudioController.PGDGJFEOLED(JOMEGEJBMBH, JOMEGEJBMBH.sourceObj);
		}
		if (!KGLHBNLBMMA && OHDAOPDBDEJ)
		{
			CriWareAudioController.JDJAIPDKAJB(LLJMDMEOLKJ);
		}
	}

	private void IJJHNKOJICD()
	{
		string mCIGEDGMPKK = $"c_{HNGFJEBBPGP.HACANAMJBIG}_BarrackEntrance_Normal";
		PKLICOKJLMJ(HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK);
		string mCIGEDGMPKK2 = $"c_{HNGFJEBBPGP.HACANAMJBIG}_BarrackIdle";
		PKLICOKJLMJ(HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK2);
		string mCIGEDGMPKK3 = $"c_{HNGFJEBBPGP.HACANAMJBIG}_ToIdle";
		PKLICOKJLMJ(HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK3);
	}

	private void ABNAIBNHLLO(uint JACONMNICNN)
	{
		if (!(LLJMDMEOLKJ == null))
		{
			HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (!(HKMPOODINGH == null))
			{
				OCPKOJOMJJE.AABFLHBICFC(LLJMDMEOLKJ, 0, DPAAPGDMIKK.HOHCDIKOPPK(JACONMNICNN, MAIHPJHPLOI));
			}
		}
	}

	public void ALFGLEAFFCL(bool DOPNDNCHIAB)
	{
		if (!DOPNDNCHIAB && OHDAOPDBDEJ)
		{
			CriWareAudioController.JDJAIPDKAJB(LLJMDMEOLKJ);
		}
		OHDAOPDBDEJ = DOPNDNCHIAB;
		NOAAEKPCNBO |= DOPNDNCHIAB;
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
		bool flag = NOAAEKPCNBO && !HKIAHPPIIPP;
		GameObject owner = (((DOPNDNCHIAB && (!HKIAHPPIIPP || !NFPCBJLKFBL)) || (!DOPNDNCHIAB & flag)) ? null : LLJMDMEOLKJ);
		GFAnimationEvent[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<GFAnimationEvent>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetVoiceOwner(owner, DOPNDNCHIAB | flag);
		}
		if (DOPNDNCHIAB)
		{
			FacilityBarrackModelInterval[] componentsInChildren2 = LLJMDMEOLKJ.GetComponentsInChildren<FacilityBarrackModelInterval>(includeInactive: true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].KGEMLJGKJKI(LLJMDMEOLKJ);
			}
		}
		if (JOMEGEJBMBH == null)
		{
			JOMEGEJBMBH = LLJMDMEOLKJ.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>(includeInactive: true);
		}
		if (JOMEGEJBMBH == null)
		{
			return;
		}
		if (DOPNDNCHIAB)
		{
			if (HBDBPEHOLAP || IDKNAJOEMJJ)
			{
				KELBFMKFKDG(KGLHBNLBMMA: false);
				return;
			}
			CriWareAudioController.PFIENHEPBCG(LLJMDMEOLKJ);
			JOMEGEJBMBH.GCFENACKLMH(LLJMDMEOLKJ);
			KELBFMKFKDG(HKIAHPPIIPP && NFPCBJLKFBL && LLJMDMEOLKJ.activeInHierarchy && !HBDBPEHOLAP && !IDKNAJOEMJJ);
		}
		else if (JOMEGEJBMBH.sourceObj == LLJMDMEOLKJ)
		{
			KELBFMKFKDG(KGLHBNLBMMA: false);
			JOMEGEJBMBH.GCFENACKLMH(null);
		}
	}

	private new void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		if (!(null == LLJMDMEOLKJ) && LLJMDMEOLKJ.activeInHierarchy)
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

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		if (CINJEKNFILK == null)
		{
			LoggerHelper.Error("missing item from [Table]: model_config tableId:" + GHOANJEJADK);
			return;
		}
		KAGJJNEOJNH = false;
		APPGBLJHHDK = false;
		PAJPIBNPHIL = false;
		LJBIAIBMMMD = new List<Animator>();
		GLGDGONNDCH();
	}

	private void GLGDGONNDCH()
	{
		OCLFFAMLFHI();
		MAGALKNMLEJ();
		DMABPAPKDIN.MJPFBJJGMND();
		MICEKKOLNOJ();
	}

	private void EDJMOLGIDEP()
	{
		if (IABJFEHMKOB == null)
		{
			IABJFEHMKOB = new List<BLCJJMJLJOM>();
		}
		IABJFEHMKOB.Clear();
		for (int i = 0; i < HNGFJEBBPGP.AIDMFFPFLEH.Length; i++)
		{
			BDFHLHEJMNG dataById = LKPKEOCIFAI.NCAKCIHMPKG.GetDataById(HNGFJEBBPGP.AIDMFFPFLEH[i]);
			if (dataById != null)
			{
				IABJFEHMKOB.Add(new BLCJJMJLJOM(dataById.FGKOPCBALLI, dataById.MMOIDFJDFAI));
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
				component.AFMOMHOKFHJ = true;
			}
		}
		else if (null != component)
		{
			component.AFMOMHOKFHJ = false;
		}
	}

	private void OCLFFAMLFHI()
	{
		if (BFANDOFGJBP)
		{
			GameObject gameObject = Singleton<KPAPOJAFCEN>.Instance.OIKJKOAJIEK;
			EEACFPBAJJP(gameObject);
			gameObject.transform.position = new Vector3(1000f, 0f, 0f);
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
					JOMEGEJBMBH = LLJMDMEOLKJ.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
					ALFGLEAFFCL(OHDAOPDBDEJ);
					MKAFBBNDDIE();
					GFAnimationEvent gFAnimationEvent = LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
					BGIDGMOGDCC = new EBIOPCOGKMC(LCGJGHODNLB, 0u);
					gFAnimationEvent.SetClothAudioId(BGIDGMOGDCC.FENBAALOJCE);
					gFAnimationEvent.SetFootAudioId(BGIDGMOGDCC.NBEKPNOJLFO);
					TransformConstraint componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<TransformConstraint>();
					if ((bool)componentInChildren)
					{
						componentInChildren.enabled = false;
					}
					if (!NOAAEKPCNBO && !HBDBPEHOLAP && !IDKNAJOEMJJ)
					{
						KELBFMKFKDG(KGLHBNLBMMA: true);
					}
					HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
					if (HKMPOODINGH != null && HNGFJEBBPGP != null && HFFBNOLPGEK != null)
					{
						JDKOPFNMBLF(LCGJGHODNLB, ReplaceableModel.JGNODIPFEKB.Barrack, HFFBNOLPGEK.OMPKIALFHKL);
					}
				}
				KAGJJNEOJNH = true;
				GHJFMBBELKG();
			}, null, gameObject.transform);
			IJJHNKOJICD();
			return;
		}
		LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(CINJEKNFILK.OIHEGFCFBPG);
		if (LLJMDMEOLKJ != null)
		{
			BFKLAAAEFGI = LLJMDMEOLKJ.GetComponent<Animator>();
			LJBIAIBMMMD.Add(BFKLAAAEFGI);
			ECLLHMBLGNL = BFKLAAAEFGI.GetComponent<BarrackModelAnimatorStateMachineBehaviour>();
			LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
			JOMEGEJBMBH = LLJMDMEOLKJ.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
			ALFGLEAFFCL(OHDAOPDBDEJ);
			if (!NOAAEKPCNBO && !HBDBPEHOLAP && !IDKNAJOEMJJ)
			{
				KELBFMKFKDG(KGLHBNLBMMA: true);
			}
		}
		KAGJJNEOJNH = true;
		GHJFMBBELKG();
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

	private bool IAAAEGMENFH()
	{
		bool flag = false;
		AnimatorStateInfo currentAnimatorStateInfo = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0);
		if (HNGFJEBBPGP == null)
		{
			return false;
		}
		string mCIGEDGMPKK = $"c_{HNGFJEBBPGP.HACANAMJBIG}_BarrackEntrance_Normal";
		flag |= BANKGNLFBNH(FFNJFLLKPJB.BarrackEntrance.ToString(), HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK, currentAnimatorStateInfo);
		string mCIGEDGMPKK2 = $"c_{HNGFJEBBPGP.HACANAMJBIG}_BarrackIdle";
		flag |= BANKGNLFBNH(FFNJFLLKPJB.BarrackIdle.ToString(), HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK2, currentAnimatorStateInfo);
		string mCIGEDGMPKK3 = $"c_{HNGFJEBBPGP.HACANAMJBIG}_ToIdle";
		flag |= BANKGNLFBNH(FFNJFLLKPJB.BarrackUpgradeToIdle.ToString(), HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK3, currentAnimatorStateInfo);
		string mCIGEDGMPKK4 = $"c_{HNGFJEBBPGP.HACANAMJBIG}_BarrackEntrance_Normal";
		return flag | BANKGNLFBNH(FFNJFLLKPJB.BarrackChangeClothes.ToString(), HNGFJEBBPGP.HACANAMJBIG, mCIGEDGMPKK4, currentAnimatorStateInfo);
	}

	private void MICEKKOLNOJ()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(GHOANJEJADK);
		if (eOICOPLMKAL != null)
		{
			PAJPIBNPHIL = true;
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.HPOHDPMNPBM("ChrScreenPanelV3_Lock_Mesh", (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (BPNAMLNEDMJ != null)
			{
				base.LJOKKHADJFE = LJOKKHADJFE;
				GNKDNMAAHDO = BPNAMLNEDMJ as GameObject;
				GNKDNMAAHDO.SetActive(value: false);
			}
			PAJPIBNPHIL = true;
			GHJFMBBELKG();
		});
	}

	private void EEACFPBAJJP(GameObject BPNAMLNEDMJ)
	{
		if (null != MJKGBIBNEHC)
		{
			BPNAMLNEDMJ.transform.SetParent(MJKGBIBNEHC, worldPositionStays: false);
		}
		HCEDNEPDCEE();
	}

	private void MAGALKNMLEJ()
	{
		IOMDAHAKJIA iOMDAHAKJIA = new IOMDAHAKJIA();
		iOMDAHAKJIA._003C_003E4__this = this;
		if (IABJFEHMKOB == null || IABJFEHMKOB.Count <= 0)
		{
			APPGBLJHHDK = true;
			GHJFMBBELKG();
			return;
		}
		iOMDAHAKJIA.count = 0u;
		foreach (BLCJJMJLJOM item in IABJFEHMKOB)
		{
			ACCFMFCLOPF CS_0024_003C_003E8__locals12 = new ACCFMFCLOPF();
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = iOMDAHAKJIA;
			CS_0024_003C_003E8__locals12.tempEffect = item;
			Singleton<JIHMNDGPNMF>.Instance.AHOOJBJEFHL(item.LOFOELMBDBM, (string path, UnityEngine.Object obj, object userData) =>
			{
				if (obj != null)
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.LJOKKHADJFE = path;
					GameObject gameObject = obj as GameObject;
					CS_0024_003C_003E8__locals12.tempEffect.LLJMDMEOLKJ = gameObject;
					CS_0024_003C_003E8__locals12.tempEffect.LLJMDMEOLKJ.SetActive(value: false);
					Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
					if (null != componentInChildren)
					{
						CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.LJBIAIBMMMD.Add(componentInChildren);
					}
					gameObject.GGIKAPJFCNL<AutoCloseParticle>();
				}
				uint num = CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.count;
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.count = num + 1;
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.APPGBLJHHDK = CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.count == CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.IABJFEHMKOB.Count;
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.GHJFMBBELKG();
			});
		}
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(29019u, GMJIIJNJNKH);
			GIPIEKABMIK = true;
		}
	}

	public void AEBPGIHNDFO(bool HAGLNLAFGNA)
	{
		if (IABJFEHMKOB == null)
		{
			return;
		}
		foreach (BLCJJMJLJOM item in IABJFEHMKOB)
		{
			if (item.LLJMDMEOLKJ != null)
			{
				item.LLJMDMEOLKJ.SetActive(HAGLNLAFGNA);
			}
		}
	}

	private async void GHJFMBBELKG()
	{
		_ = 1;
		try
		{
			if (!HKIAHPPIIPP)
			{
				return;
			}
			if (HBDBPEHOLAP)
			{
				HBDBPEHOLAP = false;
				BGEOHDGJPOC();
			}
			else
			{
				if (PBDNKIDOOBA.Count > 0)
				{
					return;
				}
				DMABPAPKDIN.BHADCGHBAEJ((CODGBPCDCNP)CINJEKNFILK.JLDINKFOIDK, LLJMDMEOLKJ);
				if (IABJFEHMKOB.Count > 0)
				{
					HNALDKEKEBL();
					AEBPGIHNDFO(HAGLNLAFGNA: false);
				}
				if (null != GNKDNMAAHDO)
				{
					GNKDNMAAHDO.transform.SetParent(LLJMDMEOLKJ.transform, worldPositionStays: false);
				}
				NFPDKHBBHCD();
				LODCustomGroup lodCustomGroup = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
				if (!(null != lodCustomGroup))
				{
					return;
				}
				lodCustomGroup.MLMEEEDKBPA();
				await lodCustomGroup.OANIFNMHBIK(0, BOGLNCMNGGG: false);
				await DMABPAPKDIN.GFOJBKGOIND(0);
				if (!HBDBPEHOLAP)
				{
					LLJMDMEOLKJ.SetActive(NFPCBJLKFBL);
					if (null == AEJHHAONNCO)
					{
						AEJHHAONNCO = LLJMDMEOLKJ.GGIKAPJFCNL<DitherSetting>();
					}
					AEJHHAONNCO.enabled = false;
					AEJHHAONNCO.enabled = true;
					OKDGDDLGOAH(OLNJLCGMCGL);
					lodCustomGroup.FCPBGGKCBJF(0, EEHMCOEDBDI: true, COCPLDFPOOD: true);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("模型加载异常，提bug单请截图下一个报错");
			Debug.LogError("军营模型加载异常：" + ex);
			if (null != GNKDNMAAHDO)
			{
				UnityEngine.Object.Destroy(GNKDNMAAHDO);
			}
		}
		finally
		{
			if (HKIAHPPIIPP && (!NOAAEKPCNBO || !IDKNAJOEMJJ))
			{
				FACHMNBODAC();
			}
		}
	}

	[CompilerGenerated]
	private void CHNPIPPMOEO(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			base.LJOKKHADJFE = LJOKKHADJFE;
			GNKDNMAAHDO = BPNAMLNEDMJ as GameObject;
			GNKDNMAAHDO.SetActive(value: false);
		}
		PAJPIBNPHIL = true;
		GHJFMBBELKG();
	}

	public void EHMDJBPDNHP(string ADFAFGDMBLM)
	{
		PKDECAHHDMH CS_0024_003C_003E8__locals3 = new PKDECAHHDMH();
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
}
