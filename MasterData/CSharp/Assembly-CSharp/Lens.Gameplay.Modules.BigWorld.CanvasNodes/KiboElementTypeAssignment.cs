using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("奇波元素属性赋值")]
[Name("奇波元素属性赋值", 0)]
public class KiboElementTypeAssignment : ActionTask
{
	public enum ElementTypeSelect
	{
		[InspectorName("离我方本阵最近的奇波的元素")]
		TowerNearestKiBoElementType = 1,
		[InspectorName("场上所有敌方奇波元素中最多的元素")]
		NumMaxElementKiBoElementType
	}

	[Name("属性mask", 0)]
	public BBParameter<int> elementTypeMask = -1;

	[Name("元素赋值策略", 0)]
	public ElementTypeSelect elementTypeSelect = ElementTypeSelect.TowerNearestKiBoElementType;

	protected override void OnExecute()
	{
		switch (elementTypeSelect)
		{
		case ElementTypeSelect.TowerNearestKiBoElementType:
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE)
			{
				elementTypeMask.value = EntityManager.GetTowerNearestKiBoElementType(ECampType.Red);
			}
			else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE)
			{
				ECampType campType2 = entity.entity.data.campType;
				elementTypeMask.value = EntityManager.GetTowerNearestKiBoElementType(campType2);
			}
			else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
			{
				MJLog.LogError("奇波擂台模拟器没有本阵，npc 行为树配置错误");
			}
			break;
		case ElementTypeSelect.NumMaxElementKiBoElementType:
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE)
			{
				elementTypeMask.value = EntityManager.GetNumMaxElementKiBoElementType(ECampType.Red);
			}
			else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
			{
				ECampType campType = entity.entity.data.campType;
				elementTypeMask.value = EntityManager.GetNumMaxElementKiBoElementType(campType);
			}
			break;
		}
	}

	protected override void OnUpdate()
	{
		EndAction(elementTypeMask.value != -1);
	}
}
