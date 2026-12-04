using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseGiftItemCell : UIBaseNode
{
	protected class UIB_UIN_ChooseGiftItemCell
	{
		public GameObject cell { get; protected set; }

		public GameObject select { get; protected set; }

		public GameObject cancelSelect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("cell", out var value);
			cell = value;
			__binding.TryGetVariableValue<GameObject>("select", out var value2);
			select = value2;
			__binding.TryGetVariableValue<GameObject>("cancelSelect", out var value3);
			cancelSelect = value3;
		}
	}

	private UIN_OneItem item;

	protected UIB_UIN_ChooseGiftItemCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseGiftItemCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		item = InitChildNode<UIN_OneItem>(ui.cell);
		item.SetOpenBaseTip(isOpen: false);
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
		if (!item.Show(itemCid, itemNum))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}
}
