using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_RewardShow : UIBase
{
	private static readonly float DELAY_TIME = 0.15f;

	private static readonly float START_TIME = 0.4f;

	public Transform trans_addTo_Middle;

	public Transform trans_addTo_Left;

	public UIGrid grid_addTo_Middle;

	public UIGrid grid_addTo_Left;

	private List<UIComponent_RewardItem> _listComponent = new List<UIComponent_RewardItem>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CreatePreviewRewardList>(Callback_CreateRewardList);
	}

	public override void CloseAnimStart()
	{
		base.OpenAnimStart();
		PlayHideAnim();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CreatePreviewRewardList>(Callback_CreateRewardList);
	}

	public void CB_Close()
	{
		ClearComponent();
		closeMe();
	}

	private void Callback_CreateRewardList(List<VecInt2> listPreview)
	{
		ClearComponent();
		UpdateUI(listPreview);
		PlayShowAnim();
	}

	private void UpdateUI(List<VecInt2> listPreview)
	{
		if (listPreview != null)
		{
			for (int i = 0; i < listPreview.Count; i++)
			{
				VecInt2 vecInt = listPreview.get_Item(i);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(vecInt.x);
				if (data != null)
				{
					CreateComponent(data, vecInt.y);
				}
			}
		}
		if (_listComponent.Count > 6)
		{
			for (int j = 0; j < _listComponent.Count; j++)
			{
				_listComponent.get_Item(j).gameObject.transform.parent = trans_addTo_Left;
			}
			grid_addTo_Left.Reposition();
		}
		else
		{
			for (int k = 0; k < _listComponent.Count; k++)
			{
				_listComponent.get_Item(k).gameObject.transform.parent = trans_addTo_Middle;
			}
			grid_addTo_Middle.Reposition();
		}
	}

	private void CreateComponent(GameData_Item itemData, int count)
	{
		if (itemData == null)
		{
			return;
		}
		UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_addTo_Middle);
		if (!(uIComponent == null))
		{
			bool special = itemData.itemType == 102;
			uIComponent.RefreshData(itemData, count, () =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			}, special);
			uIComponent.PrepareShowAnim();
			_listComponent.Add(uIComponent);
		}
	}

	private void PlayShowAnim()
	{
		if (_listComponent == null)
		{
			return;
		}
		for (int i = 0; i < _listComponent.Count; i++)
		{
			int index = i;
			DelayInvoke(START_TIME + (float)index * DELAY_TIME, () =>
			{
				if (index < _listComponent.Count)
				{
					_listComponent.get_Item(index).PlayShowAnim();
				}
			});
		}
	}

	private void PlayHideAnim()
	{
		if (_listComponent != null)
		{
			for (int i = 0; i < _listComponent.Count; i++)
			{
				_listComponent.get_Item(i).PlayHideAnim();
			}
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}
}
