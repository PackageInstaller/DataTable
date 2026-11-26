using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public static class CommonState
{
	public struct StateData
	{
		public uint step;

		public bool complete;

		public uint curHp;

		public WorldObjInteractType interactType;

		public int toolInteractType;

		public int toolInteractCfgId;

		public List<StateData> subStates;
	}

	public static StateData ParseStateData(WorldObj.StateData objState)
	{
		if (objState == null)
		{
			return default;
		}
		StateData result = new StateData
		{
			step = objState.step
		};
		if (objState.ShouldSerializeCurHp())
		{
			result.curHp = objState.curHp;
		}
		result.complete = objState.complete;
		if (objState.childrens != null)
		{
			result.subStates = new List<StateData>(objState.childrens.Count);
			for (int i = 0; i < objState.childrens.Count; i++)
			{
				result.subStates.Add(ParseStateData(objState.childrens.get_Item(i)));
			}
		}
		return result;
	}

	public static StateData ParseFormBinder(ICommonStateBinder binder)
	{
		return new StateData
		{
			step = (uint)binder.StateStep,
			complete = binder.StateComplete
		};
	}

	public static void SyncStateData(int objId, StateData stateData)
	{
		SyncStateData(objId, stateData, Vector3.zero);
	}

	public static void SyncStateData(int objId, StateData stateData, Vector3 targetPos, OnNetMsgCallback callBack = null)
	{
		CSWorldMapObjInteract cSWorldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract>();
		WorldObj worldObj = ProtoFactory.Get<WorldObj>();
		worldObj.objId = (uint)objId;
		worldObj.state_data = ProtoFactory.Get<WorldObj.StateData>();
		ParseStateProtoData(worldObj.state_data, stateData);
		CSWorldMapObjInteract.WorldMapObjInteract worldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract.WorldMapObjInteract>();
		worldMapObjInteract.obj = worldObj;
		worldMapObjInteract.pos = targetPos.ToServerPos();
		worldMapObjInteract.interactType = (uint)stateData.interactType;
		worldMapObjInteract.toolType = stateData.toolInteractType;
		worldMapObjInteract.toolCfgId = (uint)stateData.toolInteractCfgId;
		cSWorldMapObjInteract.objs.Add(worldMapObjInteract);
		StoreManager.GetStore<WorldObjStore>().SyncObjStateData(cSWorldMapObjInteract, callBack);
	}

	public static void ParseStateProtoData(WorldObj.StateData protoData, StateData stateData)
	{
		protoData.step = stateData.step;
		protoData.curHp = stateData.curHp;
		protoData.complete = stateData.complete;
		if (stateData.subStates != null && stateData.subStates.Count > 0)
		{
			for (int i = 0; i < stateData.subStates.Count; i++)
			{
				WorldObj.StateData stateData2 = ProtoFactory.Get<WorldObj.StateData>();
				ParseStateProtoData(stateData2, stateData.subStates.get_Item(i));
				protoData.childrens.Add(stateData2);
			}
		}
	}
}
