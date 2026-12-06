using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_TipsItem : UIBase
{
	[Header("隐藏道具数量")]
	public int[] HideNumItemIds;

	public int[] HideNumItemTypes;

	[Header("界面高度极值")]
	public int MaxPanelHeight = 1420;

	public int MinPanelHeight = 876;

	[Header("品质显示")]
	public UI2DSprite sprite_itemRarity;

	public UI2DSprite sprite_itemRarity1;

	public Transform trans_starList;

	[Header("道具描述")]
	public UILabel label_itemName;

	public UI2DSprite sprite_itemIcon;

	public UI2DSprite sprite_stampRank;

	public UI2DSprite sprite_stampTitle;

	public UILabel uilable_itemType;

	public UILabel uilable_itemNum;

	public UILabel uilable_timeLimit;

	public UILabel label_itemDesc;

	public UILabel label_itemTips;

	[Header("获取途径")]
	public Transform trans_getWayList;

	public Transform trans_getWayGrid;

	public Transform trans_getWayItem;

	public Transform trans_getWayPanel;

	[Header("GM按钮")]
	public GameObject btn_GM;

	public UIInput uIInput_gm;

	public int ItemIdForLook = -1;

	public UIScrollView scroll_panel;

	public UI2DSprite bg;

	public GameData_Item showItemData;

	private Action _leaveAction;

	private bool needRefreshScrollView;

	private Bounds bounds;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsItem_InitPanel>(InitPanel);
		GLMisc.SetActive(btn_GM, in_enable: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsItem_InitPanel>(InitPanel);
	}

	public void InitPanel(int cItemId, Action leaveAction = null)
	{
		ItemIdForLook = cItemId;
		showItemData = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (showItemData == null)
		{
			closeMe();
			return;
		}
		_leaveAction = leaveAction;
		SetItemIcon();
		RefreshRarity();
		RefreshItemNum();
		RefreshItemDesc();
		RefreshItemWayList();
		bounds = scroll_panel.bounds;
		needRefreshScrollView = true;
	}

	private void SetItemIcon()
	{
		if (showItemData.itemType == 102)
		{
			GLMisc.SetUI2DSprite(sprite_itemIcon, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(showItemData.icon));
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
		else if (showItemData.itemType == 103)
		{
			GLMisc.SetUI2DSprite(sprite_itemIcon, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(showItemData.icon));
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
		else if (showItemData.itemType == 701)
		{
			GLMisc.SetUI2DSprite(sprite_itemIcon, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(showItemData.icon));
			GameData_AbyssStamp abyssStampByCItemId = DataMisc.GetAbyssStampByCItemId(showItemData.ID);
			if (abyssStampByCItemId != null)
			{
				GLMisc.SetUI2DSprite(sprite_stampRank, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(abyssStampByCItemId.stage));
				GLMisc.SetUI2DSprite(sprite_stampTitle, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(abyssStampByCItemId.title));
			}
			else
			{
				GLMisc.SetUI2DSprite(sprite_stampRank, null);
				GLMisc.SetUI2DSprite(sprite_stampTitle, null);
			}
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite_itemIcon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(showItemData.icon));
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
	}

	private void RefreshRarity()
	{
		int rare = showItemData.rare;
		Color rarity = CommonColor.GetRarity(rare);
		rarity.a = sprite_itemRarity.color.a;
		GLMisc.SetColor(sprite_itemRarity, rarity);
		rarity.a = sprite_itemRarity1.color.a;
		GLMisc.SetColor(sprite_itemRarity1, rarity);
		for (int i = 0; i < 5; i++)
		{
			GLMisc.SetActive(trans_starList, "spriteStar" + (i + 1), i < rare);
		}
	}

	private void RefreshItemNum()
	{
		if (HideNumItemIds != null)
		{
			int[] hideNumItemIds = HideNumItemIds;
			for (int i = 0; i < hideNumItemIds.Length; i++)
			{
				if (hideNumItemIds[i] == showItemData.ID)
				{
					GLMisc.SetText(uilable_itemNum, "");
					return;
				}
			}
		}
		if (HideNumItemTypes != null)
		{
			int[] hideNumItemIds = HideNumItemTypes;
			foreach (int num in hideNumItemIds)
			{
				if (showItemData.itemType == num)
				{
					GLMisc.SetText(uilable_itemNum, "");
					return;
				}
			}
		}
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(showItemData.ID);
		GLMisc.SetText(uilable_itemNum, Localization.Get("Prefab_AutoExportText176") + GLMisc.DealItemNum(itemNumber));
	}

	private void RefreshItemDesc()
	{
		GLMisc.SetText(label_itemDesc, GLMisc.ReplaceSpace(showItemData.intro));
		GLMisc.SetText(label_itemTips, GLMisc.ReplaceSpace(showItemData.desc));
		GLMisc.SetText(label_itemName, showItemData.name);
		GLMisc.SetText(uilable_itemType, Localization.Get("UIPop_ItemType" + showItemData.showType));
	}

	private void RefreshItemWayList()
	{
		string[] array = showItemData.gotoUI.Split('|');
		string[] array2 = showItemData.getDesc.Split('|');
		if (array == null || array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			GLMisc.SetActive(trans_getWayPanel, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_getWayPanel, in_enable: true);
		int num = array.Length;
		GLMisc.HideAllChild(trans_getWayGrid);
		for (int i = 0; i < num; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_getWayGrid, i.ToString(), trans_getWayItem);
				string gotoDesc = ((i < array2.Length) ? array2[i] : string.Empty);
				RefreshGetWayItem(childWithClone, array[i], gotoDesc, showItemData.ID);
			}
		}
	}

	private void RefreshGetWayItem(Transform trans, string gotoPath, string gotoDesc, int citemId)
	{
		if (trans == null)
		{
			return;
		}
		string empty = string.Empty;
		string text = string.Empty;
		string[] array = gotoPath.Split(';');
		empty = array[0];
		if (array.Length >= 2)
		{
			text = array[1];
		}
		UINode_GetWayItem component = trans.GetComponent<UINode_GetWayItem>();
		if (component == null)
		{
			return;
		}
		if (text == "-1")
		{
			component.RefreshNoJump(gotoDesc);
		}
		else if (HelperGotoUI.CheckSystemIsOpen(empty, text))
		{
			component.RefreshUnlock(gotoDesc, () =>
			{
				HelperGotoUI.Go(gotoPath + ";" + citemId);
			});
		}
		else
		{
			component.RefreshLock(gotoDesc, () =>
			{
				HelperGotoUI.Go(gotoPath);
			});
		}
	}

	private void RefreshScrollView()
	{
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(scroll_panel.transform);
		if (!(this.bounds == bounds))
		{
			this.bounds = bounds;
			int num = (int)(scroll_panel.panel.finalClipRegion.w - bounds.size.y);
			int value = bg.height - num + 10;
			value = Math.Clamp(value, MinPanelHeight, MaxPanelHeight);
			num = bg.height - value;
			bg.height = value;
			scroll_panel.ResetPosition();
			uiObj_UIContent.transform.localPosition = uiObj_UIContent.transform.localPosition - new Vector3(0f, num / 2, 0f);
		}
	}

	private void LateUpdate()
	{
		if (needRefreshScrollView)
		{
			RefreshScrollView();
		}
	}

	public void ClickGMAdd()
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
