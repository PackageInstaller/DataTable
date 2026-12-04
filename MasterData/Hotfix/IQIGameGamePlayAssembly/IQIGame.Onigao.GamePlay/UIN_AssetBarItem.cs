using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;

namespace IQIGame.Onigao.GamePlay;

public class UIN_AssetBarItem : UIBaseNode
{
	protected class UIB_UIN_AssetBarItem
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

	private int _itemNum;

	protected UIB_UIN_AssetBarItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_AssetBarItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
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

	public void Show(int itemCid)
	{
		_cfgItem = TableCenter.item.Get(itemCid);
		ui.btnAdd.gameObject.SetActive(APICommon.ItemCanBuy(itemCid));
		SetImageSprite(ui.icon, _cfgItem.MoneyIcon_fullPath);
		RefreshItemNumber();
	}

	private void RefreshItemNumber()
	{
		ItemData item;
		if (_cfgItem.Id == 3)
		{
			_itemNum = GameDataCenter.PlayerData.payPoint;
		}
		else if (Singleton<ItemModule>.Instance.TryGetItem(_cfgItem.Id, out item))
		{
			_itemNum = item.num;
		}
		else
		{
			_itemNum = 0;
		}
		ui.textNum.text = APICommon.GetAssetBarItemNumText(_itemNum);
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
		if (itemData.cid == _cfgItem.Id)
		{
			RefreshItemNumber();
		}
	}

	private void OnPlayerInfoChanged(PlayerInfoKey infoKey)
	{
		if (infoKey == PlayerInfoKey.PayPoint)
		{
			RefreshItemNumber();
		}
	}
}
