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

	public FlowerPoolHomeBuilding(int _1, int _1, DateTime _1)
		: base(_1, _1, _1)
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

	public override void InitFromConfig(HomeBuildingType _1, params object[] _1)
	{
		base.InitFromConfig(_1);
	}

	public override IEnumerable<RectificationParam> GetRectificationParams()
	{
		List<RectificationParam>  = null;
		List<int> _2 = new List<int>();
		foreach (int allUnlockedNodeId in GetAllUnlockedNodeIds())
		{
			ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(allUnlockedNodeId);
			if (configDataFlowerPoolNodeInfo == null)
			{
				continue;
			}
			foreach (NodeInfo item in configDataFlowerPoolNodeInfo.NodeFunc)
			{
				LogicTools._0024MGb(ref );
				GetNodeFunc(item, ref , ref _2);
			}
		}
		if ( != null)
		{
			return ;
		}
		return ComponentConstDefine.Home.EmptyRectificationParams;
	}

	public bool IsNodeUnlocked(int _1)
	{
		return UnlockNodes.Contains(_1);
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
		List<RectificationParam>  = new List<RectificationParam>();
		List<int> _2 = new List<int>();
		foreach (int allUnlockedNodeId in GetAllUnlockedNodeIds())
		{
			ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(allUnlockedNodeId);
			if (configDataFlowerPoolNodeInfo == null)
			{
				continue;
			}
			foreach (NodeInfo item in configDataFlowerPoolNodeInfo.NodeFunc)
			{
				GetNodeFunc(item, ref , ref _2);
			}
		}
		return _2;
	}

	public void InitSelfData(int _1, DateTime _1, IEnumerable<int> _1)
	{
		ProcessingUnlockNode = _1;
		ProcessingUnlockNodeEndTime = _1;
		UnlockNodes.AddRange(_1);
	}

	public void GmSetNodeUnlockStatus(int _1, bool _1)
	{
		if (_1)
		{
			UnlockNodes.Add(_1);
		}
		else
		{
			UnlockNodes.Remove(_1);
		}
		ProcessingUnlockNode = -1;
		ProcessingUnlockNodeEndTime = DateTime.MaxValue;
		SetDirty();
	}

	public void UnlockFlowerPoolNodeStart(int _1, DateTime _1)
	{
		ProcessingUnlockNode = _1;
		ProcessingUnlockNodeEndTime = _1;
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

	private static void GetNodeFunc(NodeInfo _1, ref List<RectificationParam> _1, ref List<int> _1)
	{
		switch (_1.FuncType)
		{
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_None:
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddPlantProductionQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddPlantProductionQuantity,
				P1 = _1.P1,
				P2 = _1.P2
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddFoodConversionQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddFoodConversionQuantity,
				P1 = _1.P1,
				P2 = _1.P2
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelResourcesQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelResourcesQuantity,
				P1 = _1.P1,
				P2 = _1.P2
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelCharacterExpQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelCharacterExpQuantity,
				P1 = _1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelCharacterSpecialResourcesQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity,
				P1 = _1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddTravelCharacterQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddTravelCharacterQuantity,
				P1 = _1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddLimitedResourcesQuantity:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.AddLimitedResourcesQuantity,
				P1 = _1.P1,
				P2 = _1.P2,
				P3 = _1.P3
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_UnlockOneClickPlant:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.UnlockOneClickPlant,
				P1 = _1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_UnlockOneClickGainPlant:
			_1.Add(new RectificationParam
			{
				Type = RectificationFunctionType.UnlockOneClickGainPlant,
				P1 = _1.P1
			});
			break;
		case FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_UnlockPlantSeed:
			_1.Add(_1.P1);
			break;
		}
	}
}
