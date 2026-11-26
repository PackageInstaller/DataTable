using System;
using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeBlendTree : RuntimeMotion
{
	private BlendTree m_blendTree;

	private List<RuntimeMotion> m_childMotions = new List<RuntimeMotion>(5);

	private int m_childMotionCount;

	private AnimationMixerPlayable m_MixerPlayable;

	private bool m_isRunning;

	private bool m_isLooping;

	protected double m_time;

	private float m_weight;

	protected float m_length;

	protected double m_normalizedTime;

	private float m_speed;

	private PlayableStatus m_playableStatus;

	protected bool m_isWeightChange;

	private Vector2 m_Position;

	private Action<float> m_blendParameterXCallback;

	private Action<float> m_blendParameterYCallback;

	private int m_parameterXHandlerIndex = -1;

	private int m_parameterYHandlerIndex = -1;

	private int m_parameterXNameHash;

	private int m_parameterYNameHash;

	private static ProfilerMarker pmChangeBlendParameterX = new ProfilerMarker("RuntimeBlendTree.ChangeBlendParameterX");

	private static ProfilerMarker pmChangeBlendParameterY = new ProfilerMarker("RuntimeBlendTree.ChangeBlendParameterY");

	private static ProfilerMarker pmlength1 = new ProfilerMarker("RuntimeBlendTree.m_length1");

	private static ProfilerMarker pmlength2 = new ProfilerMarker("RuntimeBlendTree.m_length2");

	private static ProfilerMarker pmSetAllWeight = new ProfilerMarker("RuntimeBlendTreeSetAllWeight");

	private static ProfilerMarker pmUpdateLength = new ProfilerMarker("RuntimeBlendTree.UpdateLength");

	private float[] _ThresholdMagnitudes;

	private Vector2[][] _BlendFactors;

	private bool _BlendFactorsDirty = true;

	private const float AngleFactor = 2f;

	private float[] m_SimpleDirectional2DWeights = new float[3];

	public override bool isLooping => m_isLooping;

	public override double time => m_time;

	public override float weight => m_weight;

	public override float length => m_length;

	public override double normalizedTime => m_normalizedTime;

	public override float speed => m_speed;

	public override PlayableStatus playableStatus { get; }

	public float threshold1 => Mathf.Clamp(m_Position.x, m_blendTree.minThresholdX, m_blendTree.maxThresholdX);

	public float threshold2 => Mathf.Clamp(m_Position.y, m_blendTree.minThresholdY, m_blendTree.maxThresholdY);

	public string blendParameterName => m_blendTree.blendParameterName;

	public string blendParameterName2 => m_blendTree.blendParameterName2;

	public BlendTreeType blendType => m_blendTree.blendType;

	public bool useAutomaticThresholds => m_blendTree.useAutomaticThresholds;

	protected int ChildMotionCount => m_childMotionCount;

	public new PlayableDataCenter blackBoard { get; set; }

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			zero += m_childMotions.get_Item(i).GetCurrentDeltaPosition(deltaTime, needIdentity) * weight;
		}
		return zero;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			zero += m_childMotions.get_Item(i).GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity) * weight;
		}
		return zero;
	}

	public override Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			zero += m_childMotions.get_Item(i).GetDeltaPosition(currentTime, deltaTime, needIdentity) * weight;
		}
		return zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			zero += m_childMotions.get_Item(i).GetCurrentDeltaVelocity(deltaTime, needIdentity) * weight;
		}
		return zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			zero += m_childMotions.get_Item(i).GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity) * weight;
		}
		return zero;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			identity *= m_childMotions.get_Item(i).GetCurrentDeltaRotation(deltaTime);
		}
		return identity;
	}

	public override Quaternion GetAccumulatedRootRotation()
	{
		Quaternion identity = Quaternion.identity;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			identity *= m_childMotions.get_Item(i).GetAccumulatedRootRotation();
		}
		return identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			identity *= m_childMotions.get_Item(i).GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		return identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight)
	{
		if (ignoreWeight)
		{
			int index = 0;
			float result = 0f;
			for (int i = 0; i < m_childMotionCount; i++)
			{
				if (m_childMotions.get_Item(index).weight <= m_childMotions.get_Item(i).weight)
				{
					index = i;
					result = m_childMotions.get_Item(i).GetRootMotionAverageSpeed(ignoreWeight: true);
				}
			}
			return result;
		}
		float num = 0f;
		for (int j = 0; j < m_childMotionCount; j++)
		{
			num += m_childMotions.get_Item(j).GetRootMotionAverageSpeed(ignoreWeight: false) * weight;
		}
		return num;
	}

	public override List<string> GetMatchClipNames()
	{
		RuntimeMotion.s_matchClipNamesList.Clear();
		for (int i = 0; i < m_childMotionCount; i++)
		{
			RuntimeMotion.s_matchClipNamesList.AddRange(m_childMotions.get_Item(i).GetMatchClipNames());
		}
		return RuntimeMotion.s_matchClipNamesList;
	}

	public List<PoseMatching.BlendCandidate> GetBlendCandidates()
	{
		return GetBlendCandidates(RuntimeMotion.s_blendCandidateList);
	}

	public List<PoseMatching.BlendCandidate> GetBlendCandidates(List<PoseMatching.BlendCandidate> result)
	{
		if (result == null)
		{
			result = new List<PoseMatching.BlendCandidate>();
		}
		else
		{
			result.Clear();
		}
		CollectBlendCandidates(result, 1f, 1f);
		return result;
	}

	private void CollectBlendCandidates(List<PoseMatching.BlendCandidate> result, float parentWeight, float parentSpeed)
	{
		SetAllWeight();
		for (int i = 0; i < m_childMotionCount; i++)
		{
			RuntimeMotion child = GetChild(i);
			if (child != null)
			{
				float parentWeight2 = parentWeight * child.weight;
				float parentSpeed2 = parentSpeed * 1f;
				if (child is RuntimeBlendTree runtimeBlendTree)
				{
					runtimeBlendTree.CollectBlendCandidates(result, parentWeight2, parentSpeed2);
				}
				else if (child is RuntimeClipMotion runtimeClipMotion && !(runtimeClipMotion.clipMotion.GetClip() == null))
				{
					result.Add(new PoseMatching.BlendCandidate
					{
						clipName = runtimeClipMotion.clipMotion.GetClip().name,
						weight = parentWeight2,
						speed = parentSpeed2
					});
				}
			}
		}
	}

	public static RuntimeMotion NewFromMotion(Motion motion, RuntimeAnimatorController controller)
	{
		if (motion is BlendTree blendTree && blendTree.blendParameterName.EndsWith("MultiPose"))
		{
			return RuntimePoseSelectBlendTree.New(blendTree, controller);
		}
		return New(motion, controller);
	}

	public static RuntimeBlendTree New(Motion motion, RuntimeAnimatorController controller)
	{
		RuntimeBlendTree runtimeBlendTree = ClassManager.Get<RuntimeBlendTree>();
		runtimeBlendTree.Initialize(motion, controller);
		return runtimeBlendTree;
	}

	public override void Initialize(Motion motion, RuntimeAnimatorController controller)
	{
		m_blendTree = motion as BlendTree;
		runtimeAnimatorController = controller;
		blackBoard = controller?.blackBoard;
		m_parameterXHandlerIndex = -1;
		m_parameterYHandlerIndex = -1;
		m_childMotionCount = m_blendTree.childMotionData.Count;
		m_isLooping = false;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			if (m_blendTree.childMotions.get_Item(i) is BlendTree)
			{
				RuntimeMotion runtimeMotion = NewFromMotion(m_blendTree.childMotions.get_Item(i), controller);
				m_isLooping |= runtimeMotion.isLooping;
				m_childMotions.Add(runtimeMotion);
			}
			else if (m_blendTree.childMotions.get_Item(i) is ClipMotion)
			{
				RuntimeClipMotion runtimeClipMotion = RuntimeClipMotion.New(m_blendTree.childMotions.get_Item(i), controller);
				m_isLooping |= runtimeClipMotion.isLooping;
				m_childMotions.Add(runtimeClipMotion);
			}
		}
		RegisterParameterListeners();
		SetAllWeight();
		m_playableStatus = PlayableStatus.None;
	}

	protected virtual void RegisterParameterListeners()
	{
		m_parameterXNameHash = AnimParamHash.ToHash(m_blendTree.blendParameterName);
		if (m_blendParameterXCallback == null)
		{
			m_blendParameterXCallback = ChangeBlendParameterX;
		}
		m_parameterXHandlerIndex = blackBoard.AddFloatChangeListener(m_parameterXNameHash, m_blendParameterXCallback);
		m_Position.x = blackBoard.GetFloat(m_parameterXNameHash);
		if (m_blendTree.blendType != BlendTreeType.Simple1D)
		{
			m_parameterYNameHash = AnimParamHash.ToHash(m_blendTree.blendParameterName2);
			if (m_blendParameterYCallback == null)
			{
				m_blendParameterYCallback = ChangeBlendParameterY;
			}
			m_parameterYHandlerIndex = blackBoard.AddFloatChangeListener(m_parameterYNameHash, m_blendParameterYCallback);
			m_Position.y = blackBoard.GetFloat(m_parameterYNameHash);
		}
	}

	private void ChangeBlendParameterX(float parameterX)
	{
		using (new ProfilerScope(pmChangeBlendParameterX))
		{
			m_isWeightChange = true;
			m_Position.x = parameterX;
			SetAllWeight();
		}
	}

	private void ChangeBlendParameterY(float parameterY)
	{
		using (new ProfilerScope(pmChangeBlendParameterY))
		{
			m_isWeightChange = true;
			m_Position.y = parameterY;
			SetAllWeight();
		}
	}

	protected void UpdateLength()
	{
		using (new ProfilerScope(pmlength1))
		{
			m_length = ((m_childMotionCount == 0) ? 1 : 0);
		}
		using (new ProfilerScope(pmlength2))
		{
			for (int i = 0; i < m_childMotionCount; i++)
			{
				m_length += m_childMotions.get_Item(i).length * m_childMotions.get_Item(i).weight;
			}
		}
	}

	public override void OnPrepEnter(float weight, double enterTime)
	{
		m_isRunning = true;
		m_weight = weight;
		m_time = enterTime;
		m_Position.x = blackBoard.GetFloat(m_parameterXNameHash);
		if (m_blendTree.blendType != BlendTreeType.Simple1D)
		{
			m_Position.y = blackBoard.GetFloat(m_parameterYNameHash);
		}
		m_isWeightChange = true;
		SetAllWeight();
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).OnPrepEnter(m_childMotions.get_Item(i).weight, enterTime);
		}
		SetTime(enterTime);
		if (m_playableStatus == PlayableStatus.NeedDestroy || m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.Running;
		}
		else
		{
			m_playableStatus = PlayableStatus.Create;
		}
		if (m_parameterXHandlerIndex != -1)
		{
			blackBoard.SetFloatActiveListener(m_parameterXNameHash, m_parameterXHandlerIndex, isActive: true);
		}
		if (m_parameterYHandlerIndex != -1)
		{
			blackBoard.SetFloatActiveListener(m_parameterYNameHash, m_parameterYHandlerIndex, isActive: true);
		}
	}

	public override void OnEnter()
	{
	}

	public override void OnPrepExit()
	{
	}

	public override void OnExit()
	{
		m_isRunning = false;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).OnExit();
		}
		if (m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.NeedDestroy;
		}
		if (m_parameterXHandlerIndex != -1)
		{
			blackBoard.SetFloatActiveListener(m_parameterXNameHash, m_parameterXHandlerIndex, isActive: false);
		}
		if (m_parameterYHandlerIndex != -1)
		{
			blackBoard.SetFloatActiveListener(m_parameterYNameHash, m_parameterYHandlerIndex, isActive: false);
		}
	}

	public override void SetSpeed(float speed)
	{
		m_speed = speed;
	}

	public override void StartReady()
	{
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).StartReady();
		}
	}

	public override void StopReady()
	{
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).StopReady();
		}
	}

	public override void ChangeOverrideTypeId(int overrideTypeId)
	{
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).ChangeOverrideTypeId(overrideTypeId);
		}
	}

	public override void SetTime(double time)
	{
		m_time = time;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).SetTime(m_time / (double)m_length * (double)m_childMotions.get_Item(i).length);
		}
		if (isLooping)
		{
			m_normalizedTime = m_time % (double)m_length / (double)m_length;
		}
		else
		{
			m_normalizedTime = AnimatorControllerUtility.Clamp(m_time / (double)m_length, 0.0, 1.0);
		}
	}

	public override void SetNormalizeTime(double normalizedTime)
	{
		m_normalizedTime = AnimatorControllerUtility.Clamp(normalizedTime, 0.0, 1.0);
		m_time = (double)m_length * m_normalizedTime;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			m_childMotions.get_Item(i).SetNormalizeTime(m_normalizedTime);
		}
	}

	public override void SetWeight(float weight)
	{
		m_weight = weight;
	}

	public override void DisconnectPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			for (int i = 0; i < m_childMotionCount; i++)
			{
				m_MixerPlayable.DisconnectInput(i);
			}
		}
	}

	public override void DisconnectAllPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			for (int i = 0; i < m_childMotionCount; i++)
			{
				m_MixerPlayable.DisconnectInput(i);
				m_childMotions.get_Item(i).DisconnectPlayable();
			}
		}
	}

	public override Playable GetPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			return m_MixerPlayable;
		}
		return default;
	}

	public override void DestroyAllPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			for (int i = 0; i < m_childMotionCount; i++)
			{
				m_childMotions.get_Item(i).DestroyAllPlayable();
			}
			m_MixerPlayable.Destroy();
			m_playableStatus = PlayableStatus.Destroyed;
		}
	}

	public override Playable RebuildPlayable(PlayableGraph graph)
	{
		m_playableStatus = PlayableStatus.Running;
		m_MixerPlayable = AnimationMixerPlayable.Create(graph, m_childMotionCount);
		for (int i = 0; i < m_childMotionCount; i++)
		{
			Playable sourcePlayable = m_childMotions.get_Item(i).RebuildPlayable(graph);
			m_MixerPlayable.ConnectInput(i, sourcePlayable, 0, m_childMotions.get_Item(i).weight);
		}
		return m_MixerPlayable;
	}

	public override void UpdatePlayable()
	{
		for (int i = 0; i < m_childMotionCount; i++)
		{
			RuntimeMotion runtimeMotion = m_childMotions.get_Item(i);
			if (m_isWeightChange)
			{
				m_MixerPlayable.SetInputWeight(i, runtimeMotion.weight);
			}
			runtimeMotion.UpdatePlayable();
		}
	}

	public RuntimeMotion GetChild(int index)
	{
		if (index < 0 || index >= m_childMotionCount)
		{
			return null;
		}
		return m_childMotions.get_Item(index);
	}

	public int GetDomainMotionIndex()
	{
		int result = 0;
		float num = 0f;
		int count = m_childMotions.Count;
		for (int i = 0; i < count; i++)
		{
			float num2 = m_childMotions.get_Item(i).weight;
			if (num2 > num)
			{
				result = i;
				num = num2;
			}
		}
		return result;
	}

	protected virtual void SetAllWeight()
	{
		using (new ProfilerScope(pmSetAllWeight))
		{
			switch (m_blendTree.blendType)
			{
			case BlendTreeType.Simple1D:
				SetSimple1DWeight();
				break;
			case BlendTreeType.SimpleDirectional2D:
				SetSimpleDirectional2DWeights();
				break;
			case BlendTreeType.FreeformDirectional2D:
				SetFreeformDirectional2DWeights();
				break;
			case BlendTreeType.FreeformCartesian2D:
				SetFreeformCartesian2DWeights();
				break;
			case BlendTreeType.Direct:
				break;
			}
		}
		using (new ProfilerScope(pmUpdateLength))
		{
			UpdateLength();
		}
	}

	private void SetSimple1DWeight()
	{
		if (m_childMotionCount == 1)
		{
			m_childMotions.get_Item(0).SetWeight(1f);
		}
		else
		{
			if (m_childMotionCount <= 1)
			{
				return;
			}
			int num = 0;
			while (num < m_childMotionCount)
			{
				if (num < m_childMotionCount - 1 && threshold1 >= m_blendTree.childMotionData.get_Item(num).threshold && threshold1 <= m_blendTree.childMotionData.get_Item(num + 1).threshold)
				{
					float num2 = (threshold1 - m_blendTree.childMotionData.get_Item(num).threshold) / (m_blendTree.childMotionData.get_Item(num + 1).threshold - m_blendTree.childMotionData.get_Item(num).threshold);
					m_childMotions.get_Item(num).SetWeight(1f - num2);
					m_childMotions.get_Item(num + 1).SetWeight(num2);
					num += 2;
				}
				else
				{
					m_childMotions.get_Item(num).SetWeight(0f);
					num++;
				}
			}
		}
	}

	protected void SetFreeformDirectional2DWeights()
	{
		if (m_childMotionCount == 0)
		{
			return;
		}
		if (m_childMotionCount == 1)
		{
			m_childMotions.get_Item(0).SetWeight(1f);
			return;
		}
		FreeformDirectional2DCalculateBlendFactors(m_childMotionCount);
		float magnitude = m_Position.magnitude;
		float num = 0f;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			BlendTreeChildData blendTreeChildData = m_blendTree.childMotionData.get_Item(i);
			if (blendTreeChildData == null)
			{
				continue;
			}
			Vector2[] array = _BlendFactors[i];
			Vector2 position = blendTreeChildData.position;
			float num2 = _ThresholdMagnitudes[i];
			float num3 = magnitude - num2;
			float y = SignedAngle(position, m_Position) * 2f;
			float num4 = 1f;
			for (int j = 0; j < m_childMotionCount; j++)
			{
				if (j != i && GetChild(j) != null)
				{
					float num5 = (_ThresholdMagnitudes[j] + num2) * 0.5f;
					Vector2 lhs = new Vector2(num3 / num5, y);
					float num6 = 1f - Vector2.Dot(lhs, array[j]);
					if (num4 > num6)
					{
						num4 = num6;
					}
				}
			}
			if (num4 < 0.01f)
			{
				num4 = 0f;
			}
			m_childMotions.get_Item(i).SetWeight(num4);
			num += num4;
		}
		NormalizeWeights(num);
	}

	private void FreeformDirectional2DCalculateBlendFactors(int childCount)
	{
		if (!_BlendFactorsDirty)
		{
			return;
		}
		_BlendFactorsDirty = false;
		if (_BlendFactors == null || _BlendFactors.Length != childCount)
		{
			_ThresholdMagnitudes = new float[childCount];
			_BlendFactors = new Vector2[childCount][];
			for (int i = 0; i < childCount; i++)
			{
				_BlendFactors[i] = new Vector2[childCount];
			}
		}
		for (int j = 0; j < childCount; j++)
		{
			_ThresholdMagnitudes[j] = m_blendTree.childMotionData.get_Item(j).position.magnitude;
		}
		for (int k = 0; k < childCount; k++)
		{
			Vector2[] array = _BlendFactors[k];
			Vector2 position = m_blendTree.childMotionData.get_Item(k).position;
			float num = _ThresholdMagnitudes[k];
			for (int l = 0; l < childCount; l++)
			{
				if (k != l)
				{
					Vector2 position2 = m_blendTree.childMotionData.get_Item(l).position;
					float num2 = _ThresholdMagnitudes[l];
					float num3 = (num + num2) * 0.5f;
					float num4 = num2 - num;
					float num5 = SignedAngle(position, position2);
					Vector2 vector = new Vector2(num4 / num3, num5 * 2f);
					vector *= 1f / vector.sqrMagnitude;
					array[l] = vector;
					_BlendFactors[l][k] = -vector;
				}
			}
		}
	}

	private static float SignedAngle(Vector2 a, Vector2 b)
	{
		if ((a.x == 0f && a.y == 0f) || (b.x == 0f && b.y == 0f))
		{
			return 0f;
		}
		return Mathf.Atan2(a.x * b.y - a.y * b.x, a.x * b.x + a.y * b.y);
	}

	public void NormalizeWeights(float totalWeight)
	{
		if (totalWeight == 1f)
		{
			return;
		}
		totalWeight = 1f / totalWeight;
		List<RuntimeMotion> childMotions = m_childMotions;
		for (int num = childMotions.Count - 1; num >= 0; num--)
		{
			if (childMotions.get_Item(num) != null)
			{
				float num2 = m_childMotions.get_Item(num).weight * totalWeight;
				m_childMotions.get_Item(num).SetWeight(num2);
			}
		}
	}

	protected void SetFreeformCartesian2DWeights()
	{
		if (m_childMotionCount == 0)
		{
			return;
		}
		if (m_childMotionCount == 1)
		{
			m_childMotions.get_Item(0).SetWeight(1f);
			return;
		}
		FreeformCartesian2DCalculateBlendFactors(m_childMotionCount);
		float num = 0f;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			if (GetChild(i) == null)
			{
				continue;
			}
			Vector2[] array = _BlendFactors[i];
			Vector2 position = m_blendTree.childMotionData.get_Item(i).position;
			Vector2 lhs = m_Position - position;
			float num2 = 1f;
			for (int j = 0; j < m_childMotionCount; j++)
			{
				if (j != i && GetChild(j) != null)
				{
					float num3 = 1f - Vector2.Dot(lhs, array[j]);
					if (num2 > num3)
					{
						num2 = num3;
					}
				}
			}
			if (num2 < 0.01f)
			{
				num2 = 0f;
			}
			m_childMotions.get_Item(i).SetWeight(num2);
			num += num2;
		}
		NormalizeWeights(num);
	}

	private void FreeformCartesian2DCalculateBlendFactors(int childCount)
	{
		if (!_BlendFactorsDirty)
		{
			return;
		}
		_BlendFactorsDirty = false;
		if (_BlendFactors == null || _BlendFactors.Length != childCount)
		{
			_BlendFactors = new Vector2[childCount][];
			for (int i = 0; i < childCount; i++)
			{
				_BlendFactors[i] = new Vector2[childCount];
			}
		}
		for (int j = 0; j < childCount; j++)
		{
			Vector2[] array = _BlendFactors[j];
			Vector2 position = m_blendTree.childMotionData.get_Item(j).position;
			for (int k = j + 1; k < childCount; k++)
			{
				Vector2 vector = m_blendTree.childMotionData.get_Item(k).position - position;
				vector *= 1f / vector.sqrMagnitude;
				array[k] = vector;
				_BlendFactors[k][j] = -vector;
			}
		}
	}

	private void SetSimpleDirectional2DWeights()
	{
		float num = 180f;
		bool flag = false;
		int index = 0;
		int index2 = 0;
		int num2 = -1;
		for (int i = 0; i < m_childMotionCount; i++)
		{
			Vector2 position = m_blendTree.childMotionData.get_Item(i).position;
			if (position.x == 0f && position.y == 0f)
			{
				num2 = i;
			}
			m_childMotions.get_Item(i).SetWeight(0f);
		}
		for (int j = 0; j < m_childMotionCount; j++)
		{
			if (j == num2)
			{
				continue;
			}
			Vector2 position2 = m_blendTree.childMotionData.get_Item(j).position;
			float num3 = Vector2.SignedAngle(position2, m_Position);
			if (num3 == 0f)
			{
				float num4 = Mathf.Clamp01(m_Position.magnitude / position2.magnitude);
				m_SimpleDirectional2DWeights[0] = 1f - num4;
				m_childMotions.get_Item(j).SetWeight(num4);
				flag = false;
				break;
			}
			for (int k = 0; k < m_childMotionCount; k++)
			{
				if (j == k || j == num2)
				{
					continue;
				}
				Vector2 position3 = m_blendTree.childMotionData.get_Item(k).position;
				float num5 = Vector2.SignedAngle(position2, position3);
				if (Math.Abs(num3) < Math.Abs(num5) && num3 * num5 > 0f)
				{
					float num6 = Mathf.Abs(num5);
					if (num6 < num)
					{
						flag = true;
						num = num6;
						index = j;
						index2 = k;
					}
				}
			}
		}
		if (flag)
		{
			Vector2 position4 = m_blendTree.childMotionData.get_Item(index).position;
			Vector2 position5 = m_blendTree.childMotionData.get_Item(index2).position;
			BarycentricWeights(position4, position5, m_Position);
			m_childMotions.get_Item(index).SetWeight(m_SimpleDirectional2DWeights[1]);
			m_childMotions.get_Item(index2).SetWeight(m_SimpleDirectional2DWeights[2]);
		}
		if (num2 != -1)
		{
			m_childMotions.get_Item(num2).SetWeight(m_SimpleDirectional2DWeights[0]);
			return;
		}
		float num7 = m_SimpleDirectional2DWeights[0] / (float)m_childMotionCount;
		for (int l = 0; l < m_childMotionCount; l++)
		{
			float num8 = m_childMotions.get_Item(l).weight + num7;
			m_childMotions.get_Item(l).SetWeight(num8);
		}
	}

	public void BarycentricWeights(Vector2 B, Vector2 C, Vector2 P)
	{
		Vector2 vector = C - B;
		Vector2 vector2 = P - B;
		float magnitude = vector.magnitude;
		float value = Vector3.Dot(vector, vector2) / magnitude;
		value = Mathf.Clamp(value, 0f, magnitude);
		Vector2 b = vector.normalized * value + B;
		float num = Mathf.Clamp01(P.magnitude / b.magnitude);
		float num2 = Vector2.Distance(B, C);
		float num3 = num * Vector2.Distance(B, b) / num2;
		m_SimpleDirectional2DWeights[0] = 1f - num;
		m_SimpleDirectional2DWeights[1] = num - num3;
		m_SimpleDirectional2DWeights[2] = num3;
	}

	public override void OnReset()
	{
		if (m_parameterXHandlerIndex != -1)
		{
			blackBoard.RemoveFloatChangeListener(m_parameterXNameHash, m_parameterXHandlerIndex);
			m_parameterXHandlerIndex = -1;
		}
		if (m_parameterYHandlerIndex != -1)
		{
			blackBoard.RemoveFloatChangeListener(m_parameterYNameHash, m_parameterYHandlerIndex);
			m_parameterYHandlerIndex = -1;
		}
		base.OnReset();
		foreach (RuntimeMotion childMotion in m_childMotions)
		{
			ClassManager.Free(childMotion);
		}
		m_childMotions.Clear();
		m_playableStatus = PlayableStatus.None;
		_BlendFactors = null;
		_ThresholdMagnitudes = null;
		_BlendFactorsDirty = true;
		m_isRunning = false;
		m_blendTree = null;
		blackBoard = null;
	}
}
