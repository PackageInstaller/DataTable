#define LOG_PUBLISH
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace Model;

public class ModelMinion : ModelDerivativeInfoBase
{
	protected override void Ctor()
	{
		base.Ctor();
		Signals.Get<OnSpawnMinion>().AddListener(OnSpawnMinion);
		Signals.Get<OnDeSpawnMinion>().AddListener(OnDeSpawnMinion);
	}

	protected override void Dtor()
	{
		base.Dtor();
		Signals.Get<OnSpawnMinion>().RemoveListener(OnSpawnMinion);
		Signals.Get<OnDeSpawnMinion>().RemoveListener(OnDeSpawnMinion);
	}

	private void OnSpawnMinion(uint entityId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity entity = world.GetEntity(entityId);
		if (entity == null || !entity.HasTag(1024) || !PawnUtil.IsAlive(entity))
		{
			return;
		}
		MinionContextComponent component = entity.GetComponent<MinionContextComponent>();
		if (component == null)
		{
			Log.Error($"[SummonMinion] entity:{entityId} not found MinionContextComponent");
			return;
		}
		uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
		if (component.MasterId == localRoleEntityId)
		{
			FocusEntityId = entityId;
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MinionInfoPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("MinionInfoPanelController");
			}
			else
			{
				Signals.Get<OnFocusMinionChange>().Dispatch();
			}
		}
	}

	private void OnDeSpawnMinion(uint entityId)
	{
		if (entityId != FocusEntityId)
		{
			return;
		}
		FocusEntityId = 0u;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		foreach (uint minionEntityId in entity.GetComponent<RoleDerivativeBindComponent>().MinionEntityIdList)
		{
			Entity entity2 = world.GetEntity(minionEntityId);
			if (entity2 != null && PawnUtil.IsAlive(entity2))
			{
				FocusEntityId = minionEntityId;
				break;
			}
		}
		Signals.Get<OnFocusMinionChange>().Dispatch();
	}
}
