using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.ProtoID;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class DungeonEntrustSetTroopShow : UIModule
{
	protected const string BTN_PRE_TEAM = "btn_preTeam";

	protected const string BTN_NEXT_TEAM = "btn_nextTeam";

	protected const string BTN_PRE_SET = "btn_preSet";

	protected const string LIST_HERO = "list_hero";

	protected const string TXT_TEAM_NAME = "txt_teamName";

	protected const string BTN_START_FIGHT = "btn_startFight";

	protected const string RECT_PRE_TEAM = "rect_preTeam";

	protected const string RECT_NEXT_TEAM = "rect_nextTeam";

	protected const string TXT_TEAM_NUM = "txt_teamNum";

	protected const string BTN_BG = "btn_bg";

	protected const string TROOP = "troop";

	protected const string TEAM_MATCH_TIME = "teamMatchTime";

	protected RectTransformBinderWrapVector2 m_btnPreSet;

	protected LGridViewBinderModuleWrap<DungeonEntrustSetTroopCardItem> m_listHero;

	protected RectTransformBinderWrapVector2 m_btnStartFight;

	protected LButtonBinderWrap<UnityAction> m_btnBg;

	protected const string BTN_PREV_CHARACTER = "btn_prev_character";

	protected const string BTN_NEXT_CHARACTER = "btn_next_character";

	protected const string DYN_TROOP = "dyn_troop";

	protected LButton m_btnPrevCharacter;

	protected LButton m_btnNextCharacter;

	protected LDynamicModule m_dynTroop;

	private const string TroopModuleKey = "TroopModule";

	private const string TroopModuleAssetPath = "UI/Pages/DungeonEntrust/moduleDungeonEntrustSetTroop";

	private LButton m_btn_preSet;

	private LButton m_btn_preTeam;

	private LButton m_btn_nextTeam;

	private LButton m_btn_startFight;

	private LButton m_cur_btn_startFight;

	private LButton m_cur_btn_preSet;

	private RectTransform m_rectPreTeam;

	private RectTransform m_rectNextTeam;

	public int FormationPosNum;

	private List<DungeonEntrustSetTroop.HeroCardInfo> heroCarList = new List<DungeonEntrustSetTroop.HeroCardInfo>();

	private uint m_SetTeamType;

	private uint m_SetTeamIndex;

	private uint m_CurTeamIndex;

	private uint m_teamCount;

	private bool m_isEditChange;

	private PageDungeonEntrustSetTroopParam m_param;

	private bool isLockMode;

	private bool isTeachMode;

	private bool isEditing;

	private TextMeshProUGUI m_txtTeamName;

	private TextMeshProUGUI m_txtTeamNum;

	private Action m_startFightSucessCall;

	public Action<DungeonEntrustSetTroop.EEditType> OnOpenEditorPage;

	public Action OnCloseEditorPage;

	public Action<bool> OnEditorPageStateChanged;

	private DungeonEntrustSetTroop m_troop;

	private ModuleDungeonEntrustSetTroopTime m_teamMatchTime;

	private bool m_hasStartClicked;

	private ulong m_initSelectHeroGuid;

	private bool m_hideDetailBtn;

	private Formation m_formation;

	private DungeonEntrustSetTroopCardItem preItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnPrevCharacter = bind.GetComponent<LButton>("btn_prev_character");
		m_btnNextCharacter = bind.GetComponent<LButton>("btn_next_character");
		m_dynTroop = bind.GetComponent<LDynamicModule>("dyn_troop");
		m_btnPreSet = new RectTransformBinderWrapVector2("btn_preSet", bind);
		m_listHero = new LGridViewBinderModuleWrap<DungeonEntrustSetTroopCardItem>("list_hero", bind, this);
		m_btnStartFight = new RectTransformBinderWrapVector2("btn_startFight", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listHero.Dispose();
	}

	public override void Created()
	{
		m_btn_preSet = bind.Get<RectTransform>("btn_preSet").GetComponent<LButton>();
		m_btn_preTeam = bind.Get<RectTransform>("btn_preTeam").GetComponent<LButton>();
		m_btn_nextTeam = bind.Get<RectTransform>("btn_nextTeam").GetComponent<LButton>();
		m_btn_startFight = bind.Get<RectTransform>("btn_startFight").GetComponent<LButton>();
		m_rectPreTeam = bind.Get<RectTransform>("rect_preTeam");
		m_rectNextTeam = bind.Get<RectTransform>("rect_nextTeam");
		m_dynTroop.AddToggleModuleDef("TroopModule", "UI/Pages/DungeonEntrust/moduleDungeonEntrustSetTroop");
		m_txtTeamName = bind.Get<RectTransform>("txt_teamName").GetComponent<TextMeshProUGUI>();
		m_txtTeamNum = bind.Get<RectTransform>("txt_teamNum").GetComponent<TextMeshProUGUI>();
		m_btn_preSet.onClick.AddListener(OnPreSetClick);
		m_btn_preTeam.onClick.AddListener(OnPreTeam);
		m_btn_nextTeam.onClick.AddListener(OnNextTeam);
		m_btn_startFight.onClick.AddListener(OnSaveClick);
		m_listHero.SetOnAddAction(OnAddHeroItem);
		m_param = ClassManager.Get<PageDungeonEntrustSetTroopParam>();
		m_param.OnReset();
		FormationPosNum = TDGameTable.GetDataByDefaultInt("FORMATION_NUMBER", 3);
		for (int i = 0; i < FormationPosNum; i++)
		{
			DungeonEntrustSetTroop.HeroCardInfo item = new DungeonEntrustSetTroop.HeroCardInfo
			{
				Index = i
			};
			heroCarList.Add(item);
		}
		m_cur_btn_startFight = m_btn_startFight;
		m_cur_btn_preSet = m_btn_preSet;
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Page_Open_L2");
		NetManager.AddListener(CSProtoIDType.CSProtoLvUpHero, OnCSProtoLvUpHero);
		NetManager.AddListener(CSProtoIDType.CSProtoPlayerClothesInfoChange, OnCSProtoLvUpHero);
		NetManager.AddListener(CSProtoIDType.CSProtoPinchFaceDataUp, OnCSProtoLvUpHero);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.removePet, OnRemovePet);
		m_btnPrevCharacter?.onClick.AddListener(OnClickPrevCharacter);
		m_btnNextCharacter?.onClick.AddListener(OnClickNextCharacter);
	}

	public override void Destroy()
	{
		base.Destroy();
		NetManager.RemoveListener(CSProtoIDType.CSProtoLvUpHero, OnCSProtoLvUpHero);
		NetManager.RemoveListener(CSProtoIDType.CSProtoPlayerClothesInfoChange, OnCSProtoLvUpHero);
		NetManager.RemoveListener(CSProtoIDType.CSProtoPinchFaceDataUp, OnCSProtoLvUpHero);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.removePet, OnRemovePet);
		m_btnPrevCharacter?.onClick.RemoveAllListeners();
		m_btnNextCharacter?.onClick.RemoveAllListeners();
	}

	private void OnRemovePet(EPetStoreEvent id, VarList args)
	{
		PetStore store = StoreManager.GetStore<PetStore>();
		bool flag = false;
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.PetGuid != 0 && store.GetPet(heroCar.PetGuid) == null)
			{
				heroCar.PetGuid = 0uL;
				heroCar.Item?.ShowPetIcon(0uL);
				flag = true;
			}
		}
		if (flag)
		{
			UpdateShow();
			if (isEditing && m_param.EditType == DungeonEntrustSetTroop.EEditType.Pet && m_param.CardInfo != null)
			{
				m_troop?.RefreshSelectSlot(m_param);
			}
		}
	}

	private void OnCSProtoLvUpHero(int errCode, object msgdata)
	{
		if (errCode != 0)
		{
			return;
		}
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			heroCar.Item?.RefreshHero();
		}
		m_troop.RefreshTeamList();
	}

	public void RequestClosePage(string name)
	{
		if (isEditing)
		{
			RequestClose(isSave: false);
			OnCloseEditorPage?.Invoke();
		}
		else
		{
			UIManager.Close(name);
		}
	}

	public void EditMode(Action startFightSucessCall = null, LButton preSetBtn = null, LButton startFightBtn = null, int setTeamType = -1, ulong initSelectHeroGuid = 0uL, bool hideDetailBtn = false)
	{
		isTeachMode = false;
		if (setTeamType == -1)
		{
			m_SetTeamType = AzurWorld.formationMgr.GetCurFormationType();
		}
		else
		{
			m_SetTeamType = (uint)setTeamType;
		}
		m_initSelectHeroGuid = initSelectHeroGuid;
		m_hideDetailBtn = hideDetailBtn;
		m_teamCount = FormationConst.FormationTeamPresetCount.get_Item((FormationConst.FormationType)m_SetTeamType);
		m_cur_btn_preSet.gameObject.SetActive(value: false);
		m_cur_btn_startFight.gameObject.SetActive(value: false);
		m_cur_btn_preSet = ((preSetBtn != null) ? preSetBtn : m_btn_preSet);
		m_cur_btn_startFight = ((startFightBtn != null) ? startFightBtn : m_btn_startFight);
		m_cur_btn_preSet.gameObject.SetActive(value: true);
		m_cur_btn_startFight.gameObject.SetActive(value: true);
		m_cur_btn_preSet.onClick.RemoveListener(OnPreSetClick);
		m_cur_btn_preSet.onClick.AddListener(OnPreSetClick);
		m_cur_btn_startFight.onClick.RemoveListener(OnSaveClick);
		m_cur_btn_startFight.onClick.AddListener(OnSaveClick);
		m_startFightSucessCall = startFightSucessCall;
		isLockMode = false;
		UpdateHideNode();
		m_formation = AzurWorld.formationMgr.GetFormation(m_SetTeamType);
		m_SetTeamIndex = m_formation.index;
		SetTeamIndex(m_SetTeamIndex);
		m_hasStartClicked = false;
	}

	public void LockMode(List<int> heroInterimCids)
	{
		isTeachMode = true;
		for (int i = 0; i < heroCarList.Count; i++)
		{
			int heroInterimCid = 0;
			if (i < heroInterimCids.Count)
			{
				heroInterimCid = heroInterimCids.get_Item(i);
			}
			heroCarList.get_Item(i).HeroInterimCid = heroInterimCid;
			heroCarList.get_Item(i).HeoroGuid = 0uL;
			heroCarList.get_Item(i).PetGuid = 0uL;
			heroCarList.get_Item(i).IsLockState = true;
		}
		isLockMode = true;
		m_cur_btn_preSet.gameObject.SetActive(value: false);
		m_rectPreTeam.SetActive(_active: false);
		m_rectNextTeam.gameObject.SetActive(value: false);
		m_cur_btn_startFight.gameObject.SetActive(value: false);
		UpdateHideNode();
		UpdateShow(isEditChange: false);
	}

	private void UpdateHideNode()
	{
		if (isTeachMode)
		{
			m_btn_nextTeam.SetActive(_active: false);
			m_btn_preTeam.SetActive(_active: false);
			m_txtTeamName.SetActive(_active: false);
			m_txtTeamNum.SetActive(_active: false);
			return;
		}
		if (isEditing)
		{
			m_btn_nextTeam.SetActive(_active: false);
			m_btn_preTeam.SetActive(_active: false);
			m_txtTeamName.SetActive(_active: false);
			m_txtTeamNum.SetActive(_active: false);
		}
		else
		{
			m_btn_nextTeam.SetActive(_active: true);
			m_btn_preTeam.SetActive(_active: true);
			m_txtTeamName.SetActive(_active: true);
			m_txtTeamNum.SetActive(_active: true);
		}
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.Item != null)
			{
				heroCar.Item.SetIndexVisible(!isTeachMode && isEditing);
			}
		}
	}

	public void OpenTeamMatchTime()
	{
		if (m_teamMatchTime == null)
		{
			m_teamMatchTime = AddModule<ModuleDungeonEntrustSetTroopTime, GameObject>(this, bind.Get<RectTransform>("teamMatchTime").gameObject);
		}
	}

	private void OnDragStart(GameObject go, ulong guid)
	{
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.Item != null)
			{
				heroCar.Item.OnTroopDragStart(canSelect: true, m_param.EditType);
			}
		}
		if (m_param.EditType == DungeonEntrustSetTroop.EEditType.Hero)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Tab_B_Glance_L1");
		}
		else
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Tab_B_Glance_L1");
		}
	}

	private void OnDragEnd(GameObject go, ulong guid)
	{
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.Item != null)
			{
				heroCar.Item.RefreshSelect();
			}
		}
	}

	private void OnAddHeroItem(GameObject go, int index, bool isStart, DungeonEntrustSetTroopCardItem cellHero)
	{
		heroCarList.get_Item(index).Item = cellHero;
		cellHero.SetData(heroCarList.get_Item(index), OnClickSlot, OnClickPet, index);
		cellHero.SetHorizontalNavigationHandler(TryFindCharacterFocusTarget);
		cellHero.SetIndexVisible(!isTeachMode && isEditing);
		if (m_initSelectHeroGuid != 0 && heroCarList.get_Item(index).HeoroGuid == m_initSelectHeroGuid)
		{
			OnClickSlot(cellHero);
			m_initSelectHeroGuid = 0uL;
		}
		cellHero.gameObject.transform.localScale = Vector3.one;
	}

	private void OnClickSlot(DungeonEntrustSetTroopCardItem slot)
	{
		if (isLockMode)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_entrust_troop_interim"));
			return;
		}
		SelectInfo(slot, isHero: true);
		OpenEdit(DungeonEntrustSetTroop.EEditType.Hero, slot.Info);
	}

	private void OnClickPet(DungeonEntrustSetTroopCardItem slot)
	{
		if (isLockMode)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_entrust_troop_interim"));
			return;
		}
		if (slot.Info.HeoroGuid == 0L)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("residual_code_pagequickformation_03"));
			return;
		}
		SelectInfo(slot, isHero: false);
		OpenEdit(DungeonEntrustSetTroop.EEditType.Pet, slot.Info);
	}

	private void SelectInfo(DungeonEntrustSetTroopCardItem slot, bool isHero)
	{
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			heroCar.IsSelect = false;
			heroCar.IsSelectPet = false;
			heroCar.Item?.RefreshSelect();
		}
		slot.Info.IsSelectPet = !isHero;
		slot.Info.IsSelect = isHero;
		slot.RefreshSelect();
		preItem = slot;
	}

	public void OnPreSetClick()
	{
		OpenEdit(DungeonEntrustSetTroop.EEditType.Team);
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
	}

	private void OpenEdit(DungeonEntrustSetTroop.EEditType editType, DungeonEntrustSetTroop.HeroCardInfo cardInfo = null)
	{
		m_param.EditType = editType;
		m_param.list = heroCarList;
		m_param.SetTeamIndex = m_CurTeamIndex;
		m_param.SetTeamType = m_SetTeamType;
		m_param.RequestCloseCall = RequestClose;
		m_param.OnDragStart = OnDragStart;
		m_param.OnDragEnd = OnDragEnd;
		m_param.KeyDeletePetCall = OnKeyDeletePetCall;
		m_param.CardInfo = cardInfo;
		m_param.UpdateSlotSelectCall = UpdateSlotSelect;
		m_param.hideDetailBtn = m_hideDetailBtn;
		m_param.UpdateCall = () =>
		{
			if (m_CurTeamIndex != m_param.SetTeamIndex)
			{
				SetTeamIndex(m_param.SetTeamIndex);
			}
			else
			{
				UpdateShow();
			}
		};
		if (editType != DungeonEntrustSetTroop.EEditType.Team)
		{
			m_rectNextTeam.gameObject.SetActive(value: false);
			m_rectPreTeam.gameObject.SetActive(value: false);
			m_cur_btn_preSet.gameObject.SetActive(value: false);
			m_cur_btn_startFight.gameObject.SetActive(value: false);
		}
		OpenTroop(m_param);
		OnOpenEditorPage?.Invoke(editType);
	}

	private void OnKeyDeletePetCall(bool isDeletePet)
	{
		if (isDeletePet && heroCarList.Count > 0 && heroCarList.get_Item(0).Item != null)
		{
			OnClickSlot(heroCarList.get_Item(0).Item);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (isEditing)
		{
			AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: false);
		}
	}

	public void UpdateTopBar()
	{
		if (isEditing)
		{
			AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: false);
		}
	}

	private void CloseTroop()
	{
		UIManager.Close("PageDungeonEntrustSetTroop");
		m_troop.OnBeforeHideEditor();
		m_troop.gameObject.SetActive(value: false);
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: true);
		string parentPageName = GetParentPageName();
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && string.Equals(pageAreaState.pageName, parentPageName, StringComparison.OrdinalIgnoreCase) && (string.Equals(pageAreaState.areaName, "PresetTeam") || string.Equals(pageAreaState.areaName, "EditTeam")))
		{
			UIPageAreaStateMachine.instance.PopArea(pageAreaState.pageName, pageAreaState.areaName);
		}
		isEditing = false;
		UpdateHideNode();
		OnEditorPageStateChanged?.Invoke(obj: false);
		OnCloseEditorPage?.Invoke();
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Halfscreen_Close");
	}

	private void OpenTroop(PageDungeonEntrustSetTroopParam param, bool forceShow = false)
	{
		isEditing = true;
		if (_EnsureTroopModule(param))
		{
			UpdateHideNode();
			if (m_troop.gameObject.activeSelf && !forceShow)
			{
				m_troop.RefreshSelectSlot(param);
			}
			else
			{
				_ShowTroopModule(param);
			}
			OnEditorPageStateChanged?.Invoke(obj: true);
		}
	}

	private void _ShowTroopModule(PageDungeonEntrustSetTroopParam param)
	{
		m_troop.SetParam(param);
		m_troop.gameObject.SetActive(value: true);
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: false);
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Halfscreen_Open");
	}

	private bool _EnsureTroopModule(PageDungeonEntrustSetTroopParam param)
	{
		if (m_troop != null)
		{
			return true;
		}
		m_dynTroop.SetCurrentModuleByKey(this, "TroopModule", ELPrefabLoadType.ForceSync, (DungeonEntrustSetTroop module) =>
		{
			m_troop = module;
			OpenTroop(param, forceShow: true);
		});
		return false;
	}

	private void UpdateSlotSelect()
	{
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.Index != m_param.CardInfo.Index)
			{
				heroCar.IsSelect = false;
				heroCar.IsSelectPet = false;
			}
			else
			{
				m_param.CardInfo.IsSelect = false;
				m_param.CardInfo.IsSelectPet = false;
				if (m_param.EditType == DungeonEntrustSetTroop.EEditType.Hero)
				{
					m_param.CardInfo.IsSelect = true;
				}
				else if (m_param.EditType == DungeonEntrustSetTroop.EEditType.Pet)
				{
					m_param.CardInfo.IsSelectPet = true;
				}
			}
			heroCar.Item.RefreshSelect();
		}
	}

	public void ClickBgClose()
	{
		if (UIManager.GetPage("PageDungeonEntrustSetTroop") is PageDungeonEntrustSetTroop { isShowed: not false })
		{
			RequestClose(isSave: false);
		}
	}

	public void RequestClose(bool isSave)
	{
		Closeed();
		if (!isSave)
		{
			SetTeamIndex(m_CurTeamIndex);
		}
	}

	private void Closeed()
	{
		CloseTroop();
		m_rectNextTeam.gameObject.SetActive(value: true);
		m_rectPreTeam.SetActive(_active: true);
		m_cur_btn_startFight.gameObject.SetActive(value: true);
		m_cur_btn_preSet.gameObject.SetActive(value: true);
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			heroCar.IsSelect = false;
			heroCar.IsSelectPet = false;
			heroCar.Item.RefreshSelect();
		}
	}

	private void UpdateShow(bool isEditChange = true)
	{
		if (heroCarList.get_Item(0).Item != null)
		{
			foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
			{
				heroCar.Item?.Refresh();
			}
			return;
		}
		m_listHero.Count = heroCarList.Count;
	}

	private void OnClickPrevCharacter()
	{
		NavigateCharacter(-1);
	}

	private void OnClickNextCharacter()
	{
		NavigateCharacter(1);
	}

	private bool TryFindCharacterFocusTarget(LSelectable source, MoveDirection direction, out Selectable target)
	{
		target = null;
		if (!InputManager.IsEnableGamePad || source.navigation.mode == Navigation.Mode.None || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.areaName != "Default" || !string.Equals(pageAreaState.pageName, GetParentPageName(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		int num = -1;
		for (int i = 0; i < heroCarList.Count; i++)
		{
			DungeonEntrustSetTroopCardItem item = heroCarList.get_Item(i).Item;
			if (item != null)
			{
				if (source == item.HeroNavigationTarget)
				{
					num = i * 2;
				}
				else if (source == item.PetNavigationTarget)
				{
					num = i * 2 + 1;
				}
				if (num >= 0)
				{
					break;
				}
			}
		}
		if (num < 0)
		{
			return false;
		}
		int num2 = ((direction != MoveDirection.Left) ? 1 : (-1));
		int num3 = heroCarList.Count * 2;
		for (int j = 0; j < num3; j++)
		{
			num = (num + num2 + num3) % num3;
			DungeonEntrustSetTroop.HeroCardInfo heroCardInfo = heroCarList.get_Item(num / 2);
			bool flag = num % 2 == 1;
			if (heroCardInfo.Item != null && (!flag || heroCardInfo.HeoroGuid != 0L || heroCardInfo.HeroInterimCid != 0))
			{
				LSelectable lSelectable = (flag ? heroCardInfo.Item.PetNavigationTarget : heroCardInfo.Item.HeroNavigationTarget);
				if (!(lSelectable == null) && lSelectable.IsActive() && lSelectable.IsInteractable() && lSelectable.ShouldBeManaged() && lSelectable.navigation.mode != Navigation.Mode.None)
				{
					target = lSelectable;
					return true;
				}
			}
		}
		target = source;
		return true;
	}

	private void NavigateCharacter(int direction)
	{
		if (heroCarList.Count == 0)
		{
			return;
		}
		int count = heroCarList.Count;
		int num = count * 2;
		int num2 = -1;
		for (int i = 0; i < count; i++)
		{
			if (heroCarList.get_Item(i).IsSelect)
			{
				num2 = i * 2;
				break;
			}
			if (heroCarList.get_Item(i).IsSelectPet)
			{
				num2 = i * 2 + 1;
				break;
			}
		}
		if (num2 == -1)
		{
			DungeonEntrustSetTroop.HeroCardInfo heroCardInfo = heroCarList.get_Item(0);
			if (heroCardInfo.Item != null)
			{
				heroCardInfo.Item.PerformClickHero();
			}
			return;
		}
		for (int j = 0; j < num; j++)
		{
			num2 = (num2 + direction + num) % num;
			int index = num2 / 2;
			bool flag = num2 % 2 == 1;
			DungeonEntrustSetTroop.HeroCardInfo heroCardInfo2 = heroCarList.get_Item(index);
			bool flag2 = heroCardInfo2.HeoroGuid != 0 || heroCardInfo2.HeroInterimCid > 0;
			if ((!flag || flag2) && heroCardInfo2.Item != null)
			{
				if (flag)
				{
					heroCardInfo2.Item.PerformClickPet();
				}
				else
				{
					heroCardInfo2.Item.PerformClickHero();
				}
				break;
			}
		}
	}

	private void OnPreTeam()
	{
		TryExitEdit(() =>
		{
			SetTeamIndex(m_CurTeamIndex - 1);
		});
	}

	private void OnNextTeam()
	{
		TryExitEdit(() =>
		{
			SetTeamIndex(m_CurTeamIndex + 1);
		});
	}

	private void SetTeamIndex(uint index)
	{
		if (index == 0)
		{
			index = m_teamCount;
		}
		if (index > m_teamCount)
		{
			index = 1u;
		}
		m_CurTeamIndex = index;
		m_param.SetTeamIndex = m_CurTeamIndex;
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			heroCar.CurTeamIndex = m_CurTeamIndex;
		}
		UpdateTeam();
	}

	public void TryExitEdit(Action call)
	{
		call();
	}

	public static List<DungeonEntrustSetTroop.HeroInfo> GetPresetTeamList(uint teamType, uint curTeamIndex)
	{
		List<ulong> formationPosData = AzurWorld.formationMgr.GetFormationPosData(teamType, curTeamIndex);
		List<DungeonEntrustSetTroop.HeroInfo> list = new List<DungeonEntrustSetTroop.HeroInfo>();
		for (int i = 0; i < formationPosData.Count; i++)
		{
			ulong heroGuid = formationPosData.get_Item(i);
			AzurWorld.heroMgr.GetHero(heroGuid);
			ulong petByFormationPosIndex = AzurWorld.formationMgr.GetPetByFormationPosIndex(teamType, curTeamIndex, i);
			list.Add(new DungeonEntrustSetTroop.HeroInfo
			{
				heroGuid = heroGuid,
				petGuid = petByFormationPosIndex,
				index = (uint)i
			});
		}
		return list;
	}

	private void UpdateTeam()
	{
		List<DungeonEntrustSetTroop.HeroInfo> presetTeamList = GetPresetTeamList(m_SetTeamType, m_CurTeamIndex);
		for (int i = 0; i < presetTeamList.Count; i++)
		{
			DungeonEntrustSetTroop.HeroCardInfo heroCardInfo = heroCarList.get_Item(i);
			heroCardInfo.HeoroGuid = presetTeamList.get_Item(i).heroGuid;
			heroCardInfo.PetGuid = presetTeamList.get_Item(i).petGuid;
		}
		UpdateShow(isEditChange: false);
		string formationName = AzurWorld.formationMgr.GetFormationName(m_SetTeamType, m_CurTeamIndex);
		string text = m_CurTeamIndex.ToString();
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		m_txtTeamNum.text = text;
		m_txtTeamName.text = StringTool.Format("/ {0}", formationName);
	}

	public void OnSaveClick()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDWordsTable.GetValue("notice_cannot_goscene3");
			AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			return;
		}
		int num = 0;
		foreach (DungeonEntrustSetTroop.HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.HeoroGuid != 0 || heroCar.HeroInterimCid > 0)
			{
				num++;
			}
		}
		if (num == 0)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get("notice_formation_onelive"));
		}
		else
		{
			if (m_hasStartClicked)
			{
				return;
			}
			if (StoreManager.GetStore<MultiTeamStore>().GetLevelId() > 0)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				string value2 = TDWordsTable.GetValue("dungeon_crisiscrusade_team_tips");
				pageCommonTipParams.txtContent = value2;
				pageCommonTipParams.confirmCallback = () =>
				{
					StoreManager.GetStore<MultiTeamStore>().ReqExitTeam(isLeader: false, () =>
					{
						OnReqChangeCurFormation();
					});
				};
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				OnReqChangeCurFormation();
			}
		}
	}

	public void OnReqChangeCurFormation()
	{
		m_hasStartClicked = true;
		AzurWorld.formationMgr.ReqChangeCurFormation(m_SetTeamType, m_CurTeamIndex, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				m_startFightSucessCall?.Invoke();
			}
			else
			{
				m_hasStartClicked = false;
			}
		});
	}

	public void ResetHasStartClicked()
	{
		m_hasStartClicked = false;
	}

	private LuaTable CurTeamToLuaTable()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < heroCarList.Count; i++)
		{
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set("hero_guid", heroCarList.get_Item(i).HeoroGuid);
			luaTable2.Set("pet_guid", heroCarList.get_Item(i).PetGuid);
			luaTable.Set(i + 1, luaTable2);
		}
		return luaTable;
	}

	private List<ulong> getChangedPet()
	{
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < heroCarList.Count; i++)
		{
			if (heroCarList.get_Item(i).HeoroGuid != 0)
			{
				AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroCarList.get_Item(i).HeoroGuid);
				ulong heroPetGuid = AzurWorld.heroMgr.GetHeroPetGuid(heroCarList.get_Item(i).HeoroGuid);
				if (heroCarList.get_Item(i).PetGuid != heroPetGuid)
				{
					list.Add(heroCarList.get_Item(i).HeoroGuid);
				}
			}
		}
		return list;
	}
}
