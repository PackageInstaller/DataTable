using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BuyIconItem : UIBaseNode
{
	protected class UIB_UIN_BuyIconItem
	{
		public ExImage qualityLine { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExText textname { get; protected set; }

		public ExText textNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("qualityLine", out var value);
			qualityLine = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<ExText>("textname", out var value3);
			textname = value3;
			__binding.TryGetVariableValue<ExText>("textNum", out var value4);
			textNum = value4;
		}
	}

	protected UIB_UIN_BuyIconItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BuyIconItem();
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

	public void Show(int itemCid, int itemNum)
	{
		Show();
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		ui.textname.text = cfgItem.Name;
		ui.textNum.text = string.Format(APIUIMall.ItemNumStyle, itemNum);
		SetImageSprite(ui.qualityLine, APIUIMall.GetImgQualityLinePath(cfgItem.Quality));
		SetImageSprite(ui.icon, cfgItem.IconBig_fullPath);
	}
}
