using CSnap.Client;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessKillInfoReliableSystem : ClientProcessReliableMsgBaseSystem<DeathInfoReliableMsg>
{
	private bool _hasFirstKill;

	private bool _hasRegisteredListener;

	private GameStateComponent gameState;

	protected override bool ProcessSingleReliableMsg(DeathInfoReliableMsg notify)
	{
		World world = GetWorld();
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		if (!_hasRegisteredListener)
		{
			world.GetService<IMessageSystem>("MessageService")?.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnMatchPhaseChanged);
			_hasRegisteredListener = true;
		}
		if (notify.KilledPlayerEntity != 0)
		{
			PawnUtil.FreshDeadStreakInfo(world, notify.KilledPlayerEntity, notify.DeadStreak);
			PawnUtil.FreshAliveKillInfo(world, notify.KilledPlayerEntity, 0u);
			if (notify.KillerPlayerEntity != 0 && notify.KillerPlayerEntity != notify.KilledPlayerEntity)
			{
				PawnUtil.FreshBountyKillNum(world, notify.KilledPlayerEntity, 0u);
			}
		}
		if (notify.KillerPlayerEntity != 0)
		{
			PawnUtil.FreshKillStreakInfo(world, notify.KillerPlayerEntity, notify.KillerStreak, notify.RequestFrame);
			PawnUtil.FreshAliveKillInfo(world, notify.KillerPlayerEntity, notify.AliveKillNum);
			PawnUtil.FreshBountyKillNum(world, notify.KillerPlayerEntity, notify.BountyKillNum);
		}
		uint localPlayerEntityId = singletonComponent.LocalPlayerEntityId;
		if (GameConfigManager.GetCurModeConfigData(world).DisplayCampIndicatorEanbled && notify.KilledPlayerEntity == localPlayerEntityId)
		{
			Entity entity = GetWorld().GetEntity(notify.KilledPlayerEntity);
			if (entity != null)
			{
				uint num = ((notify.KillCreditRoleEntity != 0) ? notify.KillCreditRoleEntity : notify.KillerEntity);
				if (num != 0 && PawnUtil.IsEntityRole(num))
				{
					LocalPlayerRevengeTargetComponent component = entity.GetComponent<LocalPlayerRevengeTargetComponent, Game>();
					component.OnReset();
					Entity entity2 = GetWorld().GetEntity(num);
					if (entity2 != null)
					{
						RoleAvatarInfoComponent component2 = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
						component.RevengeTargetID = component2.PlayerEntityId;
					}
				}
			}
		}
		if (notify.KillerPlayerEntity == localPlayerEntityId)
		{
			Entity entity3 = GetWorld().GetEntity(notify.KilledPlayerEntity);
			if (entity3 != null)
			{
				PlayerPropertyAvartarComponent component3 = entity3.GetComponent<PlayerPropertyAvartarComponent, Game>();
				if (component3 != null)
				{
					object[] userData = new object[1] { component3.PlayerName };
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(620, userData);
				}
			}
		}
		else if (notify.AssistEntityLst != null && notify.AssistEntityLst.Count > 0)
		{
			foreach (uint item in notify.AssistEntityLst)
			{
				Entity entity4 = world.GetEntity(item);
				if (entity4 == null)
				{
					continue;
				}
				RoleAvatarInfoComponent component4 = entity4.GetComponent<RoleAvatarInfoComponent, Game>();
				if (component4 == null || component4.PlayerEntityId != localPlayerEntityId)
				{
					continue;
				}
				Entity entity5 = GetWorld().GetEntity(notify.KilledPlayerEntity);
				if (entity5 != null)
				{
					PlayerPropertyAvartarComponent component5 = entity5.GetComponent<PlayerPropertyAvartarComponent, Game>();
					if (component5 != null)
					{
						object[] userData2 = new object[1] { component5.PlayerName };
						MonoSingleton<UIViewManager>.Instance.ShowBroadCast(621, userData2);
						break;
					}
				}
			}
		}
		MonoSingleton<UIViewManager>.Instance.ShowKillBroadcast(notify);
		if (notify.KilledPlayerEntity != 0 && TeamUtils.GetTeamGroupPlayerAliveOrDeadCount(world, notify.KilledPlayerEntity).Item1 == 0)
		{
			Entity entity6 = world.GetEntity(notify.KilledPlayerEntity);
			if (entity6 != null)
			{
				uint? num2 = entity6.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId;
				uint? num3 = PawnUtil.LocalPlayerEntity(world)?.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId;
				if (num2.HasValue && num3.HasValue)
				{
					int tipsConfigId = ((num2.Value == num3.Value) ? 623 : 622);
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(tipsConfigId);
				}
			}
		}
		if (notify.IsFirstKill && !_hasFirstKill)
		{
			_hasFirstKill = true;
			Entity entity7 = world.GetEntity(notify.KillerPlayerEntity);
			if (entity7 != null)
			{
				uint? num4 = entity7.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId;
				uint? num5 = PawnUtil.LocalPlayerEntity(world)?.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId;
				if (num4.HasValue && num5.HasValue)
				{
					int tipsConfigId2 = ((num4.Value == num5.Value) ? 600 : 624);
					PlayerPropertyAvartarComponent component6 = entity7.GetComponent<PlayerPropertyAvartarComponent, Game>();
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(tipsConfigId2, component6.PlayerName);
				}
			}
		}
		return true;
	}

	private void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (newValue == EGameMatchPhase.kMatchPhase3)
		{
			_hasFirstKill = false;
		}
	}
}
