using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetPassiveCell : UIBaseNode
{
	protected class UIB_UIN_PetPassiveCell
	{
		public ExImage image { get; protected set; }

		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
		}
	}

	protected UIB_UIN_PetPassiveCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetPassiveCell();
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

	public void Show(int passiveId, bool changeValueColor = false)
	{
		CfgPabilityAttribute cfgPabilityAttribute = TableCenter.pabilityAttribute.Get(passiveId);
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(cfgPabilityAttribute.AttType.get_Item(0));
		SetImageSprite(ui.image, cfgAttribute.Icon_fullPath);
		ui.text.color = (changeValueColor ? Color.red : Color.grey);
		ui.text.text = "+" + APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, cfgPabilityAttribute.AttValve.get_Item(0));
	}
}
