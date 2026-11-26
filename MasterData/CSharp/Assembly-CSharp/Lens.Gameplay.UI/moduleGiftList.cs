using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class moduleGiftList : UIModule, IGamepadModuleGift
{
	protected const string GIFT_LIST = "giftList";

	protected const string NUMBER_FILED_ACTIVE = "numberFiledActive";

	protected const string NUMBER_MOBILE_FILED_ACTIVE = "numberMobileFiledActive";

	protected const string MODULE_INPUT_NUM = "moduleInputNum";

	protected const string MODULE_INPUT_NUM_MOBILE = "moduleInputNumMobile";

	protected const string GO_INPUT = "go_input";

	protected const string GO_EMPTY = "go_empty";

	protected const string GO_CONTENT = "go_content";

	protected const string ANIM_PLAY_ANIMATION = "anim_playAnimation";

	protected const string ON_CLICK_GO_TO_GET = "onClickGoToGet";

	protected const string ON_VALUE_CHANGE_SCROLL_LIST = "onValueChange_ScrollList";

	protected const string ON_PLAY_ANIM_HIDE = "onPlayAnimHide";

	protected LTableViewBinderWrapTable m_giftList;

	protected GameObjectBinderWrapBool m_numberFiledActive;

	protected GameObjectBinderWrapBool m_numberMobileFiledActive;

	protected UIBindingBinderWrap<ModuleSelectNum> m_moduleInputNum;

	protected UIBindingBinderWrap<ModuleSelectNum> m_moduleInputNumMobile;

	protected GameObjectBinderWrapBool m_goInput;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected GameObjectBinderWrapBool m_goContent;

	protected LAnimationBinderWrap<string> m_animPlayAnimation;

	protected LButtonBinderWrap<UnityAction> m_onClickGoToGet;

	protected LTableViewBinderWrap<UnityAction<Vector2>> m_onValueChangeScrollList;

	protected LAnimationBinderWrap<UnityAction<string>> m_onPlayAnimHide;

	private UnityAction<GameObject, int, bool, CellGiveGiftItem> m_giftList_CellGiveGiftItem_action;

	private TableComponent<CellGiveGiftItem> m_giftListCellGiveGiftItemTable;

	protected const string SELECT_NUM_NODE = "selectNumNode";

	protected const string BOARD = "board";

	protected const string VIEWPORT = "Viewport";

	protected const string CONTENT = "Content";

	protected RectTransform m_selectNumNode;

	protected RectTransform m_board;

	protected RectTransform m_viewport;

	protected RectTransform m_content;

	private int m_heroConfigId;

	private int m_selIndex = -1;

	private List<CellGiveGiftItemParam> m_dataList;

	private bool m_forceCloseScrollMoveListener;

	private bool m_bInputShow;

	private int m_favorabilityLevel;

	private bool m_isMaxLevel;

	private int m_remainTimes;

	private int m_maxValue = 1;

	private bool m_bCanGive = true;

	private TimerComponent m_timer;

	private int m_giveNum = 1;

	private const string GAMEPAD_GROUP_NAV = "Nav";

	private const string GAMEPAD_GROUP_NO_NAV = "NoNav";

	private Coroutine m_AutoSubmitCoroutine;

	private void AddgiftListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellGiveGiftItem")
		{
			CellGiveGiftItem cellGiveGiftItem = m_giftListCellGiveGiftItemTable.Spawn(go, index);
			m_giftList_CellGiveGiftItem_action?.Invoke(go, index, isAn, cellGiveGiftItem);
			cellGiveGiftItem.Refresh(m_dataList.get_Item(index));
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_selectNumNode = bind.GetComponent<RectTransform>("selectNumNode");
		m_board = bind.GetComponent<RectTransform>("board");
		m_viewport = bind.GetComponent<RectTransform>("Viewport");
		m_content = bind.GetComponent<RectTransform>("Content");
		m_giftList = new LTableViewBinderWrapTable("giftList", bind);
		m_numberFiledActive = new GameObjectBinderWrapBool("numberFiledActive", bind);
		m_numberMobileFiledActive = new GameObjectBinderWrapBool("numberMobileFiledActive", bind);
		m_moduleInputNum = new UIBindingBinderWrap<ModuleSelectNum>("moduleInputNum", bind, this);
		m_moduleInputNumMobile = new UIBindingBinderWrap<ModuleSelectNum>("moduleInputNumMobile", bind, this);
		m_goInput = new GameObjectBinderWrapBool("go_input", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_animPlayAnimation = new LAnimationBinderWrap<string>("anim_playAnimation", bind);
		m_onClickGoToGet = new LButtonBinderWrap<UnityAction>("onClickGoToGet", bind);
		m_onValueChangeScrollList = new LTableViewBinderWrap<UnityAction<Vector2>>("onValueChange_ScrollList", bind);
		m_onPlayAnimHide = new LAnimationBinderWrap<UnityAction<string>>("onPlayAnimHide", bind);
		m_giftListCellGiveGiftItemTable = AddComponent<TableComponent<CellGiveGiftItem>>();
		m_giftList.SetOnAddAction(AddgiftListAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_giftList.Dispose();
		m_moduleInputNum.Dispose();
		m_moduleInputNumMobile.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickGoToGet.Add = () =>
		{
			if ((parent as PageGiveGift).options is LuaUIOptions luaUIOptions && luaUIOptions.Get<bool>("failure_jump"))
			{
				LuaShitManager.FlyMsgManager.DoAction("showNormalMsgByKey", "common_jump_ban_tips");
			}
			else
			{
				AzurWorld.JumpMgr.JumpToCs(TDGameExtend.intVal(TDGameTable.GetData("GIFT_COMMON_JUMP_ID")));
			}
		};
		m_onPlayAnimHide.Add = OnPlayAnimHide;
		m_onValueChangeScrollList.Add = OnValueChangeScrollList;
		m_numberMobileFiledActive.Value = !AppConfigManager.IsPcPlatformForUI;
		m_numberFiledActive.Value = AppConfigManager.IsPcPlatformForUI;
	}

	public override void Destroy()
	{
		if (m_AutoSubmitCoroutine != null && uiBinding != null)
		{
			uiBinding.StopCoroutine(m_AutoSubmitCoroutine);
			m_AutoSubmitCoroutine = null;
		}
		base.Destroy();
	}

	public void refreshUI(int heroConfigId)
	{
		m_heroConfigId = heroConfigId;
		if (m_selIndex != -1)
		{
			m_giftListCellGiveGiftItemTable.GetCellByIndex(m_selIndex)?.setSel(bSel: false);
		}
		m_selIndex = -1;
		setShowModuleInput(bShow: false, isInit: true);
		if (m_dataList == null)
		{
			m_dataList = new List<CellGiveGiftItemParam>();
		}
		else
		{
			m_dataList.Clear();
		}
		List<int> allDataKeys = TDHeroFavorabilityGiftTable.getAllDataKeys();
		for (int i = 0; i < allDataKeys.Count; i++)
		{
			int num = allDataKeys.get_Item(i);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(num);
			if (itemNumByItemId > 0)
			{
				TDHeroFavorabilityGift data = TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetData(num);
				int num2 = (TDHeroFavorabilityGiftTable.isFavor(num, m_heroConfigId) ? 1 : 0);
				int favourValue = ((num2 == 1) ? data.favourValue : data.normalValue);
				string name = data.name.value ?? string.Empty;
				m_dataList.Add(new CellGiveGiftItemParam
				{
					itemId = num,
					name = name,
					favourValue = favourValue,
					itemNum = itemNumByItemId,
					bFavour = num2,
					callback = OnClickCallback
				});
			}
		}
		if (m_dataList.Count > 1)
		{
			m_dataList.Sort((CellGiveGiftItemParam a, CellGiveGiftItemParam b) =>
			{
				TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(a.itemId);
				TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(b.itemId);
				int num3 = -a.bFavour.CompareTo(b.bFavour);
				if (num3 != 0)
				{
					return num3;
				}
				num3 = -data2.rarity.CompareTo(data3.rarity);
				return (num3 != 0) ? num3 : a.itemId.CompareTo(b.itemId);
			});
		}
		m_goEmpty.Value = m_dataList.Count == 0;
		m_goContent.Value = m_dataList.Count > 0;
		m_giftList.Count = m_dataList.Count;
		if (inputActionBinding == null)
		{
			return;
		}
		string groupName = ((m_dataList.Count > 0) ? "Nav" : "NoNav");
		inputActionBinding.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		if (InputManager.IsEnableGamePad && uiBinding != null)
		{
			if (m_AutoSubmitCoroutine != null)
			{
				uiBinding.StopCoroutine(m_AutoSubmitCoroutine);
			}
			m_AutoSubmitCoroutine = uiBinding.StartCoroutine(DelayActivateUINavBinding());
		}
		else if (navigationBinding != null && !navigationBinding.isActiveAndEnabled)
		{
			navigationBinding.enabled = true;
		}
	}

	public void OnClickCallback(int itemId, RectTransform itemRoot)
	{
		int index = -1;
		int itemNum = 0;
		for (int i = 0; i < m_dataList.Count; i++)
		{
			if (m_dataList.get_Item(i).itemId == itemId)
			{
				index = i;
				itemNum = m_dataList.get_Item(i).itemNum;
				break;
			}
		}
		if (index < 0 || (InputManager.IsEnableGamePad && index == m_selIndex))
		{
			return;
		}
		Action<bool> callback = (bool isScrolling) =>
		{
			if (isScrolling)
			{
				m_forceCloseScrollMoveListener = true;
				m_timer.AddTimerOnce("cdTimer", (float t) =>
				{
					m_forceCloseScrollMoveListener = false;
					HandleClick(index, itemNum, itemRoot);
				}, 0.1f);
			}
			else
			{
				HandleClick(index, itemNum, itemRoot);
			}
		};
		GameUtil.ScrollToItemHorizontal(m_viewport, m_content, itemRoot, callback);
	}

	public void HandleClick(int index, int itemNum, RectTransform itemRoot)
	{
		if (m_selIndex != -1 && m_selIndex != index)
		{
			m_giftListCellGiveGiftItemTable.GetCellByIndex(m_selIndex)?.setSel(bSel: false);
		}
		m_selIndex = index;
		CellGiveGiftItem cellByIndex = m_giftListCellGiveGiftItemTable.GetCellByIndex(index);
		cellByIndex.setSel(bSel: true);
		setShowModuleInput(itemNum > 0);
		if (cellByIndex != null && m_board != null && m_selectNumNode != null)
		{
			Vector3 vector = new Vector3(-5f, 0f, 0f);
			Vector3 vector2 = m_board.transform.InverseTransformPoint(itemRoot.position) + vector;
			Vector2 anchoredPosition = m_selectNumNode.anchoredPosition;
			anchoredPosition.x = vector2.x;
			m_selectNumNode.anchoredPosition = anchoredPosition;
		}
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(m_heroConfigId);
		int num = (int)(heroByConfigId?.dailyGiftNum ?? 0);
		m_favorabilityLevel = heroByConfigId?.favorabilityLevel ?? 0;
		m_isMaxLevel = m_favorabilityLevel >= TDHeroFavorabilityExpTable.getMaxFavorabilityLevel();
		int intVal = TDGameTable.GetData("HERO_FAVORABILITY_GIFT_NUM").intVal;
		m_remainTimes = Mathf.Max(intVal - num, 0);
		m_maxValue = 1;
		if (!m_isMaxLevel && m_selIndex >= 0 && m_selIndex < m_dataList.Count)
		{
			int num2 = TDHeroFavorabilityExpTable.getFavorabilityTotalExp(m_favorabilityLevel - 1) + (heroByConfigId?.favorabilityExp ?? 0);
			int favorabilityTotalExp = TDHeroFavorabilityExpTable.getFavorabilityTotalExp(TDHeroFavorabilityExpTable.getMaxFavorabilityLevel());
			int num3 = Mathf.Max(m_dataList.get_Item(m_selIndex).favourValue, 1);
			int num4 = Mathf.CeilToInt((float)(favorabilityTotalExp - num2) / (float)num3);
			if (num4 > 0)
			{
				m_maxValue = Math.Min(m_remainTimes, num4);
			}
			m_maxValue = Math.Min(m_maxValue, itemNum);
		}
		if (m_remainTimes == 0)
		{
			m_maxValue = 1;
		}
		m_maxValue = Mathf.Max(1, m_maxValue);
		m_giveNum = 1;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_moduleInputNum.Value.initModule(NumChangeCallBack, onClickGift, m_maxValue, 1, m_giveNum);
		}
		else
		{
			m_moduleInputNumMobile.Value.initModule(NumChangeCallBack, onClickGift, m_maxValue, 1, m_giveNum);
		}
	}

	public void NumChangeCallBack(int num)
	{
		m_giveNum = num;
	}

	public void onClickGift()
	{
		if (!m_bCanGive)
		{
			return;
		}
		m_bCanGive = false;
		m_timer.AddTimer("GiveTimer", (float t) =>
		{
			m_bCanGive = true;
		}, 1f);
		if (m_isMaxLevel)
		{
			LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_hero_favour_level_max");
		}
		else if (m_remainTimes == 0)
		{
			LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_gift_num_max");
		}
		else if (m_dataList != null && m_selIndex >= 0 && m_selIndex < m_dataList.Count)
		{
			CellGiveGiftItemParam cellGiveGiftItemParam = m_dataList.get_Item(m_selIndex);
			int type = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(cellGiveGiftItemParam.itemId).type;
			CSSendHeroGift cSSendHeroGift = ProtoFactory.Get<CSSendHeroGift>();
			cSSendHeroGift.itemId = (uint)cellGiveGiftItemParam.itemId;
			cSSendHeroGift.num = (uint)m_giveNum;
			cSSendHeroGift.heroId = (uint)m_heroConfigId;
			cSSendHeroGift.itemType = (uint)type;
			AzurWorld.giftMgr.reqSendgift(cSSendHeroGift);
			if (m_selIndex != -1)
			{
				m_giftListCellGiveGiftItemTable.GetCellByIndex(m_selIndex)?.setSel(bSel: false);
				setShowModuleInput(bShow: false, isInit: true);
				m_selIndex = -1;
			}
		}
	}

	public void OnValueChangeScrollList(Vector2 value)
	{
		if (!InputManager.IsEnableGamePad && !m_forceCloseScrollMoveListener)
		{
			if (m_selIndex != -1)
			{
				m_giftListCellGiveGiftItemTable.GetCellByIndex(m_selIndex).setSel(bSel: false);
			}
			m_selIndex = -1;
			setShowModuleInput(bShow: false);
		}
	}

	public void setShowModuleInput(bool bShow, bool isInit = false)
	{
		if (m_bInputShow != bShow)
		{
			m_bInputShow = bShow;
			if (!bShow)
			{
				if (isInit)
				{
					m_goInput.Value = false;
				}
				else
				{
					m_animPlayAnimation.Value = "anim_bag_numSelect_hide";
				}
			}
			else
			{
				m_goInput.Value = true;
			}
		}
		if (bShow)
		{
			m_animPlayAnimation.Value = "anim_bag_numSelect_show";
		}
	}

	public void OnPlayAnimHide(string name)
	{
		if (m_animPlayAnimation.Value == "anim_bag_numSelect_hide")
		{
			m_goInput.Value = false;
		}
	}

	public int GetSelectIndex()
	{
		return m_selIndex;
	}

	private IEnumerator DelayActivateUINavBinding()
	{
		yield return new WaitUntil(() => !m_giftList.Value.needReload);
		yield return null;
		if (navigationBinding != null && !navigationBinding.isActiveAndEnabled)
		{
			navigationBinding.enabled = true;
		}
	}
}
