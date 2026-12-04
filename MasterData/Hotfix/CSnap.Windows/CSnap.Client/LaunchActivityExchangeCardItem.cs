using System.Collections;
using Model;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityExchangeCardItem : AUISelectLoopCell
{
	private MonoLaunchActivityExchangeCardItem monoData;

	public int _itemId;

	private int _curCount;

	private MonoQuantitySelectorItem quantitySelector;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityExchangeCardItem>();
		}
		quantitySelector = monoData.QuantitySelectorItem.GetComponent<MonoQuantitySelectorItem>();
		quantitySelector.btnLose.onClick.AddListener(LossValue);
		Signals.Get<CardExchangeMultipleRefreshSignal>().AddListener(Refresh);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		quantitySelector.btnLose.onClick.RemoveListener(LossValue);
		Signals.Get<CardExchangeMultipleRefreshSignal>().RemoveListener(Refresh);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_itemId = (int)((RewardData)dataList.get_Item(index)).id;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		int singleCardCount = ModelFacade4Lobby.GetModel<ModelCardCollect>().GetSingleCardCount(_itemId);
		int cardStage = ModelFacade4Lobby.GetModel<ModelCardCollect>().GetCardStage(_itemId);
		monoData.txtDesc.SetTBText(itemsBase.Name);
		monoData.txtCount.SetText($"{UIUtils.GetLanguageText(506)}:{singleCardCount}");
		monoData.txtPhase.SetText($"{UIUtils.GetLanguageText(194170)}{cardStage}");
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon);
		string path = icon.IconPath;
		if (string.IsNullOrEmpty(icon.IconPath))
		{
			path = icon.SpritePath;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(path);
		if (sprite != null)
		{
			monoData.imgItem.sprite = sprite;
		}
	}

	public override void OnClick()
	{
		base.OnClick();
		ChangeValue(1);
	}

	public void SetSelectCount(int count)
	{
		monoData.goMultSelect.gameObject.SetActive(count > 0);
		monoData.goQuantitySelectorItem.SetActive(count > 0);
		quantitySelector.inputQuantity.text = count.ToString();
		_curCount = count;
	}

	private void LossValue()
	{
		ChangeValue(-1);
	}

	private void ChangeValue(int value)
	{
		Signals.Get<CardExchangeMultipleChoiceSignal>().Dispatch(_itemId, value);
	}

	private void Refresh(int itemid, int addcount)
	{
		if (itemid == _itemId)
		{
			SetSelectCount(_curCount + addcount);
		}
	}
}
