using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class BackpackPanelController : LobbyBasePanelController
{
	private MonoBackpackPanelController monoData;

	private Animator contentCardGroup;

	private Animation contentWarehouse;

	private World currentWorld;

	public static TbPassiveSkillGroup _tbPassiveSkillGroup;

	public static List<CardGroupIconItemView> cardGroupIconItemViewList = new List<CardGroupIconItemView>();

	public static int currentDragItemId;

	public static int currentDragItemIdIndex;

	private TBIcon _tbIcon;

	private TbItemsBase _tbItemsBase;

	private const int contentlayout1ItemCount = 8;

	private const int contentlayout2ItemCount = 12;

	private List<GameObject> warehouseItemList1 = new List<GameObject>();

	private List<GameObject> warehouseItemList2 = new List<GameObject>();

	private IMessageSystem messageService;

	private HudState _hudState = HudState.ShowMiniMap | HudState.FullScreenHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		messageService = currentWorld.GetService<IMessageSystem>("MessageService");
		if (messageService != null)
		{
			messageService.AddListenerCB(40042u, DrawWarehousePanel);
		}
		Tables tables = currentWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (_tbPassiveSkillGroup == null)
		{
			_tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		}
		if (_tbIcon == null)
		{
			_tbIcon = tables.TBIcon;
		}
		if (_tbItemsBase == null)
		{
			_tbItemsBase = tables.TbItemsBase;
		}
		if (!contentCardGroup.enabled)
		{
			contentCardGroup.enabled = true;
		}
		contentCardGroup.Play("Ani_BackpackPanelController_Pland_In");
		DrawWarehousePanel();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		if (messageService != null)
		{
			messageService.RemoveListenerCB(40042u, DrawWarehousePanel);
		}
		if (!contentCardGroup.enabled)
		{
			contentCardGroup.enabled = true;
		}
		contentCardGroup.Play("Ani_BackpackPanelController_Pland_Out");
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	protected override void OnShow()
	{
		base.OnShow();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.ShowBag, value: true);
	}

	protected override void OnHide()
	{
		base.OnHide();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.ShowBag, value: false);
	}

	private void CloseBackpackPanelController()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("BackpackPanelController");
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AttributeDetailsCommonPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("AttributeDetailsCommonPanelController");
		}
	}

	private void CloseAttributeDetailsCommonPanel(bool setClose)
	{
		if (!setClose)
		{
			return;
		}
		foreach (CardGroupIconItemView cardGroupIconItemView in cardGroupIconItemViewList)
		{
			if (cardGroupIconItemView.monoData.imglight.gameObject.activeSelf)
			{
				cardGroupIconItemView.monoData.imglight.gameObject.SetActive(value: false);
			}
		}
	}

	private void DrawWarehousePanel()
	{
		Entity entity = PawnUtil.LocalPlayerEntity(currentWorld);
		Entity playerEntity = PawnUtil.LocalPlayerEntity(currentWorld);
		if (entity == null || playerEntity == null)
		{
			return;
		}
		List<FBackPackItemInfo> backPackItemTypes = new List<FBackPackItemInfo>();
		BackPackUtils.GetEntityBackPackInfo(currentWorld, entity.ID, EBackPackItemType.Item, ref backPackItemTypes);
		List<FBackPackItemInfo> list = new List<FBackPackItemInfo>();
		List<FBackPackItemInfo> list2 = new List<FBackPackItemInfo>();
		foreach (FBackPackItemInfo item in backPackItemTypes)
		{
			if (_tbItemsBase[item.Id].Bag == 2)
			{
				list.Add(item);
			}
			if (_tbItemsBase[item.Id].Bag == 3)
			{
				list2.Add(item);
			}
		}
		CreateWarehouseItem(8, warehouseItemList1, monoData.contentLayout1.transform, list);
		CreateWarehouseItem(12, warehouseItemList2, monoData.contentLayout2.transform, list2);
		monoData.draggridDiscardBg.OnDragInto.RemoveAllListeners();
		monoData.draggridDiscardBg.OnDragInto.AddListener((GameObject go) =>
		{
			BackpackWarehouseItemView component = go.transform.parent.GetComponent<BackpackWarehouseItemView>();
			BackPackUtils.RemoveBackPackItemFromEntity(currentWorld, playerEntity.ID, component.eBackPackItemType, component.itemId);
			DrawWarehousePanel();
		});
	}

	private void CreateWarehouseItem(int itemCount, List<GameObject> warehouseItemList, Transform contentlayout, List<FBackPackItemInfo> warehouseList)
	{
		if (warehouseItemList.Count == 0)
		{
			for (int i = 0; i < itemCount; i++)
			{
				GameObject gameObject = AssetFacade4Battle.InstantiateGameObject("BackpackWarehouseItem", contentlayout);
				gameObject.GetComponent<BackpackWarehouseItemView>().Init();
				warehouseItemList.Add(gameObject);
			}
		}
		for (int j = 0; j < itemCount; j++)
		{
			BackpackWarehouseItemView component = warehouseItemList.get_Item(j).GetComponent<BackpackWarehouseItemView>();
			if (j < warehouseList.Count)
			{
				FBackPackItemInfo fBackPackItemInfo = warehouseList.get_Item(j);
				component.InitData(EBackPackItemType.Item, fBackPackItemInfo.Id, fBackPackItemInfo.Num);
			}
		}
	}

	private void IsShowBackpackWarehouseItem(BackpackWarehouseItemView itemView, bool show)
	{
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoBackpackPanelController>();
			contentCardGroup = monoData.contentCardGroup.GetComponent<Animator>();
			contentWarehouse = monoData.contentWarehouse.GetComponent<Animation>();
		}
		UIUtils.SetActive(monoData.draggridDiscardBg.gameObject, flag: false);
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(CloseBackpackPanelController);
		Signals.Get<CloseAttributeDetailsCommonPanelController>().AddListener(CloseAttributeDetailsCommonPanel);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(CloseBackpackPanelController);
		Signals.Get<CloseAttributeDetailsCommonPanelController>().RemoveListener(CloseAttributeDetailsCommonPanel);
	}
}
