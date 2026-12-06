using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterStateAttack : DCombaterState
{
	public string Action;

	public string ActionName = string.Empty;

	private ActionData _actionData;

	private int _priorityOffset;

	private DCombater _target;

	private Collider _targetBody;

	private float _shiftSpeed;

	public EnumTurnScheme _turnScheme;

	private bool _turnReverse;

	private int _turnSmooth;

	private bool _moveCanInterrupt;

	private bool _inComboAttack;

	private SkillAction _nextSkillAction;

	private int _skillActionId;

	private int _attackType;

	private CommonEffect _followPath;

	private Vector3 _followStartPosition;

	private Vector3 _followStartEulerAngles;

	private Transform _turnBindPoint;

	private int _turnBindPointSpeed;

	private int _turnBindPointMaxAngle;

	private bool _isCounterAttack;

	public ActionData ActionData => _actionData;

	public bool MoveCanInterrupt => _moveCanInterrupt;

	public bool InComboAttack => _inComboAttack;

	public SkillAction NextSkillAction => _nextSkillAction;

	public int SkillActionId => _skillActionId;

	public int AttackType => _attackType;

	public override byte Priority
	{
		get
		{
			if (!_canFinish)
			{
				return (byte)(20 + _priorityOffset);
			}
			if (_moveCanInterrupt)
			{
				return 4;
			}
			return 6;
		}
	}

	public override DCombatDefine.State Type => DCombatDefine.State.Attack;

	public override DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled)
	{
		if (_actionData == null)
		{
			Core?.BindChar?.ActiveModel?.PlayDefault(queued: false, 0f);
			return DCombatDefine.State.Think;
		}
		float num = (_actionData.IgnoreByCombatTimeScale ? deltaTime_ori : deltaTime_scaled);
		if (Singleton<DCombatActionManager>.Get().UpdateActionData(_actionData, num))
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			ActionFinish();
		}
		if (_followPath == null && _turnScheme == EnumTurnScheme.ContinualTarget && CanTurnToTarget())
		{
			Vector3 dir = _targetBody.bounds.center - Core.BindChar.Position;
			dir.y = 0f;
			Core.BindChar.Turn(dir, (_turnSmooth > 0) ? _turnSmooth : int.MaxValue);
		}
		if (_turnBindPoint != null && _targetBody != null)
		{
			Vector3 to = _targetBody.bounds.center - Core.BindChar.Position;
			to.y = 0f;
			Vector3 forward = Core.BindChar.ActiveModel.CachedTrans.forward;
			float num2 = Vector3.SignedAngle(forward, to, Vector3.up);
			if (Math.Abs(num2) > (float)_turnBindPointMaxAngle)
			{
				to = ((!(num2 > 0f)) ? (Quaternion.AngleAxis(-_turnBindPointMaxAngle, Vector3.up) * forward) : (Quaternion.AngleAxis(_turnBindPointMaxAngle, Vector3.up) * forward));
			}
			num2 = Vector3.SignedAngle(_turnBindPoint.forward, to, Vector3.up);
			float num3 = (float)_turnBindPointSpeed * num;
			if (num3 >= Mathf.Abs(num2))
			{
				_turnBindPoint.rotation *= Quaternion.AngleAxis(num2, Vector3.up);
			}
			else
			{
				_turnBindPoint.rotation *= Quaternion.AngleAxis((num2 > 0f) ? num3 : (0f - num3), Vector3.up);
			}
		}
		if (_followPath != null)
		{
			Transform transform = _followPath["v_root"];
			if (transform != null && Core.BindChar?.ActiveModel?.CachedTrans != null)
			{
				Core.BindChar.ActiveModel.CachedTrans.position = _followStartPosition + transform.localPosition;
				Core.BindChar.ActiveModel.CachedTrans.eulerAngles = _followStartEulerAngles + transform.localEulerAngles;
			}
		}
		else if (Core.BindChar?.ActiveModel?.CachedTrans != null)
		{
			_followStartPosition = Core.BindChar.ActiveModel.CachedTrans.position;
			_followStartEulerAngles = Core.BindChar.ActiveModel.CachedTrans.eulerAngles;
		}
		if (_turnScheme == EnumTurnScheme.ContinualManual && _target != null && _target.BindChar != null && Core.Self.BindChar != null && _shiftSpeed > 0f && Singleton<DCombatSetting>.Get().InAidedBattle && MonoSingleton<DCombatFramePlayer>.Valid() && (double)MonoSingleton<DCombatFramePlayer>.Get().ManualTimeInterval > 0.3)
		{
			Vector3 normalized = (_target.BindChar.Position - Core.Self.BindChar.Position).normalized;
			updateShiftSpeed(normalized, SmoothType.Immediate);
		}
		if (AttackType == 10)
		{
			SkillAction activeSkillAction = Core.attackParams.activeSkillAction;
			if (activeSkillAction != null)
			{
				GameData_SkillAction data = activeSkillAction.Data;
				bool? flag;
				if (data == null)
				{
					flag = null;
				}
				else
				{
					string obj = data.opHint[0];
					flag = ((obj != null) ? new bool?(obj.IsNullOrEmpty()) : ((bool?)null));
				}
				if (flag == false && !Input.GetMouseButton(0))
				{
					Singleton<SignalManager>.Get().Find<Signal_Input__CombatLongRelease>()?.Invoke(0);
				}
			}
		}
		return Type;
	}

	public void CreateAction(string action, int actionId)
	{
		if (_actionData != null)
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			_actionData = null;
		}
		_actionData = Singleton<DCombatActionManager>.Get().GetActionData(Core.BindChar.RemoteSerial, action, actionId);
		Action = action;
	}

	protected override void Begin()
	{
		Core.Self.Subscribe<Combat_PlayAniamtion>(Callback_Combat_PlayAnimation);
		Core.Self.Subscribe<Combat_AttackPause>(Callback_Combat_AttackPause);
		Core.Self.Subscribe<Combat_FireBullet>(Callback_Combat_FireBullet);
		Core.Self.Subscribe<Combat_RemoveEffect>(Callback_Combat_RemoveEffect);
		Core.Self.Subscribe<Combat_ActivateBuff>(Callback_Combat_ActivateBuff);
		Core.Self.Subscribe<Combat_ActionCanFinish>(Callback_Combat_ActionCanFinish);
		Core.Self.Subscribe<Combat_EnableJoyStick>(Callback_Combat_EnableJoyStick);
		Core.Self.Subscribe<Combat_ComboAttack>(Callback_Combat_ComboAttack);
		Core.Self.Subscribe<Combat_FindTarget>(Callback_Combat_FindTarget);
		Core.Self.Subscribe<Combat_ChangeShiftSpeed>(Callback_Combat_ChangeShiftSpeed);
		Core.Self.Subscribe<Combat_ChangeTurnScheme>(Callback_Combat_ChangeTurnScheme);
		Core.Self.Subscribe<Combat_ChangePriority>(Callback_Combat_ChangePriority);
		Core.Self.Subscribe<Combat_CustomScript>(Callback_Combat_CustomScript);
		Core.Self.Subscribe<Combat_ForcePositionMove>(Callback_Combat_ForcePositionMove);
		Core.Self.Subscribe<Combat_ClearForcePositionMove>(Callback_Combat_ClearForcePositionMove);
		Core.Self.Subscribe<Combat_PlayEffect>(Callback_Combat_PlayEffect);
		Core.Self.Subscribe<Combat_ChangeAttack>(Callback_Combat_ChangeAttack);
		Core.Self.Subscribe<Combat_FollowPath>(Callback_Combat_FollowPath);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectInScene>(Callback_EffectInScene);
		SkillAction nextSkillAction = Core.attackParams.nextSkillAction;
		Core.attackParams.activeSkillAction = nextSkillAction;
		Core.attackParams.nextSkillAction = null;
		Core.Self.ResetSkillState(nextSkillAction);
		if (Core.Self.CounterAttackID == nextSkillAction.Data.ID)
		{
			_isCounterAttack = true;
		}
		if (nextSkillAction.Entry)
		{
			if (nextSkillAction.Owner.Data.type == 5)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__UseOugi>()?.Invoke(Core.Self);
			}
			else if (nextSkillAction.Owner.Data.type == 4)
			{
				Singleton<DCombatManager>.Get().ClearAttackCmd(Core.Self);
			}
		}
		_priorityOffset = nextSkillAction.Data.priority;
		SetSkillTarget(Core.attackParams.target, Core.attackParams.targetHitBody);
		_shiftSpeed = nextSkillAction.Data.shiftSpeed;
		_turnSmooth = nextSkillAction.Data.turnSmooth;
		_turnScheme = (EnumTurnScheme)nextSkillAction.Data.turnScheme;
		ExecOnceTurn(begin: true, !string.IsNullOrEmpty(nextSkillAction.Data.opHint[0]));
		if (!nextSkillAction.Data.turnBindpointName.IsNullOrEmpty())
		{
			_turnBindPoint = Core.BindChar.ActiveModel[nextSkillAction.Data.turnBindpointName];
			_turnBindPointSpeed = nextSkillAction.Data.turnBindpointSmooth;
			_turnBindPointMaxAngle = nextSkillAction.Data.turnBindpointAngleLimit / 2;
		}
		_ = Core.BindChar.OwnerBuddy;
		if (!string.IsNullOrEmpty(nextSkillAction.Data.actionName))
		{
			CreateAction(nextSkillAction.Data.actionName, nextSkillAction.Data.ID);
		}
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__AttackBegin>()?.Invoke(Core.Self, Core.attackParams.activeSkillAction, _targetBody != null, _actionData);
		}
		_skillActionId = nextSkillAction.Data.ID;
		_attackType = nextSkillAction.Owner.Data.type;
		if (AttackType == 5)
		{
			SwitchOugiShow(in_ougi: true);
		}
		if (nextSkillAction.Owner != null && nextSkillAction.Owner.Data != null && nextSkillAction.Owner.Data.type == 2 && DCombatFramePlayer.SLIDE_DIR.HasValue && Core.Self != null && Core.Self.BindChar != null && Core.Self.BindChar.ActiveModel != null)
		{
			Core.BindChar.ActiveModel.ClearSpin();
			Core.BindChar.ActiveModel.ForceRotateExec(Quaternion.LookRotation(Quaternion.LookRotation(DCombatFramePlayer.SLIDE_DIR.Value) * Vector3.forward));
		}
	}

	protected override void End()
	{
		if (AttackType == 5)
		{
			SwitchOugiShow(in_ougi: false);
		}
		if (_isCounterAttack)
		{
			_isCounterAttack = false;
			Core.Self.CounterAttackID = 0;
		}
		Singleton<SignalManager>.Get().Find<Signal_Combat__AttackEnd>()?.Invoke(Core.Self, Core.attackParams.activeSkillAction);
		SkillAction activeSkillAction = Core.attackParams.activeSkillAction;
		if (activeSkillAction != null)
		{
			Core.Self.CheckSkillAux(47, Core.Self, _target, new long[1] { activeSkillAction.Data.ID }, null, activeSkillAction.Owner.Data.alias);
		}
		if (_actionData != null)
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			_actionData = null;
		}
		Core?.attackParams?.activeSkillAction?.ResetPriority();
		_target = null;
		_targetBody = null;
		_canFinish = false;
		_moveCanInterrupt = false;
		_inComboAttack = false;
		_nextSkillAction = null;
		_followPath = null;
		_turnBindPoint = null;
		_priorityOffset = 0;
		Core.Self.Unsubscribe<Combat_PlayAniamtion>(Callback_Combat_PlayAnimation);
		Core.Self.Unsubscribe<Combat_AttackPause>(Callback_Combat_AttackPause);
		Core.Self.Unsubscribe<Combat_FireBullet>(Callback_Combat_FireBullet);
		Core.Self.Unsubscribe<Combat_RemoveEffect>(Callback_Combat_RemoveEffect);
		Core.Self.Unsubscribe<Combat_ActivateBuff>(Callback_Combat_ActivateBuff);
		Core.Self.Unsubscribe<Combat_ActionCanFinish>(Callback_Combat_ActionCanFinish);
		Core.Self.Unsubscribe<Combat_EnableJoyStick>(Callback_Combat_EnableJoyStick);
		Core.Self.Unsubscribe<Combat_ComboAttack>(Callback_Combat_ComboAttack);
		Core.Self.Unsubscribe<Combat_FindTarget>(Callback_Combat_FindTarget);
		Core.Self.Unsubscribe<Combat_ChangeShiftSpeed>(Callback_Combat_ChangeShiftSpeed);
		Core.Self.Unsubscribe<Combat_ChangeTurnScheme>(Callback_Combat_ChangeTurnScheme);
		Core.Self.Unsubscribe<Combat_ChangePriority>(Callback_Combat_ChangePriority);
		Core.Self.Unsubscribe<Combat_CustomScript>(Callback_Combat_CustomScript);
		Core.Self.Unsubscribe<Combat_ForcePositionMove>(Callback_Combat_ForcePositionMove);
		Core.Self.Unsubscribe<Combat_ClearForcePositionMove>(Callback_Combat_ClearForcePositionMove);
		Core.Self.Unsubscribe<Combat_PlayEffect>(Callback_Combat_PlayEffect);
		Core.Self.Unsubscribe<Combat_ChangeAttack>(Callback_Combat_ChangeAttack);
		Core.Self.Unsubscribe<Combat_FollowPath>(Callback_Combat_FollowPath);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectInScene>(Callback_EffectInScene);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickMove>(Callback_InputStickMove);
	}

	private void SetSkillTarget(DCombater target, Collider hitBody)
	{
		if (Core.SearchTarget != null && Core.SearchTarget.Valid && Core.SearchTarget.Alive && !_isCounterAttack)
		{
			_target = Core.SearchTarget;
			hitBody = null;
		}
		else
		{
			_target = target;
		}
		_targetBody = null;
		if (_target != null && _target.Valid && _target.Alive)
		{
			if (hitBody != null)
			{
				_targetBody = hitBody;
			}
			else
			{
				Collider[] hitBodies = _target.BindChar.ActiveModel.HitBodies;
				float num = float.MaxValue;
				for (int i = 0; i < hitBodies.Length; i++)
				{
					float distanceToCollider = Core.BindChar.GetDistanceToCollider(hitBodies[i]);
					if (distanceToCollider < num)
					{
						num = distanceToCollider;
						_targetBody = hitBodies[i];
					}
				}
			}
		}
		Core.SetSkillTarget(_target, hitBody);
	}

	private void ExecOnceTurn(bool begin, bool reverse)
	{
		switch (_turnScheme)
		{
		case EnumTurnScheme.OnceTarget:
		case EnumTurnScheme.ContinualTarget:
			if (CanTurnToTarget())
			{
				Vector3 dir2 = _targetBody.bounds.center - Core.BindChar.Position;
				dir2.y = 0f;
				Core.BindChar.Turn(dir2, SmoothType.Immediate, _isCounterAttack);
			}
			else if (begin)
			{
				Vector3 refDir = Core.attackParams.refDir;
				if (refDir != Vector3.zero)
				{
					Core.Self.BindChar.Turn(refDir, (_turnSmooth > 0) ? _turnSmooth : int.MaxValue);
				}
			}
			break;
		case EnumTurnScheme.ContinualManual:
		case EnumTurnScheme.OnceManual:
		{
			Vector2 vector = Vector2.zero;
			if (Core.Self.InManual)
			{
				vector = ((!reverse) ? MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, Core.BindChar) : (-MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, Core.BindChar)));
			}
			if (begin)
			{
				Core.attackParams.refDir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(vector);
				if (Core.attackParams.refDir != Vector3.zero)
				{
					Core.Self.BindChar.Turn(Core.attackParams.refDir, (_turnSmooth > 0) ? _turnSmooth : int.MaxValue);
				}
			}
			else if (vector != Vector2.zero)
			{
				Vector3 dir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(vector);
				Singleton<DCombatManager>.Get().CreateTurnCmd(Core.Self, dir, 0, Core.Self.StateNum);
			}
			break;
		}
		}
	}

	private bool ComboAttack()
	{
		if (_nextSkillAction != null)
		{
			return Core.Self.RequestAttack(_nextSkillAction, DCombatDefine.SkillInvoke.State);
		}
		return false;
	}

	private bool CanTurnToTarget()
	{
		if (_target != null && _target.IsPlayer && !_target.InManual && _target.Team != null)
		{
			DCombater curCombater = _target.Team.GetCurCombater();
			if (curCombater != null)
			{
				SetSkillTarget(curCombater, null);
			}
		}
		if (_target != null && _target.Valid)
		{
			return _targetBody != null;
		}
		return false;
	}

	private void ActionFinish()
	{
		_actionData = null;
		_moveCanInterrupt = true;
		if (!_canFinish)
		{
			_canFinish = true;
			_inComboAttack = ComboAttack();
			if (!_inComboAttack)
			{
				Singleton<SignalManager>.Get().RaiseAsync<Signal_Input__RefreshAxis>(Array.Empty<object>());
			}
		}
	}

	private void Callback_Combat_PlayAnimation(string actionname)
	{
		CommonModel activeModel = Core.BindChar.ActiveModel;
		activeModel.StopMove(withAction: false);
		activeModel.PlayAnimation(actionname, loop: false, 0f, 0f, AnimationLayer.BaseLayer, Core?.Self);
		_ = _targetBody != null;
		activeModel.ChangeActionMotionRatio(Vector3.one, float.MaxValue);
		ActionName = actionname;
	}

	private void Callback_Combat_AttackPause(float speed, float length)
	{
		Core.Self.ScaleTime(speed, length);
	}

	private void Callback_Combat_FireBullet(string bulletName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, int bulletID, BulletEffectType bulletType, string effName, string effAlias, string effectBindPoint, float speed, int skillId, int actionId)
	{
		Skill skill = Core.attackParams.activeSkillAction.Owner;
		if (skillId > 0)
		{
			skill = Core.Self.BindChar.SkillSystem.GetSkillById(skillId);
		}
		if (!Core.Self.Alive)
		{
			return;
		}
		if (_target != null && _target.IsPlayer && !_target.InManual && _target.Team != null)
		{
			DCombater curCombater = _target.Team.GetCurCombater();
			if (curCombater != null)
			{
				SetSkillTarget(curCombater, null);
			}
		}
		CreateBullet(bulletName, alias, bindPoint, endWithAction, followPos, followRot, bulletID, bulletType, effName, effAlias, effectBindPoint, _target, speed, skill, actionId);
	}

	private void Callback_Combat_PlayEffect(string effName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, bool actionEndStopFollow, bool supporterSetLayer)
	{
		CommonEffect commonEffect = CreateEffect(effName, alias, bindPoint, endWithAction, followPos, followRot, actionEndStopFollow);
		if ((!MonoSingleton<VGMain>.Get().InDevPlay && commonEffect != null) & supporterSetLayer)
		{
			if (Core.Self.IsSupporter)
			{
				Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, 14);
			}
			else
			{
				Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, 28);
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
		_inComboAttack = ComboAttack();
		if (_moveCanInterrupt)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__RefreshAxis>()?.Invoke();
		}
	}

	private void Callback_Combat_EnableJoyStick(bool enable)
	{
		if (enable)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickMove>(Callback_InputStickMove);
		}
		else
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickMove>(Callback_InputStickMove);
		}
	}

	private void Callback_Combat_ComboAttack(SkillAction skillAction)
	{
		_nextSkillAction = skillAction;
		if (_canFinish)
		{
			_inComboAttack = ComboAttack();
		}
	}

	private void Callback_Combat_ChangeAttack(ActionData in_data, SkillAction skillAction, int priorityOffset)
	{
		if (skillAction != null && skillAction.Data != null)
		{
			skillAction.ChangePriority(priorityOffset);
			if (20 + skillAction.Priority > Priority)
			{
				Singleton<SignalManager>.Get().Find<Signal_ChangeAttack>()?.Invoke(in_data);
				Core.Self.RequestAttack(skillAction, DCombatDefine.SkillInvoke.State);
			}
		}
	}

	private void Callback_Combat_FindTarget(DCombatDefine.TargetScheme targetScheme, string alias)
	{
		SetSkillTarget(null, null);
		switch (targetScheme)
		{
		case DCombatDefine.TargetScheme.Hostile:
		{
			SkillAction activeSkillAction2 = Core.attackParams.activeSkillAction;
			List<DCombater> hostile = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(Core.BindChar, withNeutral: true, ref hostile);
			DCombater dCombater2 = Core.FindSkillTarget(activeSkillAction2, hostile, Vector3.zero, out var hitBody3);
			if (dCombater2 == null && MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay && hostile.Count > 0)
			{
				dCombater2 = hostile.get_Item(0);
			}
			SetSkillTarget(dCombater2, hitBody3);
			break;
		}
		case DCombatDefine.TargetScheme.None:
			SetSkillTarget(null, null);
			break;
		case DCombatDefine.TargetScheme.Ally:
		{
			SkillAction activeSkillAction = Core.attackParams.activeSkillAction;
			List<DCombater> allies = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetValidAlliedCombaters(Core.BindChar, ref allies);
			DCombater target2 = Core.FindSkillTarget(activeSkillAction, allies, Vector3.zero, out var hitBody2);
			SetSkillTarget(target2, hitBody2);
			break;
		}
		case DCombatDefine.TargetScheme.Self:
			SetSkillTarget(Core.Self, null);
			break;
		case DCombatDefine.TargetScheme.Specific:
		{
			List<DCombater> combaters2 = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetValidCombatersByCharacterAlias(alias, ref combaters2);
			SetSkillTarget((combaters2.Count > 0) ? combaters2.get_Item(0) : null, null);
			break;
		}
		case DCombatDefine.TargetScheme.Aide:
		{
			List<DCombater> combaters = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetValidCombatersByOwner(Core.Self, ref combaters);
			float num = float.MaxValue;
			DCombater target = null;
			Collider hitBody = null;
			for (int i = 0; i < combaters.Count; i++)
			{
				DCombater dCombater = combaters.get_Item(i);
				Collider[] hitBodies = dCombater.BindChar.ActiveModel.HitBodies;
				for (int j = 0; j < hitBodies.Length; j++)
				{
					float distanceToCollider = Core.BindChar.GetDistanceToCollider(hitBodies[j]);
					if (distanceToCollider < num)
					{
						num = distanceToCollider;
						target = dCombater;
						hitBody = hitBodies[j];
					}
				}
			}
			SetSkillTarget(target, hitBody);
			break;
		}
		case DCombatDefine.TargetScheme.Lord:
			SetSkillTarget(Core.Self.Owner, null);
			break;
		}
	}

	private void Callback_Combat_ChangeShiftSpeed(float speed)
	{
		_shiftSpeed = speed;
		Singleton<SignalManager>.Get().Find<Signal_Input__RefreshAxis>()?.Invoke();
	}

	private void Callback_Combat_ChangeTurnScheme(EnumTurnScheme turn, bool reverse)
	{
		_turnScheme = turn;
		_turnReverse = reverse;
		if (_turnScheme == EnumTurnScheme.ContinualManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__RefreshAxis>()?.Invoke();
			return;
		}
		ExecOnceTurn(begin: false, reverse);
		if (_turnScheme == EnumTurnScheme.Still && Core != null && Core.BindChar != null && Core.BindChar.ActiveModel != null)
		{
			Core.BindChar.ActiveModel.ClearSpin();
		}
	}

	private void Callback_Combat_ChangePriority(int priority)
	{
		_priorityOffset = priority;
	}

	private void Callback_Combat_CustomScript(string scriptName, string funcName)
	{
		this.ExecuteScript(scriptName, funcName);
	}

	private void Callback_Combat_ForcePositionMove(Vector3 destPos, float changeSeconds, Vector3? destRotation = null)
	{
		if (!(Core == null) && !(Core.BindChar == null) && !(Core.BindChar.ActiveModel == null))
		{
			Core.BindChar.ActiveModel.ForceCloseTarget(ActionName, Core.BindChar.Position, destPos, changeSeconds, destRotation);
		}
	}

	private void Callback_Combat_ClearForcePositionMove()
	{
		if (!(Core == null) && !(Core.BindChar == null) && !(Core.BindChar.ActiveModel == null))
		{
			Core.BindChar.ActiveModel.ClearForceCloseTarget();
		}
	}

	private void Callback_InputStickMove(int index, ControlAxisDegree circle, Vector2 axis, Vector2 startPos, Vector2 nowPos)
	{
		Character playerTarget = MonoSingleton<WorldTargetInput>.Get().GetPlayerTarget(index);
		if (!(playerTarget != null) || !(playerTarget == Core.BindChar) || !Core.Self.InManual)
		{
			return;
		}
		Vector3 dir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(axis);
		_ = Core.attackParams.activeSkillAction.Data;
		if (_shiftSpeed != 0f)
		{
			updateShiftSpeed(dir, (_turnScheme == EnumTurnScheme.ContinualManual) ? SmoothType.Immediate : SmoothType.Still);
		}
		else if (_turnScheme == EnumTurnScheme.ContinualManual)
		{
			axis = ((!_turnReverse) ? MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, Core.BindChar) : (-MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, Core.BindChar)));
			dir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(axis);
			if (dir != Vector3.zero)
			{
				Singleton<DCombatManager>.Get().CreateTurnCmd(Core.Self, dir, int.MaxValue, Core.Self.StateNum);
			}
		}
	}

	private void updateShiftSpeed(Vector3 dir, SmoothType smooth)
	{
		if (_shiftSpeed != 0f)
		{
			Character playerTarget = MonoSingleton<WorldTargetInput>.Get().GetPlayerTarget(0);
			if (playerTarget != null && playerTarget == Core.BindChar && Core.Self.InManual)
			{
				Vector3[] dest = new Vector3[1] { playerTarget.Position + dir * _shiftSpeed * 100f };
				Singleton<DCombatManager>.Get().CreateShiftCmd(Core.Self, dest, _shiftSpeed, smooth, Core.Self.StateNum);
			}
		}
	}

	private void Callback_Combat_FollowPath(ActionEvent_followPath in_followPath)
	{
		_followPath = CreateEffect(in_followPath.EffectPath, in_followPath.EffectAlias, in_followPath.EffectBindPoint.ToString(), endWithAction: true, followPos: false, followRot: false, actionEndStopFollow: false);
		if (!(_followPath == null))
		{
			_followPath.SetAsBulletCarrier();
		}
	}
}
