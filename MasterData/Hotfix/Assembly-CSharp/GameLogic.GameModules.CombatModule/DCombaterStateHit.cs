using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterStateHit : DCombaterState
{
	private ActionData _actionData;

	private string _failAction;

	private bool _moveCanInterrupt;

	private Vector3 _lastPos = Vector3.zero;

	public override byte Priority
	{
		get
		{
			if (Core.Hp <= 0)
			{
				return 69;
			}
			if (!_canFinish)
			{
				return (byte)(40 + Core.hitParams.hitAction.priority);
			}
			if (_moveCanInterrupt)
			{
				return 4;
			}
			return 6;
		}
	}

	public override DCombatDefine.State Type => DCombatDefine.State.Hit;

	public override DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled)
	{
		if (!string.IsNullOrEmpty(_failAction) && Core.Hp == 0L)
		{
			Core.hitParams.failAction = _failAction;
			return DCombatDefine.State.Fail;
		}
		if (_actionData == null)
		{
			if (Core.InWeaken())
			{
				Core.BindChar.ActiveModel.PlayDefault(queued: false, 0.3f);
				return DCombatDefine.State.Status;
			}
			Core.BindChar.ActiveModel.PlayDefault(queued: false, 0f);
			return DCombatDefine.State.Think;
		}
		if (Singleton<DCombatActionManager>.Get().UpdateActionData(_actionData, _actionData.IgnoreByCombatTimeScale ? deltaTime_ori : deltaTime_scaled))
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			ActionFinish();
		}
		return Type;
	}

	protected override void Begin()
	{
		Core.Self.Subscribe<Combat_PlayAniamtion>(Callback_Combat_PlayAnimation);
		Core.Self.Subscribe<Combat_HitPause>(Callback_Combat_HitPause);
		Core.Self.Subscribe<Combat_RemoveEffect>(Callback_Combat_RemoveEffect);
		Core.Self.Subscribe<Combat_ActivateBuff>(Callback_Combat_ActivateBuff);
		Core.Self.Subscribe<Combat_ActionCanFinish>(Callback_Combat_ActionCanFinish);
		Core.Self.Subscribe<Combat_HitCheckFail>(Callback_Combat_HitCheckFail);
		Core.Self.Subscribe<Combat_HitCheckFloat>(Callback_Combat_HitCheckFloat);
		Core.Self.Subscribe<Combat_CustomScript>(Callback_Combat_CustomScript);
		Core.Self.Subscribe<Combat_PlayEffect>(Callback_Combat_PlayEffect);
		Core.Self.Subscribe<Combat_ChangeHitAction>(Callback_Combat_ChangeHitAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectInScene>(Callback_EffectInScene);
		_moveCanInterrupt = false;
		_lastPos = Vector3.zero;
		if (Core.hitParams.withRotate)
		{
			Core.BindChar.Turn(-Core.hitParams.hitDir, SmoothType.Immediate);
		}
		if (Core.hitParams.shiftScheme == DCombatDefine.HitShiftScheme.Distance && !Core.hitParams.shiftWhenPause && Core.hitParams.shiftParam != 0f && Core.BindChar != null && Core.BindChar.ActiveModel != null)
		{
			Vector3 dest = Core.BindChar.Position + Core.hitParams.hitDir * Core.hitParams.shiftParam;
			Core.BindChar.ActiveModel.Hop(dest, keepDir: true, rayCheck: true, Core.BindChar.ActiveModel.useMonsterBarrier, enableCC: true);
		}
		GameData_HitAction hitAction = Core.hitParams.hitAction;
		if (!string.IsNullOrEmpty(hitAction.actionName))
		{
			_actionData = Singleton<DCombatActionManager>.Get().GetActionData(Core.BindChar.RemoteSerial, hitAction.actionName, hitAction.ID);
		}
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__HitBegin>()?.Invoke(Core.Self, hitAction);
		}
	}

	protected override void End()
	{
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__HitEnd>()?.Invoke(Core.Self, Core.hitParams.hitAction);
		}
		if (_actionData != null)
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			_actionData = null;
		}
		_failAction = null;
		_canFinish = false;
		Singleton<SignalManager>.Get().RaiseAsync<Signal_Input__RefreshAxis>(Array.Empty<object>());
		Core.Self.Unsubscribe<Combat_PlayAniamtion>(Callback_Combat_PlayAnimation);
		Core.Self.Unsubscribe<Combat_HitPause>(Callback_Combat_HitPause);
		Core.Self.Unsubscribe<Combat_RemoveEffect>(Callback_Combat_RemoveEffect);
		Core.Self.Unsubscribe<Combat_ActivateBuff>(Callback_Combat_ActivateBuff);
		Core.Self.Unsubscribe<Combat_ActionCanFinish>(Callback_Combat_ActionCanFinish);
		Core.Self.Unsubscribe<Combat_HitCheckFail>(Callback_Combat_HitCheckFail);
		Core.Self.Unsubscribe<Combat_HitCheckFloat>(Callback_Combat_HitCheckFloat);
		Core.Self.Unsubscribe<Combat_CustomScript>(Callback_Combat_CustomScript);
		Core.Self.Unsubscribe<Combat_PlayEffect>(Callback_Combat_PlayEffect);
		Core.Self.Unsubscribe<Combat_ChangeHitAction>(Callback_Combat_ChangeHitAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectInScene>(Callback_EffectInScene);
	}

	private void ActionFinish()
	{
		_actionData = null;
	}

	private void Callback_Combat_PlayAnimation(string actionname)
	{
		Core.BindChar.ActiveModel.StopMove(withAction: false);
		CommonModel activeModel = Core.BindChar.ActiveModel;
		if (activeModel.PlayAnimation(actionname) != null && Core.hitParams.shiftScheme == DCombatDefine.HitShiftScheme.MotionRatio)
		{
			Vector3 ratio = Vector3.one * Core.hitParams.shiftParam;
			activeModel.ChangeActionMotionRatio(ratio, float.MaxValue);
		}
	}

	private void Callback_Combat_HitPause()
	{
		if (Core.hitParams.bulletPauseTime != 0f)
		{
			Core.Self.BulletScaleTime(Core.hitParams.bulletPauseTimeScale, Core.hitParams.bulletPauseTime);
		}
		if (Core.hitParams.shiftScheme == DCombatDefine.HitShiftScheme.Distance && Core.hitParams.shiftWhenPause && Core.hitParams.shiftParam != 0f && Core.BindChar != null && Core.BindChar.ActiveModel != null)
		{
			Vector3 dest = Core.BindChar.Position + Core.hitParams.hitDir * Core.hitParams.shiftParam;
			Core.BindChar.ActiveModel.Hop(dest, keepDir: true, rayCheck: true, Core.BindChar.ActiveModel.useMonsterBarrier, enableCC: true);
		}
	}

	private void Callback_Combat_PlayEffect(string effName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, bool actionEndStopFollow, bool supporterSetLayer)
	{
		CreateEffect(effName, alias, bindPoint, endWithAction, followPos, followRot, actionEndStopFollow);
	}

	private void Callback_Combat_ChangeHitAction(GameData_HitAction hitAction)
	{
		if (hitAction != null)
		{
			if (_actionData != null)
			{
				Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
				_actionData = null;
			}
			if (!string.IsNullOrEmpty(hitAction.actionName))
			{
				_actionData = Singleton<DCombatActionManager>.Get().GetActionData(Core.BindChar.RemoteSerial, hitAction.actionName, hitAction.ID);
			}
		}
	}

	private void Callback_EffectInScene(CommonEffect effect)
	{
		if (_effEndWithinState.Contains(effect))
		{
			_effEndWithinState.Remove(effect);
		}
		if (_effStopFollowWithinState.Contains(effect))
		{
			_effStopFollowWithinState.Remove(effect);
		}
	}

	private void Callback_Combat_RemoveEffect(string alias)
	{
		Core.Self.DestroyEffectByAlias(alias);
	}

	private void Callback_Combat_ActivateBuff(int id, float length, bool withinState)
	{
		CreateBuff(id, length, withinState);
	}

	private void Callback_Combat_ActionCanFinish(bool moveCanInterrupt)
	{
		_canFinish = true;
		_moveCanInterrupt = moveCanInterrupt;
		if (_moveCanInterrupt)
		{
			Singleton<SignalManager>.Get().RaiseAsync<Signal_Input__RefreshAxis>(Array.Empty<object>());
		}
	}

	private void Callback_Combat_HitCheckFail(string failAction)
	{
		_failAction = failAction;
	}

	private void Callback_Combat_HitCheckFloat(string floatLaunchAction)
	{
		if (Core.constFloatHit)
		{
			Core.BindChar.ActiveModel.PlayAnimation(floatLaunchAction, loop: false, 0.3f);
		}
	}

	private void Callback_Combat_CustomScript(string scriptName, string funcName)
	{
		this.ExecuteScript(scriptName, funcName);
	}
}
