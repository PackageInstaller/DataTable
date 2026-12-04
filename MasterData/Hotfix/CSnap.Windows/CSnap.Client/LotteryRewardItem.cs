#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryRewardItem : AUIItemView
{
	public enum State
	{
		receive = 1,
		received
	}

	private static readonly string[] BGQUALITYImage = new string[6]
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Atlas/Lottery/Img_Gacha_Bg_5.png",
		"Assets/GameRes/UI/Lobby/Atlas/Lottery/Img_Gacha_Bg_4.png",
		"Assets/GameRes/UI/Lobby/Atlas/Lottery/Img_Gacha_Bg_3.png",
		"Assets/GameRes/UI/Lobby/Atlas/Lottery/Img_Gacha_Bg_2.png"
	};

	private MonoLotteryRewardItem _monoData;

	private UIButton _button;

	private Action _customOnClick;

	private int _itemId;

	private int _itemNum;

	private ModelLottery _modelLottery;

	private int _id;

	private int _index;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryRewardItem>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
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

	public void SetOnClick(Action click)
	{
		_customOnClick = click;
	}

	public void RefreshUI()
	{
		BindUI();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_id);
		if (lotteryTable.RewardPool.Length < _index + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{_id}  index;{_index}");
			return;
		}
		int[] array = lotteryTable.RewardPool[_index];
		_itemId = array[0];
		_itemNum = array[1];
		int num = 2;
		if (array.Length >= 4)
		{
			num = array[3];
		}
		UIUtils.SetImageAsync(BGQUALITYImage[num], _monoData.rawimgBigBg);
		_monoData.rawimgBigBg.SetNativeSize();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("配置访问不到 id:" + _itemId);
			return;
		}
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItem);
		UIUtils.SetActive(_monoData.goNum, _itemNum > 1);
		if (_itemNum > 1)
		{
			_monoData.txtNumber.SetText("×" + UIUtils.Number2String(_itemNum));
		}
	}

	public void SetState()
	{
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		bool flag = _modelLottery.IsReceived(_id, _index);
		UIUtils.SetActive(_monoData.goReceived, flag);
	}

	private void OnButtonClick()
	{
		if (_customOnClick != null)
		{
			_customOnClick();
		}
	}
}
