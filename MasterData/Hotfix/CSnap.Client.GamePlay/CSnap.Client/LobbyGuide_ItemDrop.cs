using System.Collections.Generic;
using CSnap.Client.Flows;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_ItemDrop))]
public class LobbyGuide_ItemDrop : LobbyGuideStepNodeBase
{
	protected int itemId;

	protected int itemType;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		itemId = tbData.IntParam1;
		itemType = tbData.IntParam2;
	}

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		Log($"[引导][GuideFlowLog][道具Log]【注册道具监听】道具类型id:{itemType} 道具id:{itemId}");
		Signals.Get<OnItemDataChange>().AddListener(CallBack);
		Signals.Get<FlowCheckTreasureChestDataRefresh>().AddListener(CallBack);
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Log($"[引导][GuideFlowLog][道具Log]【取消道具监听】道具类型id:{itemType} 道具id:{itemId}");
		Signals.Get<OnItemDataChange>().RemoveListener(CallBack);
		Signals.Get<FlowCheckTreasureChestDataRefresh>().RemoveListener(CallBack);
	}

	private void CallBack(List<uint> itemList)
	{
		foreach (uint item in itemList)
		{
			if (itemType > 0)
			{
				if (PbConfigManager.GetTables().TbItemsBase.Get((int)item).Type == itemType)
				{
					Log($"[引导][GuideFlowLog][道具Log]【道具变化】道具类型id:{itemType} 道具id:{itemId} ");
					DoOutput("Out");
					return;
				}
			}
			else if (itemId == item)
			{
				Log($"[引导][GuideFlowLog][道具Log]【道具变化】道具类型id:{itemType} 道具id:{itemId} ");
				DoOutput("Out");
				return;
			}
		}
		Log($"[引导][GuideFlowLog][道具Log]【道具未变化】道具类型id:{itemType} 道具id:{itemId}");
	}
}
