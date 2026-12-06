using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_SuitDecompose : UIBase
{
	public static readonly int SEAT_FILT_MAX = 6;

	public static readonly int STAR_FILT_MAX = 6;

	private static readonly int DECOMPOSE_REWARD_COUNT = 4;

	private static readonly float DECOMPOSISTION_OFFSET = 139.5f;

	public static readonly float SWITCH_SEAT_POS_START = -40f;

	public static readonly float SWITCH_SEAT_POS_OFFSET = 99f;

	[Header("分解列表")]
	public DList_SuitDecompose dList_decompose;

	[Header("筛选器")]
	public UIPop_ItemSorter uiPop_sorter;

	[Header("选中个数")]
	public UILabel uiLabel_count;

	[Header("分解奖励")]
	public UIComponent_item[] arrComponent_item = new UIComponent_item[DECOMPOSE_REWARD_COUNT];

	public GameObject uiObj_decomposition;

	private Ctrl_SuitDecompose _ctrl_decompose;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitDecompose_UpdateProduct>(CallBack_RefreshProduct);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitDecompose_UpdateFilter>(CallBack_RefreshSeatFilter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitDecompose_UpdateSelect>(CallBack_RefreshConsum);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitDecompose_UpdateSuitList>(CallBack_RefreshSuitList);
		_ctrl_decompose = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SuitDecompose>();
		uiPop_sorter.InitData(new List<SortType>
		{
			SortType.Seat,
			SortType.Star
		}, (List<SortType> type, SortOrder order) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitDecompose_ItemSorterClick>()?.Invoke(type, order);
		});
		_ctrl_decompose.RP_GetDecomposeData();
		dList_decompose.InitList();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitDecompose_UpdateProduct>(CallBack_RefreshProduct);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitDecompose_UpdateFilter>(CallBack_RefreshSeatFilter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitDecompose_UpdateSelect>(CallBack_RefreshConsum);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitDecompose_UpdateSuitList>(CallBack_RefreshSuitList);
		Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(1);
	}

	public void CB_QuickSelect()
	{
		_ctrl_decompose.RP_QuickSelect();
	}

	public void CB_Decompose()
	{
		_ctrl_decompose.RP_Decompose();
	}

	public void CB_SetFilter()
	{
		_ctrl_decompose.RP_SetFilter();
	}

	public void CB_SelectAll()
	{
		_ctrl_decompose.RP_SelectSeat(0);
	}

	public void CB_SelectSeat1()
	{
		_ctrl_decompose.RP_SelectSeat(1);
	}

	public void CB_SelectSeat2()
	{
		_ctrl_decompose.RP_SelectSeat(2);
	}

	public void CB_SelectSeat3()
	{
		_ctrl_decompose.RP_SelectSeat(3);
	}

	public void CB_SelectSeat4()
	{
		_ctrl_decompose.RP_SelectSeat(4);
	}

	public void CB_SelectSeat5()
	{
		_ctrl_decompose.RP_SelectSeat(5);
	}

	private void CallBack_RefreshProduct(List<CompItemData> listItemData)
	{
		for (int i = 0; i < arrComponent_item.Length; i++)
		{
			if (i < listItemData.Count)
			{
				GLMisc.SetActive(arrComponent_item[i], in_enable: true);
				arrComponent_item[i].RefreshData(listItemData.get_Item(i));
			}
			else
			{
				GLMisc.SetActive(arrComponent_item[i], in_enable: false);
			}
		}
		Vector3 localPosition = uiObj_decomposition.transform.localPosition;
		localPosition.x = DECOMPOSISTION_OFFSET * (float)(DECOMPOSE_REWARD_COUNT - listItemData.Count);
		uiObj_decomposition.transform.localPosition = localPosition;
	}

	private void CallBack_RefreshSeatFilter(bool[] filter)
	{
	}

	private void CallBack_RefreshConsum(int count)
	{
		uiLabel_count.text = count.ToString();
	}

	private void CallBack_RefreshSuitList()
	{
		dList_decompose.ResetDList();
	}
}
