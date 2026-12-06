using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

public class UnitAnimCtrl
{
	private Dictionary<AnimCtrollerType, RuntimeAnimatorController> _animCtrlsCache = new Dictionary<AnimCtrollerType, RuntimeAnimatorController>();

	private BaseUnitView _unitView;

	private int _eventId;

	private Animator _animator;

	private AnimatorOverrideController overrideAnimCtrl;

	private Dictionary<string, bool> _hasActionSign = new Dictionary<string, bool>();

	private static Dictionary<AnimState, string> _dicStateToString = new Dictionary<AnimState, string>();

	private Dictionary<string, float> _clipLengthRecord = new Dictionary<string, float>();

	private AnimCtrollerType _curAnimCtrollerType;

	private static Dictionary<string, AnimationClip> _clipLoadCache = new Dictionary<string, AnimationClip>();

	private float _lastFadeDuration;

	private int _lastFadeTick;

	private Dictionary<AnimState, AnimationClip> _animReplaceRecord = new Dictionary<AnimState, AnimationClip>();

	private bool _dontCheckDead;

	public AnimState state { get; private set; }

	public UnitAnimCtrl(BaseUnitView unitView, int eventId, Animator animator, AnimCtrollerType animCtrlType)
	{
		if (_dicStateToString.Count == 0)
		{
			Array values = Enum.GetValues(typeof(AnimState));
			for (int i = 0; i < values.Length; i++)
			{
				AnimState key = (AnimState)values.GetValue(i);
				_dicStateToString.set_Item(key, key.ToString().ToLower());
			}
		}
		_unitView = unitView;
		_eventId = eventId;
		_animator = animator;
		_clipLengthRecord.Clear();
		SetAnimController(animCtrlType);
	}

	public void SetAnimController(AnimCtrollerType type)
	{
		_curAnimCtrollerType = type;
		if (_animCtrlsCache.ContainsKey(type))
		{
			_animator.runtimeAnimatorController = _animCtrlsCache.get_Item(type);
			return;
		}
		switch (type)
		{
		case AnimCtrollerType.SFG_Move:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/spg_move_controller_override.overrideController"));
			break;
		case AnimCtrollerType.SFG_Attack:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/spg_attack_controller_override.overrideController"));
			break;
		case AnimCtrollerType.Airbomber:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/airbomber_controller_override.overrideController"));
			break;
		case AnimCtrollerType.Normal_Ready_Skill01:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/common_spine_anim_ready_controller_override.overrideController"));
			break;
		case AnimCtrollerType.Normal_Ready_Skill02:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/common_spine_anim_ready_controller_override_2.overrideController"));
			break;
		case AnimCtrollerType.Submarine:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/submarine_Controller_override.overrideController"));
			break;
		case AnimCtrollerType.B4_Warning:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/b4_warning_anim_controller_override.overrideController"));
			break;
		case AnimCtrollerType.PreWarningSkill01:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/skill_pre_warning_01_Controller_override.overrideController"));
			break;
		case AnimCtrollerType.PreWarningSkill02:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/skill_pre_warning_02_Controller_override.overrideController"));
			break;
		case AnimCtrollerType.Skill01_Ready:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/skill01_ready_Controller_override.overrideController"));
			break;
		case AnimCtrollerType.Common_Warn:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/common_warning_anim_controller_override.overrideController"));
			break;
		case AnimCtrollerType.Big_Crab_Boss:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/big_crab_Controller_override.overrideController"));
			break;
		case AnimCtrollerType.Common_Stun:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/common_stun_anim_controller_override.overrideController"));
			break;
		case AnimCtrollerType.Feidinan_Tanke:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/feidinan_tanke_spine_anim_controller_override.overrideController"));
			break;
		default:
			overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/common_spine_anim_controller_override.overrideController"));
			break;
		}
		_animCtrlsCache.Add(type, overrideAnimCtrl);
		UseOwnAnimClipIfExist(overrideAnimCtrl);
		_animator.runtimeAnimatorController = overrideAnimCtrl;
	}

	private AnimationClip GetAnimationClip(string clipFullPath, bool notCacheToLoad)
	{
		if (_clipLoadCache.ContainsKey(clipFullPath))
		{
			return _clipLoadCache.get_Item(clipFullPath);
		}
		if (notCacheToLoad)
		{
			AnimationClip animationClip = WMResources.Load<AnimationClip>(clipFullPath);
			_clipLoadCache.set_Item(clipFullPath, animationClip);
			return animationClip;
		}
		return null;
	}

	private void UseOwnAnimClipIfExist(AnimatorOverrideController overrideAnimCtrl)
	{
		SkeletonDataAsset skeletonDataAsset = _unitView.skeletonDataAsset;
		SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(quiet: true);
		string text = _unitView.model.Info.ResPath.Replace(Define.ModelPathRoot, string.Empty);
		string text2 = "Battle/UnitSpine/" + text + "/AnimationClip/";
		foreach (Spine.Animation animation in skeletonData.Animations)
		{
			string name = animation.Name;
			string clipFullPath = text2 + name + ".asset";
			AnimationClip animationClip = GetAnimationClip(clipFullPath, notCacheToLoad: true);
			Timeline[] items = animation.Timelines.Items;
			for (int i = 0; i < items.Length; i++)
			{
				if (!(items[i] is EventTimeline { Frames: var frames } eventTimeline))
				{
					continue;
				}
				for (int j = 0; j < frames.Length; j++)
				{
					Spine.Event obj = eventTimeline.Events[j];
					string name2 = obj.Data.Name;
					if (UnitAudioForAnimator.AudioEvents.Contains(name2))
					{
						AddEventFunc(animationClip, frames[j], name2, obj.Data.String);
					}
				}
			}
			if (animationClip != null)
			{
				overrideAnimCtrl.set_Item(name, animationClip);
				_clipLengthRecord.set_Item(name, animationClip.length);
				if (WMUtilPlatform.IsEditor)
				{
					_hasActionSign.set_Item(name, true);
				}
				if (name.Contains("ready01"))
				{
					string text3 = name + "_back";
					overrideAnimCtrl.set_Item(text3, animationClip);
					_clipLengthRecord.set_Item(text3, animationClip.length);
					_hasActionSign.set_Item(text3, true);
				}
			}
			else if (WMUtilPlatform.IsEditor)
			{
				_hasActionSign.set_Item(name, false);
			}
		}
	}

	private void NoSelfActionTipInEditor(AnimState state)
	{
		string clipNameByStateEditor = GetClipNameByStateEditor(state);
		if ((!_hasActionSign.ContainsKey(clipNameByStateEditor) || !_hasActionSign.get_Item(clipNameByStateEditor)) && !clipNameByStateEditor.EndsWith("no_loop") && !clipNameByStateEditor.EndsWith("_back") && !clipNameByStateEditor.EndsWith("start"))
		{
			Debug.LogError(_unitView.ctrl.model.NumberBasic + " 动作缺失:" + clipNameByStateEditor);
			BattleUI.inst.ShowTipEditorTest(_unitView.ctrl, "动作缺失:" + clipNameByStateEditor);
		}
	}

	private AnimState AssistCHelp(AnimState anim)
	{
		if (anim == AnimState.assistc && !_clipLengthRecord.ContainsKey("assistc"))
		{
			return AnimState.skill01_erect_c;
		}
		if (anim == AnimState.assista && !_clipLengthRecord.ContainsKey("assista"))
		{
			return AnimState.skill01_erect_a;
		}
		return anim;
	}

	public static void ClearClipCache()
	{
		_clipLoadCache.Clear();
	}

	public float GetAnimDuration(AnimState state)
	{
		string clipNameByStateEditor = GetClipNameByStateEditor(state);
		if (_clipLengthRecord.ContainsKey(clipNameByStateEditor))
		{
			return _clipLengthRecord.get_Item(clipNameByStateEditor);
		}
		return 1f;
	}

	public void PlayAnim(AnimState state, float crossDuration = 0f, bool forceReplay = false, float speedRatio = 1f, bool checkAnimGroup = true)
	{
		if (IsPlaying(AnimState.die) && !_dontCheckDead)
		{
			return;
		}
		_dontCheckDead = false;
		if (state == AnimState.idle && IsPlaying(AnimState.idle))
		{
			return;
		}
		if (checkAnimGroup && UnitAnimGroup.inst != null)
		{
			state = ((!UnitAnimGroup.inst.CheckEnable(_unitView)) ? UnitAnimGroup.inst.GetAnimMap(state, _unitView) : UnitAnimGroup.inst.PlayAnim(state, _unitView));
		}
		if (state == AnimState.hit && (_animator.speed <= 0f || IsPlaying(AnimState.die)))
		{
			return;
		}
		if (NeedForceReplay(state))
		{
			forceReplay = true;
		}
		if (!forceReplay && this.state == state)
		{
			_animator.speed = speedRatio;
			return;
		}
		this.state = state;
		_lastFadeDuration = crossDuration;
		state = AssistCHelp(state);
		if (WMUtilPlatform.IsEditor)
		{
			NoSelfActionTipInEditor(state);
		}
		if (crossDuration == 0f)
		{
			_animator.Play(GetClipNameByState(state), 0, 0f);
		}
		else
		{
			_lastFadeTick = WMUtils.Tick;
			_animator.CrossFade(GetClipNameByState(state), crossDuration, 0, 0f);
		}
		_animator.Update(0f);
		_animator.speed = speedRatio;
	}

	private bool NeedForceReplay(AnimState state)
	{
		if (state == AnimState.hit || state == AnimState.hit2 || state == AnimState.dodge || state == AnimState.hit_l || state == AnimState.hit_l2 || state == AnimState.hit_r || state == AnimState.hit_r2 || state == AnimState.hit_z || state == AnimState.hit_2)
		{
			return true;
		}
		return false;
	}

	public bool IsPlaying(AnimState state)
	{
		if (this.state == state && _lastFadeDuration > 0f)
		{
			float num = (float)(WMUtils.Tick - _lastFadeTick) / 1000f;
			if (num <= GetAnimDuration(state) + _lastFadeDuration)
			{
				return true;
			}
		}
		if (_animator == null)
		{
			return true;
		}
		return _animator.GetCurrentAnimatorStateInfo(0).IsName(_dicStateToString.get_Item(state));
	}

	private void AddEventFunc(AnimationClip animClip, float evtTime, string evtFunc, string eventParam = "")
	{
		string empty = string.Empty;
		GameObject gameObject = _unitView.gameObject;
		bool allowRepeat = true;
		HotBehaviourAnimEvent.CreateClipEvent(_animator, animClip, _eventId + string.Empty, eventParam, empty, evtTime, evtFunc, gameObject, allowRepeat);
	}

	private void LogState(string log)
	{
		LogStackManager.Log(_animator.gameObject, LogType.UnitAnim, log);
	}

	private string GetClipNameByState(AnimState state)
	{
		return _dicStateToString.get_Item(state);
	}

	private string GetClipNameByStateEditor(AnimState state)
	{
		if (_curAnimCtrollerType == AnimCtrollerType.SFG_Attack || _curAnimCtrollerType == AnimCtrollerType.B4_Warning)
		{
			switch (state)
			{
			case AnimState.attack01:
			case AnimState.attack02:
			case AnimState.idle:
			case AnimState.hit:
			case AnimState.die:
			case AnimState.att01_ready01:
			case AnimState.att02_ready01:
			case AnimState.skill01:
			case AnimState.skill01a:
			case AnimState.skill01c:
			case AnimState.skill02:
			case AnimState.skill02a:
			case AnimState.skill02c:
			case AnimState.treat:
				return _dicStateToString.get_Item(state) + "_erect";
			case AnimState.skill01_ready01:
				return "skill01_erect_ready01";
			case AnimState.skill01_ready02:
				return "skill01_erect_ready02";
			case AnimState.skill02_ready01:
				return "skill02_erect_ready01";
			case AnimState.skill02_ready02:
				return "skill02_erect_ready02";
			default:
				return _dicStateToString.get_Item(state);
			}
		}
		if (_curAnimCtrollerType == AnimCtrollerType.Common_Warn)
		{
			if (state == AnimState.att01_ready01 || state == AnimState.att02_ready01)
			{
				return _dicStateToString.get_Item(state) + "_erect";
			}
			return "warn_" + _dicStateToString.get_Item(state);
		}
		if (_curAnimCtrollerType == AnimCtrollerType.Common_Stun)
		{
			if (state == AnimState.reset)
			{
				return "stun_up";
			}
			return _dicStateToString.get_Item(state);
		}
		return _dicStateToString.get_Item(state);
	}

	public void ReplaceAnim(AnimState newAnim, AnimState oldAnim)
	{
		string clipNameByState = GetClipNameByState(oldAnim);
		AnimationClip value = overrideAnimCtrl.get_Item(GetClipNameByState(newAnim));
		if (!_animReplaceRecord.ContainsKey(oldAnim))
		{
			_animReplaceRecord.Add(oldAnim, value);
		}
		overrideAnimCtrl.set_Item(clipNameByState, value);
	}

	public void RevertAnim(AnimState animState)
	{
		if (_animReplaceRecord.ContainsKey(animState))
		{
			overrideAnimCtrl.set_Item(GetClipNameByState(animState), _animReplaceRecord.get_Item(animState));
		}
	}

	public AnimState GetBackAnimState(AnimState animState)
	{
		try
		{
			string value = GetClipNameByState(animState) + "_back";
			return (AnimState)Enum.Parse(typeof(AnimState), value);
		}
		catch (Exception ex)
		{
			Debug.LogError("!!!err :" + ex.Message + "   " + animState);
			return AnimState.none;
		}
	}

	public AnimCtrollerType GetCurAnimCtrollerType()
	{
		return _curAnimCtrollerType;
	}

	public void OnDead()
	{
	}

	public void UndoDead()
	{
		_dontCheckDead = true;
	}
}
