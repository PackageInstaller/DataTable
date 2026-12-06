using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ItemDetail : UIBase
{
	public Transform trans_grid;

	public Transform trans_item;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowMayGetItems>(Callback_ShowMayGetItems);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowMayGetItems>(Callback_ShowMayGetItems);
	}

	private void Callback_ShowMayGetItems(string listCommonItem)
	{
		GLMisc.HideAllChild(trans_grid);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(listCommonItem);
		for (int i = 0; i < list.Count; i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(trans_grid, i.ToString(), trans_item);
			GameData_Item gameDataItem = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(i).x);
			childWithClone.GetComponent<UIComponent_RewardItem>().RefreshData(gameDataItem, list.get_Item(i).y, () =>
			{
				CommonUI.ShowCommonItemTips(gameDataItem);
			});
		}
	}
}
