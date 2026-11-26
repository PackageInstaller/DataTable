using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility.Ecology;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("查找范围内实体", 0)]
[Category("WorldNodes/Functions/WorldRandomEvt")]
[Description("查找范围内的实体，如果没有找到会一直找下去")]
public class FindEntityListToRangeFilter : WorldFlowNode
{
	[Name("筛选的实体id", 0)]
	public BBParameter<int> rangeFilterId;

	[Name("间隔时间", 0)]
	public BBParameter<float> intervalTime;

	[Name("超时时间", 0)]
	public BBParameter<float> timeOut;

	[Name("模板中的index", 0)]
	public BBParameter<int> filterIndex;

	[Name("全组有存活就查找成功", 0)]
	public BBParameter<bool> isAll;

	[Name("最小数量", 0)]
	public BBParameter<int> minCount;

	[Name("最大数量", 0)]
	public BBParameter<int> maxCount;

	[Name("是否需要是大世界状态", 0)]
	public BBParameter<bool> needWorldState;

	[Name("是否不允许有归巢状态Tag的怪", 0)]
	public bool disallowGoHomeTags = true;

	[Name("是否需要是可破坏物满血", 0)]
	public bool needEntityBreakItemFullHp;

	private List<int> m_EntityList = new List<int>();

	private List<Vector3> m_PosList = new List<Vector3>();

	private List<Vector3> m_RotList = new List<Vector3>();

	private FlowOutput m_Success;

	private FlowOutput m_Fail;

	private Flow m_Flow;

	private int m_EcologyId;

	private System.Random random = new System.Random();

	public int GetNeedCount()
	{
		if (minCount == null)
		{
			return 0;
		}
		return minCount.value;
	}

	protected override void RegisterPorts()
	{
		m_Success = AddFlowOutput("成功");
		m_Fail = AddFlowOutput("失败");
		AddValueOutput("查找到的entity列表", () => m_EntityList);
		AddValueOutput("查找到的entity坐标列表", () => m_PosList);
		AddValueOutput("查找到的entity旋转列表", () => m_RotList);
		AddFlowInput("开始查找", (Flow f) =>
		{
			status = Status.Running;
			m_EntityList.Clear();
			m_PosList.Clear();
			m_RotList.Clear();
			m_Flow = f;
			RangeFilterActionData rangeFilterActionData = ClassManager.Get<RangeFilterActionData>();
			rangeFilterActionData.entityCallback = FindEntityListCallback;
			rangeFilterActionData.movePosCallback = FindEntityListPosCallback;
			rangeFilterActionData.moveRotCallback = FindEntityListRotCallback;
			rangeFilterActionData.allMovePosCallback = FindAllPosCallback;
			rangeFilterActionData.allMoveRotCallback = FindAllRotCallback;
			rangeFilterActionData.finishCallback = FindEntityStop;
			rangeFilterActionData.timeOut = timeOut.value;
			rangeFilterActionData.configId = rangeFilterId.value;
			rangeFilterActionData.intervalTime = intervalTime.value;
			rangeFilterActionData.index = filterIndex.value;
			if (isAll.value)
			{
				rangeFilterActionData.maxCount = 0;
				rangeFilterActionData.minCount = 0;
			}
			else
			{
				rangeFilterActionData.maxCount = maxCount.value;
				rangeFilterActionData.minCount = minCount.value;
			}
			if (m_EcologyId != 0)
			{
				AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
				m_EcologyId = 0;
			}
			AzurWorld.EcologyMgr.StartEcology(rangeFilterActionData, out m_EcologyId);
		});
	}

	private void FindEntityListCallback(List<int> entityList)
	{
		m_EntityList = new List<int>(entityList);
		for (int num = m_EntityList.Count - 1; num > 0; num--)
		{
			int index = random.Next(num + 1);
			int value = m_EntityList.get_Item(num);
			m_EntityList.set_Item(num, m_EntityList.get_Item(index));
			m_EntityList.set_Item(index, value);
		}
	}

	private void FindEntityListPosCallback(List<Vector3> posList)
	{
	}

	private void FindEntityListRotCallback(List<Vector3> rotList)
	{
	}

	private void FindAllPosCallback(List<Vector3> posList)
	{
		m_PosList.Clear();
		m_PosList.AddRange(posList);
	}

	private void FindAllRotCallback(List<Vector3> rotList)
	{
		m_RotList.Clear();
		m_RotList.AddRange(rotList);
	}

	private void FindEntityStop(int ecologyId, bool isTimeOut)
	{
		if (m_EcologyId != ecologyId)
		{
			return;
		}
		if (isTimeOut)
		{
			status = Status.Failure;
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
			m_EcologyId = 0;
			m_Fail.Call(m_Flow);
			return;
		}
		RemoveDuplicates();
		if (needEntityBreakItemFullHp)
		{
			bool flag = false;
			for (int num = m_EntityList.Count - 1; num >= 0; num--)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(m_EntityList.get_Item(num));
				if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is WorldItemEntity worldItemEntity && AzurWorld.WorldMapMgr.GetWorldMapUnit(worldItemEntity.GetWorldGuid()) is BreakableItem breakableItem && breakableItem.IsBreakItemFullHp())
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				status = Status.Failure;
				AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
				m_EcologyId = 0;
				m_Fail.Call(m_Flow);
				return;
			}
		}
		if (m_EntityList.Count == 0)
		{
			status = Status.Failure;
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
			m_EcologyId = 0;
			m_Fail.Call(m_Flow);
			return;
		}
		if (m_PosList.Count == 0)
		{
			status = Status.Failure;
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
			m_EcologyId = 0;
			m_Fail.Call(m_Flow);
			return;
		}
		if (m_RotList.Count == 0)
		{
			status = Status.Failure;
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
			m_EcologyId = 0;
			m_Fail.Call(m_Flow);
			return;
		}
		BBParameter<bool> bBParameter = needWorldState;
		if (bBParameter != null && bBParameter.value)
		{
			for (int i = 0; i < m_EntityList.Count; i++)
			{
				EntityHandle entityHandle2 = EntityManager.GetEntity(m_EntityList.get_Item(i));
				if (entityHandle2 != null && entityHandle2.entity != null && entityHandle2.entity is MonsterEntity monsterEntity && (monsterEntity.GetMonsterScene() != EEntityScene.World || monsterEntity.data.BelongGroup == null || monsterEntity.data.BelongGroup.CurrentEnemyState != EWorldEnemyState.World))
				{
					status = Status.Failure;
					AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
					m_EcologyId = 0;
					m_Fail.Call(m_Flow);
					return;
				}
			}
		}
		if (disallowGoHomeTags)
		{
			for (int j = 0; j < m_EntityList.Count; j++)
			{
				EntityHandle entityHandle3 = EntityManager.GetEntity(m_EntityList.get_Item(j));
				if (entityHandle3 != null && entityHandle3.entity != null && (entityHandle3.entity.data.gameplayTagContainer.HasTag("Monster.LosePatience") || entityHandle3.entity.data.gameplayTagContainer.HasTag("Monster.BackHome")))
				{
					status = Status.Failure;
					AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
					m_EcologyId = 0;
					m_Fail.Call(m_Flow);
					return;
				}
			}
		}
		AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
		m_EcologyId = 0;
		status = Status.Success;
		m_Success.Call(m_Flow);
	}

	protected override void OnStop()
	{
		if (m_EcologyId != 0)
		{
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.RangeFilterAction, m_EcologyId);
			m_EcologyId = 0;
		}
	}

	private void RemoveDuplicates()
	{
		HashSet<int> hashSet = new HashSet<int>();
		int count = m_EntityList.Count;
		int num = 0;
		int count2 = m_PosList.Count;
		int num2 = 0;
		int count3 = m_RotList.Count;
		int num3 = 0;
		for (int i = 0; i < count; i++)
		{
			int item = m_EntityList.get_Item(i);
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
				m_EntityList.set_Item(num, m_EntityList.get_Item(i));
				num++;
				if (i < count2)
				{
					m_PosList.set_Item(num2, m_PosList.get_Item(i));
					num2++;
				}
				if (i < count3)
				{
					m_RotList.set_Item(num3, m_RotList.get_Item(i));
					num3++;
				}
			}
		}
		m_EntityList.RemoveRange(num, count - num);
		m_PosList.RemoveRange(num2, count2 - num2);
		m_RotList.RemoveRange(num3, count3 - num3);
	}
}
