using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class StandalonePlayerCoinScoreSystem : MatchPhaseSystemBase, IInitializeSystem, ISystem, ICleanupSystem
{
	public void Initialize()
	{
		World world = GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service.AddListenerCB<int, int, float>(3205u, OnFlowAddCoinScore);
				service.AddListenerCB<FKillNotifyInfo>(3206u, OnKillAddScore);
			}
		}
	}

	public void Cleanup()
	{
		World world = GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service.RemoveListenerCB<int, int, float>(3205u, OnFlowAddCoinScore);
				service.RemoveListenerCB<FKillNotifyInfo>(3206u, OnKillAddScore);
			}
		}
	}

	private float GetCoinScoreParam(World _world)
	{
		return 1f;
	}

	private void AddPlayerCoinScore(World world, Entity playerEntity, int coinScore, EEnterBackPackWay enterWay = EEnterBackPackWay.None)
	{
		if (playerEntity != null)
		{
			GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(60004);
			BackPackUtils.ChangeBackPackItemToEntity(world, playerEntity.ID, EBackPackItemType.Item, gameConst.IntData, coinScore, enterWay);
		}
	}

	private void OnFlowAddCoinScore(int _team, int _score, float _forceParam)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		bool flag = _team >= 0;
		uint team_ = (flag ? ((uint)_team) : 0u);
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, entity);
			if (!flag || TeamUtils.CheckFactionTeam(world, team_, teamGroupId))
			{
				float num = ((_forceParam > 0f) ? _forceParam : GetCoinScoreParam(world));
				int coinScore = (int)((float)_score * num);
				AddPlayerCoinScore(world, entity, coinScore, EEnterBackPackWay.FlowAdd);
			}
		}
	}

	private void OnKillAddScore(FKillNotifyInfo _killInfo)
	{
		if (_killInfo.DeathType == EntityDeathType.SilentRemove)
		{
			return;
		}
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(_killInfo.TargetEntityID);
		if (!PawnUtil.IsMonster(entity))
		{
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(entity);
		if (combatActor == null)
		{
			return;
		}
		Entity entity2 = world.GetEntity(_killInfo.KillerEntityId);
		if (PawnUtil.IsRolePawn(entity2))
		{
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, entity2);
			if (playerEntityByRole != null)
			{
				int killCoinScore = combatActor.GetKillCoinScore();
				float coinScoreParam = GetCoinScoreParam(world);
				int coinScore = (int)((float)killCoinScore * coinScoreParam);
				AddPlayerCoinScore(world, playerEntityByRole, coinScore, EEnterBackPackWay.KillJungleMonsters);
			}
		}
	}
}
