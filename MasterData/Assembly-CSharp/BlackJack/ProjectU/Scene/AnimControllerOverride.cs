using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class AnimControllerOverride : AnimController
{
	private enum EDummyState
	{
		None,
		Dummy,
		DummyExtra,
		Max
	}

	protected Animator m_animator;

	protected RuntimeAnimatorController m_initCtrl;

	protected AnimatorOverrideController m_animOverCtrl;

	protected Dictionary<string, PriorityStack<string>> m_clipOverrideNameStackMap = new Dictionary<string, PriorityStack<string>>();

	protected Dictionary<string, AnimationClip> m_clipMap = new Dictionary<string, AnimationClip>();

	protected string m_dummyClipName;

	protected string m_dummyExtraClipName;

	protected string m_normalIdleClipName;

	protected string m_combatIdleClipName;

	protected string m_blendIdleTriggerName;

	protected string m_cutIdleTriggerName;

	protected string m_cutIdleImmTriggerName;

	protected string m_defaultDummyClipName;

	protected string m_defaultDummyExtraClipName;

	protected string m_defaultNormalIdleClipName;

	protected string m_defaultCombatIdleClipName;

	protected string m_defaultBlendIdleTriggerName;

	protected string m_defaultCutIdleTriggerName;

	protected string m_defaultCutIdleImmTriggerName;

	protected int m_lastStateNameHash;

	protected bool m_isStockLastState;

	protected bool m_useLayerMask;

	private bool m_needReCreate;

	private int m_layerIndex;

	private EDummyState m_dummyState;

	private List<KeyValuePair<AnimationClip, AnimationClip>> m_initOverrideList = new List<KeyValuePair<AnimationClip, AnimationClip>>();

	private bool m_isLowMemory;

	private Dictionary<string, string> m_clipPathMap;

	private Dictionary<string, string> m_animStateClipMap;

	public override float speed
	{
		get
		{
			if (m_animSpeedStack.TopKey == 1)
			{
				return m_animSpeedStack.topValue;
			}
			return m_animator.speed;
		}
	}

	public override Vector3 rootMotionDeltaPos => m_animator.deltaPosition;

	public override Quaternion rootMotionTargetRotation => m_animator.targetRotation;

	public override string dummyClipName => GetParamOfLayer(m_defaultDummyClipName, m_dummyClipName);

	public override string dummyExtraClipName => GetParamOfLayer(m_defaultDummyExtraClipName, m_dummyExtraClipName);

	public override string normalIdleClipName => GetParamOfLayer(m_defaultNormalIdleClipName, m_normalIdleClipName);

	public override string combatIdleClipName => GetParamOfLayer(m_defaultCombatIdleClipName, m_combatIdleClipName);

	public override string blendIdleTriggerName => GetParamOfLayer(m_defaultBlendIdleTriggerName, m_blendIdleTriggerName);

	public override string cutIdleTriggerName => GetParamOfLayer(m_defaultCutIdleTriggerName, m_cutIdleTriggerName);

	public override string cutIdleImmTriggerName => GetParamOfLayer(m_defaultCutIdleImmTriggerName, m_cutIdleImmTriggerName);

	public AnimControllerOverride(Animator _1, bool _1 = true)
		: this()
	{
		m_animator = _1;
		m_needReCreate = _1;
		m_layerIndex = 0;
		m_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
	}

	public AnimControllerOverride(Animator _1, BattleSceneActorOverrideConfig _1)
		: this()
	{
		m_animator = _1;
		m_layerIndex = _1.layerIndex;
		m_useLayerMask = _1.useLayerMask;
		m_needReCreate = false;
		if (m_useLayerMask)
		{
			m_dummyClipName = _1.dummyAnimName;
			m_dummyExtraClipName = _1.dummyExtraClipName;
			m_normalIdleClipName = _1.normalIdleAnimName;
			m_combatIdleClipName = _1.combatIdleAnimName;
			m_blendIdleTriggerName = _1.blendIdleTriggerName;
			m_cutIdleTriggerName = _1.cutIdleTriggerName;
			m_cutIdleImmTriggerName = _1.cutIdleImmTriggerName;
		}
		m_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
	}

	public AnimControllerOverride()
	{
		m_defaultDummyClipName = ConstDefine.m_dummyClipName;
		m_defaultDummyExtraClipName = ConstDefine.m_dummyExtraClipName;
		m_defaultNormalIdleClipName = "NormalIdle";
		m_defaultCombatIdleClipName = "Combat_Idle";
		m_defaultBlendIdleTriggerName = "BlendIdleTrigger";
		m_defaultCutIdleTriggerName = "CutIdleTrigger";
		m_defaultCutIdleImmTriggerName = "CutIdleImmTrigger";
	}

	public override void InitAnimationClipList(IList<AnimationClip> _1, bool _1, List<string> _1 = null)
	{
		m_isLowMemory = _1;
		if (m_isLowMemory)
		{
			if (_1 == null)
			{
				Debug.LogError("clipPathList==null");
				return;
			}
			m_clipPathMap = new Dictionary<string, string>();
			m_animStateClipMap = new Dictionary<string, string>();
			for (int i = 0; i < _1.Count; i++)
			{
				if (!(_1.get_Item(i) == null) && !string.IsNullOrEmpty(_1.get_Item(i)))
				{
					m_clipPathMap.Add(_1.get_Item(i).name, _1.get_Item(i));
				}
			}
		}
		m_clipMap.Clear();
		if (_1 == null)
		{
			return;
		}
		for (int j = 0; j < _1.Count; j++)
		{
			AnimationClip animationClip = _1.get_Item(j);
			if (!(animationClip == null) && !m_clipMap.ContainsKey(animationClip.name))
			{
				m_clipMap.Add(animationClip.name, animationClip);
			}
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		if (m_initCtrl == null)
		{
			m_initCtrl = m_animator.runtimeAnimatorController;
		}
		if (m_animOverCtrl == null)
		{
			AnimatorOverrideController animatorOverrideController = m_initCtrl as AnimatorOverrideController;
			if (animatorOverrideController != null)
			{
				m_initOverrideList.Clear();
				animatorOverrideController.GetOverrides(m_initOverrideList);
				if (m_needReCreate)
				{
					m_animOverCtrl = new AnimatorOverrideController(animatorOverrideController.runtimeAnimatorController);
					foreach (KeyValuePair<AnimationClip, AnimationClip> initOverride in m_initOverrideList)
					{
						m_animOverCtrl.set_Item(initOverride.Key.name, initOverride.Value);
					}
				}
				else
				{
					m_animOverCtrl = animatorOverrideController;
				}
			}
			else
			{
				m_animOverCtrl = new AnimatorOverrideController(m_initCtrl);
			}
			if (m_animator.runtimeAnimatorController != m_animOverCtrl)
			{
				m_animator.runtimeAnimatorController = m_animOverCtrl;
			}
		}
		foreach (KeyValuePair<string, PriorityStack<string>> item in m_clipOverrideNameStackMap)
		{
			item.Value.RemoveAll();
		}
	}

	protected override void OnUnInit()
	{
		Debug.Log("AnimControllerOverride OnUnInit");
		base.OnUnInit();
		HandleLowMemoryUnInit();
	}

	private void HandleLowMemoryUnInit()
	{
		Debug.Log("HandleLowMemoryUnInit");
		if (!m_isLowMemory)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in m_animStateClipMap)
		{
			if (!string.IsNullOrEmpty(item.Value))
			{
				Singleton<AnimClipLoader>.Instance.ReleaseClip(item.Value);
			}
		}
	}

	private PriorityStack<string> GetClipOverrideNameStack(string _1)
	{
		if (!m_clipOverrideNameStackMap.TryGetValue(_1, out var value))
		{
			value = new PriorityStack<string>();
			value.name = _1;
			string text = string.Empty;
			if (m_animOverCtrl != null)
			{
				AnimationClip animationClip = m_animOverCtrl.get_Item(_1);
				if (animationClip != null)
				{
					text = animationClip.name;
				}
			}
			value.Init(0, text, OnOverrideClipChanged);
			m_clipOverrideNameStackMap.Add(_1, value);
		}
		return value;
	}

	private void OnOverrideClipChanged(PriorityStack<string> _1)
	{
		ReplaceOverClip(_1.name, _1.topValue);
	}

	public override void SetClipOverrideName(string _1, EIdleOverridePriority _1, string _1)
	{
		GetClipOverrideNameStack(_1).AddItem((int)_1, _1);
	}

	public override bool ReplaceOverClipToInit(string _1)
	{
		GetClipOverrideNameStack(_1).RemoveAll();
		return true;
	}

	public override void ResetClipOverrideName(string _1, EIdleOverridePriority _1)
	{
		GetClipOverrideNameStack(_1).Remove((int)_1);
	}

	protected override float OnPlayState(string _1, bool _1 = false, float _1 = 0f, float _1 = 0f)
	{
		if (m_animSpeedStack.TopKey == 1)
		{
			return 0f;
		}
		int layerIndex = GetLayerIndex();
		SetTrigger("ResetPose");
		AnimatorStateInfo currentAnimatorStateInfo;
		if (_1 < 0f)
		{
			m_animator.Play(_1, m_layerIndex, _1);
			m_animator.Update(0f);
			currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(m_layerIndex);
			m_animator.Update(currentAnimatorStateInfo.length);
			return 0f;
		}
		if (_1 > 0f)
		{
			if (!m_animator.GetCurrentAnimatorStateInfo(layerIndex).IsName(_1))
			{
				m_animator.CrossFadeInFixedTime(_1, 0.2f, layerIndex, 0f);
				m_animator.Update(0f);
				currentAnimatorStateInfo = m_animator.GetNextAnimatorStateInfo(layerIndex);
			}
			else
			{
				m_animator.Play(_1, layerIndex, _1);
				m_animator.Update(0f);
				currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(layerIndex);
			}
		}
		else
		{
			if (!_1)
			{
				if (!m_animator.GetCurrentAnimatorStateInfo(layerIndex).IsName(_1))
				{
					m_animator.Play(_1, layerIndex, _1);
				}
				else
				{
					m_animator.Play(_1, layerIndex);
				}
			}
			else
			{
				m_animator.Play(_1, layerIndex, _1);
			}
			m_animator.Update(0f);
			currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(layerIndex);
		}
		NotifyAnimChanged();
		float num = currentAnimatorStateInfo.length * m_animator.speed;
		if (float.IsNaN(num))
		{
			num = 0f;
		}
		return num;
	}

	public override bool IsCurAnimationLoop()
	{
		int layerIndex = GetLayerIndex();
		return m_animator.GetCurrentAnimatorStateInfo(layerIndex).loop;
	}

	protected override void RefreshAnimSpeed()
	{
		if (!(Mathf.Abs(speed - m_animator.speed) < float.Epsilon))
		{
			m_animator.speed = speed;
		}
	}

	public override bool ReplaceOverClip(string _1, string _1)
	{
		if (m_isLowMemory)
		{
			return HandleReplaceClipLowMemory(_1, _1);
		}
		bool result = false;
		AnimationClip value = null;
		if (string.IsNullOrEmpty(_1))
		{
			m_animOverCtrl.set_Item(_1, (AnimationClip)null);
		}
		else if (m_clipMap.TryGetValue(_1, out value))
		{
			result = true;
			m_animOverCtrl.set_Item(_1, value);
		}
		return result;
	}

	private bool HandleReplaceClipLowMemory(string _1, string _1)
	{
		AnimationClip animationClip = null;
		string value = null;
		string value2 = null;
		m_animStateClipMap.TryGetValue(_1, out value2);
		if (string.IsNullOrEmpty(_1))
		{
			m_animOverCtrl.set_Item(_1, (AnimationClip)null);
			m_animStateClipMap.set_Item(_1, (string)null);
			if (value2 != null)
			{
				Singleton<AnimClipLoader>.Instance.ReleaseClip(value2);
			}
			return false;
		}
		if (!m_clipPathMap.TryGetValue(_1, out value) || value == null)
		{
			Debug.LogError($"找不到clipName对应的Path clipName:{_1}");
			return false;
		}
		if (value == value2)
		{
			return true;
		}
		if (value2 != null)
		{
			Singleton<AnimClipLoader>.Instance.ReleaseClip(value2);
		}
		animationClip = Singleton<AnimClipLoader>.Instance.LoadClip(value);
		m_animOverCtrl.set_Item(_1, animationClip);
		m_animStateClipMap.set_Item(_1, value);
		return true;
	}

	public override bool CanReplaceClip(string _1, string _1)
	{
		AnimationClip value = null;
		if (m_clipMap.TryGetValue(_1, out value))
		{
			return true;
		}
		return false;
	}

	public override float PlayDummyClip(string _1, bool _1 = false, float _1 = 0f, EDummyReturnType _1 = EDummyReturnType.None)
	{
		ResetTrigger(blendIdleTriggerName);
		ResetTrigger(cutIdleTriggerName);
		ResetTrigger(cutIdleImmTriggerName);
		m_dummyState++;
		if (m_dummyState == EDummyState.Max)
		{
			m_dummyState = EDummyState.Dummy;
		}
		if (!ReplaceOverClip(GetDummyClipNameByState(m_dummyState), _1))
		{
			return 0f;
		}
		switch (_1)
		{
		case EDummyReturnType.Blend:
			SetTrigger(blendIdleTriggerName);
			break;
		case EDummyReturnType.Cut:
			SetTrigger(cutIdleTriggerName);
			break;
		}
		return PlayState(GetDummyStateNameByState(m_dummyState), _1, _1);
	}

	public override void PlayDummyToFinish()
	{
		int layerIndex = GetLayerIndex();
		if (IsCurAnimatorStateName(GetDummyStateNameByState(m_dummyState), layerIndex))
		{
			m_animator.Play(0, layerIndex, 1f);
		}
	}

	public override bool IsInTransition(int _1)
	{
		return m_animator.IsInTransition(_1);
	}

	public override bool HasParam(string _1)
	{
		AnimatorControllerParameter[] parameters = m_animator.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == _1)
			{
				return true;
			}
		}
		return false;
	}

	public override void SetTrigger(string _1)
	{
		if (HasParam(_1))
		{
			m_animator.SetTrigger(_1);
			m_animator.Update(0f);
		}
	}

	public override void ResetTrigger(string _1)
	{
		m_animator.ResetTrigger(_1);
	}

	public override void SetParam(string _1, bool _1)
	{
		m_animator.SetBool(_1, _1);
		m_animator.Update(0f);
	}

	public override void SetParam(string _1, float _1)
	{
		m_animator.SetFloat(_1, _1);
		m_animator.Update(0f);
	}

	public override bool GetParam(string _1)
	{
		return m_animator.GetBool(_1);
	}

	public override bool IsCurAnimatorStateName(string _1, int _1)
	{
		if (m_animator != null)
		{
			return m_animator.GetCurrentAnimatorStateInfo(_1).IsName(_1);
		}
		return base.IsCurAnimatorStateName(_1, _1);
	}

	public override void LoadState()
	{
		int layerIndex = GetLayerIndex();
		if (m_isStockLastState)
		{
			m_animator.Play(m_lastStateNameHash, layerIndex, 1f);
		}
	}

	public override void SaveState()
	{
		int layerIndex = GetLayerIndex();
		AnimatorStateInfo currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(layerIndex);
		m_isStockLastState = true;
		m_lastStateNameHash = currentAnimatorStateInfo.fullPathHash;
	}

	protected int GetLayerIndex()
	{
		if (m_useLayerMask)
		{
			return m_layerIndex;
		}
		return 0;
	}

	private string GetDummyClipNameByState(EDummyState _1)
	{
		return _1 switch
		{
			EDummyState.Dummy => dummyClipName, 
			EDummyState.DummyExtra => dummyExtraClipName, 
			_ => string.Empty, 
		};
	}

	private string GetDummyStateNameByState(EDummyState _1)
	{
		return _1 switch
		{
			EDummyState.Dummy => ConstDefine.m_dummyStateName, 
			EDummyState.DummyExtra => ConstDefine.m_dummyExtraStateName, 
			_ => string.Empty, 
		};
	}

	private string GetParamOfLayer(string _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		return _1;
	}
}
