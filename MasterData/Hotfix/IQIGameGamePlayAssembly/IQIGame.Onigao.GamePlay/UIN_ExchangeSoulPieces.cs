using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ExchangeSoulPieces : UIBaseNode
{
	protected class UIB_UIN_ExchangeSoulPieces
	{
		public ExImage image_Icon { get; protected set; }

		public ExText text_Titile { get; protected set; }

		public ExImage image_Bg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExText>("text_Titile", out var value2);
			text_Titile = value2;
			__binding.TryGetVariableValue<ExImage>("image_Bg", out var value3);
			image_Bg = value3;
		}
	}

	protected UIB_UIN_ExchangeSoulPieces ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ExchangeSoulPieces();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(ExchangeItemData exchangeItemData)
	{
		if (exchangeItemData == null)
		{
			LogGame.LogError("灵迹碎片回收列表数据为空");
			return;
		}
		CfgItem cfgItem = TableCenter.item.Get(exchangeItemData.itemCid);
		if (cfgItem == null)
		{
			LogGame.LogError($"灵迹碎片道具配置不存在，itemCid:{exchangeItemData.itemCid}");
			return;
		}
		SetImageSprite(ui.image_Icon, cfgItem.Icon_fullPath);
		SetImageSprite(ui.image_Bg, APICommonItem.GetItemCellQualityIcon(cfgItem.Quality));
		ui.text_Titile.text = exchangeItemData.recycleCount.ToString();
	}
}
