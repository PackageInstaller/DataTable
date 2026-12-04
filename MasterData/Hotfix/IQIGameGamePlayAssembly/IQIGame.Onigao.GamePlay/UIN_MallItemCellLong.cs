using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallItemCellLong : UIBaseNode
{
	protected class UIB_UIN_MallItemCellLong
	{
		public GameObject nodeCommon { get; protected set; }

		public ExButton cellLong { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("nodeCommon", out var value);
			nodeCommon = value;
			__binding.TryGetVariableValue<ExButton>("cellLong", out var value2);
			cellLong = value2;
		}
	}

	private UIN_MallItemCellCommon mallItemCellCommon;

	private CfgMallItem cfgMallItem;

	protected UIB_UIN_MallItemCellLong ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int mallItemId { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallItemCellLong();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		mallItemCellCommon = InitChildNode<UIN_MallItemCellCommon>(ui.nodeCommon);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.cellLong.onClick.AddListener(OnCellLongClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		mallItemCellCommon = null;
		cfgMallItem = null;
	}

	public void Show(int mallItemId)
	{
		this.mallItemId = mallItemId;
		cfgMallItem = TableCenter.mallItem.Get(this.mallItemId);
		mallItemCellCommon.Show(cfgMallItem);
	}

	private void OnCellLongClick()
	{
		OpenUI<UIBuyPanel>(UD_BuyPanel.Create(mallItemId));
	}
}
