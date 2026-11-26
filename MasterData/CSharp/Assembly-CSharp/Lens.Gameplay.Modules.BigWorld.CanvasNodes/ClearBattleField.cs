using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("清空战场")]
[Name("清空战场", 0)]
public class ClearBattleField : ActionTask
{
	public bool IsClearStaticColliderId;

	[Name("清除的空气墙", 0)]
	public BBParameter<GameObject> boradWallGo;

	[Name("战场生成的静态怪物（非大世界）", 0)]
	public BBParameter<List<int>> staticMonsterIdList;

	protected override string info => "清空战场";

	protected override void OnExecute()
	{
		if (boradWallGo != null && !boradWallGo.isNull && (bool)boradWallGo.value)
		{
			ExternalManager.Destroy(boradWallGo.value);
		}
		entity.entity.Transmit(ETransmitType.ReleaseAirWall, null);
		if (!staticMonsterIdList.isNull)
		{
			List<int> value = staticMonsterIdList.value;
			for (int i = 0; i < value.Count; i++)
			{
				EntityManager.RemoveImmediateEntityWithEntityId(value.get_Item(i));
			}
			staticMonsterIdList.value.Clear();
		}
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
