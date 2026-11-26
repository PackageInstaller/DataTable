using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("选择距离最近的满足条件的奇波,将他的位置赋值到黑板")]
[Name("奇波选择", 0)]
public class SelectKiboByCondition : ConditionTask
{
	[Name("距离条件", 0)]
	public BBParameter<float> dis;

	[Name("距离大小关系", 0)]
	public CompareMethod disCompareMethod;

	[Name("血量百分比", 0)]
	public BBParameter<float> hpPer;

	[Name("血量大小关系", 0)]
	public CompareMethod hpPerCompareMethod;

	[Name("阵营选择", 0)]
	public ETargetType kiboCampType;

	[Name("位置", 0)]
	public BBParameter<Vector3> summonPos = Vector3.positiveInfinity;

	private List<EntityHandle> kibos;

	protected override bool OnCheck()
	{
		if (base.entity != null && base.entity.IsValid())
		{
			BaseData data = base.entity.entity.data;
			Vector3 position = data.transform.position;
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(data.campType, kiboCampType);
			if (kibos == null)
			{
				kibos = new List<EntityHandle>();
			}
			else
			{
				kibos.Clear();
			}
			EntityManager.GetKiBoList(targetCampType, kibos);
			if (kibos.Count <= 0)
			{
				summonPos = Vector3.positiveInfinity;
				return false;
			}
			float num = float.MaxValue;
			Entity entity = null;
			for (int num2 = kibos.Count - 1; num2 >= 0; num2--)
			{
				EntityHandle entityHandle = kibos.get_Item(num2);
				if (entityHandle != null && entityHandle.IsValid())
				{
					float hpPercent = (entityHandle.entity.data as AliveData).aliveProperty.hpPercent;
					Vector3 position2 = entityHandle.entity.transform.position;
					bool flag = false;
					switch (hpPerCompareMethod)
					{
					case CompareMethod.EqualTo:
						if (!Mathf.Approximately(hpPercent, hpPer.value))
						{
							flag = true;
						}
						break;
					case CompareMethod.GreaterOrEqualTo:
						if (hpPercent < hpPer.value)
						{
							flag = true;
						}
						break;
					case CompareMethod.GreaterThan:
						if (hpPercent <= hpPer.value)
						{
							flag = true;
						}
						break;
					case CompareMethod.LessOrEqualTo:
						if (hpPercent > hpPer.value)
						{
							flag = true;
						}
						break;
					case CompareMethod.LessThan:
						if (hpPercent >= hpPer.value)
						{
							flag = true;
						}
						break;
					}
					if (flag)
					{
						kibos.RemoveAt(num2);
					}
					else
					{
						float num3 = dis.value * dis.value;
						float num4 = Vector3.SqrMagnitude(position - position2);
						switch (disCompareMethod)
						{
						case CompareMethod.EqualTo:
							if (!Mathf.Approximately(num4, num3))
							{
								flag = true;
							}
							break;
						case CompareMethod.GreaterOrEqualTo:
							if (num4 < num3)
							{
								flag = true;
							}
							break;
						case CompareMethod.GreaterThan:
							if (num4 <= num3)
							{
								flag = true;
							}
							break;
						case CompareMethod.LessOrEqualTo:
							if (num4 > num3)
							{
								flag = true;
							}
							break;
						case CompareMethod.LessThan:
							if (num4 >= num3)
							{
								flag = true;
							}
							break;
						}
						if (flag)
						{
							kibos.RemoveAt(num2);
						}
						else if (num4 < num)
						{
							num = num4;
							entity = entityHandle.entity;
						}
					}
				}
			}
			if (entity != null)
			{
				summonPos.value = entity.transform.position;
				return true;
			}
		}
		summonPos.value = Vector3.positiveInfinity;
		return false;
	}
}
