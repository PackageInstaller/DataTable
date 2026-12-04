using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class ItemExpirePanelController : APanelController
{
	private enum LanguageID
	{
		Desc = 180005,
		DescAndExchange
	}

	private MonoItemExpirePanelController monoData;

	private ModelItem _modelItem;

	protected override void OnOpen()
	{
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		RefreshUI();
		Signals.Get<ItemExpireSignal>().AddListener(OnItemExpireSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<ItemExpireSignal>().AddListener(OnItemExpireSignal);
		_modelItem.ClearExpire();
	}

	private void RefreshUI()
	{
		monoData.scrollItem.Clear();
		List<RewardData> expireItemList = _modelItem.GetExpireItemList();
		expireItemList.Sort(UIUtils.CommonRewardItemSort);
		bool flag = false;
		for (int i = 0; i < expireItemList.Count; i++)
		{
			RewardData rewardData = expireItemList.get_Item(i);
			if (PbConfigManager.GetTables().TbItemsBase.Get((int)rewardData.id).TimeTransform.Count > 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			monoData.txtDesc.SetText(Util.EnumValue(LanguageID.DescAndExchange));
		}
		else
		{
			monoData.txtDesc.SetText(Util.EnumValue(LanguageID.Desc));
		}
		monoData.scrollItem.UpdateScrollView(expireItemList);
	}

	private void OnItemExpireSignal()
	{
		RefreshUI();
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnConfirmClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemExpirePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
