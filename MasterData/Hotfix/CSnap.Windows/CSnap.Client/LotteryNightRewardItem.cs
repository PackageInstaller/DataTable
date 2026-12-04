#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryNightRewardItem : AUIItemView
{
	private int _id;

	private int _index;

	private int _itemId;

	private int _itemNum;

	private MonoLotteryNightRewardItem01 _monoData;

	private ModelLottery _modelLottery;

	private Action _customOnClick;

	private UIButton _button;

	private const string Ani_Select = "Ani_LotteryNightRewardItem_Select";

	private Animation _animSelect;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryNightRewardItem01>();
		}
		if (_animSelect == null)
		{
			_animSelect = _monoData.goSelect.GetComponent<Animation>();
		}
		_button.onClick.AddListener(OnButtonClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_button.onClick.RemoveListener(OnButtonClick);
	}

	public void SetData(int id, int index)
	{
		_id = id;
		_index = index;
		RefreshUI();
	}

	public void RefreshUI()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_id);
		if (lotteryTable.RewardPool.Length < _index + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{_id}  index;{_index}");
			return;
		}
		int[] array = lotteryTable.RewardPool[_index];
		int num = 0;
		if (lotteryTable.SpecailDisplaymg.Count > _index)
		{
			num = lotteryTable.SpecailDisplaymg.get_Item(_index);
		}
		_itemId = array[0];
		_itemNum = array[1];
		if (num == 0)
		{
			UIUtils.SetActive(_monoData.imgReward.gameObject, flag: true);
			UIUtils.SetActive(_monoData.imgLotteryCellIcon.gameObject, flag: false);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error("items is null  " + _itemId);
			}
			else
			{
				UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgReward);
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.imgReward.gameObject, flag: false);
			UIUtils.SetActive(_monoData.imgLotteryCellIcon.gameObject, flag: true);
			UIUtils.SetImageAsync(num, _monoData.imgLotteryCellIcon);
		}
	}

	private void CheckOwned()
	{
		UIUtils.SetActive(_monoData.goHaveDone, ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(_itemId));
	}

	public void SetState()
	{
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		bool flag = _modelLottery.IsReceived(_id, _index);
		UIUtils.SetActive(_monoData.goReceived, flag);
		CheckOwned();
	}

	public void SetIsSelect(bool isSelect)
	{
		UIUtils.SetActive(_monoData.goSelect, isSelect);
		if (isSelect)
		{
			transform.parent.SetAsLastSibling();
			_animSelect.Play("Ani_LotteryNightRewardItem_Select");
		}
		_button.interactable = !isSelect;
	}

	public void SetOnClick(Action click)
	{
		_customOnClick = click;
	}

	private void OnButtonClick()
	{
		if (_customOnClick != null)
		{
			_customOnClick();
		}
	}
}
