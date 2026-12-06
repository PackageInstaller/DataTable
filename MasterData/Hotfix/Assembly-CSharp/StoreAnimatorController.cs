using System.Collections.Generic;
using CommonFrameWork;
using CriWare;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class StoreAnimatorController : MonoBehaviour
{
	private class NMDONHKJDLN
	{
		private float KOOAAIJOPNA;

		private int BPGEPIFKNOH;

		public void PADJHECFOCO(int CFOJAGIBLJB, float LDFDKFBCNIF)
		{
			KOOAAIJOPNA = LDFDKFBCNIF;
			BPGEPIFKNOH = CFOJAGIBLJB;
			CriWareAudioController.NIFKNICFMKK();
			if (LDFDKFBCNIF <= 0f)
			{
				DKHJHPCBNON();
			}
		}

		public NMDONHKJDLN()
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

		public void Update(float PBJNMIALFIJ)
		{
			if (KOOAAIJOPNA > 0f)
			{
				KOOAAIJOPNA -= PBJNMIALFIJ;
				if (KOOAAIJOPNA <= 0f)
				{
					DKHJHPCBNON();
				}
			}
		}

		private void DKHJHPCBNON()
		{
			if (BPGEPIFKNOH <= 0)
			{
				return;
			}
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(BPGEPIFKNOH);
			if (dataById != null)
			{
				GOOHDNDEOJK nLCEOGLCJCH = dataById.NLCEOGLCJCH;
				if (nLCEOGLCJCH == GOOHDNDEOJK.CharacterVoice)
				{
					CGBMGEDJEOK.BDMJNEDNEBM(dataById.OALBLBHCHJH);
				}
				else
				{
					CGBMGEDJEOK.HOJGFFBKCPA(BPGEPIFKNOH);
				}
			}
		}
	}

	public string stateIdle = "idle";

	public string stateGiftIdle = "idle_gift";

	public string stateStartAction = "start_action";

	public string stateCircleAction = "circle_action";

	public string stateEndAction = "trans_action";

	public string stateAutoAction = "self_act";

	public string triggerStartAction = "touch";

	public string triggerStartIdle = "singleact";

	public string boolDailyReward = "gift";

	public string triggerExitAction = "exit";

	private AnimationClip FOFPGKMEMLH;

	private AnimationClip AJLCDMCDIFG;

	private AnimationClip GAPPPLKGKAC;

	private AnimationClip EBIDDPMBKMI;

	private AnimatorOverrideController GPBHMPAJPNP;

	private static FAPPGOAKGPG KNBCOPCCJNM;

	private FAPPGOAKGPG FAJLOIFOODE;

	private Dictionary<string, AnimationClip> IOHMJBAMLEE = new Dictionary<string, AnimationClip>();

	private NMDONHKJDLN FBEHMKKADFB = new NMDONHKJDLN();

	private float BKCGEJHKFIL = -1f;

	private IJKBDEFCBOC BOEPDPIKOKE;

	private Animator OKFLJFIDGIM;

	private RepeatPlayHelper JIHHCLEPFKD;

	private int BLEIPFOMAIH = 1;

	public bool ELNCFMPDHPJ
	{
		get
		{
			return OKFLJFIDGIM.GetBool(boolDailyReward);
		}
		set
		{
		}
	}

	public NKIJEPBLKGE GNJAPHJAPPC()
	{
		return HAFGKNEKDKH(ANECEPMBLEG.eTouch);
	}

	private void KGEADFKHCDC()
	{
		BKCGEJHKFIL = LKPKEOCIFAI.HJEOEEHIBHG.GKJCHBEKDGF;
		BOEPDPIKOKE = FAJLOIFOODE.CJLJMGIDPHE();
	}

	private void OnEnable()
	{
		if (!(GPBHMPAJPNP == null))
		{
			return;
		}
		Animator component = GetComponent<Animator>();
		FOFPGKMEMLH = CKBKOOEANJL(component, stateStartAction);
		AJLCDMCDIFG = CKBKOOEANJL(component, stateCircleAction);
		GAPPPLKGKAC = CKBKOOEANJL(component, stateEndAction);
		EBIDDPMBKMI = CKBKOOEANJL(component, stateAutoAction);
		component.Play(stateIdle);
		GPBHMPAJPNP = new AnimatorOverrideController();
		GPBHMPAJPNP.runtimeAnimatorController = component.runtimeAnimatorController;
		component.runtimeAnimatorController = GPBHMPAJPNP;
		OKFLJFIDGIM = component;
		JIHHCLEPFKD = component.GetBehaviour<RepeatPlayHelper>();
		CriLipsShapeForAtomSource componentInChildren = gameObject.GetComponentInChildren<CriLipsShapeForAtomSource>();
		if (componentInChildren != null && !(CriWareAudioController.IMEHFOJFKKB == null))
		{
			CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB.player.StopWithoutReleaseTime();
			if (componentInChildren.enabled && componentInChildren.atomAnalyzer != null)
			{
				componentInChildren.AttachToAtomSource(CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB);
			}
			else
			{
				componentInChildren.source = CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB;
				componentInChildren.enabled = true;
			}
			componentInChildren.samplingRate = 48000;
		}
	}

	private NKIJEPBLKGE HAFGKNEKDKH(ANECEPMBLEG PAPJDGEPNMB)
	{
		if (!LNOFCPOLBLO())
		{
			OKFLJFIDGIM.Play(stateIdle);
			OKFLJFIDGIM.Update(0.001f);
		}
		if (FAJLOIFOODE == null)
		{
			Debug.LogError("错误的好感等级，请确认是否调用SetAffectionLevel 初始化过好感等级！");
			return default;
		}
		OCFPHHGGCGI oCFPHHGGCGI = FAJLOIFOODE.JKPCMKMGLAO(PAPJDGEPNMB);
		if (oCFPHHGGCGI == null)
		{
			return default;
		}
		float num = 0f;
		AnimationClip animationClip = FFDHLLBJDOM(oCFPHHGGCGI.CONEILLICCH);
		GPBHMPAJPNP.set_Item(FOFPGKMEMLH, animationClip);
		num += animationClip.length;
		AnimationClip animationClip2 = FFDHLLBJDOM(oCFPHHGGCGI.LJCDACMECBD);
		GPBHMPAJPNP.set_Item(AJLCDMCDIFG, animationClip2);
		num += animationClip2.length * (float)oCFPHHGGCGI.APOICOEDKMA;
		AnimationClip animationClip3 = FFDHLLBJDOM(oCFPHHGGCGI.HEHGOKEBIPF);
		GPBHMPAJPNP.set_Item(GAPPPLKGKAC, animationClip3);
		num += animationClip3.length;
		FBEHMKKADFB.PADJHECFOCO((int)oCFPHHGGCGI.GAOLLCBEAPP, (float)oCFPHHGGCGI.OMFMJBFAIID / 60f);
		JIHHCLEPFKD.exitNormalizedTime = 1f * (float)oCFPHHGGCGI.APOICOEDKMA;
		OKFLJFIDGIM.SetTrigger(triggerStartAction);
		KGEADFKHCDC();
		return new NKIJEPBLKGE
		{
			LMDKNIEANNM = (float)oCFPHHGGCGI.OMFMJBFAIID / 60f,
			MKLGCENPBKL = num
		};
	}

	public NKIJEPBLKGE IPHAGPBAIFO()
	{
		return HAFGKNEKDKH(ANECEPMBLEG.eDailyRewards);
	}

	private bool LNOFCPOLBLO()
	{
		AnimatorStateInfo animatorStateInfo = (OKFLJFIDGIM.IsInTransition(0) ? OKFLJFIDGIM.GetNextAnimatorStateInfo(0) : OKFLJFIDGIM.GetCurrentAnimatorStateInfo(0));
		if (!animatorStateInfo.IsName(stateIdle) && !animatorStateInfo.IsName(stateGiftIdle))
		{
			return animatorStateInfo.IsName(stateAutoAction);
		}
		return true;
	}

	public NKIJEPBLKGE GNDOIMEALBI()
	{
		return HAFGKNEKDKH(ANECEPMBLEG.eBuy);
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<string, AnimationClip> item in IOHMJBAMLEE)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		IOHMJBAMLEE.Clear();
	}

	private AnimationClip FFDHLLBJDOM(string MCIGEDGMPKK)
	{
		if (!IOHMJBAMLEE.TryGetValue(MCIGEDGMPKK, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.LHGJNNIGBBL(MCIGEDGMPKK);
			IOHMJBAMLEE.Add(MCIGEDGMPKK, value);
		}
		return value;
	}

	public void LDOPKFBJBNB()
	{
		LDOPKFBJBNB(BLEIPFOMAIH);
	}

	public NKIJEPBLKGE HKPPBOIBCFD()
	{
		return HAFGKNEKDKH(ANECEPMBLEG.eRewards);
	}

	public void JFBEAOFBGCB()
	{
		if (LNOFCPOLBLO())
		{
			OKFLJFIDGIM.Play("leave", 0, 0f);
		}
	}

	private AnimationClip CKBKOOEANJL(Animator JODIKCJCEIP, string DCNCKLOKFJM)
	{
		JODIKCJCEIP.Play(DCNCKLOKFJM);
		JODIKCJCEIP.Update(0.1f);
		AnimatorClipInfo[] currentAnimatorClipInfo = JODIKCJCEIP.GetCurrentAnimatorClipInfo(0);
		if (currentAnimatorClipInfo.Length == 0 || currentAnimatorClipInfo[0].clip == null)
		{
			Debug.LogError(gameObject.name + " 动画状态机的状态" + DCNCKLOKFJM + "未设置任何动画！", gameObject);
			return null;
		}
		return currentAnimatorClipInfo[0].clip;
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		FBEHMKKADFB.Update(deltaTime);
		if (BKCGEJHKFIL >= 0f && OKFLJFIDGIM.GetCurrentAnimatorStateInfo(0).IsName(stateIdle))
		{
			BKCGEJHKFIL -= deltaTime;
			if (BKCGEJHKFIL < 0f)
			{
				AnimationClip eBIDDPMBKMI = EBIDDPMBKMI;
				GPBHMPAJPNP.set_Item(eBIDDPMBKMI, FFDHLLBJDOM(BOEPDPIKOKE.EKKHGACDHMG));
				FBEHMKKADFB.PADJHECFOCO((int)BOEPDPIKOKE.GAOLLCBEAPP, (float)BOEPDPIKOKE.OMFMJBFAIID / 60f);
				OKFLJFIDGIM.SetTrigger(triggerStartIdle);
				KGEADFKHCDC();
			}
		}
	}

	public void LDOPKFBJBNB(int JJDBINEHHEK)
	{
		if (KNBCOPCCJNM == null)
		{
			KNBCOPCCJNM = new FAPPGOAKGPG(JJDBINEHHEK);
		}
		else if (JJDBINEHHEK != KNBCOPCCJNM.HLMCCDDOJDN)
		{
			KNBCOPCCJNM.LDOPKFBJBNB(JJDBINEHHEK);
		}
		FAJLOIFOODE = KNBCOPCCJNM;
		BKCGEJHKFIL = LKPKEOCIFAI.HJEOEEHIBHG.JMNCJPKCMGH;
		BOEPDPIKOKE = FAJLOIFOODE.JPLBDHLJGBA();
	}
}
