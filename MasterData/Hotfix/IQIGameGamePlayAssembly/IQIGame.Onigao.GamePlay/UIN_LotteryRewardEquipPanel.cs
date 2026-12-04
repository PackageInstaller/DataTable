using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryRewardEquipPanel : UIBaseNode
{
	protected class UIB_UIN_LotteryRewardEquipPanel
	{
		public ExImage imageClassType { get; protected set; }

		public ExImage imageQualityType { get; protected set; }

		public ExImage imageQualityType2 { get; protected set; }

		public ExText textDesc { get; protected set; }

		public ExRawImage icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageClassType", out var value);
			imageClassType = value;
			__binding.TryGetVariableValue<ExImage>("imageQualityType", out var value2);
			imageQualityType = value2;
			__binding.TryGetVariableValue<ExImage>("imageQualityType2", out var value3);
			imageQualityType2 = value3;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value4);
			textDesc = value4;
			__binding.TryGetVariableValue<ExRawImage>("icon", out var value5);
			icon = value5;
		}
	}

	private int _itemCid;

	protected UIB_UIN_LotteryRewardEquipPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryRewardEquipPanel();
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
		_itemCid = 0;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgLotteryCard cfgLotteryCard)
	{
		Show();
		if (_itemCid != cfgLotteryCard.ItemId)
		{
			_itemCid = cfgLotteryCard.ItemId;
			CfgItem cfgItem = TableCenter.item.Get(cfgLotteryCard.ItemId);
			SetImageSprite(ui.imageClassType, APIUIEquip.GetEquipType(cfgItem.SubType));
			SetImageSprite(ui.imageQualityType, APIUILotteryReward.GetEquipQualityIcon(cfgItem.Quality));
			SetImageSprite(ui.imageQualityType2, APIUILotteryReward.GetEquipQualityIcon2(cfgItem.Quality));
			SetRawImageTexture(ui.icon, cfgItem.EquipCard_fullPath);
			ui.textDesc.text = cfgItem.Describe;
		}
	}
}
