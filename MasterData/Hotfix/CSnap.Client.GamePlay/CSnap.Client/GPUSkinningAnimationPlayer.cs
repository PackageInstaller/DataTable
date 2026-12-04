using System;
using System.Collections.Generic;
using Animancer;
using GPUSkinning;
using UnityEngine;

namespace CSnap.Client;

public class GPUSkinningAnimationPlayer : MonoBehaviour
{
	[SerializeField]
	public GPUSkinningInstance[] m_SkinInstances;

	private Dictionary<string, GPUSkinningAnimClip> m_ClipDictCache;

	public const float DefaultFadeTime = 0f;

	[SerializeField]
	private float TotalFadeTime = 0.25f;

	[SerializeField]
	private float HasFadeTime;

	[SerializeField]
	private bool NeedFade;

	[SerializeField]
	private bool IsPause;

	[Header("当前播放数据")]
	[SerializeField]
	public GPUAniPlayState m_CurPlayState = new GPUAniPlayState();

	[Header("上个播放数据")]
	[SerializeField]
	public GPUAniPlayState m_FrontPlayState = new GPUAniPlayState();

	[SerializeField]
	private float animationSpeed = 1f;

	public string animationName;

	private bool m_IsForceRenderOff;

	public Vector2 MixerParam
	{
		get
		{
			return m_CurPlayState.MixerParam;
		}
		set
		{
			m_CurPlayState.MixerParam = value;
		}
	}

	public float LinearParam
	{
		get
		{
			return m_CurPlayState.LinearParam;
		}
		set
		{
			m_CurPlayState.LinearParam = value;
		}
	}

	public Action OnEnd
	{
		set
		{
			if (m_CurPlayState != null)
			{
				m_CurPlayState.OnEnd = value;
			}
		}
	}

	public void PauseAnim()
	{
		IsPause = true;
	}

	public void ResumeAnim()
	{
		IsPause = false;
	}

	public void SetAnimSpeed(float speed)
	{
		animationSpeed = speed;
		GPUSkinningInstance[] skinInstances = m_SkinInstances;
		foreach (GPUSkinningInstance gPUSkinningInstance in skinInstances)
		{
			if (gPUSkinningInstance != null)
			{
				gPUSkinningInstance.animationSpeed = speed;
			}
		}
	}

	public bool Play(string animName, float animSpeed = 1f, float fadeTime = 0f)
	{
		return _Play(fadeTime, animSpeed, animName, null, null, null, null);
	}

	public bool Play(LinearMixerTransition trans, float animSpeed = 1f, float fadeTime = 0f)
	{
		return _Play(fadeTime, animSpeed, null, null, null, null, trans);
	}

	public bool Play(AnimationClip clip, float animSpeed = 1f, float fadeTime = 0f)
	{
		return _Play(fadeTime, animSpeed, null, clip, null, null, null);
	}

	public bool Play(MotionTransition state, float animSpeed = 1f, float fadeTime = 0f)
	{
		return _Play(fadeTime, animSpeed, null, null, state, null, null);
	}

	public bool Play(MixerTransition2D state, float animSpeed = 1f, float fadeTime = 0f)
	{
		return _Play(fadeTime, animSpeed, null, null, null, state, null);
	}

	public bool IsPlay(MotionTransition transition)
	{
		if (m_CurPlayState != null)
		{
			return m_CurPlayState.MotionTransition == transition;
		}
		return false;
	}

	public bool IsPlay(MixerTransition2D transition)
	{
		if (m_CurPlayState != null)
		{
			return m_CurPlayState.MixerTransition == transition;
		}
		return false;
	}

	public bool IsPlay(LinearMixerTransition transition)
	{
		if (m_CurPlayState != null)
		{
			return m_CurPlayState.LinearMixerTransition == transition;
		}
		return false;
	}

	public bool IsPlayingAndNotEnding(AnimationClip clip)
	{
		if (clip == null)
		{
			return false;
		}
		if (m_CurPlayState != null && m_CurPlayState.AnimationClip == clip && m_CurPlayState.IsPlaying)
		{
			return !m_CurPlayState.HasPlayOnce;
		}
		return false;
	}

	public bool IsPlayingAndNotEnding(MotionTransition transition)
	{
		if (transition == null)
		{
			return false;
		}
		if (m_CurPlayState != null && m_CurPlayState.MotionTransition == transition && m_CurPlayState.IsPlaying)
		{
			return !m_CurPlayState.HasPlayOnce;
		}
		return false;
	}

	public bool IsPlayDone(MotionTransition transition)
	{
		if (transition == null)
		{
			return true;
		}
		if (m_CurPlayState != null && m_CurPlayState.MotionTransition == transition)
		{
			return m_CurPlayState.HasPlayOnce;
		}
		return false;
	}

	public bool IsPlayDone(AnimationClip clip)
	{
		if (clip == null)
		{
			return true;
		}
		if (m_CurPlayState != null && m_CurPlayState.AnimationClip == clip)
		{
			return m_CurPlayState.HasPlayOnce;
		}
		return false;
	}

	private bool FreshGPUAnimClipData()
	{
		return m_CurPlayState.CurAnimClip != null;
	}

	private bool StartPlay()
	{
		if (!FreshGPUAnimClipData())
		{
			return false;
		}
		GPUSkinningInstance[] skinInstances = m_SkinInstances;
		foreach (GPUSkinningInstance obj in skinInstances)
		{
			obj.animationBone = obj.animData.totalBoneNum;
			obj.animationTimer = 0f;
			obj.animationSpeed = animationSpeed;
			obj.animationDuration = m_CurPlayState.CurAnimClip.GetDuration();
		}
		Play();
		return true;
	}

	private void Start()
	{
		if (m_SkinInstances == null || m_SkinInstances.Length == 0)
		{
			m_SkinInstances = GetComponentsInChildren<GPUSkinningInstance>(includeInactive: true);
		}
		if (m_SkinInstances != null && m_SkinInstances.Length != 0 && m_SkinInstances[0].animData != null)
		{
			m_SkinInstances[0].animData.EnsureClipIdIndex();
		}
		m_CurPlayState?.Reset();
		m_FrontPlayState?.Reset();
	}

	private void Update()
	{
		if (!IsPause && m_CurPlayState != null && m_CurPlayState.CurAnimClip != null && m_CurPlayState.IsPlaying)
		{
			if (!m_IsForceRenderOff)
			{
				m_CurPlayState.UpdateAnimationClip();
			}
			UpdateAnimation(Time.deltaTime);
		}
	}

	public static int CalculateCurrentFrame(int startFrame, int endFrame, int curFrame, float frameRate, float time, bool loop)
	{
		curFrame = Mathf.Clamp(curFrame, startFrame, endFrame);
		if (frameRate <= 0f)
		{
			return curFrame;
		}
		int num = endFrame - startFrame + 1;
		int num2 = Mathf.FloorToInt(time * frameRate);
		if (!loop)
		{
			return Mathf.Min(curFrame + num2, endFrame);
		}
		int num3 = endFrame - curFrame + 1;
		_ = num2 / num;
		int num4 = num2 % num;
		if (num4 < num3)
		{
			return curFrame + num4;
		}
		return startFrame + (num4 - num3) % num;
	}

	public bool _Play(float fadeOutTime, float animationSpeed, string animName, AnimationClip clip, MotionTransition trans, MixerTransition2D mixerTransition2D, LinearMixerTransition linearMixerTransition)
	{
		this.animationSpeed = animationSpeed;
		if (fadeOutTime > 0f && (!NeedFade || !(HasFadeTime / TotalFadeTime < 0.2f)))
		{
			m_FrontPlayState.CopyFrom(m_CurPlayState);
		}
		NeedFade = fadeOutTime > 0f && m_FrontPlayState.CurAnimClip != null;
		TotalFadeTime = fadeOutTime;
		HasFadeTime = 0f;
		m_CurPlayState.Player = this;
		m_CurPlayState.SetPlayData(animName, clip, trans, mixerTransition2D, linearMixerTransition);
		return StartPlay();
	}

	private void UpdateAnimation(float deltaTime)
	{
		deltaTime *= animationSpeed;
		m_CurPlayState.TickAnim(deltaTime, m_IsForceRenderOff);
		if (m_IsForceRenderOff)
		{
			if (NeedFade && m_FrontPlayState.CurAnimClip != null && HasFadeTime < TotalFadeTime)
			{
				HasFadeTime = TotalFadeTime;
			}
			return;
		}
		int value;
		int num;
		float num2;
		if (m_CurPlayState.IsPlayMixer)
		{
			value = m_CurPlayState.mixerLeft.startFrame + m_CurPlayState.CurDeltaFrame;
			num = m_CurPlayState.mixerRight.startFrame + m_CurPlayState.CurDeltaFrame;
			num2 = m_CurPlayState.mixerPercent;
		}
		else if (NeedFade && m_FrontPlayState.CurAnimClip != null && HasFadeTime < TotalFadeTime)
		{
			m_FrontPlayState.TickAnim(deltaTime, m_IsForceRenderOff);
			value = m_FrontPlayState.CurAnimClip.startFrame + m_FrontPlayState.CurDeltaFrame;
			num = m_CurPlayState.CurAnimClip.startFrame + m_CurPlayState.CurDeltaFrame;
			num2 = HasFadeTime / TotalFadeTime;
			HasFadeTime += deltaTime;
		}
		else
		{
			value = m_CurPlayState.CurAnimClip.startFrame + m_CurPlayState.CurDeltaFrame;
			num = m_CurPlayState.CurAnimClip.startFrame + m_CurPlayState.CurDeltaFrame + 1;
			num2 = m_CurPlayState.SelfBlendProcess;
			if (num > m_CurPlayState.CurAnimClip.endFrame)
			{
				num = m_CurPlayState.CurAnimClip.endFrame;
				num2 = 0f;
			}
		}
		int maxFrameIndex = GetMaxFrameIndex();
		value = Mathf.Clamp(value, 0, maxFrameIndex);
		num = Mathf.Clamp(num, 0, maxFrameIndex);
		if (float.IsNaN(num2) || float.IsInfinity(num2))
		{
			num2 = 0f;
		}
		num2 = Mathf.Clamp01(num2);
		GPUSkinningInstance[] skinInstances = m_SkinInstances;
		foreach (GPUSkinningInstance obj in skinInstances)
		{
			obj.animationCurrentFrame = value;
			obj.animationNextFrame = num;
			obj.animationBlendProcess = num2;
		}
	}

	public GPUSkinningAnimClip FindAnimClip(string animName)
	{
		if (string.IsNullOrEmpty(animName))
		{
			return null;
		}
		if (m_ClipDictCache == null && m_SkinInstances != null && m_SkinInstances.Length != 0 && m_SkinInstances[0].animData != null)
		{
			m_ClipDictCache = m_SkinInstances[0].animData.GetAnimationClipsDict();
		}
		if (m_ClipDictCache != null && m_ClipDictCache.TryGetValue(animName, out var value))
		{
			return value;
		}
		Debug.LogError("找不到动画:" + animName + " 请检查你的动画导出！！！！");
		return null;
	}

	public GPUSkinningAnimClip GetClipByNameCached(string animName)
	{
		if (string.IsNullOrEmpty(animName))
		{
			return null;
		}
		GPUSkinningAnimData gPUSkinningAnimData = ((m_SkinInstances != null && m_SkinInstances.Length != 0) ? m_SkinInstances[0].animData : null);
		if (gPUSkinningAnimData != null)
		{
			return GPUSkinningAnimDataExtensions.GetClipByNameCached(gPUSkinningAnimData, animName);
		}
		return null;
	}

	public int GetMaxFrameIndex()
	{
		if (m_SkinInstances != null && m_SkinInstances.Length != 0 && m_SkinInstances[0].animData != null)
		{
			return m_SkinInstances[0].animData.totalFrame - 1;
		}
		return 0;
	}

	public void Play()
	{
		if (m_CurPlayState != null && m_CurPlayState.CurAnimClip != null)
		{
			m_CurPlayState.IsPlaying = true;
			m_CurPlayState.HasPlayTime = 0f;
			m_CurPlayState.HasPlayOnce = false;
		}
	}

	public void Pause()
	{
		if (m_CurPlayState != null && m_CurPlayState.CurAnimClip != null)
		{
			m_CurPlayState.IsPlaying = false;
		}
	}

	public void Stop()
	{
		if (m_CurPlayState != null && m_CurPlayState.CurAnimClip != null)
		{
			m_CurPlayState.IsPlaying = false;
		}
	}

	public void SetForceRenderOff(bool forceRenderOff)
	{
		if (!GameEntryIni.ENABLE_CPURASTER)
		{
			forceRenderOff = false;
		}
		m_IsForceRenderOff = forceRenderOff;
		GPUSkinningInstance[] skinInstances = m_SkinInstances;
		for (int i = 0; i < skinInstances.Length; i++)
		{
			skinInstances[i].isForceOffRender = forceRenderOff;
		}
	}
}
