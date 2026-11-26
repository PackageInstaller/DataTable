using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageControllerQuickRoulette")]
public class PageControllerQuickRoulette : PageControllerRouletteBase, ICheckable, IEscSystem, IUISystem
{
	protected const string ON_CLICK_MASK = "onClick_mask";

	protected const string ON_CLICK_EDIT = "onClick_edit";

	protected const string TXT_ROULETTE_TITLE = "txt_rouletteTitle";

	protected const string IMG_RS = "img_RS";

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected LButtonBinderWrap<UnityAction> m_onClickEdit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRouletteTitle;

	protected LImageBinderWrap<string> m_imgRs;

	protected const string LIST_FACE_BTN_ROULETTE = "list_faceBtnRoulette";

	protected const string LIST_DPAD_ROULETTE = "list_dpadRoulette";

	protected const string MODULE_COMMON_QUICK_ROULETTE = "moduleCommonQuickRoulette";

	protected const string ANI_PAGE_MOUNT_ROULETTE = "ani_pageMountRoulette";

	protected const string ANI_MODULE_MOUNT_ROULETTE = "ani_moduleMountRoulette";

	protected const string REDDOT_SMALL = "reddotSmall";

	protected LList m_listFaceBtnRoulette;

	protected LList m_listDpadRoulette;

	protected LRoulette m_moduleCommonQuickRoulette;

	protected Animation m_aniPageMountRoulette;

	protected Animation m_aniModuleMountRoulette;

	protected RectTransform m_reddotSmall;

	private const int SUB_ROULETTE_ITEM_NUM = 4;

	private TableComponent<CellControllerRoulette> m_TableActionAndAnimDpad;

	private Dictionary<uint, CellControllerRoulette> m_CacheTableActionAndAnimDpad;

	private TableComponent<CellControllerRoulette> m_TableActionAndAnimFaceBtn;

	private Dictionary<uint, CellControllerRoulette> m_CacheTableActionAndAnimFaceBtn;

	private List<int> m_defaultInUsage;

	private bool m_guideIdHasKey;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listFaceBtnRoulette = bind.GetComponent<LList>("list_faceBtnRoulette");
		m_listDpadRoulette = bind.GetComponent<LList>("list_dpadRoulette");
		m_moduleCommonQuickRoulette = bind.GetComponent<LRoulette>("moduleCommonQuickRoulette");
		m_aniPageMountRoulette = bind.GetComponent<Animation>("ani_pageMountRoulette");
		m_aniModuleMountRoulette = bind.GetComponent<Animation>("ani_moduleMountRoulette");
		m_reddotSmall = bind.GetComponent<RectTransform>("reddotSmall");
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_onClickEdit = new LButtonBinderWrap<UnityAction>("onClick_edit", bind);
		m_txtRouletteTitle = new LTextMeshProUGUIBinderWrap<string>("txt_rouletteTitle", bind);
		m_imgRs = new LImageBinderWrap<string>("img_RS", bind);
	}

	public override void Created()
	{
		base.Created();
		m_moduleRoulette = m_moduleCommonQuickRoulette;
		m_TableActionAndAnimDpad = AddComponent<TableComponent<CellControllerRoulette>>();
		m_CacheTableActionAndAnimDpad = new Dictionary<uint, CellControllerRoulette>();
		m_TableActionAndAnimFaceBtn = AddComponent<TableComponent<CellControllerRoulette>>();
		m_CacheTableActionAndAnimFaceBtn = new Dictionary<uint, CellControllerRoulette>();
		m_onClickMask.Add = OnClickBack;
		m_reddotSmall.gameObject.SetActive(value: false);
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_aniModuleMountRoulette.Play("anim_mountwheel_in");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonEast, OnKeyEventButtonEast);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonSouth, OnKeyEventButtonSouth);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonWest, OnKeyEventButtonWest);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonNorth, OnKeyEventButtonNorth);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadRight, OnKeyEventDpadRight);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadDown, OnKeyEventDpadDown);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadLeft, OnKeyEventDpadLeft);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadUp, OnKeyEventDpadUp);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerRouletteSwitcherEdit, OnEditPage);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.SetGamepadUIInputMap(name, isEnable: true);
	}

	public override void OnClose()
	{
		m_onClickMask.Remove = OnClickBack;
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonEast, OnKeyEventButtonEast);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonSouth, OnKeyEventButtonSouth);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonWest, OnKeyEventButtonWest);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteButtonNorth, OnKeyEventButtonNorth);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadRight, OnKeyEventDpadRight);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadDown, OnKeyEventDpadDown);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadLeft, OnKeyEventDpadLeft);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerQuickRouletteDpadUp, OnKeyEventDpadUp);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerRouletteSwitcherEdit, OnEditPage);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.SetGamepadUIInputMap(name, isEnable: false);
		base.OnClose();
	}

	public void OnEsc()
	{
	}

	protected override void InitData()
	{
		base.InitData();
		m_listDpadRoulette.onAddHandler = AddActionAndAnimDpad;
		m_listDpadRoulette.totalCount = 4;
		m_listDpadRoulette.ReloadData();
		m_listFaceBtnRoulette.onAddHandler = AddActionAndAnimFaceBtn;
		m_listFaceBtnRoulette.totalCount = 4;
		m_listFaceBtnRoulette.ReloadData();
	}

	protected override void LoadDefault()
	{
		base.LoadDefault();
		int[] collection = new int[9];
		m_defaultInUsage = new List<int>(collection);
		TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.TableKeyEnumerator keysEnumerator = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetKeysEnumerator();
		while (keysEnumerator.MoveNext())
		{
			TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData(keysEnumerator.Current);
			if (data.owner_roulette == 1 && data.type == 1 && ControllerRouletteCommon.IsInRouletteRange(data.default_wheel_slot))
			{
				m_defaultInUsage.set_Item(data.default_wheel_slot, keysEnumerator.Current);
			}
		}
	}

	protected override int GetCellId(int pos)
	{
		if (pos <= 0)
		{
			return base.GetCellId(pos);
		}
		if (pos == 1 && m_guideUseId && !m_guideIdHasKey)
		{
			return m_guideId;
		}
		string saveKey = ControllerRouletteCommon.GetSaveKey(pos);
		if (!PlayerPrefsUtility.HasKey(saveKey))
		{
			return m_defaultInUsage.get_Item(pos);
		}
		return PlayerPrefsUtility.GetInt(saveKey);
	}

	protected override void UpdateTitleText(string key)
	{
		m_txtRouletteTitle.Value = GetText(key);
	}

	private void AddActionAndAnimDpad(GameObject go, int index, bool isAnim)
	{
		CellControllerRoulette cellControllerRoulette = m_TableActionAndAnimDpad.Spawn(go, index);
		cellControllerRoulette.InitCell(isInit: true, index, 2);
		index++;
		m_CacheTableActionAndAnimDpad.Add((uint)index, cellControllerRoulette);
	}

	private void AddActionAndAnimFaceBtn(GameObject go, int index, bool isAnim)
	{
		CellControllerRoulette cellControllerRoulette = m_TableActionAndAnimFaceBtn.Spawn(go, index);
		cellControllerRoulette.InitCell(isInit: true, index, 3);
		index++;
		m_CacheTableActionAndAnimFaceBtn.Add((uint)index, cellControllerRoulette);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		m_imgRs.Value = InputManager.GetKeyImagePath("RS");
	}

	private void GoToTarget(ELocationType type, uint targetIdx)
	{
		ProcessRouletteTarget(type switch
		{
			ELocationType.Main => m_CacheTableActionAndAnimMain, 
			ELocationType.Dpad => m_CacheTableActionAndAnimDpad, 
			ELocationType.FaceBtn => m_CacheTableActionAndAnimFaceBtn, 
			_ => new Dictionary<uint, CellControllerRoulette>(), 
		}, targetIdx);
	}

	private void OnKeyEventButtonNorth(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.FaceBtn, 1u);
		}
	}

	private void OnKeyEventButtonEast(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.FaceBtn, 2u);
		}
	}

	private void OnKeyEventButtonSouth(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.FaceBtn, 3u);
		}
	}

	private void OnKeyEventButtonWest(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.FaceBtn, 4u);
		}
	}

	private void OnKeyEventDpadUp(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.Dpad, 1u);
		}
	}

	private void OnKeyEventDpadRight(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.Dpad, 2u);
		}
	}

	private void OnKeyEventDpadDown(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.Dpad, 3u);
		}
	}

	private void OnKeyEventDpadLeft(bool isPress)
	{
		if (isPress)
		{
			GoToTarget(ELocationType.Dpad, 4u);
		}
	}

	private void OnEditPage(bool _)
	{
		UIManager.Open<PageControllerEditQuickRoulette>();
	}

	protected override void ParseGuideIdHasKey()
	{
		m_guideIdHasKey = false;
		bool flag = false;
		for (int i = 1; i <= 8; i++)
		{
			string saveKey = ControllerRouletteCommon.GetSaveKey(i);
			if (PlayerPrefsUtility.HasKey(saveKey))
			{
				flag = true;
				if (PlayerPrefsUtility.GetInt(saveKey) == m_guideId)
				{
					m_guideIndex = i;
					m_guideIdHasKey = true;
					break;
				}
			}
		}
		if (!m_guideIdHasKey)
		{
			if (flag)
			{
				m_guideIndex = 1;
				m_guideIdHasKey = false;
			}
			else
			{
				m_guideIndex = m_defaultInUsage.IndexOf(m_guideId);
				m_guideIdHasKey = true;
			}
		}
		LuaShitManager.GuideManager.DoAction("setRStickRouletteIndex", m_guideIndex);
	}
}
