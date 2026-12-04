using System.Collections.Generic;
using cfg.common;

namespace CSnap.Client;

public class StoreRechargeView : StoreViewBase
{
	private MonoStoreRechargeView monoData;

	private const string bgPath = "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Icon_Shop_Recharge.png";

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreRechargeView>();
		}
		monoData.scrollList.Clear();
		Signals.Get<RefreshStoreRechargeRebateUISignal>().AddListener(RefreshData);
		Signals.Get<RefreshStoreRechargeRebateSignal>().Dispatch();
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<RefreshStoreRechargeRebateUISignal>().RemoveListener(RefreshData);
	}

	protected override void SetWindowBg()
	{
		Signals.Get<ChangeStoreWindowBgSignal>().Dispatch(StoreWindowBgState.CustomBg, "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Icon_Shop_Recharge.png");
	}

	private void RefreshData()
	{
		monoData.scrollList.Clear();
		List<RechargeRebate> dataList = PbConfigManager.GetTables().TbRechargeRebate.DataList;
		List<int> list = new List<int>(dataList.Count);
		for (int i = 0; i < dataList.Count; i++)
		{
			list.Add(dataList.get_Item(i).Id);
		}
		if (monoData.scrollList.itemTemplate.GetComponent<ComPayItemCell>() == null)
		{
			monoData.scrollList.itemTemplate.gameObject.AddComponent<ComPayItemCell>();
		}
		monoData.scrollList.UpdateScrollView(list);
	}
}
