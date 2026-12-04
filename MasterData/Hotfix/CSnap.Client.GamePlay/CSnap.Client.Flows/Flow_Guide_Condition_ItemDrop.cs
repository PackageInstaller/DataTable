using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听道具数量变化", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ItemDrop : Flow_Guide_Condition_Base
{
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_1, "监听的道具id")]
	[Header("监听的道具id")]
	public int itemId;

	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_2, "监听的道具类型")]
	[Header("监听的道具类型")]
	public int itemType;

	private string str = "";

	public override string name
	{
		get
		{
			if (itemType > 0)
			{
				str = $"道具类型id:{itemType}";
			}
			else if (itemId > 0)
			{
				str = $"道具id:{itemId}";
			}
			return "监听道具数量变化 \n" + str + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Log($"[引导][GuideFlowLog][道具Log]【注册道具监听】道具类型id:{itemType} 道具id:{itemId}");
		Signals.Get<OnItemDataChange>().AddListener(CallBack);
		Signals.Get<FlowCheckTreasureChestDataRefresh>().AddListener(CallBack);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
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
					OnSuccess();
					return;
				}
			}
			else if (itemId == item)
			{
				Log($"[引导][GuideFlowLog][道具Log]【道具变化】道具类型id:{itemType} 道具id:{itemId} ");
				OnSuccess();
				return;
			}
		}
		Log($"[引导][GuideFlowLog][道具Log]【道具未变化】道具类型id:{itemType} 道具id:{itemId}");
	}
}
