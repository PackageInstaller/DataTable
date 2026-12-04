using System;
using Animancer;
using GPUSkinning;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class GPUAniPlayState
{
	public int CurDeltaFrame;

	public float SelfBlendProcess;

	public float HasPlayTime;

	public bool IsPlaying;

	public bool HasPlayOnce;

	public GPUSkinningAnimClip mixerLeft;

	public GPUSkinningAnimClip mixerRight;

	public float mixerPercent;

	public GPUSkinningAnimationPlayer Player;

	public Action OnEnd;

	public bool IsMixer;

	public MixerTransition2D MixerTransition;

	public bool IsLinear;

	public LinearMixerTransition LinearMixerTransition;

	public bool IsMotion;

	public MotionTransition MotionTransition;

	public AnimationClip AnimationClip;

	public string TestAnimName;

	[Header("Mixer Settings")]
	public const float mixerSmoothTime = 0.05f;

	private Vector2 currentMixerParam;

	private Vector2 targetMixerParam;

	private Vector2 mixerParamVelocity;

	[Header("Mixer Settings")]
	public const float linearSmoothTime = 0.05f;

	private float currentLinearParam;

	private float targetLinearParam;

	private float LinearParamVelocity;

	private GPUSkinningAnimClip[] m_MixerClipsCache;

	private GPUSkinningAnimClip[] m_LinearClipsCache;

	private GPUSkinningAnimClip m_MotionClipCache;

	private GPUSkinningAnimClip m_AnimClipCache;

	private int[] m_MixerClipIds;

	private int[] m_LinearClipIds;

	private int m_MotionClipId = -1;

	private int m_AnimClipId = -1;

	public bool IsPlayMixer
	{
		get
		{
			if (!IsMixerTrans)
			{
				return IsLinearMixerTrans;
			}
			return true;
		}
	}

	public GPUSkinningAnimClip CurAnimClip
	{
		get
		{
			if (IsPlayMixer)
			{
				if (!(mixerPercent > 0.5f))
				{
					return mixerLeft;
				}
				return mixerRight;
			}
			return mixerRight;
		}
	}

	public Vector2 MixerParam
	{
		get
		{
			return currentMixerParam;
		}
		set
		{
			targetMixerParam = value;
		}
	}

	public float LinearParam
	{
		get
		{
			return currentLinearParam;
		}
		set
		{
			targetLinearParam = value;
		}
	}

	public bool MotionTrans => IsMotion;

	public bool IsMixerTrans => IsMixer;

	public bool IsLinearMixerTrans => IsLinear;

	public void CopyFrom(GPUAniPlayState copyFrom)
	{
		if (copyFrom != null)
		{
			CurDeltaFrame = copyFrom.CurDeltaFrame;
			SelfBlendProcess = copyFrom.SelfBlendProcess;
			HasPlayTime = copyFrom.HasPlayTime;
			IsPlaying = copyFrom.IsPlaying;
			HasPlayOnce = copyFrom.HasPlayOnce;
			mixerLeft = copyFrom.mixerLeft;
			mixerRight = copyFrom.mixerRight;
			mixerPercent = copyFrom.mixerPercent;
			Player = copyFrom.Player;
			OnEnd = null;
			IsMixer = copyFrom.IsMixer;
			MixerTransition = copyFrom.MixerTransition;
			IsLinear = copyFrom.IsLinear;
			LinearMixerTransition = copyFrom.LinearMixerTransition;
			IsMotion = copyFrom.IsMotion;
			MotionTransition = copyFrom.MotionTransition;
			AnimationClip = copyFrom.AnimationClip;
			currentMixerParam = copyFrom.currentMixerParam;
			targetMixerParam = copyFrom.targetMixerParam;
			mixerParamVelocity = copyFrom.mixerParamVelocity;
			currentLinearParam = copyFrom.currentLinearParam;
			targetLinearParam = copyFrom.targetLinearParam;
			LinearParamVelocity = copyFrom.LinearParamVelocity;
		}
	}

	public void Reset()
	{
		CurDeltaFrame = 0;
		SelfBlendProcess = 0f;
		HasPlayTime = 0f;
		IsPlaying = false;
		HasPlayOnce = false;
		mixerLeft = null;
		mixerRight = null;
		mixerPercent = 0f;
		OnEnd = null;
		IsMixer = false;
		MixerTransition = null;
		IsLinear = false;
		LinearMixerTransition = null;
		IsMotion = false;
		MotionTransition = null;
		AnimationClip = null;
		m_MotionClipCache = null;
		m_AnimClipCache = null;
		m_MotionClipId = -1;
		m_AnimClipId = -1;
		m_MixerClipsCache = null;
		m_LinearClipsCache = null;
		m_MixerClipIds = null;
		m_LinearClipIds = null;
	}

	public void SetMixerParamImmediate(Vector2 value)
	{
		targetMixerParam = value;
		currentMixerParam = value;
		MixerParam = value;
		mixerParamVelocity = Vector2.zero;
	}

	public void UpdateAnimationClip(bool isInit = false)
	{
		if (IsMixerTrans)
		{
			currentMixerParam = Vector2.SmoothDamp(currentMixerParam, targetMixerParam, ref mixerParamVelocity, 0.05f);
			(int, int, float) tuple = MixerTransition.CalculateWeights(currentMixerParam);
			if (m_MixerClipsCache == null || m_MixerClipsCache.Length != MixerTransition.Animations.Length)
			{
				GPUSkinningAnimData gPUSkinningAnimData = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
				m_MixerClipsCache = new GPUSkinningAnimClip[MixerTransition.Animations.Length];
				m_MixerClipIds = new int[MixerTransition.Animations.Length];
				if (gPUSkinningAnimData != null)
				{
					gPUSkinningAnimData.EnsureClipIdIndex();
				}
				for (int i = 0; i < MixerTransition.Animations.Length; i++)
				{
					string name = MixerTransition.Animations[i].name;
					if (gPUSkinningAnimData != null && GPUSkinningAnimDataExtensions.TryGetClipId(gPUSkinningAnimData, name, out var id))
					{
						m_MixerClipIds[i] = id;
						m_MixerClipsCache[i] = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData, id);
					}
				}
			}
			GPUSkinningAnimData gPUSkinningAnimData2 = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
			GPUSkinningAnimClip gPUSkinningAnimClip = null;
			GPUSkinningAnimClip gPUSkinningAnimClip2 = null;
			if (gPUSkinningAnimData2 != null)
			{
				if (tuple.Item1 >= 0 && tuple.Item1 < m_MixerClipIds.Length)
				{
					gPUSkinningAnimClip = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData2, m_MixerClipIds[tuple.Item1]);
				}
				if (tuple.Item2 >= 0 && tuple.Item2 < m_MixerClipIds.Length)
				{
					gPUSkinningAnimClip2 = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData2, m_MixerClipIds[tuple.Item2]);
				}
			}
			mixerLeft = gPUSkinningAnimClip ?? mixerLeft;
			mixerRight = gPUSkinningAnimClip2 ?? mixerRight;
			mixerPercent = tuple.Item3;
		}
		else if (IsLinearMixerTrans)
		{
			currentLinearParam = Mathf.SmoothDamp(currentLinearParam, targetLinearParam, ref LinearParamVelocity, 0.05f);
			(int, int, float, float) tuple2 = LinearMixerTransition.CalculateWeights(currentLinearParam);
			if (m_LinearClipsCache == null || m_LinearClipsCache.Length != LinearMixerTransition.Animations.Length)
			{
				GPUSkinningAnimData gPUSkinningAnimData3 = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
				m_LinearClipsCache = new GPUSkinningAnimClip[LinearMixerTransition.Animations.Length];
				m_LinearClipIds = new int[LinearMixerTransition.Animations.Length];
				if (gPUSkinningAnimData3 != null)
				{
					gPUSkinningAnimData3.EnsureClipIdIndex();
				}
				for (int j = 0; j < LinearMixerTransition.Animations.Length; j++)
				{
					string name2 = LinearMixerTransition.Animations[j].name;
					if (gPUSkinningAnimData3 != null && GPUSkinningAnimDataExtensions.TryGetClipId(gPUSkinningAnimData3, name2, out var id2))
					{
						m_LinearClipIds[j] = id2;
						m_LinearClipsCache[j] = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData3, id2);
					}
				}
			}
			GPUSkinningAnimData gPUSkinningAnimData4 = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
			GPUSkinningAnimClip gPUSkinningAnimClip3 = null;
			GPUSkinningAnimClip gPUSkinningAnimClip4 = null;
			if (gPUSkinningAnimData4 != null)
			{
				if (tuple2.Item1 >= 0 && tuple2.Item1 < m_LinearClipIds.Length)
				{
					gPUSkinningAnimClip3 = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData4, m_LinearClipIds[tuple2.Item1]);
				}
				if (tuple2.Item2 >= 0 && tuple2.Item2 < m_LinearClipIds.Length)
				{
					gPUSkinningAnimClip4 = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData4, m_LinearClipIds[tuple2.Item2]);
				}
			}
			mixerLeft = gPUSkinningAnimClip3 ?? mixerLeft;
			mixerRight = gPUSkinningAnimClip4 ?? mixerRight;
			mixerPercent = tuple2.Item3;
		}
		else if (isInit && MotionTrans)
		{
			AnimationClip = MotionTransition.Clip;
			if (m_MotionClipCache == null && AnimationClip != null)
			{
				GPUSkinningAnimData gPUSkinningAnimData5 = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
				if (gPUSkinningAnimData5 != null)
				{
					gPUSkinningAnimData5.EnsureClipIdIndex();
					if (GPUSkinningAnimDataExtensions.TryGetClipId(gPUSkinningAnimData5, AnimationClip.name, out m_MotionClipId))
					{
						m_MotionClipCache = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData5, m_MotionClipId);
					}
				}
			}
			if (m_MotionClipCache != null)
			{
				mixerLeft = (mixerRight = m_MotionClipCache);
			}
			mixerPercent = 1f;
		}
		else if (isInit && AnimationClip != null)
		{
			if (m_AnimClipCache == null)
			{
				GPUSkinningAnimData gPUSkinningAnimData6 = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
				if (gPUSkinningAnimData6 != null)
				{
					gPUSkinningAnimData6.EnsureClipIdIndex();
					if (GPUSkinningAnimDataExtensions.TryGetClipId(gPUSkinningAnimData6, AnimationClip.name, out m_AnimClipId))
					{
						m_AnimClipCache = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData6, m_AnimClipId);
					}
				}
			}
			if (m_AnimClipCache != null)
			{
				mixerLeft = (mixerRight = m_AnimClipCache);
			}
			mixerPercent = 1f;
		}
		else
		{
			if (!isInit || string.IsNullOrEmpty(TestAnimName))
			{
				return;
			}
			if (m_AnimClipCache == null)
			{
				GPUSkinningAnimData gPUSkinningAnimData7 = ((Player != null && Player.m_SkinInstances != null && Player.m_SkinInstances.Length != 0) ? Player.m_SkinInstances[0].animData : null);
				if (gPUSkinningAnimData7 != null)
				{
					gPUSkinningAnimData7.EnsureClipIdIndex();
					if (GPUSkinningAnimDataExtensions.TryGetClipId(gPUSkinningAnimData7, TestAnimName, out m_AnimClipId))
					{
						m_AnimClipCache = GPUSkinningAnimDataExtensions.GetClipById(gPUSkinningAnimData7, m_AnimClipId);
					}
				}
			}
			if (m_AnimClipCache != null)
			{
				mixerLeft = (mixerRight = m_AnimClipCache);
			}
			mixerPercent = 1f;
		}
	}

	public static void SplitFloat(float number, out int integerPart, out float fractionalPart)
	{
		integerPart = Mathf.FloorToInt(number);
		fractionalPart = number - (float)integerPart;
	}

	public void TickAnim(float deltaTime, bool isCulling)
	{
		GPUSkinningAnimClip curAnimClip = CurAnimClip;
		if (!isCulling)
		{
			int num = curAnimClip.Length() - 1;
			if (curAnimClip.isLooping)
			{
				SplitFloat(HasPlayTime % curAnimClip.GetDuration() * curAnimClip.frameRate, out var integerPart, out var fractionalPart);
				SelfBlendProcess = fractionalPart;
				CurDeltaFrame = integerPart;
			}
			else
			{
				SplitFloat(HasPlayTime * curAnimClip.frameRate, out var integerPart2, out var fractionalPart2);
				if (integerPart2 > num)
				{
					fractionalPart2 = 0f;
				}
				SelfBlendProcess = fractionalPart2;
				CurDeltaFrame = integerPart2;
			}
			if (CurDeltaFrame > num)
			{
				CurDeltaFrame = num;
			}
		}
		if (HasPlayTime > curAnimClip.GetDuration())
		{
			HasPlayOnce = true;
			if (!curAnimClip.isLooping)
			{
				IsPlaying = false;
				if (OnEnd != null)
				{
					OnEnd?.Invoke();
					OnEnd = null;
				}
			}
		}
		HasPlayTime += deltaTime;
	}

	public void SetPlayData(string animName = null, AnimationClip clip = null, MotionTransition trans = null, MixerTransition2D mixerTransition2D = null, LinearMixerTransition linearMixerTransition = null)
	{
		Reset();
		TestAnimName = animName;
		AnimationClip = clip;
		IsMotion = trans != null && trans.Clip != null;
		MotionTransition = trans;
		IsMixer = mixerTransition2D != null && mixerTransition2D.Animations.Length != 0;
		MixerTransition = mixerTransition2D;
		IsLinear = linearMixerTransition != null && linearMixerTransition.Animations.Length != 0;
		LinearMixerTransition = linearMixerTransition;
		UpdateAnimationClip(isInit: true);
	}
}
