using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIPortableItem : UIEntityWindow
{
	protected class UIB_UIPortableItem
	{
		public ExButton btnMask { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject panelRight { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnMask", out var value);
			btnMask = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value2);
			loopVerticalScrollRect = value2;
			__binding.TryGetVariableValue<GameObject>("panelRight", out var value3);
			panelRight = value3;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value4);
			btnConfirm = value4;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value5);
			btnCancel = value5;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value6);
			btnClose = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPortableItem",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private LoopScrollAdapter<UIN_PortableItem> _loopListHandle;

	private UIN_PortableItemPanel _panel;

	private ItemPortableData _selectedPortableItemData;

	private QuestCornerMarkItemHelper _questItemHelper;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_PortableItem _uiData => _data as UD_PortableItem;

	protected UIB_UIPortableItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIPortableItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_loopListHandle = InitLoopScroll<UIN_PortableItem>(ui.loopVerticalScrollRect, RefreshItem);
		UIN_PortableItem.onItemSelected = OnItemSelected;
		_panel = InitChildNode<UIN_PortableItemPanel>(ui.panelRight);
	}

	protected override void OnHide()
	{
		_questItemHelper.Put2Pool();
		_questItemHelper = null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnBtnCloseClick);
		ui.btnMask.onClick.AddListener(OnBtnCloseClick);
		ui.btnConfirm.onClick.AddListener(OnConfirmClick);
		ui.btnCancel.onClick.AddListener(OnCancelClick);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (!(data is UD_PortableItem uD_PortableItem))
		{
			LogGame.LogError("UIPortableItem 必须传参");
			return;
		}
		_questItemHelper = QuestCornerMarkItemHelper.Create();
		SelectItem(uD_PortableItem.defaultItemData).Forget();
		_loopListHandle.RefillCells(_uiData.portableItems.Count);
	}

	protected override void OnDispose()
	{
		if (UIN_PortableItem.onItemSelected == new Action<ItemPortableData>(OnItemSelected))
		{
			UIN_PortableItem.onItemSelected = null;
		}
	}

	private void OnItemSelected(ItemPortableData data)
	{
		SelectItem(data).Forget();
	}

	private async UniTaskVoid SelectItem(ItemPortableData data)
	{
		_selectedPortableItemData = data;
		_panel.Show();
		_panel.Refresh(data);
		await SendViewItem(data);
		_loopListHandle.RefreshCells();
	}

	private async UniTask SendViewItem(ItemPortableData data)
	{
		await Singleton<ItemModule>.Instance.SendViewPortableItem(data);
	}

	private void RefreshItem(UIN_PortableItem portableItem, int index)
	{
		ItemPortableData itemPortableData = _uiData.portableItems.get_Item(index);
		portableItem.Refresh(itemPortableData, _selectedPortableItemData.cid, _questItemHelper.GetItemQuestType(itemPortableData.cid));
	}

	private void OnBtnCloseClick()
	{
		Close();
	}

	private void OnConfirmClick()
	{
		Switch(_selectedPortableItemData?.id ?? 0);
	}

	private void OnCancelClick()
	{
		Switch(0L);
	}

	private void Switch(long itemId)
	{
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			ItemModule.NetCore.CS_setPortableItem(itemId).Forget();
			Close();
		}
	}
}
