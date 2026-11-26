using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("还原人物状态(debug)")]
[Name("还原人物状态(debug)", 0)]
public class RevertDebugPlayer : ActionTask
{
	protected override string info => "还原人物状态(debug)";

	protected override void OnExecute()
	{
		if (BattleSimulatorManager.instance.isNoMainControl)
		{
			foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
			{
				formationHero.Value.ClearPetEntity();
				formationHero.Value.ClearHeroEntity();
			}
			EndAction();
			return;
		}
		bool hasNoMain = EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid();
		Vector3 pos = ((!hasNoMain) ? EntityManager.ControllingEntity.entity.data.GetPosition() : Vector3.zero);
		(AzurWorld.playerMgr.myPlayerUnitAdapter as SimulatorPlayerUnitAdapter).isCustom = false;
		(AzurWorld.playerMgr.myPlayerUnitAdapter as SimulatorPlayerUnitAdapter).SwitchSimulatorFormation(() =>
		{
			if (!hasNoMain)
			{
				EntityManager.ControllingEntity.entity.data.SetPosition(pos);
			}
			EndAction();
		});
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
