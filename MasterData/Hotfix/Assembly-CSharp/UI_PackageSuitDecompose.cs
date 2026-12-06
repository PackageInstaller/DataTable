using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_PackageSuitDecompose : UIBase
{
	public static readonly string SUIT_DECOMPOSE_DISCARD_SELECT = "SuitDecomposeDiscardSelect";

	[Header("魂迹列表")]
	public DList_PackageSuit DListBackPackSuit;

	[Header("道具详情")]
	public UIPanel uiPanel_detail;

	public UILabel uiLabel_seat;

	public UI2DSprite sprite_rarity;

	public UI2DSprite sprite_rarityPoint;

	public UI2DSprite sprite_icon;

	public Transform trans_starList;

	public UILabel label_itemName;

	public UILabel label_level;

	public Transform trans_lock;

	public Transform trans_unlock;

	public UILabel uiLabel_desc;

	public UILabel uiLabel_groupName;

	public Transform trans_groupEffectPanel;

	public UILayoutTable uiLayout_table;

	public GameObject ownObj;

	public GameObject emptyObj;

	[Header("属性界面")]
	public UILabel label_mainAttrName;

	public UILabel label_mainAttrValue;

	public UIGrid uiGrid_extraAttr;

	public Transform trans_viceAttrItem;

	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoValue = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("装备锁定弹窗")]
	public GameObject uiObj_lockTip;

	[Header("弃置")]
	public GameObject uiObj_discard;

	public UI2DSprite uiSprite_discardRarity;

	public GameObject uiObj_discardActive;

	public GameObject uiObj_discardInactive;

	[Header("排序")]
	public UIInst_Sort _uiInst_sort;

	private List<CompSuitData> _suitData = new List<CompSuitData>();

	private Ctrl_BackPackSuit _ctrlBackPackSuit;

	private bool[] _seats = new bool[6] { true, false, false, false, false, false };

	private bool[] _stars = new bool[6] { true, false, false, false, false, false };

	private List<int> _suits = new List<int>();

	private CompSuitData _currSuitData;

	private PackageSuitFilterData _suitFilter;

	private SortType _type = SortType.Star;

	private SortOrder _order;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PackageSuit_Decompose_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PackageSuit_Decompose_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PackageSuit_Decompose_Discard>(CallBack_DiscardSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PackageSuit_Decompose_ConfirmQuickSelect>(CallBack_ConfirmQuickSetting);
		_ctrlBackPackSuit = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BackPackSuit>();
		_suitFilter = new PackageSuitFilterData(null, new FiltType[2]
		{
			FiltType.Star,
			FiltType.Seat
		}, null, () =>
		{
			RefreshFiltData(_suitFilter.Filters);
			RefreshData();
		});
		_uiInst_sort.Init(new List<SortType>
		{
			SortType.Star,
			SortType.Seat
		}, new List<string>
		{
			GLMisc.GetSortTypeText(SortType.Star),
			GLMisc.GetSortTypeText(SortType.Seat)
		}, RefreshSortData, _order, (_type != SortType.Star) ? ((_type == SortType.Level) ? 1 : 2) : 0);
		GLMisc.SetActive(trans_viceAttrItem.gameObject, in_enable: false);
		RefreshData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PackageSuit_Decompose_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PackageSuit_Decompose_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PackageSuit_Decompose_Discard>(CallBack_DiscardSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PackageSuit_Decompose_ConfirmQuickSelect>(CallBack_ConfirmQuickSetting);
		Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(1);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_AutoExportText573", PrefabName);
	}

	public void CB_ClickLockBtn()
	{
		if (_currSuitData.Valid())
		{
			Singleton<EquipManager>.Get().UnlockEquip(_currSuitData.Proto.itemId, () =>
			{
				RefreshLock(isLock: false);
			}, () =>
			{
			});
		}
	}

	public void CB_ClickUnlockBtn()
	{
		if (_currSuitData.Valid())
		{
			Singleton<EquipManager>.Get().LockEquip(_currSuitData.Proto.itemId, () =>
			{
				RefreshLock(isLock: true);
			}, () =>
			{
			});
		}
	}

	public void CB_Discard()
	{
		_ctrlBackPackSuit.RP_Discard(_currSuitData);
	}

	public void CB_Filter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()(_suitFilter);
	}

	public void RP_SetQuickSelect()
	{
		bool flag = PlayerPrefs.HasKey(SUIT_DECOMPOSE_DISCARD_SELECT) && PlayerPrefs.GetInt(SUIT_DECOMPOSE_DISCARD_SELECT) == 1;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_QuickDecompose });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_RefreshQuickSelect>()?.Invoke(flag);
	}

	public void RP_QuickSelect()
	{
		DListBackPackSuit.RefreshQuickSelect();
	}

	private void RefreshFiltData(Dictionary<FiltType, List<int>> dictfilttype)
	{
		_seats = new bool[7] { true, false, false, false, false, false, false };
		_stars = new bool[6] { true, false, false, false, false, false };
		_suits.Clear();
		foreach (KeyValuePair<FiltType, List<int>> item in dictfilttype)
		{
			if (item.Key == FiltType.Star)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					_stars[item.Value.get_Item(i)] = true;
					_stars[0] = false;
				}
			}
			else if (item.Key == FiltType.Seat)
			{
				for (int j = 0; j < item.Value.Count; j++)
				{
					_seats[item.Value.get_Item(j)] = true;
					_seats[0] = false;
				}
			}
			else if (item.Key == FiltType.Suit)
			{
				_suits = item.Value;
			}
		}
	}

	private void RefreshSortData(SortType arg1, SortOrder arg2)
	{
		_type = arg1;
		_order = arg2;
		RefreshData();
	}

	private void CallBack_RefreshData(CompSuitData compdata)
	{
		_currSuitData = compdata;
		if (_currSuitData.Valid())
		{
			GLMisc.SetActive(uiObj_discard, in_enable: true);
			GLMisc.SetActive(ownObj, in_enable: true);
			GLMisc.SetActive(emptyObj, in_enable: false);
			GLMisc.SetActive(uiObj_lockTip, _currSuitData.Proto.locked == 1);
			RefreshItemData(_currSuitData.Item, _currSuitData.Proto.level - 1);
			RefreshLock(_currSuitData.Proto.locked == 1);
			uiSprite_discardRarity.color = CommonColor.GetRarity(_currSuitData.Rarity);
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(_currSuitData.Proto.itemId);
			GLMisc.SetActive(uiObj_discardActive, discardFlag);
			GLMisc.SetActive(uiObj_discardInactive, !discardFlag);
			RefreshAttr();
			int suitGroupActiveCount = GLMisc.GetSuitGroupActiveCount(_currSuitData);
			RefreshGroupEffect(_currSuitData.Group, suitGroupActiveCount);
			sprite_rarity.color = CommonColor.GetRarity(_currSuitData.Rarity);
			Color rarity = CommonColor.GetRarity(_currSuitData.Rarity);
			sprite_rarityPoint.color = new Color(rarity.r, rarity.g, rarity.b, sprite_rarityPoint.color.a);
		}
		else
		{
			GLMisc.SetActive(uiObj_discard, in_enable: false);
			GLMisc.SetActive(uiObj_lockTip, in_enable: false);
			GLMisc.SetActive(ownObj, in_enable: false);
			GLMisc.SetActive(emptyObj, in_enable: true);
		}
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel_detail);
	}

	private void CallBack_InitData()
	{
		RefreshData();
	}

	private void CallBack_DiscardSuit(long itemId, bool isDiscard)
	{
		if (_currSuitData.Valid() && _currSuitData.Proto.itemId == itemId)
		{
			RefreshDiscard(itemId, isDiscard);
		}
	}

	private void CallBack_ConfirmQuickSetting(List<int> stars, bool enabled)
	{
		DListBackPackSuit.RefreshQuickSelectSetting(stars, enabled);
	}

	private void RefreshData()
	{
		_suitData = _ctrlBackPackSuit.GetSuitDatas(_seats, _stars, _suits);
		FilterSuitData();
		SortOrder();
		DListBackPackSuit.PreInitData(_suitData);
		DListBackPackSuit.InitList();
	}

	private void SortOrder()
	{
		bool localOrder = _order == GameLogic.UI.SortOrder.Ascend;
		if (_type == SortType.Star)
		{
			_suitData.Sort((CompSuitData left, CompSuitData right) =>
			{
				if (left.Item.rare > right.Item.rare)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Item.rare == right.Item.rare)
				{
					return 0;
				}
				return (!localOrder) ? 1 : (-1);
			});
		}
		else if (_type == SortType.Level)
		{
			_suitData.Sort((CompSuitData left, CompSuitData right) =>
			{
				if (left.Proto.level > right.Proto.level)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Proto.level == right.Proto.level)
				{
					return 0;
				}
				return (!localOrder) ? 1 : (-1);
			});
		}
		else
		{
			if (_type != SortType.Seat)
			{
				return;
			}
			_suitData.Sort((CompSuitData left, CompSuitData right) =>
			{
				if (left.Suit.seat > right.Suit.seat)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Suit.seat == right.Suit.seat)
				{
					return 0;
				}
				return (!localOrder) ? 1 : (-1);
			});
		}
	}

	private void FilterSuitData()
	{
		List<CompSuitData> list = new List<CompSuitData>(_suitData);
		_suitData.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			CompSuitData compSuitData = list.get_Item(i);
			if (!(compSuitData.Owner != null) && !CheckUp(compSuitData))
			{
				_suitData.Add(compSuitData);
			}
		}
	}

	private bool CheckUp(CompSuitData compSuitData)
	{
		if (compSuitData.Proto.level <= 1 && compSuitData.Proto.curexp <= 0)
		{
			return compSuitData.Item.canSell == 1;
		}
		return true;
	}

	private void RefreshItemData(GameData_Item itemData, int level)
	{
		GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon));
		int num = ((itemData.rare == 0) ? 1 : itemData.rare);
		GLMisc.SetText(label_level, "+" + level);
		for (int i = 0; i < 5; i++)
		{
			GLMisc.SetActive(trans_starList, "spriteStar" + (i + 1), i < num);
		}
		GLMisc.SetText(label_itemName, itemData.name);
		GLMisc.SetText(uiLabel_desc, itemData.desc);
		GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemData.ID);
		GLMisc.SetText(uiLabel_seat, string.Format(Localization.Get("UIPop_TipsSuitSeat"), equipSuit.seat));
	}

	private void RefreshAttr()
	{
		RefreshMainAttr();
		RefreshViceAttr();
	}

	private void RefreshMainAttr()
	{
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(_currSuitData.Proto.attr, _currSuitData.Proto.level, _currSuitData.Rarity);
		GLMisc.SetText(label_mainAttrName, GLMisc.GetAttributeTitle(suitMainAttribute.x));
		GLMisc.SetText(label_mainAttrValue, GLMisc.GetAttributeValueText(suitMainAttribute.x, suitMainAttribute.y));
	}

	private void RefreshViceAttr()
	{
		for (int i = 0; i < uiGrid_extraAttr.transform.childCount; i++)
		{
			GLMisc.SetActive(uiGrid_extraAttr.transform.GetChild(i).gameObject, in_enable: false);
		}
		List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(_currSuitData.Proto.entrys, _currSuitData.Rarity, _currSuitData.Proto.level, 0);
		List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(_currSuitData.Proto.entrys_echo, _currSuitData.Rarity, _currSuitData.Proto.level, 0);
		for (int j = 0; j < suitExtraAttribute.Count; j++)
		{
			VecInt2 vecInt = suitExtraAttribute.get_Item(j);
			if (vecInt.y > 0)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(uiGrid_extraAttr.transform, j.ToString(), trans_viceAttrItem);
				if (childWithClone != null)
				{
					GLMisc.SetText(childWithClone, "label_attrName", GLMisc.GetAttributeTitle(vecInt.x));
					GLMisc.SetText(childWithClone, "label_attrValue", GLMisc.GetAttributeValueText(vecInt.x, vecInt.y));
					GLMisc.SetActive(childWithClone, "sprite_bg", j % 2 != 0);
				}
			}
		}
		SuitEchoUIBinder.SetAsLastSibling(uiObj_echoTitle, arrObj_echoAttr);
		SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoValue, suitEchoAttribute);
		uiGrid_extraAttr.Reposition();
		uiLayout_table.Reposition();
	}

	private void RefreshGroupEffect(GameData_EquipSuitGroup groupData, int activeCount)
	{
		GLMisc.SetText(uiLabel_groupName, groupData.name);
		CompSuitGroupData compSuitGroupData = new CompSuitGroupData(groupData, activeCount, 0);
		if (!compSuitGroupData.Valid())
		{
			return;
		}
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(compSuitGroupData.Group);
		for (int i = 0; i < 2; i++)
		{
			if (i < GlobalConfig.SuitEffectStage.Count)
			{
				UILabel uILabel = GLMisc.GetUILabel(GLMisc.GetChild(trans_groupEffectPanel, "GroupEffect" + i, isActive: true), "label_effectDesc");
				string text = "-";
				if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]) && i < GlobalConfig.SuitEffectStage.Count)
				{
					text = string.Format(Localization.Get("UI_SuitGroupCount"), GlobalConfig.SuitEffectStage.get_Item(i)) + ":";
					text += suitGroupEffectText[i];
				}
				GLMisc.SetText(uILabel, text);
			}
			else
			{
				GLMisc.SetActive(trans_groupEffectPanel, "GroupEffect" + i, in_enable: false);
			}
		}
	}

	private void RefreshLock(bool isLock)
	{
		GLMisc.SetActive(trans_lock, isLock);
		GLMisc.SetActive(trans_unlock, !isLock);
		GLMisc.SetActive(uiObj_lockTip, isLock);
		DListBackPackSuit.RefreshSuitLock(isLock);
	}

	private void RefreshDiscard(long itemId, bool isDiscard)
	{
		GLMisc.SetActive(uiObj_discardActive, isDiscard);
		GLMisc.SetActive(uiObj_discardInactive, !isDiscard);
		DListBackPackSuit.RefreshSuitDiscard(itemId);
	}
}
