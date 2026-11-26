using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class DungeonPhaseTransferAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		TDWords data = TDWordsTable.GetData(Data.overrideParam.Split(',')[0]);
		if (!string.IsNullOrEmpty(data.title))
		{
			Data.SetLangString(data.words);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u || !int.TryParse(Data.overrideParam.Split(',')[1], out var result))
		{
			return;
		}
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		List<ServerDungeonSceneData> sceneDatas = serverDungeonInfo.sceneDatas;
		int num = -999;
		int pointId = 0;
		switch (result)
		{
		case -1:
		{
			for (int num2 = sceneDatas.Count - 1; num2 > 0; num2--)
			{
				if (sceneDatas.get_Item(num2).sceneId == serverDungeonInfo.curSceneId)
				{
					num = sceneDatas.get_Item(num2 - 1).sceneId;
					break;
				}
			}
			break;
		}
		case 1:
		{
			for (int i = 0; i < sceneDatas.Count - 1; i++)
			{
				if (sceneDatas.get_Item(i).sceneId == serverDungeonInfo.curSceneId)
				{
					num = sceneDatas.get_Item(i + 1).sceneId;
					break;
				}
			}
			break;
		}
		default:
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(result);
			if (data.id != 0)
			{
				int cityId = data.cityId;
				AzurWorld.proxyCenter.RequestTransfer(cityId, result);
			}
			return;
		}
		case 0:
			break;
		}
		if (num != -999)
		{
			CSEnterDungeonScene cSEnterDungeonScene = ProtoFactory.Get<CSEnterDungeonScene>();
			cSEnterDungeonScene.sceneId = (uint)num;
			cSEnterDungeonScene.pointId = pointId;
			NetManager.SendMessage(CSProtoIDType.CSProtoEnterDungeonScene, cSEnterDungeonScene);
			return;
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon)
		{
			AzurWorld.DungeonMgr.ExitDungeon(isProactive: true);
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			AzurWorld.MultipleDungeonMgr.QuitDungeon();
		}
	}
}
