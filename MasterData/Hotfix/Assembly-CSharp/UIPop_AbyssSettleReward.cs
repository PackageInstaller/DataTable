using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_AbyssSettleReward : UIBase
{
	public UIGrid grid_list;

	public Transform trans_item;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssSettleReward_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssSettleReward_RefreshPanel>(CallBack_RefreshPanel);
	}

	private void CallBack_RefreshPanel(int rank)
	{
		GLMisc.HideAllChild(grid_list.transform);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssRank> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_AbyssRank gameData_AbyssRank = dataList.get_Item(i);
			Transform childWithClone = GLMisc.GetChildWithClone(grid_list.transform, i.ToString(), trans_item);
			if (childWithClone != null && gameData_AbyssRank != null)
			{
				childWithClone.GetComponent<UINode_abyssSettleReward>()?.RefreshData(gameData_AbyssRank);
				childWithClone.GetComponent<UINode_abyssSettleReward>()?.RefreshSelf(rank == gameData_AbyssRank.ID);
			}
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
