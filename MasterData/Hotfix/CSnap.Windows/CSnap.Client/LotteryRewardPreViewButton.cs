#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryRewardPreViewButton : AUIItemView
{
	private MonoLotteryRewardPreViewButton monoData;

	private int _itemId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryRewardPreViewButton>();
			GetComponent<UIButton>().onClick.AddListener(ClickPreview);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		GetComponent<UIButton>().onClick.RemoveListener(ClickPreview);
	}

	public void SetMouldData(int lotteryId)
	{
		PbConfigManager.GetTables().TbLotteryMould.Get(lotteryId);
	}

	public void SetItem(int itemID)
	{
		_itemId = itemID;
		RefreshUI();
	}

	public void SetIsComplete(bool isComplete)
	{
		if (!(monoData.goHaveDone == null))
		{
			monoData.goHaveDone.SetActive(isComplete);
		}
	}

	private void RefreshUI()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryRewardPreViewButton>();
			GetComponent<UIButton>().onClick.AddListener(ClickPreview);
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + _itemId);
		}
		else if (monoData.txtRewardName != null)
		{
			monoData.txtRewardName.SetTBText(itemsBase.Name);
		}
	}

	private void ClickPreview()
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase != null)
		{
			switch (itemsBase.Type)
			{
			case 105:
			{
				int skinType2 = 0;
				ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, skinType2);
				break;
			}
			case 106:
			{
				int skinType = 1;
				ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, skinType);
				break;
			}
			}
		}
	}
}
