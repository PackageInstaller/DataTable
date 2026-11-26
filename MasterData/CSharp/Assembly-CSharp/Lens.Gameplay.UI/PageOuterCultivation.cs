using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace Lens.Gameplay.UI;

[CSPage("pageOuterCultivation")]
public class PageOuterCultivation : Page
{
	private enum ButtonState
	{
		NONE,
		LOCKED,
		LOCKED_HIGH_LEVEL,
		UNLOCKED,
		MAX_LEVEL,
		Max
	}

	public struct OverflowInfo
	{
		public float left;

		public float right;

		public float top;

		public float bottom;

		public bool HasOverflow
		{
			get
			{
				if (!(left > 0f) && !(right > 0f) && !(top > 0f))
				{
					return bottom > 0f;
				}
				return true;
			}
		}

		public bool topOverFlow => top > 0f;

		public bool leftOverFlow => left > 0f;

		public float overflowX => Mathf.Max(left, right, 0f);

		public float overflowY => Mathf.Max(top, bottom, 0f);
	}

	protected const string GO_CONTENT = "go_content";

	protected const string BTN_MASK = "btn_mask";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_ATTR = "txt_attr";

	protected const string TXT_LV = "txt_lv";

	protected const string IMG_MONENY = "img_moneny";

	protected const string TXT_MONENY = "txt_moneny";

	protected const string BTN_UPDATE = "btn_update";

	protected const string TXT_DEC = "txt_dec";

	protected const string POS_CONTENT = "pos_content";

	protected const string GO_UPDATE = "go_update";

	protected const string GO_DEX = "go_dex";

	protected const string GO_TXT_MONENY = "go_txt_moneny";

	protected const string GO_IMG_MONENY = "go_img_moneny";

	protected const string GO_LV = "go_lv";

	protected const string GO_LOCK = "go_lock";

	protected const string POS_TIP = "pos_tip";

	protected const string SCALE_TIP_BG = "scale_tipBg";

	protected GameObjectBinderWrapBool m_goContent;

	protected LButtonBinderWrap<UnityAction> m_btnMask;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttr;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected LImageBinderWrap<string> m_imgMoneny;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMoneny;

	protected LButtonBinderWrap<UnityAction> m_btnUpdate;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDec;

	protected RectTransformBinderWrapVector3 m_posContent;

	protected GameObjectBinderWrapBool m_goUpdate;

	protected GameObjectBinderWrapBool m_goDex;

	protected GameObjectBinderWrapBool m_goTxtMoneny;

	protected GameObjectBinderWrapBool m_goImgMoneny;

	protected GameObjectBinderWrapBool m_goLv;

	protected GameObjectBinderWrapBool m_goLock;

	protected RectTransformBinderWrapVector3 m_posTip;

	protected RectTransformBinderWrapVector3 m_scaleTipBg;

	protected const string DYNAMIC = "dynamic";

	protected const string GO_POS_1 = "go_pos_1";

	protected const string GO_POS_2 = "go_pos_2";

	protected const string GO_POS_3 = "go_pos_3";

	protected const string GO_POS_4 = "go_pos_4";

	protected const string GO_POS_5 = "go_pos_5";

	protected const string GO_POS_6 = "go_pos_6";

	protected const string GO_POS_7 = "go_pos_7";

	protected const string GO_POS_8 = "go_pos_8";

	protected const string GO_POS_9 = "go_pos_9";

	protected const string GO_POS_10 = "go_pos_10";

	protected const string GO_POS_11 = "go_pos_11";

	protected const string GO_POS_12 = "go_pos_12";

	protected const string GO_POS_13 = "go_pos_13";

	protected const string GO_POS_14 = "go_pos_14";

	protected const string GO_POS_15 = "go_pos_15";

	protected const string GO_POS_16 = "go_pos_16";

	protected const string GO_POS_17 = "go_pos_17";

	protected const string GO_POS_18 = "go_pos_18";

	protected const string TIP_RECT = "tip_rect";

	protected const string CONTENT_RECT = "content_rect";

	protected const string BOARD = "board";

	protected const string GO_TIP = "go_tip";

	protected const string ANIMATION = "animation";

	protected const string TIP_ANIMATION = "tip_animation";

	protected LDynamicModule m_dynamic;

	protected RectTransform m_goPos1;

	protected RectTransform m_goPos2;

	protected RectTransform m_goPos3;

	protected RectTransform m_goPos4;

	protected RectTransform m_goPos5;

	protected RectTransform m_goPos6;

	protected RectTransform m_goPos7;

	protected RectTransform m_goPos8;

	protected RectTransform m_goPos9;

	protected RectTransform m_goPos10;

	protected RectTransform m_goPos11;

	protected RectTransform m_goPos12;

	protected RectTransform m_goPos13;

	protected RectTransform m_goPos14;

	protected RectTransform m_goPos15;

	protected RectTransform m_goPos16;

	protected RectTransform m_goPos17;

	protected RectTransform m_goPos18;

	protected RectTransform m_tipRect;

	protected RectTransform m_contentRect;

	protected RectTransform m_board;

	protected RectTransform m_goTip;

	protected RectTransform m_animation;

	protected Animation m_tipAnimation;

	protected int activityID;

	protected List<int> m_cardList = new List<int>();

	protected List<int> m_uxList = new List<int>();

	protected int m_selectIndex;

	protected int m_moneyId;

	protected List<RectTransform> m_goList = new List<RectTransform>();

	protected ListComponent<ModuleOutCultivationHeroHead> m_cardListData;

	protected float m_duration = 0.3f;

	protected bool m_canSelectCard = true;

	private const string GAMEPAD_AREA_TIP = "TipArea";

	protected virtual void BindAnchors()
	{
		m_goPos1 = bind.GetComponent<RectTransform>("go_pos_1");
		m_goPos2 = bind.GetComponent<RectTransform>("go_pos_2");
		m_goPos3 = bind.GetComponent<RectTransform>("go_pos_3");
		m_goPos4 = bind.GetComponent<RectTransform>("go_pos_4");
		m_goPos5 = bind.GetComponent<RectTransform>("go_pos_5");
		m_goPos6 = bind.GetComponent<RectTransform>("go_pos_6");
		m_goPos7 = bind.GetComponent<RectTransform>("go_pos_7");
		m_goPos8 = bind.GetComponent<RectTransform>("go_pos_8");
		m_goPos9 = bind.GetComponent<RectTransform>("go_pos_9");
		m_goPos10 = bind.GetComponent<RectTransform>("go_pos_10");
		m_goPos11 = bind.GetComponent<RectTransform>("go_pos_11");
		m_goPos12 = bind.GetComponent<RectTransform>("go_pos_12");
		m_goPos13 = bind.GetComponent<RectTransform>("go_pos_13");
		m_goPos14 = bind.GetComponent<RectTransform>("go_pos_14");
		m_goPos15 = bind.GetComponent<RectTransform>("go_pos_15");
		m_goPos16 = bind.GetComponent<RectTransform>("go_pos_16");
		m_goPos17 = bind.GetComponent<RectTransform>("go_pos_17");
		m_goPos18 = bind.GetComponent<RectTransform>("go_pos_18");
	}

	public override void BindComponent()
	{
		base.BindComponent();
		BindAnchors();
		m_dynamic = bind.GetComponent<LDynamicModule>("dynamic");
		m_tipRect = bind.GetComponent<RectTransform>("tip_rect");
		m_contentRect = bind.GetComponent<RectTransform>("content_rect");
		m_board = bind.GetComponent<RectTransform>("board");
		m_goTip = bind.GetComponent<RectTransform>("go_tip");
		m_animation = bind.GetComponent<RectTransform>("animation");
		m_tipAnimation = bind.GetComponent<Animation>("tip_animation");
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_btnMask = new LButtonBinderWrap<UnityAction>("btn_mask", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtAttr = new LTextMeshProUGUIBinderWrap<string>("txt_attr", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_imgMoneny = new LImageBinderWrap<string>("img_moneny", bind);
		m_txtMoneny = new LTextMeshProUGUIBinderWrap<string>("txt_moneny", bind);
		m_btnUpdate = new LButtonBinderWrap<UnityAction>("btn_update", bind);
		m_txtDec = new LTextMeshProUGUIBinderWrap<string>("txt_dec", bind);
		m_posContent = new RectTransformBinderWrapVector3("pos_content", bind);
		m_goUpdate = new GameObjectBinderWrapBool("go_update", bind);
		m_goDex = new GameObjectBinderWrapBool("go_dex", bind);
		m_goTxtMoneny = new GameObjectBinderWrapBool("go_txt_moneny", bind);
		m_goImgMoneny = new GameObjectBinderWrapBool("go_img_moneny", bind);
		m_goLv = new GameObjectBinderWrapBool("go_lv", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_posTip = new RectTransformBinderWrapVector3("pos_tip", bind);
		m_scaleTipBg = new RectTransformBinderWrapVector3("scale_tipBg", bind);
	}

	public override void Created()
	{
		m_btnMask.Add = OnClickMask;
		m_btnUpdate.Add = OnClickUpdate;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.ScenarioAssistHeroGrowUp, OnGrowUp);
		m_cardListData = AddComponent<ListComponent<ModuleOutCultivationHeroHead>>();
		AddCardAnchors();
		InitData();
		CreateHead();
	}

	public override void Destroy()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "TipArea", EInputKeyType.EBack, OnTipAreaBack);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.ScenarioAssistHeroGrowUp, OnGrowUp);
		m_btnMask.Remove = OnClickMask;
		m_btnUpdate.Remove = OnClickUpdate;
		if (m_contentRect != null)
		{
			m_contentRect.DOKill();
		}
		base.Destroy();
	}

	public override void OnOpen()
	{
		RefreshView();
		UIPageAreaStateMachine.instance.AddKeyListener(name, "TipArea", EInputKeyType.EBack, OnTipAreaBack);
	}

	protected virtual void SetHighLevelLock(bool enabled)
	{
	}

	protected virtual void AddCardAnchors()
	{
		m_goList.Add(m_goPos1);
		m_goList.Add(m_goPos2);
		m_goList.Add(m_goPos3);
		m_goList.Add(m_goPos4);
		m_goList.Add(m_goPos5);
		m_goList.Add(m_goPos6);
		m_goList.Add(m_goPos7);
		m_goList.Add(m_goPos8);
		m_goList.Add(m_goPos9);
		m_goList.Add(m_goPos10);
		m_goList.Add(m_goPos11);
		m_goList.Add(m_goPos12);
		m_goList.Add(m_goPos13);
		m_goList.Add(m_goPos14);
		m_goList.Add(m_goPos15);
		m_goList.Add(m_goPos16);
		m_goList.Add(m_goPos17);
		m_goList.Add(m_goPos18);
	}

	private void InitData()
	{
		m_cardList = CollectionPool<List<int>, int>.Get();
		List<(int, int)> list = new List<(int, int)>();
		List<int> list2 = new List<int>();
		TDGameEventsCulExcultivationTable instance = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance();
		activityID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		foreach (KeyValuePair<int, TDGameEventsCulExcultivation> item in instance)
		{
			if (item.Value.eventsid == activityID && !list2.Contains(item.Value.uXtype))
			{
				list.Add((item.Value.type, item.Value.uXtype));
				list2.Add(item.Value.uXtype);
			}
		}
		list.Sort(((int, int) a, (int, int) b) => a.Item2.CompareTo(b.Item2));
		m_uxList.Clear();
		foreach (var item2 in list)
		{
			m_cardList.Add(item2.Item1);
			m_uxList.Add(item2.Item2);
		}
	}

	protected virtual void RefreshAnimStatus()
	{
	}

	private void RefreshView()
	{
		RefreshAnimStatus();
		if (m_goContent.Value)
		{
			RefreshDetail();
		}
	}

	protected RectTransform GetAnchorByCardIndex(int index)
	{
		if (index < 0 || index >= m_uxList.Count)
		{
			return null;
		}
		int num = m_uxList.get_Item(index);
		if (num < 1 || num > m_goList.Count)
		{
			return null;
		}
		return m_goList.get_Item(num - 1);
	}

	protected virtual void CreateHead()
	{
		m_cardListData.Clear();
		for (int i = 0; i < m_cardList.Count; i++)
		{
			RectTransform anchorByCardIndex = GetAnchorByCardIndex(i);
			if (!(anchorByCardIndex == null))
			{
				OnCharModuleCreated(i, anchorByCardIndex.gameObject, shouldCheckLvl: false);
			}
		}
	}

	protected void RefreshDetail()
	{
		if (m_cardList.Count <= 0)
		{
			return;
		}
		int type = m_cardList.get_Item(Math.Clamp(m_selectIndex, 0, m_cardList.Count - 1));
		int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel);
		if (data == null)
		{
			return;
		}
		m_txtName.Value = data.name.value;
		m_txtAttr.Value = data.desc.value;
		if (excultivationLevel == 0)
		{
			string text = TDWordsTable.Get("menu_common_lock");
			if (text != null)
			{
				m_txtLv.Value = text;
			}
		}
		else
		{
			m_txtLv.Value = "Lv." + excultivationLevel;
		}
		TDGameEventsCulExcultivation data2 = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel + 1);
		if (data2 != null)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(data2.cost);
			if (list != null && list.Count > 0)
			{
				m_moneyId = list.get_Item(0).itemId;
				int itemNum = list.get_Item(0).itemNum;
				TDCurrency data3 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(m_moneyId);
				if (data3 != null && data3.iconSmall != null && data3.iconSmall.Length != 0)
				{
					m_imgMoneny.Value = data3.iconSmall[0];
					m_txtMoneny.Value = itemNum.ToString();
				}
			}
		}
		if (!IsUnlock(type))
		{
			RefreshButton(ButtonState.LOCKED);
		}
		else if (IsLockedByExtraCondition(type))
		{
			RefreshButton(ButtonState.LOCKED_HIGH_LEVEL);
		}
		else if (TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel + 1) == null)
		{
			RefreshButton(ButtonState.MAX_LEVEL);
		}
		else
		{
			RefreshButton(ButtonState.UNLOCKED);
		}
	}

	private Vector3 GetTipsPos(int index)
	{
		return new Vector3(0f, 0f, 0f);
	}

	protected bool IsUnlock(int type)
	{
		int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
		if (excultivationLevel > 1)
		{
			return true;
		}
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel);
		if (data != null)
		{
			return AzurWorld.scenarioManager.ConditionChecker.Check(data.unlockcondition);
		}
		return false;
	}

	protected bool IsLockedByExtraCondition(int type)
	{
		int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
		if (excultivationLevel < 1)
		{
			return false;
		}
		int key;
		TDGameEventsCulExcultivation value;
		foreach (KeyValuePair<int, TDGameEventsCulExcultivation> item in TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance())
		{
			item.Deconstruct(out key, out value);
			TDGameEventsCulExcultivation tDGameEventsCulExcultivation = value;
			if (tDGameEventsCulExcultivation.type == type && tDGameEventsCulExcultivation.lvl == 0 && tDGameEventsCulExcultivation.eventsid == activityID)
			{
				if (!AzurWorld.scenarioManager.ConditionChecker.Check(tDGameEventsCulExcultivation.unlockcondition))
				{
					return false;
				}
				break;
			}
		}
		foreach (KeyValuePair<int, TDGameEventsCulExcultivation> item2 in TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance())
		{
			item2.Deconstruct(out key, out value);
			TDGameEventsCulExcultivation tDGameEventsCulExcultivation2 = value;
			if (tDGameEventsCulExcultivation2.type == type && tDGameEventsCulExcultivation2.lvl == excultivationLevel + 1 && tDGameEventsCulExcultivation2.eventsid == activityID && !AzurWorld.scenarioManager.ConditionChecker.Check(tDGameEventsCulExcultivation2.unlockcondition))
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshButton(ButtonState state)
	{
		switch (state)
		{
		case ButtonState.LOCKED:
			m_goUpdate.Value = false;
			m_goDex.Value = true;
			SetHighLevelLock(enabled: false);
			RefreshDesc(TDWordsTable.Get("menu_common_lock"));
			SetGoMoneyVisible(isShow: false);
			SetLvVisible(isShow: false);
			break;
		case ButtonState.LOCKED_HIGH_LEVEL:
			m_goUpdate.Value = false;
			m_goDex.Value = false;
			SetHighLevelLock(enabled: true);
			SetGoMoneyVisible(isShow: false);
			SetLvVisible(isShow: true);
			break;
		case ButtonState.UNLOCKED:
			m_goUpdate.Value = true;
			m_goDex.Value = false;
			SetHighLevelLock(enabled: false);
			SetGoMoneyVisible(isShow: true);
			SetLvVisible(isShow: true);
			break;
		case ButtonState.MAX_LEVEL:
			m_goUpdate.Value = false;
			m_goDex.Value = true;
			SetHighLevelLock(enabled: false);
			SetLvVisible(isShow: true);
			SetGoMoneyVisible(isShow: false);
			RefreshDesc(TDWordsTable.Get("ui_common_lvmax"));
			break;
		}
	}

	private OverflowInfo CalculateOverflow(RectTransform childRectTrans, RectTransform parentRectTrans)
	{
		OverflowInfo result = default;
		if (childRectTrans == null || parentRectTrans == null)
		{
			return result;
		}
		Vector3[] array = new Vector3[4];
		childRectTrans.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array[i] = parentRectTrans.InverseTransformPoint(array[i]);
		}
		float num = Mathf.Min(array[0].x, array[1].x, array[2].x, array[3].x);
		float num2 = Mathf.Max(array[0].x, array[1].x, array[2].x, array[3].x);
		float num3 = Mathf.Min(array[0].y, array[1].y, array[2].y, array[3].y);
		float num4 = Mathf.Max(array[0].y, array[1].y, array[2].y, array[3].y);
		Rect rect = parentRectTrans.rect;
		Vector2 pivot = parentRectTrans.pivot;
		float num5 = (0f - rect.width) * pivot.x;
		float num6 = rect.width * (1f - pivot.x);
		float num7 = (0f - rect.height) * pivot.y;
		float num8 = rect.height * (1f - pivot.y);
		result.left = Mathf.Max(num5 - num, 0f);
		result.right = Mathf.Max(num2 - num6, 0f);
		result.bottom = Mathf.Max(num7 - num3, 0f);
		result.top = Mathf.Max(num4 - num8, 0f);
		return result;
	}

	protected void OnCharModuleCreated(int spawnID, GameObject go, bool shouldCheckLvl)
	{
		ModuleOutCultivationHeroHead moduleOutCultivationHeroHead = m_cardListData.Spawn(go);
		go.transform.localScale = Vector3.one;
		if (spawnID >= m_cardList.Count)
		{
			return;
		}
		int type = m_cardList.get_Item(spawnID);
		int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
		excultivationLevel = Math.Max(excultivationLevel, 0);
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel);
		if (!(data == null))
		{
			if (data.icon.Length == 0)
			{
				_ = string.Empty;
			}
			else
			{
				_ = data.icon[0];
			}
			moduleOutCultivationHeroHead.InitData(spawnID, data.id, !IsUnlock(type));
			moduleOutCultivationHeroHead.SetClick(OnSelectCard);
		}
	}

	protected virtual void OnGrowUp(EScenarioEvent events, VarList varList)
	{
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			int index = cardListDatum.GetIndex();
			if (index >= 0 && index < m_cardList.Count)
			{
				int type = m_cardList.get_Item(index);
				int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
				TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel);
				if (data == null)
				{
					return;
				}
				RefreshCellAt(index, data.id, !IsUnlock(type), isLvlVisible: false);
			}
		}
		if (m_goContent.Value)
		{
			RefreshDetail();
		}
	}

	protected virtual void RefreshCellAt(int index, int id, bool isLocked, bool isLvlVisible)
	{
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			if (cardListDatum.GetIndex() == index)
			{
				cardListDatum.InitData(index, id, isLocked);
				break;
			}
		}
	}

	protected void OnSelectCard(int index)
	{
		if (m_canSelectCard)
		{
			m_selectIndex = index;
			SetContentVisible(isShow: true);
			RefreshDetail();
		}
	}

	private void OnClickMask()
	{
		SetContentVisible(isShow: false);
	}

	private void OnClickUpdate()
	{
		if (m_selectIndex >= 0 && m_selectIndex < m_cardList.Count)
		{
			int type = m_cardList.get_Item(m_selectIndex);
			int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
			if (CheckUpdateCurrencyEnough(type, excultivationLevel + 1))
			{
				CSActivityGrowUpExcultivationReq cSActivityGrowUpExcultivationReq = ProtoFactory.Get<CSActivityGrowUpExcultivationReq>();
				cSActivityGrowUpExcultivationReq.activityId = (uint)activityID;
				cSActivityGrowUpExcultivationReq.type = (uint)type;
				NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpExcultivationReq, cSActivityGrowUpExcultivationReq);
			}
		}
	}

	private bool CheckUpdateCurrencyEnough(int type, int nextLvl)
	{
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, nextLvl);
		if (data == null)
		{
			return true;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.cost);
		if (list == null || list.Count <= 0)
		{
			return true;
		}
		int itemId = list.get_Item(0).itemId;
		int itemNum = list.get_Item(0).itemNum;
		if ((AzurWorld.playerMgr?.myPlayerData?.GetCurrencyNum(itemId)).GetValueOrDefault() >= itemNum)
		{
			return true;
		}
		string notEnoughCurrencyText = GetNotEnoughCurrencyText();
		if (notEnoughCurrencyText != null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(notEnoughCurrencyText);
		}
		return false;
	}

	protected virtual string GetNotEnoughCurrencyText()
	{
		return TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1093");
	}

	protected void SetContentVisible(bool isShow)
	{
		m_goContent.Value = isShow;
		if (isShow)
		{
			RectTransform selectedTipTransform = GetSelectedTipTransform();
			if (selectedTipTransform != null)
			{
				Vector3 position = selectedTipTransform.position;
				Vector3 contentLocalPosition = m_contentRect?.InverseTransformPoint(position) ?? default(Vector3);
				SetContentLocalPosition(contentLocalPosition);
			}
			if (m_contentRect != null)
			{
				OverflowInfo overflowInfo = CalculateOverflow(m_goTip, m_board);
				if (overflowInfo.HasOverflow)
				{
					Vector3 localPosition = m_contentRect.localPosition;
					if (overflowInfo.topOverFlow)
					{
						localPosition.y -= overflowInfo.top;
					}
					else
					{
						localPosition.y += overflowInfo.bottom;
					}
					if (overflowInfo.leftOverFlow)
					{
						localPosition.x += overflowInfo.left;
					}
					else
					{
						localPosition.x -= overflowInfo.right;
					}
					MoveContentToPosition(localPosition);
				}
			}
			m_tipAnimation?.Play("anim_OuterCultivation_contentshow");
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Cul_Window");
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "TipRead");
		}
		else
		{
			ResetSelectedCellState();
		}
	}

	protected virtual RectTransform GetSelectedTipTransform()
	{
		for (int i = 0; i < m_cardListData.Count; i++)
		{
			if (m_selectIndex == m_cardListData.GetCellAt(i).GetIndex())
			{
				return m_cardListData.GetCellAt(i).GetOutRoot();
			}
		}
		return null;
	}

	protected virtual void ResetSelectedCellState()
	{
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			if (cardListDatum.GetIndex() == m_selectIndex)
			{
				cardListDatum.ChangeButtonState();
				break;
			}
		}
	}

	private void SetGoMoneyVisible(bool isShow)
	{
		m_goImgMoneny.Value = isShow;
		m_goTxtMoneny.Value = isShow;
	}

	private void MoveContentToPosition(Vector3 targetPos)
	{
		if (!(m_contentRect == null))
		{
			float num = Vector3.Distance(m_contentRect.localPosition, targetPos);
			DOTweenAnimation component = m_contentRect.GetComponent<DOTweenAnimation>();
			m_contentRect.DOKill();
			float num2 = num / 1600f;
			if (num2 < m_duration)
			{
				num2 = m_duration;
			}
			m_contentRect.DOLocalMove(targetPos, num2).SetEase(component.easeCurve).SetUpdate(isIndependentUpdate: true);
		}
	}

	private void SetLvVisible(bool isShow)
	{
		m_goLv.Value = isShow;
		m_goLock.Value = !isShow;
	}

	private void SetContentLocalPosition(Vector3 pos)
	{
		m_posContent.Value = pos;
	}

	private void RefreshDesc(string desc)
	{
		if (!string.IsNullOrEmpty(desc))
		{
			m_txtDec.Value = desc;
		}
	}

	private void OnTipAreaBack(bool isPress)
	{
		SetContentVisible(isShow: false);
	}
}
