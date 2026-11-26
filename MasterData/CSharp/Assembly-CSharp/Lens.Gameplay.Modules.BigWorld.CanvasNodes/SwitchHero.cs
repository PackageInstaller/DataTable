using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Player")]
[Name("切人节点", 0)]
[Description("强制切换到对应index的角色")]
public class SwitchHero : ActionTask
{
	[Name("自己", 0)]
	public BBParameter<EntityWrap> Hero;

	private Dictionary<int, FormationHero> _formation;

	private int _formationCount;

	private PlayerManager playerMgr => AzurWorld.playerMgr;

	protected override void OnExecute()
	{
		if (Hero.isNoneOrNull || Hero.value.entity == null)
		{
			EndAction();
		}
		_formationCount = 0;
		foreach (EntityHandle item in EntityManager.MainPlayer?.GetEntity<PlayerEntity>().data.childEntities)
		{
			if (item.entity is HeroEntity)
			{
				_formationCount++;
			}
		}
		_formation = playerMgr.myPlayerData.formationHeroes;
		if (_formation == null || _formationCount <= 1)
		{
			EndAction();
		}
	}

	protected override void OnUpdate()
	{
		if (playerMgr.myPlayerData.GetIsSwitchInCd())
		{
			return;
		}
		int num = 999;
		int num2 = 999;
		foreach (FormationHero value in _formation.Values)
		{
			if (!(EntityManager.GetAliveEntity(value.heroEntityId)?.entity is AliveEntity { isAlive: not false }))
			{
				continue;
			}
			if (value.heroEntityId == Hero.value.entity.entity.data.entityId)
			{
				num2 = value.index;
				continue;
			}
			if (num == 999)
			{
				num = value.index;
			}
			if (value.index == num2 + 1)
			{
				num = value.index;
				break;
			}
		}
		playerMgr?.myPlayerUnitAdapter?.SwitchFormationMainControlIndex(num);
		EndAction();
	}
}
