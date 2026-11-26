using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取路径中的下一个点", 0)]
[Description("获取路径中的下一个点")]
public class PatrolNextPathIndex : PatrolOneBaseAction
{
	public enum EPatrolType
	{
		DirectSet = -1,
		LinearLoop,
		LoopPingpong,
		Random,
		LinearOnce
	}

	[Name("巡逻类型", 0)]
	[Tooltip("-1: 直接设置 0: 线性循环 1: 往返循环 2: 随机 3: 线性单次")]
	public BBParameter<int> patrolType;

	[Name("和上次不重复 (Random时)", 0)]
	[ShowIf("ShowIsPosIndexNoRepeat", 1, false)]
	public bool isPosIndexNoRepeat;

	[BlackboardOnly]
	[Name("路径点列表", 0)]
	public BBParameter<List<Vector3>> pathPosList;

	[Name("当前路径索引", 0)]
	public BBParameter<int> pathPosNo;

	[BlackboardOnly]
	[Name("下一个路径点", 0)]
	public BBParameter<Vector3> patrolPosition;

	[ShowIf("ShowIsLoopPong", 1, false)]
	public BBParameter<bool> isLoopPong;

	[BlackboardOnly]
	[Name("巡逻是否结束", 0)]
	public BBParameter<bool> isPatrolEnd;

	protected override string info => $"获取下一个路径点 [{pathPosNo}]";

	private int ShowIsPosIndexNoRepeat
	{
		get
		{
			if (patrolType.value != 2)
			{
				return 0;
			}
			return 1;
		}
	}

	private int ShowIsLoopPong
	{
		get
		{
			if (patrolType.value != 1)
			{
				return 0;
			}
			return 1;
		}
	}

	protected override bool OnPlay()
	{
		if (isPatrolEnd.value)
		{
			return false;
		}
		int num = pathPosNo.value;
		List<Vector3> value = pathPosList.value;
		int num2 = value?.Count ?? 0;
		if (num2 == 0)
		{
			isPatrolEnd.value = true;
			return false;
		}
		switch ((EPatrolType)patrolType.value)
		{
		case EPatrolType.DirectSet:
			if (num < 0)
			{
				num = 0;
			}
			else if (num > num2 - 1)
			{
				num = num2 - 1;
			}
			break;
		case EPatrolType.LinearLoop:
			num++;
			if (num >= num2)
			{
				num = 0;
			}
			break;
		case EPatrolType.LoopPingpong:
			if (num2 == 1)
			{
				num = 0;
			}
			else if (!isLoopPong.value)
			{
				num++;
				if (num >= num2)
				{
					num = num2 - 2;
					isLoopPong.value = true;
				}
			}
			else
			{
				num--;
				if (num < 0)
				{
					num = 1;
					isLoopPong.value = false;
				}
			}
			break;
		case EPatrolType.Random:
			if (num2 == 1)
			{
				num = 0;
			}
			else
			{
				if (num2 <= 1)
				{
					break;
				}
				int num3 = num;
				num = Random.Range(0, num2);
				if (isPosIndexNoRepeat && num == num3)
				{
					num++;
					if (num >= num2)
					{
						num = 0;
					}
				}
			}
			break;
		case EPatrolType.LinearOnce:
			num++;
			break;
		}
		if (num >= num2 || num < 0)
		{
			isPatrolEnd.value = true;
			return false;
		}
		pathPosNo.value = num;
		patrolPosition.value = value.get_Item(num);
		return true;
	}
}
