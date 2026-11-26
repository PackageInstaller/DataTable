using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class TranspointRecoverAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u || AzurWorld.playerMgr.myPlayerData.IsFormationAce())
		{
			return;
		}
		foreach (FormationHero value in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
		{
			if (!CheckFormationFullHp(value.GetHeroEntity()))
			{
				CSActiveBehavior cSActiveBehavior = ProtoFactory.Get<CSActiveBehavior>();
				cSActiveBehavior.type = 3u;
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapActiveBehavior, cSActiveBehavior, OnComplete);
				break;
			}
		}
	}

	private bool CheckFormationFullHp(EntityHandle handle)
	{
		if (handle != null && handle.IsValid())
		{
			HeroEntity entity = handle.GetEntity<HeroEntity>();
			bool flag = CheckFullHp(entity);
			PetEntity petEntity = entity.data.petEntity?.GetEntity<PetEntity>();
			if (petEntity != null)
			{
				bool flag2 = CheckFullHp(petEntity);
				return flag & flag2;
			}
			return flag;
		}
		return true;
	}

	private bool CheckFullHp(AliveEntity entity)
	{
		AliveProperty aliveProperty = entity.data.aliveProperty;
		float hp = aliveProperty.hp;
		float maxHp = aliveProperty.maxHp;
		return hp >= maxHp;
	}

	private void OnComplete(int errorCode, object msgData)
	{
		WorldAdapter.ShowFlyMsg("world_csd_hp", isWordsKey: true);
	}
}
