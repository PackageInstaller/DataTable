using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EnergyItem : UIBaseNode
{
	protected class UIB_UIN_EnergyItem
	{
		public ExImage icon { get; protected set; }

		public ExText textNum { get; protected set; }

		public ExButton btnAdd { get; protected set; }

		public ExButton btnTip { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textNum", out var value2);
			textNum = value2;
			__binding.TryGetVariableValue<ExButton>("btnAdd", out var value3);
			btnAdd = value3;
			__binding.TryGetVariableValue<ExButton>("btnTip", out var value4);
			btnTip = value4;
		}
	}

	private CfgItem _cfgItem;

	protected UIB_UIN_EnergyItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EnergyItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		if (_cfgItem != null)
		{
			RefreshItemNumber();
		}
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnAdd.onClick.AddListener(OnClickBtnAdd);
		ui.btnTip.onClick.AddListener(OnClickBtnTip);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnItemChanged);
		uiMsgDispatcher.AddListener<PlayerInfoKey>(MsgEventType.PlayerInfoChanged, OnPlayerInfoChanged);
	}

	protected override void OnDispose()
	{
	}

	public void ShowEnergy()
	{
		Show();
		_cfgItem = TableCenter.item.Get(4);
		ui.btnAdd.gameObject.SetActive(APICommon.ItemCanBuy(4));
		SetImageSprite(ui.icon, _cfgItem.MoneyIcon_fullPath);
		RefreshItemNumber();
	}

	private void RefreshItemNumber()
	{
		int itemNum = 0;
		if (Singleton<ItemModule>.Instance.TryGetItem(_cfgItem.Id, out var item))
		{
			itemNum = item.num;
		}
		CfgPlayerLevel cfgPlayerLevel = TableCenter.playerLevel.Get(GameDataCenter.PlayerData.level);
		string assetBarItemNumText = APICommon.GetAssetBarItemNumText(itemNum);
		string assetBarItemNumText2 = APICommon.GetAssetBarItemNumText(cfgPlayerLevel.EnergyMax);
		ui.textNum.text = assetBarItemNumText + "/" + assetBarItemNumText2;
	}

	private void OnClickBtnAdd()
	{
		Singleton<ItemModule>.Instance.BuyItem(_cfgItem.Id);
	}

	private void OnClickBtnTip()
	{
		OpenUI<UIMoneyPanelInfo>(UD_MoneyPanelInfo.NewFromPool().Sync(_cfgItem.Id, transform));
	}

	private void OnItemChanged(ItemData itemData, ItemChangeType type)
	{
		if (itemData.cid == 4)
		{
			RefreshItemNumber();
		}
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key)
	{
		if (key == PlayerInfoKey.Level)
		{
			RefreshItemNumber();
		}
	}
}
