using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class WorldObjStore : BaseStore
{
	public override void Initialize()
	{
	}

	public override void Clear()
	{
	}

	public void InteractObject(int objId, Vector3 targetPos)
	{
		CSWorldMapObjInteract data = ProtoFactory.Get<CSWorldMapObjInteract>();
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjInteract, data, null, isMask: false);
	}

	public virtual void InteractObject(List<CSWorldMapObjInteract.WorldMapObjInteract> result)
	{
		CSWorldMapObjInteract cSWorldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract>();
		cSWorldMapObjInteract.objs.AddRange(result);
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjInteract, cSWorldMapObjInteract, null, isMask: false);
	}

	public virtual void InteractObject(CSWorldMapObjInteract.WorldMapObjInteract result, OnNetMsgCallback callBack = null)
	{
		CSWorldMapObjInteract cSWorldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract>();
		cSWorldMapObjInteract.objs.Add(result);
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjInteract, cSWorldMapObjInteract, callBack, isMask: false);
	}

	public virtual void SyncObjStateData(CSWorldMapObjInteract reqData, OnNetMsgCallback callBack = null)
	{
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjInteract, reqData, callBack);
	}
}
