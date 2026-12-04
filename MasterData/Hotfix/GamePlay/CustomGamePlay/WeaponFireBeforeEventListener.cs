#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EWeaponFireBefore)]
public class WeaponFireBeforeEventListener : PassiveEventListenerBase
{
	public override bool NeedAntiCheat => true;

	public override void OnEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if ((!NeedAntiCheat || args == null || !CheckAntiCheat(operationID, skillInfo, selfID, senderID, args.AntiCheatCommandArgs)) && CheckCondition(operationID, skillInfo, selfID, senderID, args))
		{
			skillInfo.TryTrigger(_world, new PassiveTriggerParams
			{
				senderId = senderID,
				args = args
			});
		}
	}

	public override void OnRemoveEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		_ = NeedAntiCheat;
		if (CheckCondition(operationID, skillInfo, selfID, senderID, args))
		{
			skillInfo.TryRemove(selfID, senderID, args);
		}
	}

	public override bool CheckAntiCheat(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, AntiCheatCommandArgs? antiArgs)
	{
		if (_world.IsStandalone || antiArgs == null)
		{
			return false;
		}
		if (!(antiArgs is WeaponFireAntiCheatCommandArgs { FireTokenIndex: var fireTokenIndex, WeaponEntityID: var weaponEntityID } weaponFireAntiCheatCommandArgs))
		{
			return false;
		}
		if (fireTokenIndex <= 0 || weaponEntityID == 0)
		{
			return false;
		}
		FireToken fireToken = new FireToken
		{
			PlayerEntityID = 0u,
			FireIndex = fireTokenIndex,
			WeaponEntityId = weaponEntityID
		};
		if (_world.IsRunningClient())
		{
			weaponFireAntiCheatCommandArgs.ResolvedFireToken = fireToken;
			return false;
		}
		if (_world.IsRunningDedicatedServer())
		{
			if (AntiCheatServerUtil.AntiCheat_IsFireHit(_world, fireToken))
			{
				return true;
			}
			_world.GetSingletonComponent<AllAntiCheatStateComponent>(createNew: false);
			return false;
		}
		return false;
	}

	private bool CheckCondition(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (!(args is WeaponFireBeforeCommandArgs weaponFireBeforeCommandArgs))
		{
			Log.Error($"[WeaponFireBeforeEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		int byIndex = EventParamC.GetByIndex(0);
		if (byIndex == 1 && !weaponFireBeforeCommandArgs.IsHitTarget)
		{
			return false;
		}
		if (byIndex == 2 && weaponFireBeforeCommandArgs.IsHitTarget)
		{
			return false;
		}
		return true;
	}
}
