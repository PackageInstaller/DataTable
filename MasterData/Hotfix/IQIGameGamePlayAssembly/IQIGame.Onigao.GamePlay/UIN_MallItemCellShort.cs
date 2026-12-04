using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallItemCellShort : UIBaseNode
{
	protected class UIB_UIN_MallItemCellShort
	{
		public GameObject nodeCommon { get; protected set; }

		public GameObject numNode { get; protected set; }

		public ExText textItemNum { get; protected set; }

		public ExButton cellShort { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("nodeCommon", out var value);
			nodeCommon = value;
			__binding.TryGetVariableValue<GameObject>("numNode", out var value2);
			numNode = value2;
			__binding.TryGetVariableValue<ExText>("textItemNum", out var value3);
			textItemNum = value3;
			__binding.TryGetVariableValue<ExButton>("cellShort", out var value4);
			cellShort = value4;
		}
	}

	private UIN_MallItemCellCommon mallItemCellCommon;

	private CfgMallItem cfgMallItem;

	public int mallItemId { get; private set; }

	protected UIB_UIN_MallItemCellShort ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallItemCellShort();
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
		ui.cellShort.onClick.AddListener(OnClickCellShort);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		mallItemCellCommon = null;
		cfgMallItem = null;
	}

	public void Show(int nMallItemId)
	{
		mallItemId = nMallItemId;
		cfgMallItem = TableCenter.mallItem.Get(mallItemId);
		ui.textItemNum.text = string.Format(APIUIMall.ItemNumStyle, cfgMallItem.ItemNum.get_Item(0));
		mallItemCellCommon.Show(cfgMallItem);
	}

	private void OnClickCellShort()
	{
		OpenUI<UIBuyPanel>(UD_BuyPanel.Create(mallItemId));
	}
}
