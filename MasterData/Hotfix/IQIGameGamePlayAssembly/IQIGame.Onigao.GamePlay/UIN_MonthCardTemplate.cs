using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MonthCardTemplate : UIBaseNode
{
	protected class UIB_UIN_MonthCardTemplate
	{
		public GameObject left { get; protected set; }

		public GameObject right { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("left", out var value);
			left = value;
			__binding.TryGetVariableValue<GameObject>("right", out var value2);
			right = value2;
		}
	}

	private UIN_MonthCardCell monthCardNormal;

	private UIN_MonthCardCell monthCardBig;

	protected UIB_UIN_MonthCardTemplate ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MonthCardTemplate();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		monthCardNormal = InitChildNode<UIN_MonthCardCell>(ui.left);
		monthCardBig = InitChildNode<UIN_MonthCardCell>(ui.right);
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

	public void Show(CfgMallType cfgMallType)
	{
		if (TableCenter.mallItem.MallItemMap.TryGetValue(cfgMallType.Id, out var value))
		{
			CfgMallItem cfgMallItem = TableCenter.mallItem.Get(value.get_Item(0));
			CfgMallItem cfgMallItem2 = TableCenter.mallItem.Get(value.get_Item(1));
			monthCardNormal.Show(cfgMallItem);
			monthCardBig.Show(cfgMallItem2);
			Show();
		}
	}
}
