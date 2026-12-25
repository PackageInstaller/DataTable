using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class FlowerPoolHomeBuilding : HomeBuilding, IFlowerPoolHomeBuilding, IHomeBuilding, IRectificationFuncParamProvider
{
	public int ProcessingUnlockNode { get; private set; }

	public List<int> UnlockNodes { get; private set; }

	public DateTime ProcessingUnlockNodeEndTime { get; private set; }

	public FlowerPoolHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
		InitDataMember();
	}

	public FlowerPoolHomeBuilding()
	{
		InitDataMember();
	}

	public bool IsInProcessingNodeUnlock()
	{
		if (ProcessingUnlockNode != -1)
		{
			return true;
		}
		return false;
	}

	public override void InitFromConfig(HomeBuildingType p1, params object[] p2)
	{
		base.InitFromConfig(p1);
	}

	public override IEnumerable<RectificationParam> GetRectificationParams()
	{
		List<RectificationParam> p = null;
		List<int> p2 = new List<int>();
		foreach (int allUnlockedNodeId in GetAllUnlockedNodeIds())
		{
			ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(allUnlockedNodeId);
			if (configDataFlowerPoolNodeInfo == null)
			{
				continue;
			}
			foreach (NodeInfo item in configDataFlowerPoolNodeInfo.NodeFunc)
			{
				LogicTools._0024vhb(ref p);
				GetNodeFunc(item, ref p, ref p2);
			}
		}
		if (p != null)
		{
			return p;
		}
		return ComponentConstDefine.Home.EmptyRectificationParams;
	}

	public bool IsNodeUnlocked(int p1)
	{
		return UnlockNodes.Contains(p1);
	}

	public int GetProcessingUnlockNode()
	{
		return ProcessingUnlockNode;
	}

	public DateTime GetProcessingUnlockNodeEndTime()
	{
		return ProcessingUnlockNodeEndTime;
	}

	public IEnumerable<int> GetAllUnlockedNodeIds()
	{
		List<int> list = new List<int>();
		list.AddRange(UnlockNodes);
		return list;
	}

	public IList<int> GetUnlockedPlantSeedIds()
	{
		List<RectificationParam> p = new List<RectificationParam>();
		List<int> p2 = new List<int>();
		foreach (int allUnlockedNodeId in GetAllUnlockedNodeIds())
		{
			ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(allUnlockedNodeId);
			if (configDataFlowerPoolNodeInfo == null)
			{
				continue;
			}
			foreach (NodeInfo item in configDataFlowerPoolNodeInfo.NodeFunc)
			{
				GetNodeFunc(item, ref p, ref p2);
			}
		}
		return p2;
	}

	public void InitSelfData(int p1, DateTime p2, IEnumerable<int> p3)
	{
		ProcessingUnlockNode = p1;
		ProcessingUnlockNodeEndTime = p2;
		UnlockNodes.AddRange(p3);
	}

	public void GmSetNodeUnlockStatus(int p1, bool p2)
	{
		if (p2)
		{
			UnlockNodes.Add(p1);
		}
		else
		{
			UnlockNodes.Remove(p1);
		}
		ProcessingUnlockNode = -1;
		ProcessingUnlockNodeEndTime = DateTime.MaxValue;
		SetDirty();
	}

	public void UnlockFlowerPoolNodeStart(int p1, DateTime p2)
	{
		ProcessingUnlockNode = p1;
		ProcessingUnlockNodeEndTime = p2;
		SetDirty();
	}

	public void UnlockFlowerPoolNodeEnd()
	{
		UnlockNodes.Add(ProcessingUnlockNode);
		ProcessingUnlockNode = -1;
		ProcessingUnlockNodeEndTime = DateTime.MaxValue;
		SetDirty();
	}

	public void CancelUnlockingFlowerPoolNode()
	{
		ProcessingUnlockNode = -1;
		ProcessingUnlockNodeEndTime = DateTime.MaxValue;
		SetDirty();
	}

	private void InitDataMember()
	{
		ProcessingUnlockNode = -1;
		UnlockNodes = new List<int>();
		ProcessingUnlockNodeEndTime = DateTime.MaxValue;
	}

	private static void GetNodeFunc(NodeInfo p1, ref List<RectificationParam> p2, ref List<int> p3)
	{
		switch (p1.FuncType)
		{
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_None:
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddPlantProductionQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddPlantProductionQuantity,
				P1 = p1.P1,
				P2 = p1.P2
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddFoodConversionQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddFoodConversionQuantity,
				P1 = p1.P1,
				P2 = p1.P2
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelResourcesQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelResourcesQuantity,
				P1 = p1.P1,
				P2 = p1.P2
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelCharacterExpQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelCharacterExpQuantity,
				P1 = p1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelCharacterSpecialResourcesQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity,
				P1 = p1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelCharacterQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelCharacterQuantity,
				P1 = p1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddLimitedResourcesQuantity:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddLimitedResourcesQuantity,
				P1 = p1.P1,
				P2 = p1.P2,
				P3 = p1.P3
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_UnlockOneClickPlant:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.UnlockOneClickPlant,
				P1 = p1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_UnlockOneClickGainPlant:
			p2.Add(new RectificationParam
			{
				Type = RectificationFunctionType.UnlockOneClickGainPlant,
				P1 = p1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_UnlockPlantSeed:
			p3.Add(p1.P1);
			break;
		}
	}
}
