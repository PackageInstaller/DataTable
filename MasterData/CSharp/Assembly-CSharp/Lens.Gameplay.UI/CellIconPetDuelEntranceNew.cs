using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellIconPetDuelEntranceNew : UIModule
{
	protected const string TOGGLE_EMPTY = "toggle_empty";

	protected const string NONE_IMG_SELECT = "none_img_select";

	protected const string ACTIVE_IMG_SELECT = "active_img_select";

	protected const string IMG_BG = "img_bg";

	protected const string IMG_PET_ICON = "img_petIcon";

	protected const string IMG_ELEMENT_BG = "img_elementBg";

	protected const string IMG_ELEMENT_ICON = "img_elementIcon";

	protected const string COLOR_ELEMENT_ICON = "color_elementIcon";

	protected const string POS_ELEMENT_ICON = "pos_elementIcon";

	protected const string IMG_SUB_ELEMENT_BG = "img_subElementBg";

	protected const string IMG_SUB_ELEMENT_ICON = "img_subElementIcon";

	protected const string COLOR_SUB_ELEMENT_ICON = "color_subElementIcon";

	protected const string POS_SUB_ELEMENT_ICON = "pos_subElementIcon";

	protected const string ACTIVE_SUB_ELEMENT_BG = "active_subElementBg";

	protected const string TXT_COST = "txt_cost";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_PET_NAME = "txt_petName";

	protected const string TAG_LIST = "tagList";

	protected const string ACTIVE_TRIAL_NODE = "active_trialNode";

	protected const string ACTIVE_FORBIDDEN_NODE = "active_forbiddenNode";

	protected const string ALPHA_CONTENT = "alpha_content";

	protected const string SHINING_ACTIVE = "shiningActive";

	protected const string SHINING_FX_ACTIVE = "shiningFxActive";

	protected const string ON_CLICK_SELECT = "onClick_select";

	private const float CARD_GLANCE_SOUND_CD = 0.05f;

	private static float s_lastCardGlanceSoundTime;

	protected LToggleBinderWrapBool m_toggleEmpty;

	protected GameObjectBinderWrapBool m_noneImgSelect;

	protected GameObjectBinderWrapBool m_activeImgSelect;

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgPetIcon;

	protected LImageBinderWrap<string> m_imgElementBg;

	protected LImageBinderWrap<string> m_imgElementIcon;

	protected LImageBinderWrapColor m_colorElementIcon;

	protected RectTransformBinderWrapVector2 m_posElementIcon;

	protected LImageBinderWrap<string> m_imgSubElementBg;

	protected LImageBinderWrap<string> m_imgSubElementIcon;

	protected LImageBinderWrapColor m_colorSubElementIcon;

	protected RectTransformBinderWrapVector2 m_posSubElementIcon;

	protected GameObjectBinderWrapBool m_activeSubElementBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetName;

	protected LListBinderModuleWrap<CellKiBoDuelTag> m_tagList;

	protected GameObjectBinderWrapBool m_activeTrialNode;

	protected GameObjectBinderWrapBool m_activeForbiddenNode;

	protected CanvasGroupBinderWrapFloat m_alphaContent;

	protected GameObjectBinderWrapBool m_shiningActive;

	protected GameObjectBinderWrapBool m_shiningFxActive;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	private const string OPT_ACTIVE_REMOVE_BTN = "active_removeBtn";

	private const string OPT_ON_CLICK_REMOVE = "onClick_remove";

	private const string OPT_ON_POINT_ENTER_CONTENT = "onPointEnter_content";

	private const string OPT_ON_POINT_EXIT_CONTENT = "onPointExit_content";

	private const string OPT_ACTIVE_IMG_ON_DRAG = "active_img_onDrag";

	private const string OPT_ACTIVE_EXCHANGE = "active_exchange";

	private const string OPT_ON_POINT_ENTER_EXCHANGE = "onPointEnter_exchange";

	private const string OPT_ON_POINT_EXIT_EXCHANGE = "onPointExit_exchange";

	private const string OPT_ACTIVE_IMG_SELECT_FRAME = "active_img_selectFrame";

	private const string OPT_NONE_IMG_MASK = "none_img_mask";

	private const string OPT_IMG_PET_ICON_NEW = "img_petIconNew";

	private const string OPT_ACTIVE_PET_ICON_NEW = "active_petIconNew";

	private const string OPT_ACTIVE_GO_NEST_EMPTY = "active_goNestEmpty";

	private const string OPT_IMG_CARD_ICON = "img_cardIcon";

	private const string OPT_ACTIVE_ANNOY = "active_annoy";

	private const string OPT_ACTIVE_FRONT = "active_front";

	private const string OPT_ACTIVE_BACK = "active_back";

	private const string OPT_IMG_DEC = "img_dec";

	private const string OPT_IMG_GLOW_DEC = "img_glowDec";

	private const string OPT_IMG_COST = "img_cost";

	private const string COMP_CARD_EFFECTS = "cellconPetCardEffects";

	private const string COMP_BTN_SELECT = "btn_select";

	private const string COMP_TXT_NAME = "txt_name";

	private const string COMP_KIBO_CARD_ANIM = "KiboCardAnim";

	private const string ANIM_SHAKE = "anim_pagePetDuelMain_EntranceNew_330_shake";

	private const string ANIM_SHAKE_STATE = "anim_pagePetDuelMain_EntranceNew_330_shake_state";

	private const string EXCHANGE_AUDIO_TIMER = "exchangeAudioTimer";

	private const string DefaultCardBack = "UI/Texture/PetBoxCard/tex_icon_petcard_quality_1.png";

	private static readonly string[] s_costIconPaths = new string[10] { "UI/Icon/PetDuelIcon/tex_petduel_num_0.png", "UI/Icon/PetDuelIcon/tex_petduel_num_1.png", "UI/Icon/PetDuelIcon/tex_petduel_num_2.png", "UI/Icon/PetDuelIcon/tex_petduel_num_3.png", "UI/Icon/PetDuelIcon/tex_petduel_num_4.png", "UI/Icon/PetDuelIcon/tex_petduel_num_5.png", "UI/Icon/PetDuelIcon/tex_petduel_num_6.png", "UI/Icon/PetDuelIcon/tex_petduel_num_7.png", "UI/Icon/PetDuelIcon/tex_petduel_num_8.png", "UI/Icon/PetDuelIcon/tex_petduel_num_9.png" };

	private static readonly Dictionary<int, string> s_levelTextCache = new Dictionary<int, string>();

	private static readonly string[] s_costTextCache = new string[s_costIconPaths.Length];

	private int m_petCfgId;

	private int m_petLv;

	private ulong m_petGuid;

	private PetData m_petItem;

	private PetDuelEntranceCellMode m_cellMode;

	private int m_slotId;

	private int m_selectSlotId;

	private bool m_isTrial;

	private bool m_hasFingerprint;

	private ulong m_lastPetGuid;

	private int m_lastPetCfgId;

	private int m_lastPetLv;

	private int m_lastCatchItem;

	private int m_lastPetSpecial;

	private PetDuelEntranceCellMode m_lastCellMode;

	private int m_lastSlotId;

	private int m_lastSelectSlotId;

	private int m_lastTrialPetCfgId;

	private bool m_lastIsForbidden;

	private bool m_lastIsTrial;

	private bool m_lastIsTeachMode;

	private string m_lastPetName;

	private bool m_isForbidden;

	private bool m_isTeachMode;

	private int m_trialPetCfgId;

	private int m_petSpecial;

	private string m_petName;

	private int m_catchItem;

	private bool m_isDragging;

	private bool m_isDragSelect;

	private string m_lastOutlineHtml;

	private Action<CellIconPetDuelEntranceNew> m_callback;

	private Action<CellIconPetDuelEntranceNew> m_callbackRemove;

	private Action<CellIconPetDuelEntranceNew> m_pointEnterCallback;

	private Action<CellIconPetDuelEntranceNew> m_pointExitCallback;

	private readonly List<int> m_tagIds = new List<int>();

	private CellconPetCardEffects m_cardEffects;

	private TimerComponent m_timerComponent;

	private bool m_exchangeActive;

	private bool m_exchangeTimerRunning;

	private AudioSourceWrap m_petExchangeWrap;

	public ulong PetGuid => m_petGuid;

	public bool IsTrial => m_isTrial;

	public int SlotId => m_slotId;

	public PetDuelEntranceCellMode CellMode => m_cellMode;

	public RectTransform CardRect
	{
		get
		{
			if (!(gameObject != null))
			{
				return null;
			}
			return gameObject.transform as RectTransform;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleEmpty = new LToggleBinderWrapBool("toggle_empty", bind);
		m_noneImgSelect = new GameObjectBinderWrapBool("none_img_select", bind);
		m_activeImgSelect = new GameObjectBinderWrapBool("active_img_select", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgPetIcon = new LImageBinderWrap<string>("img_petIcon", bind);
		m_imgElementBg = new LImageBinderWrap<string>("img_elementBg", bind);
		m_imgElementIcon = new LImageBinderWrap<string>("img_elementIcon", bind);
		m_colorElementIcon = new LImageBinderWrapColor("color_elementIcon", bind);
		m_posElementIcon = new RectTransformBinderWrapVector2("pos_elementIcon", bind);
		m_imgSubElementBg = new LImageBinderWrap<string>("img_subElementBg", bind);
		m_imgSubElementIcon = new LImageBinderWrap<string>("img_subElementIcon", bind);
		m_colorSubElementIcon = new LImageBinderWrapColor("color_subElementIcon", bind);
		m_posSubElementIcon = new RectTransformBinderWrapVector2("pos_subElementIcon", bind);
		m_activeSubElementBg = new GameObjectBinderWrapBool("active_subElementBg", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtPetName = new LTextMeshProUGUIBinderWrap<string>("txt_petName", bind);
		m_tagList = new LListBinderModuleWrap<CellKiBoDuelTag>("tagList", bind, this);
		m_activeTrialNode = new GameObjectBinderWrapBool("active_trialNode", bind);
		m_activeForbiddenNode = new GameObjectBinderWrapBool("active_forbiddenNode", bind);
		m_alphaContent = new CanvasGroupBinderWrapFloat("alpha_content", bind);
		m_shiningActive = new GameObjectBinderWrapBool("shiningActive", bind);
		m_shiningFxActive = new GameObjectBinderWrapBool("shiningFxActive", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tagList.Dispose();
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClickSelect;
		bind.SetAction("onClick_remove", OnClickRemove);
		bind.SetAction("onPointEnter_content", OnPointEnterContent);
		bind.SetAction("onPointExit_content", OnPointExitContent);
		bind.SetAction("onPointEnter_exchange", OnPointEnterExchange);
		bind.SetAction("onPointExit_exchange", OnPointExitExchange);
		m_tagList.SetOnAddAction(OnTagCellAdd);
	}

	public override void OnOpen()
	{
		EnsureCardEffects();
	}

	public override void OnClose()
	{
		SetCardEffectsOccluded(occluded: false);
		StopExchangeAudio();
	}

	public override void Destroy()
	{
		StopExchangeAudio();
		m_callback = null;
		m_callbackRemove = null;
		m_pointEnterCallback = null;
		m_pointExitCallback = null;
		m_cardEffects = null;
		base.Destroy();
	}

	public void SetCardEffectsOccluded(bool occluded)
	{
		m_cardEffects?.SetOccluded(occluded);
	}

	public void SetDataContent(CellIconPetDuelEntranceNewData data, int index)
	{
		if (!ContentChanged(in data))
		{
			if (data.selectSlotId != m_lastSelectSlotId)
			{
				m_lastSelectSlotId = data.selectSlotId;
				m_selectSlotId = data.selectSlotId;
				RefreshSelectFrame();
			}
			return;
		}
		m_lastPetGuid = data.petGuid;
		m_lastPetCfgId = data.petCfgId;
		m_lastPetLv = data.petLv;
		m_lastCatchItem = data.catchItem;
		m_lastPetSpecial = data.petSpecial;
		m_lastCellMode = data.cellMode;
		m_lastSlotId = data.slotId;
		m_lastIsTrial = data.isTrial;
		m_lastIsTeachMode = data.isTeachMode;
		m_lastIsForbidden = data.isForbidden;
		m_lastTrialPetCfgId = data.trialPetCfgId;
		m_lastPetName = data.petName;
		m_lastSelectSlotId = data.selectSlotId;
		m_hasFingerprint = true;
		ApplyCommonData(data);
		m_petName = GetPetDisplayName(data.petName);
		m_petSpecial = data.petSpecial;
		RefreshView();
	}

	private bool ContentChanged(in CellIconPetDuelEntranceNewData data)
	{
		if (!m_hasFingerprint)
		{
			return true;
		}
		if (data.petGuid == m_lastPetGuid && data.petCfgId == m_lastPetCfgId && data.petLv == m_lastPetLv && data.catchItem == m_lastCatchItem && data.petSpecial == m_lastPetSpecial && data.cellMode == m_lastCellMode && data.slotId == m_lastSlotId && data.isTrial == m_lastIsTrial && data.isTeachMode == m_lastIsTeachMode && data.isForbidden == m_lastIsForbidden && data.trialPetCfgId == m_lastTrialPetCfgId)
		{
			return !string.Equals(data.petName, m_lastPetName, StringComparison.Ordinal);
		}
		return true;
	}

	public void UpdateSelectSlot(int selectSlotId)
	{
		if (m_selectSlotId != selectSlotId)
		{
			m_selectSlotId = selectSlotId;
			RefreshSelectFrame();
		}
	}

	private void RefreshSelectFrame()
	{
		bool flag = m_slotId == m_selectSlotId;
		switch (m_cellMode)
		{
		case PetDuelEntranceCellMode.FormationSlot:
			SetOptionalActive("active_img_selectFrame", flag);
			m_noneImgSelect.Value = flag && m_petGuid == 0;
			break;
		case PetDuelEntranceCellMode.FormationPetPool:
			SetOptionalActive("active_img_selectFrame", flag);
			break;
		}
	}

	public void InitData(CellIconPetDuelEntranceNewData data)
	{
		ApplyCommonData(data);
		m_petName = GetPetDisplayName(data.petName);
		RefreshView();
	}

	public void PlayShakeAnim()
	{
		Animation animation = ((bind != null) ? bind.GetComponent<Animation>("KiboCardAnim") : null);
		if (!(animation == null))
		{
			animation.Play("anim_pagePetDuelMain_EntranceNew_330_shake");
			if (m_timerComponent == null)
			{
				m_timerComponent = AddComponent<TimerComponent>();
			}
			m_timerComponent.AddTimerOnce(OnShakeStateTimer, 0.467f);
		}
	}

	public GameObject GetRaycastGo()
	{
		if (bind == null)
		{
			return null;
		}
		RectTransform component = bind.GetComponent<RectTransform>("btn_select");
		if (!(component != null))
		{
			return null;
		}
		return component.gameObject;
	}

	public void RefreshBackImgOut(ulong petGuid)
	{
		RefreshBackImg((int)(StoreManager.GetStore<PetStore>().GetPet(petGuid)?.PetCatchItemId() ?? 0));
	}

	public void SetSelectHero(bool select)
	{
		if (m_cellMode == PetDuelEntranceCellMode.FormationSlot)
		{
			bool flag = m_slotId == m_selectSlotId;
			if (m_toggleEmpty.Value)
			{
				m_activeImgSelect.Value = !flag;
				m_noneImgSelect.Value = flag && !select;
			}
			else
			{
				m_activeImgSelect.Value = flag && !select;
				m_noneImgSelect.Value = !flag;
			}
		}
	}

	public void SetExchangeEmptySelect(bool value)
	{
		SetOptionalActive("active_img_onDrag", value);
	}

	public void SetExchangeSelect(bool value)
	{
		if (m_cellMode == PetDuelEntranceCellMode.FormationPetPool)
		{
			return;
		}
		m_exchangeActive = value;
		SetOptionalActive("active_exchange", value);
		SetOptionalActive("active_img_onDrag", value);
		if (value)
		{
			m_petExchangeWrap = GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_PickUp_Hold");
			if (!m_exchangeTimerRunning)
			{
				if (m_timerComponent == null)
				{
					m_timerComponent = AddComponent<TimerComponent>();
				}
				m_timerComponent.AddTimer("exchangeAudioTimer", OnExchangeAudioTimer, 1f);
				m_exchangeTimerRunning = true;
			}
		}
		else
		{
			StopExchangeAudio();
		}
	}

	public void SetIsDragging(bool isDragging, bool isDragSelect)
	{
		if (m_exchangeActive || m_exchangeTimerRunning || m_petExchangeWrap.IsValid())
		{
			SetExchangeSelect(value: false);
		}
		m_pointExitCallback?.Invoke(this);
		m_isDragging = isDragging;
		m_isDragSelect = isDragSelect;
		SetOptionalActive("active_back", !isDragSelect);
		SetOptionalActive("active_img_onDrag", isDragSelect);
		RefreshView();
	}

	private void ApplyCommonData(CellIconPetDuelEntranceNewData data)
	{
		m_petCfgId = data.petCfgId;
		m_petLv = data.petLv;
		m_petGuid = data.petGuid;
		m_petItem = StoreManager.GetStore<PetStore>().GetPet(m_petGuid);
		m_cellMode = data.cellMode;
		m_slotId = data.slotId;
		m_selectSlotId = data.selectSlotId;
		m_isTrial = data.isTrial;
		m_isForbidden = data.isForbidden;
		m_isTeachMode = data.isTeachMode;
		m_petName = data.petName;
		m_catchItem = data.catchItem;
		m_callback = data.callback;
		m_callbackRemove = data.callbackRemove;
		m_pointEnterCallback = data.pointEnterCallback;
		m_pointExitCallback = data.pointExitCallback;
		m_trialPetCfgId = 0;
		if (m_isTeachMode)
		{
			m_trialPetCfgId = data.trialPetCfgId;
			if (TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().HasKey(m_trialPetCfgId))
			{
				m_petCfgId = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(m_trialPetCfgId).trialPet;
			}
			else
			{
				MJLog.LogError("CellIconPetDuelEntranceNew 教学模式试用奇波配置缺失:{0}", m_trialPetCfgId, ELogModule.KiboDuel);
			}
		}
	}

	private void RefreshView()
	{
		SetOptionalActive("active_annoy", value: false);
		ulong cardEffectsGuid = ((!m_isTrial && m_petItem != null) ? m_petGuid : 0);
		SetCardEffectsGuid(cardEffectsGuid);
		if (m_isTrial || m_petItem == null)
		{
			m_shiningActive.Value = false;
			m_shiningFxActive.Value = false;
		}
		else
		{
			bool flag = m_petItem.HasFlashGene();
			m_shiningActive.Value = flag || m_petItem.colorMatId != 0;
			m_shiningFxActive.Value = flag;
		}
		if (m_cellMode == PetDuelEntranceCellMode.PreparePvp)
		{
			m_toggleEmpty.Value = false;
			SetOptionalActive("active_front", value: false);
			RefreshBackImg(m_catchItem);
		}
		if (m_cellMode == PetDuelEntranceCellMode.PrepareEnemy)
		{
			m_toggleEmpty.Value = false;
			SetOptionalActive("none_img_mask", value: true);
			m_activeImgSelect.Value = false;
			m_noneImgSelect.Value = false;
			SetOptionalActive("active_img_selectFrame", value: false);
			SetOptionalActive("active_img_onDrag", value: false);
			m_activeTrialNode.Value = false;
			m_activeForbiddenNode.Value = false;
			m_alphaContent.Value = 1f;
			if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(m_petCfgId))
			{
				m_toggleEmpty.Value = true;
				return;
			}
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petCfgId);
			m_txtPetName.Value = GetPetName(data, 0);
			FillCardCommonView(data, 0, m_petLv);
			RefreshTagList(m_petCfgId);
			RefreshBackImg(0);
		}
		else if (m_cellMode == PetDuelEntranceCellMode.FormationNestTeamMember)
		{
			m_toggleEmpty.Value = false;
			SetOptionalActive("none_img_mask", value: true);
			m_activeImgSelect.Value = false;
			SetOptionalActive("active_img_onDrag", value: false);
			m_activeTrialNode.Value = false;
			m_activeForbiddenNode.Value = false;
			m_alphaContent.Value = 1f;
			if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(m_petCfgId))
			{
				m_toggleEmpty.Value = true;
				SetOptionalActive("active_goNestEmpty", value: true);
				return;
			}
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petCfgId);
			int isSpecial = ((m_petSpecial == 1 || m_petSpecial == 3 || m_petSpecial == 5) ? 1 : 0);
			bool flag2 = m_petSpecial == 4 || m_petSpecial == 5;
			m_txtPetName.Value = GetPetName(data2, isSpecial, flag2);
			FillCardCommonView(data2, isSpecial, m_petLv);
			RefreshTagList(m_petCfgId);
			bool flag3 = m_petSpecial == 2 || m_petSpecial == 3 || m_petSpecial == 5;
			m_shiningActive.Value = flag3 | flag2;
			m_shiningFxActive.Value = flag3;
			RefreshBackImg(0);
		}
		else if (m_cellMode == PetDuelEntranceCellMode.PrepareSelf)
		{
			SetOptionalActive("none_img_mask", value: true);
			m_activeImgSelect.Value = false;
			m_noneImgSelect.Value = false;
			SetOptionalActive("active_img_onDrag", value: false);
			SetOptionalActive("active_removeBtn", value: false);
			m_toggleEmpty.Value = m_petGuid == 0;
			m_activeTrialNode.Value = m_isTrial && m_petGuid != 0;
			m_activeForbiddenNode.Value = m_isForbidden;
			m_alphaContent.Value = (m_isForbidden ? 0.5f : 1f);
			if (m_isTeachMode)
			{
				SetTeachModeInfo();
			}
			else if (m_petGuid != 0)
			{
				ResolveTrialOrOwnedPet(out var petCfgId, out var petCatchItemId, out var petLv, out var isSpecial2);
				m_txtPetName.Value = m_petName ?? string.Empty;
				if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(petCfgId))
				{
					TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(petCfgId);
					FillCardCommonView(data3, isSpecial2, petLv);
					RefreshBackImg(petCatchItemId);
				}
			}
		}
		else if (m_cellMode == PetDuelEntranceCellMode.FormationSlot)
		{
			bool flag4 = m_petGuid == 0;
			m_toggleEmpty.Value = flag4;
			m_activeTrialNode.Value = m_isTrial && m_petGuid != 0;
			m_activeForbiddenNode.Value = m_isForbidden;
			m_alphaContent.Value = ((m_isForbidden || m_isDragSelect) ? 0.5f : 1f);
			bool flag5 = m_slotId == m_selectSlotId;
			SetOptionalActive("active_img_selectFrame", flag5);
			m_noneImgSelect.Value = flag5 & flag4;
			SetOptionalActive("active_img_onDrag", m_isDragSelect);
			SetOptionalActive("active_removeBtn", m_slotId > 0 && !flag4);
			if (!flag4)
			{
				ResolveTrialOrOwnedPet(out var petCfgId2, out var petCatchItemId2, out var petLv2, out var isSpecial3);
				m_txtPetName.Value = m_petName ?? string.Empty;
				if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(petCfgId2))
				{
					TDPet data4 = TDBaseTable<TDPetTable, TDPet, int>.GetData(petCfgId2);
					FillCardCommonView(data4, isSpecial3, petLv2);
					RefreshBackImg(petCatchItemId2);
				}
			}
		}
		else if (m_cellMode == PetDuelEntranceCellMode.FormationPetPool)
		{
			m_activeImgSelect.Value = m_slotId >= 0;
			SetOptionalActive("active_img_selectFrame", m_slotId == m_selectSlotId);
			SetOptionalActive("active_img_onDrag", m_isDragSelect);
			m_toggleEmpty.Value = false;
			m_activeTrialNode.Value = m_isTrial && m_petGuid != 0;
			m_activeForbiddenNode.Value = m_isForbidden;
			m_alphaContent.Value = ((m_isForbidden || m_isDragSelect) ? 0.5f : 1f);
			SetOptionalActive("active_removeBtn", m_slotId > 0);
			int num = 0;
			int petCatchItemId3 = 0;
			int petLv3 = 0;
			int isSpecial4 = 0;
			if (m_isTrial)
			{
				int key = (int)m_petGuid;
				if (TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().HasKey(key))
				{
					TDTrialPet data5 = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(key);
					num = data5.trialPet;
					petLv3 = GetTrialPetLevel(data5.trialPetLevel);
					if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(num))
					{
						TDPet data6 = TDBaseTable<TDPetTable, TDPet, int>.GetData(num);
						m_txtPetName.Value = GetPetName(data6, 0);
					}
					RefreshTagList(num);
				}
			}
			else if (m_petItem != null)
			{
				num = m_petItem.PetCfgId();
				petCatchItemId3 = (int)m_petItem.PetCatchItemId();
				petLv3 = m_petItem.PetLv();
				m_txtPetName.Value = GetPetDisplayName();
				RefreshTagList(num);
				isSpecial4 = (int)m_petItem.IsSpecialPet();
			}
			if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(num))
			{
				TDPet data7 = TDBaseTable<TDPetTable, TDPet, int>.GetData(num);
				FillCardCommonView(data7, isSpecial4, petLv3);
				RefreshBackImg(petCatchItemId3);
			}
		}
		else
		{
			if (m_cellMode != PetDuelEntranceCellMode.FormationPreviewSlot)
			{
				return;
			}
			bool flag6 = m_petGuid == 0;
			m_toggleEmpty.Value = flag6;
			SetOptionalActive("none_img_mask", value: true);
			m_activeTrialNode.Value = m_isTrial && m_petGuid != 0;
			m_activeForbiddenNode.Value = m_isForbidden;
			m_alphaContent.Value = ((m_isForbidden || m_isDragSelect) ? 0.5f : 1f);
			SetOptionalActive("active_img_selectFrame", value: false);
			m_noneImgSelect.Value = false;
			if (!flag6)
			{
				SetOptionalActive("active_removeBtn", value: false);
				ResolveTrialOrOwnedPet(out var petCfgId3, out var petCatchItemId4, out var petLv4, out var isSpecial5);
				m_txtPetName.Value = m_petName ?? string.Empty;
				if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(petCfgId3))
				{
					MJLog.LogError("CellIconPetDuelEntranceNew 没有该宠物的配置:{0}", petCfgId3, ELogModule.KiboDuel);
					return;
				}
				TDPet data8 = TDBaseTable<TDPetTable, TDPet, int>.GetData(petCfgId3);
				FillCardCommonView(data8, isSpecial5, petLv4);
				RefreshBackImg(petCatchItemId4);
			}
		}
	}

	private void ResolveTrialOrOwnedPet(out int petCfgId, out int petCatchItemId, out int petLv, out int isSpecial)
	{
		petCfgId = 0;
		petCatchItemId = 0;
		petLv = 0;
		isSpecial = 0;
		if (m_isTrial)
		{
			int key = (int)m_petGuid;
			if (TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().HasKey(key))
			{
				TDTrialPet data = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(key);
				petCfgId = data.trialPet;
				petLv = GetTrialPetLevel(data.trialPetLevel);
				RefreshTagList(petCfgId);
			}
		}
		else if (m_petItem != null)
		{
			petCfgId = m_petItem.PetCfgId();
			petCatchItemId = (int)m_petItem.PetCatchItemId();
			petLv = m_petItem.PetLv();
			RefreshTagList(petCfgId);
			isSpecial = (int)m_petItem.IsSpecialPet();
		}
	}

	private void SetTeachModeInfo()
	{
		if (!TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().HasKey(m_trialPetCfgId))
		{
			MJLog.LogError("CellIconPetDuelEntranceNew 教学模式试用奇波配置缺失:{0}", m_trialPetCfgId, ELogModule.KiboDuel);
			return;
		}
		int trialPetLevel = GetTrialPetLevel(TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(m_trialPetCfgId).trialPetLevel);
		m_toggleEmpty.Value = m_petCfgId <= 0;
		m_activeTrialNode.Value = m_isTrial && m_petCfgId > 0;
		if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(m_petCfgId))
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petCfgId);
			m_txtPetName.Value = GetPetName(data, 0);
			FillCardCommonView(data, 0, trialPetLevel);
			RefreshBackImg(0);
		}
	}

	private void FillCardCommonView(TDPet petCfg, int isSpecial, int petLv)
	{
		string kiboCardIcon = GetKiboCardIcon(petCfg, isSpecial);
		if (kiboCardIcon != null)
		{
			m_imgPetIcon.Value = kiboCardIcon;
		}
		string kiboCardIconBg = GetKiboCardIconBg(petCfg, isSpecial);
		if (kiboCardIconBg != null)
		{
			m_imgBg.Value = kiboCardIconBg;
		}
		if (!string.IsNullOrEmpty(kiboCardIcon))
		{
			SetOptionalActive("active_petIconNew", value: true);
			SetOptionalImg("img_petIconNew", kiboCardIcon);
		}
		else
		{
			SetOptionalActive("active_petIconNew", value: false);
		}
		if (!s_levelTextCache.TryGetValue(petLv, out var value))
		{
			value = $"Lv.{petLv}";
			s_levelTextCache.Add(petLv, value);
		}
		m_txtLevel.Value = value;
		int petOriginalCost = GetPetOriginalCost(petCfg.id);
		if (petOriginalCost >= 0 && petOriginalCost < s_costTextCache.Length)
		{
			ref LTextMeshProUGUIBinderWrap<string> txtCost = ref m_txtCost;
			ref string reference = ref s_costTextCache[petOriginalCost];
			txtCost.Value = reference ?? (reference = petOriginalCost.ToString());
		}
		else
		{
			m_txtCost.Value = petOriginalCost.ToString();
		}
		if (petOriginalCost >= 0 && petOriginalCost < s_costIconPaths.Length)
		{
			SetOptionalImg("img_cost", s_costIconPaths[petOriginalCost]);
		}
		RefreshElementInfo(petCfg);
	}

	private void RefreshElementInfo(TDPet petCfg)
	{
		List<int> element = petCfg.element;
		if (element == null || element.Count == 0)
		{
			return;
		}
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(0));
		if (m_cellMode == PetDuelEntranceCellMode.FormationPetPool)
		{
			SetOptionalImg("img_dec", GetElementImg(data, 5));
			SetOptionalImg("img_glowDec", GetElementImg(data, 6));
			SetOptionalImg("img_elementBg", GetElementImg(data, 7));
			SetOptionalImg("img_elementIcon", GetElementImg(data, 8));
		}
		else
		{
			SetOptionalImg("img_dec", GetElementImg(data, 1));
			SetOptionalImg("img_glowDec", GetElementImg(data, 2));
			SetOptionalImg("img_elementBg", GetElementImg(data, 3));
			SetOptionalImg("img_elementIcon", GetElementImg(data, 4));
		}
		string kiboDuelNameColor = data.kiboDuelNameColor;
		if (m_lastOutlineHtml != kiboDuelNameColor)
		{
			m_lastOutlineHtml = kiboDuelNameColor;
			LTextMeshProUGUI lTextMeshProUGUI = ((bind != null) ? bind.GetComponent<LTextMeshProUGUI>("txt_name") : null);
			if (lTextMeshProUGUI != null)
			{
				lTextMeshProUGUI.style.outlineColor = (ColorUtility.TryParseHtmlString(kiboDuelNameColor, out var color) ? color : Color.white);
				lTextMeshProUGUI.RefreshStyle();
			}
		}
		m_activeSubElementBg.Value = false;
		if (element.Count > 1)
		{
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(1));
			m_activeSubElementBg.Value = true;
			SetOptionalImg("img_subElementBg", GetElementImg(data, 3));
			SetOptionalImg("img_subElementIcon", GetElementImg(data2, 4));
		}
	}

	private void RefreshBackImg(int petCatchItemId)
	{
		if (petCatchItemId != 0 && TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().HasKey(petCatchItemId))
		{
			int subId = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(petCatchItemId).subId;
			if (TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().HasKey(subId))
			{
				string[] cardBgImg = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(subId).cardBgImg;
				SetOptionalImg("img_cardIcon", (cardBgImg != null && cardBgImg.Length != 0) ? cardBgImg[0] : "UI/Texture/PetBoxCard/tex_icon_petcard_quality_1.png");
				return;
			}
		}
		SetOptionalImg("img_cardIcon", "UI/Texture/PetBoxCard/tex_icon_petcard_quality_1.png");
	}

	private void RefreshTagList(int petCfgId)
	{
		if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(petCfgId))
		{
			if (m_tagIds.Count != 0)
			{
				m_tagIds.Clear();
				m_tagList.Count = 0;
			}
			return;
		}
		List<int> kiboDuelTag = TDBaseTable<TDPetTable, TDPet, int>.GetData(petCfgId).kiboDuelTag;
		if (kiboDuelTag == null || kiboDuelTag.Count == 0)
		{
			if (m_tagIds.Count != 0)
			{
				m_tagIds.Clear();
				m_tagList.Count = 0;
			}
			return;
		}
		if (m_tagIds.Count == kiboDuelTag.Count)
		{
			bool flag = true;
			for (int i = 0; i < m_tagIds.Count; i++)
			{
				if (m_tagIds.get_Item(i) != kiboDuelTag.get_Item(i))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		m_tagIds.Clear();
		m_tagIds.AddRange(kiboDuelTag);
		m_tagList.Count = m_tagIds.Count;
	}

	private bool TryTrigger(bool isShowTip = false)
	{
		if (m_isTeachMode)
		{
			if (isShowTip)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_entrust_troop_interim"));
			}
			return false;
		}
		return true;
	}

	private void OnClickSelect()
	{
		if (TryTrigger(isShowTip: true))
		{
			m_callback?.Invoke(this);
		}
	}

	private void OnClickRemove()
	{
		if (TryTrigger())
		{
			m_callbackRemove?.Invoke(this);
		}
	}

	private void OnPointEnterContent()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime - s_lastCardGlanceSoundTime >= 0.05f)
		{
			s_lastCardGlanceSoundTime = unscaledTime;
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_Card_Glance");
		}
		if (TryTrigger() && AppConfigManager.IsPcPlatformForUI && m_petGuid != 0)
		{
			_ = m_isDragging;
		}
	}

	private void OnPointExitContent()
	{
		if (TryTrigger() && AppConfigManager.IsPcPlatformForUI && m_petGuid != 0)
		{
			_ = m_isDragging;
		}
	}

	private void OnPointEnterExchange()
	{
		if (TryTrigger() && m_isDragging && !m_isDragSelect && m_cellMode != PetDuelEntranceCellMode.FormationPetPool)
		{
			if (m_petGuid == 0)
			{
				SetExchangeEmptySelect(value: true);
			}
			else
			{
				SetExchangeSelect(value: true);
			}
		}
	}

	private void OnPointExitExchange()
	{
		if (TryTrigger() && m_isDragging && !m_isDragSelect && m_cellMode != PetDuelEntranceCellMode.FormationPetPool)
		{
			if (m_petGuid == 0)
			{
				SetExchangeEmptySelect(value: false);
			}
			else
			{
				SetExchangeSelect(value: false);
			}
		}
	}

	private void OnTagCellAdd(GameObject go, int index, bool isReload, CellKiBoDuelTag cell)
	{
		if (cell != null && index >= 0 && index < m_tagIds.Count)
		{
			cell.SetTagId(m_tagIds.get_Item(index));
		}
	}

	private bool EnsureCardEffects()
	{
		if (m_cardEffects != null)
		{
			return true;
		}
		if (bind == null)
		{
			return false;
		}
		RectTransform component = bind.GetComponent<RectTransform>("cellconPetCardEffects");
		if (component == null)
		{
			return false;
		}
		m_cardEffects = AddModuleMulti<CellconPetCardEffects, GameObject>(this, component.gameObject);
		return m_cardEffects != null;
	}

	private void SetCardEffectsGuid(ulong guid)
	{
		if (EnsureCardEffects())
		{
			m_cardEffects.SetGuid(guid);
		}
	}

	private void OnShakeStateTimer(float deltaTime)
	{
		Animation animation = ((bind != null) ? bind.GetComponent<Animation>("KiboCardAnim") : null);
		if (animation != null)
		{
			animation.Play("anim_pagePetDuelMain_EntranceNew_330_shake_state");
		}
	}

	private void OnExchangeAudioTimer(float deltaTime)
	{
		m_petExchangeWrap = GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_PickUp_Hold");
	}

	private void StopExchangeAudio()
	{
		if (m_petExchangeWrap.IsValid())
		{
			GameAudioManager.StopSound(m_petExchangeWrap);
		}
		m_petExchangeWrap = default;
		if (m_exchangeTimerRunning && m_timerComponent != null)
		{
			m_timerComponent.RemoveTimer("exchangeAudioTimer");
			m_exchangeTimerRunning = false;
		}
	}

	private void SetOptionalActive(string key, bool value)
	{
		if (bind.HasBinder(key))
		{
			bind.SetBool(key, value);
		}
	}

	private void SetOptionalImg(string key, string value)
	{
		if (value != null && bind.HasBinder(key))
		{
			bind.SetString(key, value);
		}
	}

	private static int GetTrialPetLevel(int trialPetLevel)
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetTrialPetLevel(trialPetLevel);
	}

	private static int GetPetOriginalCost(int petCfgId)
	{
		Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(petCfgId).GetBaseAttribute();
		if (baseAttribute == null || !baseAttribute.TryGetValue(304, out var value))
		{
			return 0;
		}
		return (int)value;
	}

	private static string GetPetName(TDPet petCfg, int isSpecial, bool isStarColor = false)
	{
		if (isSpecial != 0)
		{
			List<LangString> nameSp = petCfg.nameSp;
			int num = isSpecial - 1;
			if (nameSp != null && num >= 0 && num < nameSp.Count && nameSp.get_Item(num) != null)
			{
				return nameSp.get_Item(num).value;
			}
		}
		if (!isStarColor)
		{
			return petCfg.name?.value ?? string.Empty;
		}
		return petCfg.petColorName?.value ?? petCfg.name?.value ?? string.Empty;
	}

	private string GetPetDisplayName(string fallbackName = null)
	{
		if (m_isTrial)
		{
			int key = (int)m_petGuid;
			if (TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().HasKey(key))
			{
				int trialPet = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(key).trialPet;
				if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(trialPet))
				{
					return GetPetName(TDBaseTable<TDPetTable, TDPet, int>.GetData(trialPet), 0);
				}
			}
		}
		if (m_petItem == null)
		{
			if (!m_isTrial)
			{
				return string.Empty;
			}
			return fallbackName ?? string.Empty;
		}
		if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(m_petItem.PetCfgId()))
		{
			return m_petItem.petName ?? string.Empty;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petItem.PetCfgId());
		string text = m_petItem.petName ?? string.Empty;
		if (text != GetPetName(data, 0))
		{
			return text;
		}
		return GetPetName(data, (int)m_petItem.IsSpecialPet(), m_petItem.colorMatId != 0);
	}

	private static string GetKiboCardIcon(TDPet petCfg, int isSpecial)
	{
		return GetKiboCardIconItem(petCfg, isSpecial, 1);
	}

	private static string GetKiboCardIconBg(TDPet petCfg, int isSpecial)
	{
		return GetKiboCardIconItem(petCfg, isSpecial, 2);
	}

	private static string GetKiboCardIconItem(TDPet petCfg, int isSpecial, int index1Based)
	{
		int num = index1Based - 1;
		if (num < 0)
		{
			return null;
		}
		if (isSpecial <= 0)
		{
			return GetArrayItem(petCfg.kiboCardIcon, index1Based);
		}
		List<string> listItem = GetListItem(petCfg.kiboCardIconSp, isSpecial);
		if (listItem == null || listItem.Count == 0)
		{
			return null;
		}
		if (listItem.Count > 1)
		{
			return GetListItem(listItem, index1Based);
		}
		if (string.IsNullOrEmpty(listItem.get_Item(0)))
		{
			return null;
		}
		string[] array = listItem.get_Item(0).Split(',');
		if (num >= array.Length)
		{
			return null;
		}
		return array[num];
	}

	private static string GetElementImg(TDElementType eTpl, int index)
	{
		return GetArrayItem(eTpl.kiboDuelCard, index);
	}

	private static string GetArrayItem(string[] arr, int index1Based)
	{
		int num = index1Based - 1;
		if (arr == null || num < 0 || num >= arr.Length)
		{
			return null;
		}
		return arr[num];
	}

	private static string GetListItem(List<string> list, int index1Based)
	{
		int num = index1Based - 1;
		if (list == null || num < 0 || num >= list.Count)
		{
			return null;
		}
		return list.get_Item(num);
	}

	private static List<string> GetListItem(List<List<string>> list, int index1Based)
	{
		int num = index1Based - 1;
		if (list == null || num < 0 || num >= list.Count)
		{
			return null;
		}
		return list.get_Item(num);
	}
}
