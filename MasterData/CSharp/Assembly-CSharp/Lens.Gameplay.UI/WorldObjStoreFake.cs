using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class WorldObjStoreFake : WorldObjStore
{
	private bool needCallback;

	private OnNetMsgCallback callback;

	public override void InteractObject(List<CSWorldMapObjInteract.WorldMapObjInteract> result)
	{
	}

	public override void InteractObject(CSWorldMapObjInteract.WorldMapObjInteract result, OnNetMsgCallback _callBack = null)
	{
		needCallback = true;
		callback = _callBack;
		callback?.Invoke(0, null);
		FakeDropReward(result);
	}

	public override void SyncObjStateData(CSWorldMapObjInteract reqData, OnNetMsgCallback _callBack = null)
	{
		needCallback = true;
		callback = _callBack;
		callback?.Invoke(0, null);
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
		if (needCallback)
		{
			needCallback = false;
			callback?.Invoke(0, null);
		}
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}

	private void FakeDropReward(CSWorldMapObjInteract.WorldMapObjInteract result)
	{
		Rewards rewards = ProtoFactory.Get<Rewards>();
		rewards.Reset();
		rewards.seq = 0u;
		rewards.src = 120u;
		Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		commonItem.Reset();
		commonItem.itemid = 2u;
		commonItem.itemnum = 800u;
		commonItem.itemtype = 10u;
		rewards.rewards.Add(commonItem);
		Protocal.Cs.CommonItem commonItem2 = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		commonItem2.Reset();
		commonItem2.itemid = 701u;
		commonItem2.itemnum = 2u;
		commonItem2.itemtype = 10u;
		rewards.rewards.Add(commonItem2);
		Protocal.Cs.CommonItem commonItem3 = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		commonItem3.Reset();
		commonItem3.itemid = 402000u;
		commonItem3.itemnum = 3u;
		commonItem3.itemtype = 3u;
		rewards.rewards.Add(commonItem3);
		AzurWorld.DropItemMgr.DropReward(result.pos.ToClientPos(), rewards);
	}
}
