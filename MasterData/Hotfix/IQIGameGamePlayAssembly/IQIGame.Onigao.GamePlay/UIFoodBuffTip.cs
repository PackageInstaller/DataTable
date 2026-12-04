using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIFoodBuffTip : UIBaseWindow
{
	protected class UIB_UIFoodBuffTip
	{
		public ExButton btnClose { get; protected set; }

		public ExButton btnClose2 { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textNum { get; protected set; }

		public ExText textDesc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButton>("btnClose2", out var value2);
			btnClose2 = value2;
			__binding.TryGetVariableValue<ExImage>("icon", out var value3);
			icon = value3;
			__binding.TryGetVariableValue<ExText>("textName", out var value4);
			textName = value4;
			__binding.TryGetVariableValue<ExText>("textNum", out var value5);
			textNum = value5;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value6);
			textDesc = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFoodBuffTip",
		parentPath = "DefaultUI",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFoodBuffTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFoodBuffTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_FoodBuffTip uD_FoodBuffTip = data as UD_FoodBuffTip;
		Refresh(uD_FoodBuffTip.itemData);
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
		ui.btnClose2.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void Refresh(ItemData itemData)
	{
		SetImageSprite(ui.icon, itemData.cfgData.Icon_fullPath);
		ui.textName.text = itemData.cfgData.Name;
		ui.textNum.text = Math.Max(itemData.cfgData.Durability - itemData.usedNum, 0).ToString();
		ui.textDesc.text = itemData.cfgData.Describe;
	}
}
