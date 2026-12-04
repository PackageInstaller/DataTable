#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class PlayerCombatSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private float OutOfCombatRequireTime = 5f;

	public PlayerCombatSystem()
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, PlayerCombatComponent>.value))
	{
	}

	public void Initialize()
	{
		ReadAndInitConfig();
		(GetWorld()?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<FBattleBeHurtMD>(9005u, OnHurt);
	}

	private void ReadAndInitConfig()
	{
		GameConst gameConst = GetWorld()?.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables()?.TbGameConst?.Get(10016);
		if (gameConst == null)
		{
			Log.Error("[PlayerCombatSystem] ReadAndInitConfig | gameconst is null");
		}
		else
		{
			OutOfCombatRequireTime = gameConst.FloatData;
		}
	}

	private void OnHurt(FBattleBeHurtMD battleOnBeHitMD)
	{
		Entity entity = GetWorld()?.GetEntity(battleOnBeHitMD.CasterID);
		Entity entity2 = GetWorld()?.GetEntity(battleOnBeHitMD.SelfID);
		OnHurtRole(entity);
		OnHurtRole(entity2);
	}

	private bool OnHurtRole(Entity? entity)
	{
		if (entity != null && entity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null)
			{
				uint playerEntityId = component.PlayerEntityId;
				Entity entity2 = GetWorld()?.GetEntity(playerEntityId);
				if (entity2 != null)
				{
					GotoInCombatState(entity2);
					return true;
				}
			}
		}
		return false;
	}

	protected override void Execute(Entity entity)
	{
		PlayerCombatComponent playerCombatComponent = entity?.GetComponent<PlayerCombatComponent, Game>();
		if (playerCombatComponent == null)
		{
			Log.Error("[PlayerCombatSystem] Execute | PlayerCombatComponent is null");
		}
		else
		{
			if (playerCombatComponent.GetPlayerCombatState != EPlayerCombatState.InCombat)
			{
				return;
			}
			World world = GetWorld();
			GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
			if (singletonComponent != null && PawnUtil.IsAlive(entity))
			{
				foreach (uint roleEntityId in world.GetEntity(entity.ID).GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
				{
					if (GamePlayStaticUtils.CheckIsVisualPlayerRole(world, roleEntityId))
					{
						singletonComponent.TryGetRoleStatisDetail(roleEntityId).InCombatTime += DeltaTime;
					}
				}
			}
			playerCombatComponent.TimeAfterLastIntoCombat += DeltaTime;
			if (playerCombatComponent.TimeAfterLastIntoCombat > OutOfCombatRequireTime)
			{
				GotoOutOfCombatState(entity, playerCombatComponent);
			}
		}
	}

	private void GotoOutOfCombatState(Entity entity, PlayerCombatComponent comp)
	{
		SetPlayerCombatState(GetWorld(), entity, comp, EPlayerCombatState.OutOfCombat);
		comp.TimeAfterLastIntoCombat = 0f;
		entity.ModifyComponent<PlayerCombatComponent, Game>(1);
	}

	private void GotoInCombatState(Entity entity)
	{
		PlayerCombatComponent playerCombatComponent = entity?.GetComponent<PlayerCombatComponent, Game>();
		if (playerCombatComponent == null)
		{
			Log.Error("[PlayerCombatSystem] GotoInCombatState | PlayerCombatComponent is null");
			return;
		}
		SetPlayerCombatState(GetWorld(), entity, playerCombatComponent, EPlayerCombatState.InCombat);
		playerCombatComponent.TimeAfterLastIntoCombat = 0f;
		entity.ModifyComponent<PlayerCombatComponent, Game>(1);
	}

	public void SetPlayerCombatState(World world, Entity entity, PlayerCombatComponent comp, EPlayerCombatState newState)
	{
		EPlayerCombatState playerCombatState = comp.PlayerCombatState;
		if (playerCombatState != newState)
		{
			comp.PlayerCombatState = newState;
			OnChangePlayerCombatState(world, entity, playerCombatState, newState);
		}
	}

	public void OnChangePlayerCombatState(World world, Entity entity, EPlayerCombatState oldState, EPlayerCombatState newState)
	{
		IMessageSystem messageSystem = world?.GetService<IMessageSystem>("MessageService");
		FOnPlayerBattleStateChange arg = new FOnPlayerBattleStateChange
		{
			PlayerID = entity.ID,
			prevState = oldState,
			newState = newState
		};
		messageSystem?.DoBroadCast(9007u, arg);
	}
}
