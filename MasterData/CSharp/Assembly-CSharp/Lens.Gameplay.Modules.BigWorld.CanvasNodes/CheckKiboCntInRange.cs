using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("判断以自身为中心，一定范围内的友方/敌方奇波（不包括防御塔和水晶）的数量是否满足要求，参数：范围，奇波阵营，奇波数量，大小关系")]
[Name("奇波数量检测", 0)]
public class CheckKiboCntInRange : ConditionTask
{
	[Name("范围", 0)]
	public BBParameter<float> wide;

	[Name("奇波阵营", 0)]
	public ETargetType kiboCampType;

	[Name("奇波数量", 0)]
	public BBParameter<int> cnt;

	[Name("大小关系", 0)]
	public CompareMethod compareMethod;

	private List<EntityHandle> kibos;

	private EEntityType[] entityTypes;

	protected override bool OnCheck()
	{
		if (entity != null && entity.IsValid())
		{
			if (entityTypes == null)
			{
				entityTypes = new EEntityType[2]
				{
					EEntityType.KiBo,
					EEntityType.KiBoMonster
				};
			}
			BaseData data = entity.entity.data;
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(data.campType, kiboCampType);
			if (kibos == null)
			{
				kibos = new List<EntityHandle>();
			}
			else
			{
				kibos.Clear();
			}
			EntityManager.GetKiBoList(targetCampType, entityTypes, kibos);
			Vector3 position = data.transform.position;
			float value = wide.value;
			for (int num = kibos.Count - 1; num >= 0; num--)
			{
				EntityHandle entityHandle = kibos.get_Item(num);
				if (entityHandle != null && entityHandle.IsValid())
				{
					Vector3 position2 = entityHandle.entity.transform.position;
					if (Vector3.SqrMagnitude(position - position2) > value * value)
					{
						kibos.RemoveAt(num);
					}
				}
			}
			int value2 = cnt.value;
			int count = kibos.Count;
			switch (compareMethod)
			{
			case CompareMethod.GreaterThan:
				return count > value2;
			case CompareMethod.GreaterOrEqualTo:
				return count >= value2;
			case CompareMethod.LessThan:
				return count < value2;
			case CompareMethod.LessOrEqualTo:
				return count <= value2;
			case CompareMethod.EqualTo:
				return count == value2;
			}
		}
		return false;
	}
}
