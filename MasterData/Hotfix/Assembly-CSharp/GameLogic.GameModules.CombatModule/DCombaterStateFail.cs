using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterStateFail : DCombaterState
{
	private ActionData _actionData;

	public override byte Priority => 70;

	public override DCombatDefine.State Type => DCombatDefine.State.Fail;

	public override DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled)
	{
		if (_actionData == null)
		{
			Core.Self.RequestFail();
			return DCombatDefine.State.Null;
		}
		if (Singleton<DCombatActionManager>.Get().UpdateActionData(_actionData, _actionData.IgnoreByCombatTimeScale ? deltaTime_ori : deltaTime_scaled))
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			_actionData = null;
		}
		return Type;
	}

	protected override void Begin()
	{
		Core.Self.Subscribe<Combat_PlayAniamtion>(Callback_Combat_PlayAnimation);
		Core.Self.Subscribe<Combat_FireBullet>(Callback_Combat_FireBullet);
		Core.Self.Subscribe<Combat_RemoveEffect>(Callback_Combat_RemoveEffect);
		Core.Self.Subscribe<Combat_PlayEffect>(Callback_Combat_PlayEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectInScene>(Callback_EffectInScene);
		string failAction = Core.hitParams.failAction;
		if (!string.IsNullOrEmpty(failAction))
		{
			_actionData = Singleton<DCombatActionManager>.Get().GetActionData(Core.BindChar.RemoteSerial, failAction, -1);
		}
		Core.BindChar.ActiveModel.StopMove(withAction: false);
		Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterFail>()?.Invoke(Core.Self);
		if (Core.BindChar.Trait.Check(TagEnum.BOSS) && Core != null && Core.BindChar != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__BOSSFail>()?.Invoke(Core.BindChar.RemoteSerial);
		}
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__FailBegin>()?.Invoke(Core.Self);
		}
		Core.Self.CheckSkillAux(15, Core.Attacker, Core.Self);
		Core.Self.CheckSkillAux(68, Core.Attacker, Core.Self);
	}

	protected override void End()
	{
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__FailEnd>()?.Invoke(Core.Self);
		}
		if (_actionData != null)
		{
			Singleton<DCombatActionManager>.Get().RecycleActionData(_actionData);
			_actionData = null;
		}
		Core.Self.Unsubscribe<Combat_PlayAniamtion>(Callback_Combat_PlayAnimation);
		Core.Self.Unsubscribe<Combat_FireBullet>(Callback_Combat_FireBullet);
		Core.Self.Unsubscribe<Combat_RemoveEffect>(Callback_Combat_RemoveEffect);
		Core.Self.Unsubscribe<Combat_PlayEffect>(Callback_Combat_PlayEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectInScene>(Callback_EffectInScene);
	}

	private void Callback_Combat_PlayAnimation(string actionname)
	{
		Core.BindChar.ActiveModel.PlayAnimation(actionname);
	}

	private void Callback_Combat_FireBullet(string bulletName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, int bulletID, BulletEffectType bulletType, string effName, string effAlias, string effectBindPoint, float speed, int skillId, int actionId)
	{
		if (Core.Self.Valid)
		{
			CreateBullet(bulletName, alias, bindPoint, endWithAction, followPos, followRot, bulletID, bulletType, effName, effAlias, effectBindPoint, null, speed, null, actionId);
		}
	}

	private void Callback_Combat_PlayEffect(string effName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, bool actionEndStopFollow, bool supporterSetLayer)
	{
		CreateEffect(effName, alias, bindPoint, endWithAction, followPos, followRot, actionEndStopFollow);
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
}
