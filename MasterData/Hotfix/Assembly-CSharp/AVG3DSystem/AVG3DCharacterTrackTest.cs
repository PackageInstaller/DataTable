using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Cinemachine;
using CommonFrameWork;
using LogEngine;
using Sirenix.OdinInspector;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace AVG3DSystem;

public class AVG3DCharacterTrackTest : MonoBehaviour
{
	public enum OEPFNMMKCNG
	{
		Idle,
		Walk,
		Run
	}

	public double ANIM_EASE_DURATION = 0.3;

	private PlayableDirector KIEOECCOKFL;

	private TimelineAsset AIMBDGNNAEE;

	public AVG3DTrackCommand_Test TrackCommand = new AVG3DTrackCommand_Test();

	private Transform IABBAMELMLF;

	private HashSet<uint> GALEMGBKKHK = new HashSet<uint>();

	private CinemachineDollyCart FLFPOPIJBOK;

	private CinemachineDollyCart FNHCIAKJILA;

	private Transform LJNBAKCNEFK;

	public CinemachineSmoothPath SmoothPath;

	public float Speed;

	public OEPFNMMKCNG CurrMotionType;

	public string IdleAnimStrTemplate = "Control_{0}_Idle_0_Loop";

	public string WalkAnimStrTemplate = "Control_{0}_Walk_0_Loop";

	public string RunAnimStrTemplate = "Control_{0}_Run_0_Loop";

	private void Awake()
	{
		LJNBAKCNEFK = transform.Find("CharacterRoot/1052/ClukaySSR01");
		FNHCIAKJILA = LJNBAKCNEFK.GGIKAPJFCNL<CinemachineDollyCart>();
		LJNBAKCNEFK.GetComponent<Animator>().applyRootMotion = false;
		CurrMotionType = OEPFNMMKCNG.Idle;
		PGJBOENIBGH();
	}

	public void HJJMEDHAFDJ()
	{
		if (!(SmoothPath == null))
		{
			FNHCIAKJILA.m_Path = SmoothPath;
			FNHCIAKJILA.m_PositionUnits = CinemachinePathBase.PositionUnits.PathUnits;
			FNHCIAKJILA.m_Speed = Speed;
		}
	}

	public void NIEPBAHFJHB()
	{
		FNHCIAKJILA.m_Position = 0f;
	}

	private void PGJBOENIBGH()
	{
		PlayableDirector playableDirector = MNKDOOOLHHN();
		TimelineAsset timelineAsset = GFMCPNAHOGF();
		if (playableDirector.playableAsset != timelineAsset)
		{
			playableDirector.playableAsset = timelineAsset;
		}
		AnimationTrack animationTrack = AOOKMJJJGIP(timelineAsset);
		playableDirector.SetGenericBinding(animationTrack, LJNBAKCNEFK.GetComponent<Animator>());
		double num = DHGAGNDFNNM(playableDirector);
		TimelineClip timelineClip = null;
		List<TimelineClip> list = new List<TimelineClip>();
		double easeInDuration = ANIM_EASE_DURATION;
		foreach (TimelineClip clip in animationTrack.GetClips())
		{
			if (clip.start >= num || clip.end <= num)
			{
				list.Add(clip);
				continue;
			}
			if (timelineClip != null)
			{
				list.Add(timelineClip);
			}
			timelineClip = clip;
			clip.blendInCurveMode = TimelineClip.BlendCurveMode.Auto;
			clip.blendOutCurveMode = TimelineClip.BlendCurveMode.Auto;
			clip.easeInDuration = 0.0;
			double aNIM_EASE_DURATION = ANIM_EASE_DURATION;
			clip.duration = num - clip.start + aNIM_EASE_DURATION;
			if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
			{
				animationPlayableAsset.loop = AnimationPlayableAsset.LoopMode.On;
			}
			clip.easeOutDuration = aNIM_EASE_DURATION;
			easeInDuration = aNIM_EASE_DURATION;
		}
		foreach (TimelineClip item in list)
		{
			animationTrack.DeleteClip(item);
		}
		int num2 = animationTrack.GetClips().Count();
		AnimationClip animationClip = JHIEAKIIOJG(CurrMotionType);
		TimelineClip timelineClip2 = animationTrack.CreateClip(animationClip);
		timelineClip2.start = num;
		timelineClip2.blendInCurveMode = TimelineClip.BlendCurveMode.Auto;
		timelineClip2.blendOutCurveMode = TimelineClip.BlendCurveMode.Auto;
		timelineClip2.duration = animationClip.length;
		if (num2 > 0)
		{
			timelineClip2.easeInDuration = easeInDuration;
		}
		timelineAsset.durationMode = TimelineAsset.DurationMode.FixedLength;
		timelineAsset.fixedDuration = timelineClip2.start + timelineClip2.duration;
		playableDirector.RebuildGraph();
		playableDirector.RebindPlayableGraphOutputs();
		playableDirector.time = num;
		playableDirector.Evaluate();
		playableDirector.Play();
	}

	private AnimationTrack AOOKMJJJGIP(TimelineAsset FMDMOPMBGMK)
	{
		string text = HDMICNGGGAF(JNICACFKOOD: true);
		string text2 = "AnimTrack_" + text;
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			if (rootTrack is AnimationTrack && rootTrack.name == text2)
			{
				return rootTrack as AnimationTrack;
			}
		}
		return FMDMOPMBGMK.CreateTrack<AnimationTrack>(null, text2);
	}

	private void EAKPAKNCJED()
	{
		if (Input.GetKeyDown(KeyCode.Keypad0))
		{
			CurrMotionType = OEPFNMMKCNG.Idle;
			PGJBOENIBGH();
		}
		else if (Input.GetKeyDown(KeyCode.Keypad1))
		{
			CurrMotionType = OEPFNMMKCNG.Walk;
			PGJBOENIBGH();
		}
		else if (Input.GetKeyDown(KeyCode.Keypad2))
		{
			CurrMotionType = OEPFNMMKCNG.Run;
			PGJBOENIBGH();
		}
	}

	private void Update()
	{
		EAKPAKNCJED();
		IFFJOGPFILK();
	}

	private AnimationClip JHIEAKIIOJG(OEPFNMMKCNG ECEODBMFNKM)
	{
		string text = HDMICNGGGAF(JNICACFKOOD: true);
		string text2 = HDMICNGGGAF(JNICACFKOOD: false);
		string format = "";
		switch (ECEODBMFNKM)
		{
		case OEPFNMMKCNG.Idle:
			format = IdleAnimStrTemplate;
			break;
		case OEPFNMMKCNG.Walk:
			format = WalkAnimStrTemplate;
			break;
		case OEPFNMMKCNG.Run:
			format = RunAnimStrTemplate;
			break;
		}
		string text3 = string.Format(format, text2);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + text2 + "Control/" + text3 + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	private CinemachineSmoothPath NFKGJMKEKJB(string JANFKIIFBHG)
	{
		if (IABBAMELMLF == null)
		{
			IABBAMELMLF = base.transform.Find("TrackRoot");
		}
		Transform transform = IABBAMELMLF.Find(JANFKIIFBHG);
		if (!(transform == null))
		{
			return transform.GetComponent<CinemachineSmoothPath>();
		}
		return null;
	}

	private PlayableDirector MNKDOOOLHHN()
	{
		if (KIEOECCOKFL != null)
		{
			return KIEOECCOKFL;
		}
		string text = HDMICNGGGAF(JNICACFKOOD: true);
		PlayableDirector[] componentsInChildren = transform.GetComponentsInChildren<PlayableDirector>();
		foreach (PlayableDirector playableDirector in componentsInChildren)
		{
			if (playableDirector.name.Equals("AVG3DTL_" + text))
			{
				KIEOECCOKFL = playableDirector;
				KIEOECCOKFL.stopped += CGGAFMOJILN;
				return KIEOECCOKFL;
			}
		}
		return null;
	}

	private CinemachineDollyCart DCHJAEGEPMP(GameObject DHDMIDDLJAO)
	{
		if (DHDMIDDLJAO == null)
		{
			LoggerHelper.Error("[AVG3D] 角色模型为空，获取 Dolly Cart 失败");
			return null;
		}
		return DHDMIDDLJAO.transform.GGIKAPJFCNL<CinemachineDollyCart>();
	}

	private void CBMLAPAMOCF()
	{
		if (Application.isPlaying)
		{
			PGJBOENIBGH();
		}
	}

	private string HDMICNGGGAF(bool JNICACFKOOD)
	{
		if (LJNBAKCNEFK == null)
		{
			return string.Empty;
		}
		string text = LJNBAKCNEFK.name;
		text = text.Replace("(Clone)", "");
		text = text.Replace("(clone)", "");
		if (JNICACFKOOD)
		{
			string pattern = "(^.*?)(SSR|SR|R|Dorm)\\d*$";
			Match match = Regex.Match(text, pattern);
			if (match.Success)
			{
				return match.Groups.get_Item(1).Value;
			}
		}
		return text;
	}

	public static ValueDropdownList<OEPFNMMKCNG> NIHHHINBOJO()
	{
		ValueDropdownList<OEPFNMMKCNG> valueDropdownList = new ValueDropdownList<OEPFNMMKCNG>();
		foreach (OEPFNMMKCNG value in Enum.GetValues(typeof(OEPFNMMKCNG)))
		{
			valueDropdownList.Add(value);
		}
		return valueDropdownList;
	}

	public void FCILEFBPEHB()
	{
		if (Application.isPlaying)
		{
			CinemachineSmoothPath cinemachineSmoothPath = NFKGJMKEKJB(TrackCommand.TrackName);
			if (cinemachineSmoothPath == null)
			{
				LoggerHelper.Error("[AVG3D] 没有找到对应轨道: Track Name[" + TrackCommand.TrackName + "]");
				return;
			}
			FLFPOPIJBOK = DCHJAEGEPMP(LJNBAKCNEFK?.parent?.gameObject);
			FLFPOPIJBOK.m_Speed = 0f;
			GALEMGBKKHK.Clear();
			FLFPOPIJBOK.m_PositionUnits = CinemachinePathBase.PositionUnits.PathUnits;
			FLFPOPIJBOK.m_Path = cinemachineSmoothPath;
			FLFPOPIJBOK.m_Position = 0f;
			FLFPOPIJBOK.m_Speed = (cinemachineSmoothPath.MaxPos - cinemachineSmoothPath.MinPos) / TrackCommand.Duration;
		}
	}

	private void ACGLHBOGBDO()
	{
		if (LJNBAKCNEFK != null)
		{
			CinemachineDollyCart componentInChildren = LJNBAKCNEFK.parent.GetComponentInChildren<CinemachineDollyCart>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
				UnityEngine.Object.Destroy(componentInChildren);
			}
		}
	}

	private TimelineAsset GFMCPNAHOGF()
	{
		if (AIMBDGNNAEE != null)
		{
			return AIMBDGNNAEE;
		}
		string text = HDMICNGGGAF(JNICACFKOOD: true);
		TimelineAsset timelineAsset = ScriptableObject.CreateInstance<TimelineAsset>();
		timelineAsset.name = "TimelineAsset_" + text;
		AIMBDGNNAEE = timelineAsset;
		return AIMBDGNNAEE;
	}

	private double DHGAGNDFNNM(PlayableDirector NODBMGAFADJ)
	{
		return NODBMGAFADJ?.time ?? 0.0;
	}

	private void IFFJOGPFILK()
	{
		if (FLFPOPIJBOK == null)
		{
			return;
		}
		uint num = (uint)math.floor(FLFPOPIJBOK.m_Position);
		if (GALEMGBKKHK.Add(num))
		{
			AVG3DTrackPoint_Test aVG3DTrackPoint_Test = TrackCommand.FIDHMFBNEDN(num);
			if (aVG3DTrackPoint_Test != null)
			{
				CurrMotionType = aVG3DTrackPoint_Test.MotionAnim;
				PGJBOENIBGH();
			}
		}
	}

	private void CGGAFMOJILN(PlayableDirector NODBMGAFADJ)
	{
		double time = 0.0;
		TimelineAsset fMDMOPMBGMK = GFMCPNAHOGF();
		AnimationTrack animationTrack = AOOKMJJJGIP(fMDMOPMBGMK);
		List<TimelineClip> list = new List<TimelineClip>();
		List<TimelineClip> list2 = animationTrack.GetClips().ToList();
		for (int i = 0; i < list2.Count; i++)
		{
			TimelineClip timelineClip = list2.get_Item(i);
			if (i >= list2.Count - 1)
			{
				time = timelineClip.start;
			}
			else
			{
				list.Add(timelineClip);
			}
			timelineClip.easeInDuration = 0.0;
			timelineClip.easeOutDuration = 0.0;
		}
		foreach (TimelineClip item in list)
		{
			animationTrack.DeleteClip(item);
		}
		NODBMGAFADJ.RebuildGraph();
		NODBMGAFADJ.RebindPlayableGraphOutputs();
		NODBMGAFADJ.time = time;
		NODBMGAFADJ.Play();
	}
}
