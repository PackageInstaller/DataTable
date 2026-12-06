using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SkillTimeline;

[RequireComponent(typeof(PlayableDirector))]
[ExecuteInEditMode]
public class SkillTimelineBehaviour : MonoBehaviour, INotificationReceiver, BOKIHGAIAGG
{
	[Header("技能类型（仅有动作的需要配置）")]
	public NAMLFGPIBPA m_SkillName = NAMLFGPIBPA.None;

	[NonSerialized]
	public bool IsUsed;

	private bool CKIJJBECLLK;

	private bool JPLMEPBBNHM;

	public bool IsIk;

	[Range(0f, 1f)]
	public int IkWeight = 1;

	public bool IKIgnoreAnimTrigger;

	public CJCAPLFODIM AnimDirType;

	public bool isAnimation;

	public bool IsIkEffectBodyPartCaster;

	public List<BodyPartAnimDirType> BodyPartAnimDirTypes;

	[Tooltip("播放期间启用人形根节点 KeyAimIK 上对应 Key 的瞄准逻辑。")]
	[Header("按 Key 启用的IK")]
	public List<string> KeyAimIKKeys = new List<string>();

	private bool NIFPDDPDMND;

	private Dictionary<DNLAPFKPNEI, AHOBGNHAEDL> FKANBIAONHG = new Dictionary<DNLAPFKPNEI, AHOBGNHAEDL>();

	private HashSet<DNLAPFKPNEI> BGLJHMFGLMN = new HashSet<DNLAPFKPNEI>();

	[CompilerGenerated]
	private GDEKFHEBPLB MCFLJOKHEDF__BackingField;

	private PDGBPOHCJPD NGEDCCGCABI;

	private PlayableDirector EOAJPFMPHOC;

	[CompilerGenerated]
	private TimelineAsset EGJIKFPMJBG__BackingField;

	[CompilerGenerated]
	private bool OFGEKBIGDBJ__BackingField;

	[CompilerGenerated]
	private bool OHPFELMNJKC__BackingField;

	private List<NIAEJFHAPLL> CIFDHCGPOJA = new List<NIAEJFHAPLL>();

	private TimelineClip NNLENMELOGI;

	private DLEGEPACLKF BLEGJLJIPFH;

	public bool GCKEKIHDCJN => CKIJJBECLLK;

	public bool IIIIEDEGGIB => JPLMEPBBNHM;

	public GDEKFHEBPLB HMCIPCHCCCH
	{
		[CompilerGenerated]
		get
		{
			return MCFLJOKHEDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCFLJOKHEDF__BackingField = value;
		}
	}

	public PDGBPOHCJPD ABEJGPBLGOF => NGEDCCGCABI;

	public GameObject MEEDMDMIPFM
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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

	public PlayableDirector EPMGGJIIBHF
	{
		get
		{
			if (EOAJPFMPHOC == null && gameObject != null)
			{
				EOAJPFMPHOC = gameObject.GetComponent<PlayableDirector>();
			}
			return EOAJPFMPHOC;
		}
	}

	public TimelineAsset KPOLCAJCBNO
	{
		[CompilerGenerated]
		get
		{
			return EGJIKFPMJBG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EGJIKFPMJBG__BackingField = value;
		}
	}

	public bool OKMOBPNFAMA
	{
		[CompilerGenerated]
		get
		{
			return OFGEKBIGDBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OFGEKBIGDBJ__BackingField = value;
		}
	}

	public bool NPMIOJPAAME
	{
		[CompilerGenerated]
		get
		{
			return OHPFELMNJKC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OHPFELMNJKC__BackingField = value;
		}
	}

	public IReadOnlyCollection<NIAEJFHAPLL> MBNAMDEHCGB => CIFDHCGPOJA;

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
		}
		_ = 6;
		/*Error near IL_0003: Not a type handle*/;
	}

	private string MGJHMHJCICJ(string EKKHGACDHMG, string CHLOOJCBMLD)
	{
		return "frame-" + DebugCenter.OAADOPOCHOI() + " [SkillTimeline] [" + DebugCenter.MGLFOJFLOKG(gameObject.GetHashCode()) + "] <color=#FF5B0F>" + EKKHGACDHMG + "</color> " + CHLOOJCBMLD;
	}

	private void AKACFDCEELM(PlayableDirector DGHDEHALJAN)
	{
		if (!DGHDEHALJAN.Equals(EPMGGJIIBHF))
		{
			return;
		}
		foreach (NIAEJFHAPLL item in MBNAMDEHCGB)
		{
			item.EJDAONADHHJ(EPMGGJIIBHF.duration + 1.401298464324817E-45, Time.deltaTime);
		}
		EBEAKHAAHBM();
		CMNMODFONNA();
		CKIJJBECLLK = false;
		GMDDNIKMNKG();
		JPLMEPBBNHM = false;
		if (NGEDCCGCABI != null)
		{
			NGEDCCGCABI.GMCLLBHDDGA(HMCIPCHCCCH);
		}
		IsUsed = false;
		EPMGGJIIBHF.stopped -= AKACFDCEELM;
	}

	public void PADJHECFOCO()
	{
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
		ABEJGPBLGOF.FAGHHFMMNLH(this);
		EPMGGJIIBHF.Play();
		IPOCNMEIHGO();
		if (!CKIJJBECLLK)
		{
			CKIJJBECLLK = true;
			IsUsed = true;
			FHMCLHLLLPP();
			ABEJGPBLGOF.PBABPKDMMDF(this);
			GHLDLAKOIMI();
		}
	}

	private void GMDDNIKMNKG()
	{
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
		if (NPMIOJPAAME)
		{
			return;
		}
		foreach (NIAEJFHAPLL item in MBNAMDEHCGB)
		{
			item.CBBMKKMGCCE();
		}
	}

	private void FDBMMEJNNMF(string IHIJNGMLPPK)
	{
		Debug.LogError(IHIJNGMLPPK, gameObject);
	}

	private bool JKOIHKLKMPE(Type ELNHEKLHDIE, Type IEELGIJIDAL)
	{
		TrackBindingTypeAttribute trackBindingTypeAttribute = (TrackBindingTypeAttribute)Attribute.GetCustomAttribute(ELNHEKLHDIE, typeof(TrackBindingTypeAttribute));
		if (trackBindingTypeAttribute != null)
		{
			return trackBindingTypeAttribute.type == IEELGIJIDAL;
		}
		return false;
	}

	private void FAFADHPAMIO()
	{
		KPOLCAJCBNO = (TimelineAsset)EPMGGJIIBHF.playableAsset;
		if (KPOLCAJCBNO == null)
		{
			bool flag = KPOLCAJCBNO.Equals(null);
			Debug.LogError("技能Timeline " + gameObject.name + " 的PlayableDirector组件没有绑定TimelineAsset！\nDirector=" + ((EOAJPFMPHOC != null) ? EOAJPFMPHOC.GetInstanceID().ToString() : "null") + " " + $"\npoolStatus= isPlaying={CKIJJBECLLK} IsUsed={IsUsed} IsInitialized={JPLMEPBBNHM} ReadyToPlay={OKMOBPNFAMA}" + $"\n==null=true, Equals(null)={flag} (false=对象已被Unity卸载变成fake null, true=C#引用本身就是null)");
		}
		if (EPMGGJIIBHF.playOnAwake)
		{
			FDBMMEJNNMF("技能Timeline" + gameObject.name + "的PlayableDirector组件勾选了Play On Awake！请相关策划检查一下资源！");
			EPMGGJIIBHF.playOnAwake = false;
		}
		if (EPMGGJIIBHF.extrapolationMode != DirectorWrapMode.None)
		{
			FDBMMEJNNMF("技能Timeline" + gameObject.name + "的PlayableDirector组件Wrap Mode 没有选择 None! 请负相关策划检查一下资源！");
			EPMGGJIIBHF.extrapolationMode = DirectorWrapMode.None;
		}
		EPMGGJIIBHF.time = 0.0;
		PPCMMMBJDKO();
		EPMGGJIIBHF.stopped += AKACFDCEELM;
	}

	private string MGJHMHJCICJ(string EKKHGACDHMG)
	{
		return "frame-" + DebugCenter.OAADOPOCHOI() + " [SkillTimeline] [" + DebugCenter.MGLFOJFLOKG(gameObject.GetHashCode()) + "] <color=#FF5B0F>" + EKKHGACDHMG + "</color>";
	}

	private void FHMCLHLLLPP()
	{
		if (KeyAimIKKeys == null || KeyAimIKKeys.Count == 0 || HMCIPCHCCCH?.HDNOFLPMLOE?.JILALONNJLE == null)
		{
			return;
		}
		FOLIEOFGDCF fOLIEOFGDCF = DynamicSkillEffectRoute.KLAPECIODPM(HMCIPCHCCCH) ?? HMCIPCHCCCH.HDNOFLPMLOE;
		GameObject gameObject = fOLIEOFGDCF.JILALONNJLE.JLJJLHALGAD as GameObject;
		if (gameObject == null)
		{
			return;
		}
		KeyAimIK component = gameObject.GetComponent<KeyAimIK>();
		if (component == null)
		{
			Debug.LogWarning("技能 Timeline " + base.gameObject.name + " 配置了 KeyAimIK Key，但施法者模型 " + gameObject.name + " 根节点未挂载 KeyAimIK。", gameObject);
			return;
		}
		BLEGJLJIPFH = new DLEGEPACLKF(component);
		if (!BLEGJLJIPFH.AFFJPPPMDLD)
		{
			Debug.LogWarning("技能 Timeline " + base.gameObject.name + " 配置的施法者模型 " + gameObject.name + " 没有有效的 KeyAimIK 配置。", gameObject);
			BLEGJLJIPFH = null;
		}
		else
		{
			BLEGJLJIPFH.KKGEHCPMFDC = fOLIEOFGDCF.JILALONNJLE.ACPDBHOHOEF?.KKGEHCPMFDC;
			BLEGJLJIPFH.NDHKCCPGIJI(fOLIEOFGDCF.JILALONNJLE.ACPDBHOHOEF);
			BLEGJLJIPFH.NKLIHGKNFHD(KeyAimIKKeys);
		}
	}

	private void MGILJLEDEBO(INotification BOAMMIIAFCI)
	{
		try
		{
			if (BOAMMIIAFCI is DNLAPFKPNEI dNLAPFKPNEI)
			{
				if (FKANBIAONHG.TryGetValue(dNLAPFKPNEI, out var value))
				{
					BGLJHMFGLMN.Add(dNLAPFKPNEI);
					value.GIIBKAMBJND(this);
				}
				else
				{
					Debug.LogError($"检测到未注册接收器的通知类{BOAMMIIAFCI}!!");
				}
			}
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC("执行的动作错误");
			NKPCJIMOOLG.HCACLDKOOCC(ex.Message);
			NKPCJIMOOLG.HCACLDKOOCC(ex.StackTrace);
		}
	}

	private void GHLDLAKOIMI()
	{
		foreach (NIAEJFHAPLL item in MBNAMDEHCGB)
		{
			item.GMEIEHPGMKC();
		}
	}

	public void OHIAPNJLPOE(Action<PlayableDirector> EKKHGACDHMG)
	{
		EPMGGJIIBHF.stopped -= EKKHGACDHMG;
	}

	public void BLEBNDFADNC(NIAEJFHAPLL MEEEPLDGHBJ)
	{
		if (!CIFDHCGPOJA.Contains(MEEEPLDGHBJ))
		{
			CIFDHCGPOJA.Add(MEEEPLDGHBJ);
			NGEDCCGCABI?.FANEMAJKDGD(MEEEPLDGHBJ);
		}
	}

	public void HBIFOLLIDPO()
	{
		NIFPDDPDMND = true;
		if (NNLENMELOGI != null)
		{
			TimerRootPlayableAssets timerRootPlayableAssets = (TimerRootPlayableAssets)NNLENMELOGI.asset;
			if (Application.isPlaying)
			{
				NNLENMELOGI.duration = (double)timerRootPlayableAssets.minDuration / KPOLCAJCBNO.editorSettings.frameRate;
			}
		}
	}

	private void EBEAKHAAHBM()
	{
		foreach (KeyValuePair<DNLAPFKPNEI, AHOBGNHAEDL> item in FKANBIAONHG)
		{
			if (!BGLJHMFGLMN.Contains(item.Key) && !(item.Key as Marker == null))
			{
				MGILJLEDEBO(item.Key);
			}
		}
	}

	public static void DPBACHHFKKE(GameObject HKPFCJPBJHF, GameObject IOJPEFJHEJM)
	{
		ADONOKEGLCA[] componentsInChildren = HKPFCJPBJHF.GetComponentsInChildren<ADONOKEGLCA>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GDIBHDCKNEP(IOJPEFJHEJM);
		}
	}

	private void OnDestroy()
	{
		CMNMODFONNA();
		if (MBNAMDEHCGB.Count <= 0)
		{
			return;
		}
		foreach (NIAEJFHAPLL item in new List<NIAEJFHAPLL>(MBNAMDEHCGB))
		{
			item.OONPKLNIDAK();
		}
	}

	private void LateUpdate()
	{
		if (!CKIJJBECLLK || EPMGGJIIBHF == null || EPMGGJIIBHF.state != PlayState.Playing)
		{
			return;
		}
		if (NIFPDDPDMND)
		{
			NIFPDDPDMND = false;
			if (EPMGGJIIBHF != null && EPMGGJIIBHF.playableAsset is TimelineAsset { durationMode: TimelineAsset.DurationMode.BasedOnClips })
			{
				EPMGGJIIBHF.playableGraph.GetRootPlayable(0).SetDuration(EPMGGJIIBHF.duration);
				NNLENMELOGI.duration = EPMGGJIIBHF.duration;
			}
		}
		if (NPMIOJPAAME || !CKIJJBECLLK || !OKMOBPNFAMA)
		{
			return;
		}
		foreach (NIAEJFHAPLL item in MBNAMDEHCGB)
		{
			item.EJDAONADHHJ(EPMGGJIIBHF.time, Time.deltaTime);
		}
		NGEDCCGCABI.LKOLLIOIEBI(EPMGGJIIBHF.time, HMCIPCHCCCH);
	}

	private void PPCMMMBJDKO()
	{
		if (KPOLCAJCBNO == null)
		{
			return;
		}
		Animator componentInParent = transform.GetComponentInParent<Animator>();
		if (FKANBIAONHG.Count > 0)
		{
			Debug.LogError($"检测到未清理的SkillTimelineBehavior{gameObject}", gameObject);
			FKANBIAONHG.Clear();
		}
		if (BGLJHMFGLMN.Count > 0)
		{
			BGLJHMFGLMN.Clear();
		}
		foreach (PlayableBinding output in KPOLCAJCBNO.outputs)
		{
			UnityEngine.Object sourceObject = output.sourceObject;
			if ((object)sourceObject == null)
			{
				goto IL_00db;
			}
			if (!(sourceObject is AnimationTrack))
			{
				if (!(sourceObject is ModelMaterialTrack))
				{
					goto IL_00db;
				}
				EPMGGJIIBHF.SetGenericBinding(output.sourceObject, componentInParent.gameObject);
			}
			else
			{
				EPMGGJIIBHF.SetGenericBinding(output.sourceObject, componentInParent);
			}
			goto IL_0125;
			IL_00db:
			if (output.sourceObject != null && output.sourceObject is TrackAsset && JKOIHKLKMPE(output.sourceObject.GetType(), GetType()))
			{
				EPMGGJIIBHF.SetGenericBinding(output.sourceObject, this);
			}
			goto IL_0125;
			IL_0125:
			if (!(output.sourceObject is TrackAsset trackAsset))
			{
				continue;
			}
			foreach (IMarker marker in trackAsset.GetMarkers())
			{
				if (marker is DNLAPFKPNEI dNLAPFKPNEI)
				{
					FKANBIAONHG.Add(dNLAPFKPNEI, dNLAPFKPNEI.ILMADLPMDFK(HMCIPCHCCCH));
				}
			}
		}
	}

	public void LDDIILOJEJF(GDEKFHEBPLB OODGHJHLMFL, bool HDEPELMNCBJ = false)
	{
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
		HMCIPCHCCCH = OODGHJHLMFL;
		NPMIOJPAAME = HDEPELMNCBJ;
		GameObject iOJPEFJHEJM = OODGHJHLMFL.HDNOFLPMLOE.JILALONNJLE.JLJJLHALGAD as GameObject;
		DPBACHHFKKE(gameObject, iOJPEFJHEJM);
		FAFADHPAMIO();
		OKMOBPNFAMA = true;
	}

	private void IPOCNMEIHGO()
	{
		foreach (NIAEJFHAPLL item in MBNAMDEHCGB)
		{
			item.ENMHGBMHIGA();
		}
	}

	public void MGKPHJIIBLO()
	{
		NNANHFAGKBI(0f);
		NADFENEGALA();
	}

	public void GCOIBHGFMOC()
	{
		CMNMODFONNA();
		foreach (NIAEJFHAPLL item in CIFDHCGPOJA)
		{
			item.GCOIBHGFMOC();
		}
		if (EPMGGJIIBHF != null)
		{
			EPMGGJIIBHF.stopped -= AKACFDCEELM;
			if (EPMGGJIIBHF.state == PlayState.Playing)
			{
				EPMGGJIIBHF.Stop();
			}
		}
		CIFDHCGPOJA.Clear();
		NGEDCCGCABI?.GCOIBHGFMOC();
		FKANBIAONHG.Clear();
		BGLJHMFGLMN.Clear();
		JPLMEPBBNHM = false;
		OKMOBPNFAMA = false;
		CKIJJBECLLK = false;
		HMCIPCHCCCH = null;
		NGEDCCGCABI = null;
		IsUsed = false;
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
		}
		_ = 6;
		/*Error near IL_0003: Not a type handle*/;
	}

	public void IOMMLPDDAGF(PDGBPOHCJPD HLMFEMPKOEP)
	{
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
		NGEDCCGCABI = HLMFEMPKOEP;
	}

	public void BLMAMHKMKFB(NIAEJFHAPLL MEEEPLDGHBJ)
	{
		if (CIFDHCGPOJA.Remove(MEEEPLDGHBJ))
		{
			NGEDCCGCABI?.FDHKFCHKKOP(MEEEPLDGHBJ);
		}
	}

	public void CKBFCBCLGHA(Action<PlayableDirector> EKKHGACDHMG)
	{
		EPMGGJIIBHF.stopped += EKKHGACDHMG;
	}

	private void CMNMODFONNA()
	{
		BLEGJLJIPFH?.LPBCOBKBDHC();
		BLEGJLJIPFH = null;
	}

	public void NADFENEGALA()
	{
		bool flag = false;
		foreach (KeyValuePair<DNLAPFKPNEI, AHOBGNHAEDL> item in FKANBIAONHG)
		{
			if (item.Key is CameraLoadMarker { time: 0.0 })
			{
				item.Value.GIIBKAMBJND(this);
				flag = true;
			}
		}
		if (!flag)
		{
			Debug.LogError($"{gameObject}相机轨道没有找到配置在第一帧的相机信号！");
		}
	}

	public void OPHEHCEIELM(TimelineClip LPGLJLFKGKP)
	{
		NNLENMELOGI = LPGLJLFKGKP;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		gameObject.SetActive(KGLHBNLBMMA);
	}

	public void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		MGILJLEDEBO(BOAMMIIAFCI);
	}

	public void NNANHFAGKBI(float LMPKNNDBFFF)
	{
		if (!CKIJJBECLLK || EPMGGJIIBHF == null)
		{
			return;
		}
		EPMGGJIIBHF.time = LMPKNNDBFFF;
		EPMGGJIIBHF.Evaluate();
		foreach (NIAEJFHAPLL item in MBNAMDEHCGB)
		{
			item.EJDAONADHHJ(EPMGGJIIBHF.time, 0f);
		}
	}
}
