using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class DungeonEntrustSetTroopCardItem : UIModule
{
	protected const string IMG_HERO = "img_hero";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_NAME = "txt_name";

	protected const string CELL_PIXEL_PET = "cellPixelPet";

	protected const string LIST_STAR = "list_star";

	protected const string GB_HERO = "gb_hero";

	protected const string GB_EMPTY = "gb_empty";

	protected const string IMG_ELEMENT = "img_Element";

	protected const string GB_SELECT = "gb_select";

	protected const string BTN_PET = "btn_pet";

	protected const string GB_LOCK = "gb_lock";

	protected const string BTN_ITEM = "btn_item";

	protected const string TXT_INDEX = "txt_index";

	protected const string RECT_SUB_ELEMENT = "rect_subElement";

	protected const string IMG_SUB_ELEMENT = "img_SubElement";

	protected const string RECT_MAIN_ELEMENT = "rect_mainElement";

	protected const string RECT_INDEX = "rect_index";

	protected const string GB_CAN_SELECT = "gb_canSelect";

	protected const string GB_PET = "gb_pet";

	protected const string GB_PETBG = "gb_petbg";

	protected const string GB_PETBG_EMPTY = "gb_petbgEmpty";

	protected const string GB_TRY = "gb_try";

	protected const string GO_EMPTY = "go_empty";

	protected const string GO_HERO = "go_hero";

	protected const string PANEL_PET_EMPTY = "Panel_pet_empty";

	protected const string PANEL_PET_EMPTY_SELECT = "Panel_pet_emptySelect";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<DungeonEntrustStarItem> m_listStar;

	protected GameObjectBinderWrapBool m_gbHero;

	protected GameObjectBinderWrapBool m_gbEmpty;

	protected LImageBinderWrap<string> m_imgElement;

	protected GameObjectBinderWrapBool m_gbSelect;

	protected GameObjectBinderWrapBool m_gbLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	protected LImageBinderWrap<string> m_imgSubElement;

	protected GameObjectBinderWrapBool m_gbCanSelect;

	protected GameObjectBinderWrapBool m_gbPet;

	protected GameObjectBinderWrapBool m_gbPetbg;

	protected GameObjectBinderWrapBool m_gbPetbgEmpty;

	protected GameObjectBinderWrapBool m_gbTry;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected GameObjectBinderWrapBool m_goHero;

	protected GameObjectBinderWrapBool m_panelPetEmpty;

	protected GameObjectBinderWrapBool m_panelPetEmptySelect;

	private Action<DungeonEntrustSetTroopCardItem> m_clickCall;

	private Action<DungeonEntrustSetTroopCardItem> m_petClickCall;

	public DungeonEntrustSetTroop.HeroCardInfo Info;

	private LImage m_imgHero;

	private TableComponent<CellPixelPetFormation> petCell;

	private GameObject item;

	private CellPixelPetFormation cellPixelPet;

	private LButton m_btnItem;

	private LButton m_btnPet;

	private LSelectable.HorizontalNavigationHandler m_horizontalNavigationHandler;

	private int m_index;

	private Vector3 m_heroIconDefaultPos = Vector3.zero;

	private RectTransform m_rectSubElement;

	private RectTransform m_rectMainElement;

	private RectTransform m_rectIndex;

	private bool m_parentDragging;

	private DungeonEntrustSetTroop.EEditType m_dragEditType;

	private TimerComponent m_TimerComponent;

	public Animator m_AnimatorSlot;

	private bool isInited;

	private ulong preHeroId;

	private ulong prePetId;

	private uint preTeamIndex;

	private bool openDelay;

	public LSelectable HeroNavigationTarget => m_btnItem;

	public LSelectable PetNavigationTarget => m_btnPet;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listStar = new LListBinderModuleWrap<DungeonEntrustStarItem>("list_star", bind, this);
		m_gbHero = new GameObjectBinderWrapBool("gb_hero", bind);
		m_gbEmpty = new GameObjectBinderWrapBool("gb_empty", bind);
		m_imgElement = new LImageBinderWrap<string>("img_Element", bind);
		m_gbSelect = new GameObjectBinderWrapBool("gb_select", bind);
		m_gbLock = new GameObjectBinderWrapBool("gb_lock", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_imgSubElement = new LImageBinderWrap<string>("img_SubElement", bind);
		m_gbCanSelect = new GameObjectBinderWrapBool("gb_canSelect", bind);
		m_gbPet = new GameObjectBinderWrapBool("gb_pet", bind);
		m_gbPetbg = new GameObjectBinderWrapBool("gb_petbg", bind);
		m_gbPetbgEmpty = new GameObjectBinderWrapBool("gb_petbgEmpty", bind);
		m_gbTry = new GameObjectBinderWrapBool("gb_try", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goHero = new GameObjectBinderWrapBool("go_hero", bind);
		m_panelPetEmpty = new GameObjectBinderWrapBool("Panel_pet_empty", bind);
		m_panelPetEmptySelect = new GameObjectBinderWrapBool("Panel_pet_emptySelect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public void SetHorizontalNavigationHandler(LSelectable.HorizontalNavigationHandler handler)
	{
		if (m_btnItem != null && m_btnItem.horizontalNavigationOverride == m_horizontalNavigationHandler)
		{
			m_btnItem.horizontalNavigationOverride = handler;
		}
		if (m_btnPet != null && m_btnPet.horizontalNavigationOverride == m_horizontalNavigationHandler)
		{
			m_btnPet.horizontalNavigationOverride = handler;
		}
		m_horizontalNavigationHandler = handler;
	}

	public override void Created()
	{
		petCell = AddComponent<TableComponent<CellPixelPetFormation>>();
		item = bind.Get<RectTransform>("cellPixelPet").gameObject;
		m_listStar.SetOnAddAction(OnAddStar);
		m_btnItem = bind.Get<RectTransform>("btn_item").GetComponent<LButton>();
		m_btnPet = bind.Get<RectTransform>("btn_pet").GetComponent<LButton>();
		m_btnItem.onClick.AddListener(OnSlotClick);
		m_btnPet.onClick.AddListener(OnPetClick);
		m_btnItem.onPointerEnter.AddListener(OnHeroPointerEnter);
		m_btnItem.onPointerExit.AddListener(OnHeroPointerExit);
		m_btnPet.onPointerEnter.AddListener(OnPetPointerEnter);
		m_btnPet.onPointerExit.AddListener(OnPetPointerExit);
		m_imgHero = bind.Get<RectTransform>("img_hero").GetComponent<LImage>();
		m_rectSubElement = bind.Get<RectTransform>("rect_subElement");
		m_rectMainElement = bind.Get<RectTransform>("rect_mainElement");
		m_rectIndex = bind.Get<RectTransform>("rect_index");
		m_TimerComponent = AddComponent<TimerComponent>();
		m_AnimatorSlot = gameObject.GetComponent<Animator>();
		m_AnimatorSlot.enabled = true;
		m_heroIconDefaultPos = m_imgHero.rectTransform.localPosition;
		Transform transform = item.transform.Find("pet");
		if (transform != null)
		{
			LHitArea component = transform.GetComponent<LHitArea>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ERefreshMainPlayer, OnRefreshMainPlayer);
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ESyncHeroServerData, OnSyncHeroServerData);
	}

	public override void OnClose()
	{
		SetHorizontalNavigationHandler(null);
		base.OnClose();
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ERefreshMainPlayer, OnRefreshMainPlayer);
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ESyncHeroServerData, OnSyncHeroServerData);
		if (petCell != null)
		{
			foreach (KeyValuePair<GameObject, CellPixelPetFormation> cell in petCell.GetCells())
			{
				cell.Value?.ReleasePetHeadTexture();
			}
		}
		petCell?.OnClose();
	}

	private void OnRefreshMainPlayer(EHeroEvent id, VarList args)
	{
		if (Info.HeoroGuid == AzurWorld.heroMgr.GetDefaultHeroGuid())
		{
			RefreshHero();
		}
	}

	private void OnSyncHeroServerData(EHeroEvent id, VarList args)
	{
		if (Info.HeoroGuid != 0L && args.GetObject(0) is Azur.Gameplay.PlayerModule.HeroData heroData && heroData.guid == Info.HeoroGuid)
		{
			RefreshHero();
		}
	}

	public int GetIndex()
	{
		return m_index;
	}

	private void OnSlotClick()
	{
		m_clickCall(this);
	}

	private void OnPetClick()
	{
		m_petClickCall(this);
	}

	public bool IsFindHero(LImage img)
	{
		if (img.GetInstanceID() == m_btnItem.GetComponent<LImage>().GetInstanceID())
		{
			return true;
		}
		return false;
	}

	public bool IsFindPet(LImage img)
	{
		if (img.GetInstanceID() == m_btnPet.GetComponent<LImage>().GetInstanceID())
		{
			return true;
		}
		if (cellPixelPet != null && cellPixelPet.gameObject.activeSelf && img.transform.IsChildOf(item.transform))
		{
			return true;
		}
		return false;
	}

	private void OnAddStar(GameObject obj, int index, bool flag, DungeonEntrustStarItem cell)
	{
	}

	public void SetData(DungeonEntrustSetTroop.HeroCardInfo info, Action<DungeonEntrustSetTroopCardItem> clickCall, Action<DungeonEntrustSetTroopCardItem> petClickCall, int index)
	{
		cellPixelPet = petCell.Spawn(item, index);
		Info = info;
		Info.Item = this;
		m_index = index;
		m_clickCall = clickCall;
		m_petClickCall = petClickCall;
		if (!isInited)
		{
			ulong num = ((Info.HeoroGuid != 0) ? Info.HeoroGuid : ((ulong)Info.HeroInterimCid));
			m_goEmpty.Value = num == 0;
			m_goHero.Value = num != 0;
		}
		Refresh();
		isInited = true;
		m_AnimatorSlot.keepAnimatorStateOnDisable = true;
	}

	public void RefreshSelect()
	{
		m_parentDragging = false;
		m_gbSelect.Value = Info.IsSelect;
		m_gbCanSelect.Value = Info.IsSelect;
		UpdatePetSelect();
	}

	public void SetIndexVisible(bool visible)
	{
		m_rectIndex.SetActive(visible);
	}

	public void OnTroopDragStart(bool canSelect, DungeonEntrustSetTroop.EEditType editType)
	{
		m_parentDragging = true;
		m_dragEditType = editType;
		m_gbCanSelect.Value = canSelect;
		m_gbSelect.Value = false;
	}

	private void OnHeroPointerEnter()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Glance_L2");
		if (m_parentDragging && m_dragEditType == DungeonEntrustSetTroop.EEditType.Hero)
		{
			m_gbSelect.Value = true;
		}
	}

	private void OnHeroPointerExit()
	{
		if (m_parentDragging && m_dragEditType == DungeonEntrustSetTroop.EEditType.Hero)
		{
			m_gbSelect.Value = false;
		}
	}

	private void OnPetPointerEnter()
	{
	}

	private void OnPetPointerExit()
	{
	}

	public void RefreshLockState()
	{
		m_gbLock.Value = Info.IsLockState;
	}

	public void Refresh()
	{
		openDelay = true;
		if (isInited && preTeamIndex == Info.CurTeamIndex)
		{
			openDelay = true;
		}
		preTeamIndex = Info.CurTeamIndex;
		ulong num = ((Info.HeoroGuid != 0) ? Info.HeoroGuid : ((ulong)Info.HeroInterimCid));
		Info.Item.gameObject.SetActive(value: true);
		if (num != 0)
		{
			SetSlotAnimatorParam("Filled", isTrue: true);
		}
		else
		{
			if (!isInited)
			{
				m_AnimatorSlot.Play("showEmpty");
			}
			SetSlotAnimatorParam("Filled", isTrue: false);
		}
		m_txtIndex.Value = (m_index + 1).ToString();
		TryRefreshHeroAnim(num);
		TryRefreshPetAnim();
		RefreshSelect();
		RefreshLockState();
	}

	private void TryRefreshHeroAnim(ulong curHeroId)
	{
		if (curHeroId != preHeroId)
		{
			if (preHeroId != 0 && curHeroId != 0)
			{
				SetSlotAnimatorTrigger("ChangeHero", 0.264f, RefreshHero);
				GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Focus");
			}
			else if (curHeroId == 0L)
			{
				m_goEmpty.Value = true;
				AddTimerOnce(0.3f, CloseGoHero);
			}
			else
			{
				m_gbHero.Value = true;
				RefreshHero();
				AddTimerOnce(0.15f, CloseGoEmpty);
				GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Focus");
			}
		}
		preHeroId = ((Info.HeoroGuid != 0) ? Info.HeoroGuid : ((ulong)Info.HeroInterimCid));
	}

	private void TryRefreshPetAnim()
	{
		if (Info.PetGuid != prePetId)
		{
			SetSlotAnimatorTrigger("ChangePet", 0.017f, RefreshPet);
		}
		else if (Info.PetGuid == 0L)
		{
			RefreshPet();
		}
		prePetId = Info.PetGuid;
	}

	private void RefreshPet()
	{
		ShowPetIcon(Info.PetGuid);
	}

	public void ShowPetIcon(ulong petGuid)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		bool flag = petGuid != 0 && pet != null;
		m_panelPetEmpty.Value = !flag;
		m_gbPetbgEmpty.Value = !flag;
		m_gbPetbg.Value = flag;
		cellPixelPet.gameObject.SetActive(flag);
		if (petGuid != 0 && pet != null)
		{
			cellPixelPet.SyncBindData(5, pet.configId, petGuid, OnPetContentClick, null, notSelectGray: true, showGameplayStatus: false);
		}
		UpdatePetSelect();
	}

	private void UpdatePetSelect()
	{
		if (cellPixelPet.gameObject.activeSelf)
		{
			cellPixelPet.RefreshView();
			cellPixelPet.SetSelected(Info.IsSelectPet);
		}
		else
		{
			m_panelPetEmptySelect.Value = Info.IsSelectPet;
		}
	}

	private void OnPetContentClick(LuaTable td)
	{
		OnPetClick();
	}

	public void RefreshHero()
	{
		m_gbHero.Value = false;
		m_gbEmpty.Value = false;
		if (Info.HeoroGuid != 0 || Info.HeroInterimCid > 0)
		{
			m_gbHero.Value = true;
			TDHero tDHero = default;
			TDHeroClothing tDHeroClothing = default;
			int num = 0;
			string value = "";
			if (Info.HeroInterimCid > 0)
			{
				TDHeroInterim data = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(Info.HeroInterimCid);
				num = data.level;
				try
				{
					value = data.name.value;
				}
				catch (Exception ex)
				{
					Debug.LogError("HeroInterimCid " + Info.HeroInterimCid + "\n" + ex.Message);
				}
				int heroId = data.GetHeroId();
				tDHero = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
				tDHeroClothing = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroId);
			}
			else
			{
				Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(Info.HeoroGuid);
				tDHero = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
				tDHeroClothing = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(Info.HeoroGuid, hero.configId));
				value = ((!Info.IsMainCtrl && Info.HeoroGuid != AzurWorld.heroMgr.GetDefaultHeroGuid()) ? tDHero.name.value : LuaShitManager.L_PlayerStore.DoFunc<string>("getPlayerName"));
				num = hero.lv;
			}
			m_imgElement.Value = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(tDHero.element).elementIcon[2];
			m_rectMainElement.SetActive(_active: true);
			bool active = false;
			if (tDHero.subElement > 0)
			{
				active = true;
			}
			m_imgSubElement.Value = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(tDHero.subElement).elementIcon[2];
			m_rectSubElement.SetActive(active);
			m_txtLevel.Value = "Level." + num;
			m_txtName.Value = value;
			if (GameUtil.IsMainHero(tDHero.id))
			{
				int num2 = HeroSkinHelper.GetHeroSkinId(Info.HeoroGuid, tDHero.id);
				if (num2 == 0)
				{
					num2 = 10001;
				}
				List<List<string>> teamPic = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(num2).teamPic;
				string path = ((GameUtil.GetSexByHeroId(tDHero.id) == EPlayerSexType.Male) ? teamPic.get_Item(0).get_Item(0) : teamPic.get_Item(1).get_Item(0));
				m_imgHero.LoadSprite(path, isAtlas: false);
			}
			else
			{
				m_imgHero.LoadSprite(tDHeroClothing.avatarTexture[5], isAtlas: false);
			}
			if (tDHero.setTroopPicParam != null && tDHero.setTroopPicParam.Count >= 3)
			{
				m_imgHero.rectTransform.localPosition = new Vector3(tDHero.setTroopPicParam.get_Item(0), tDHero.setTroopPicParam.get_Item(1), 0f);
				m_imgHero.rectTransform.localScale = Vector3.one * tDHero.setTroopPicParam.get_Item(2);
			}
			else
			{
				m_imgHero.rectTransform.localPosition = m_heroIconDefaultPos;
			}
			m_listStar.Count = tDHero.rarity + 1;
			m_gbPet.Value = true;
			m_gbTry.Value = true;
		}
		else
		{
			m_gbTry.Value = false;
			m_gbEmpty.Value = true;
			m_rectSubElement.SetActive(_active: false);
			m_rectMainElement.SetActive(_active: false);
			if (Info.IsLockState)
			{
				m_gbPet.Value = false;
			}
			m_txtName.Value = "";
		}
	}

	private void CloseGoEmpty()
	{
		m_goEmpty.Value = false;
	}

	private void CloseGoHero()
	{
		m_goHero.Value = false;
	}

	private void AddTimerOnce(float delayTime, Action call)
	{
		if (!openDelay)
		{
			call();
			return;
		}
		string timerName = "closeNode" + Info.Index;
		m_TimerComponent.RemoveTimer(timerName);
		m_TimerComponent.AddTimerOnce(timerName, (float _) =>
		{
			call();
		}, delayTime);
	}

	private void SetSlotAnimatorParam(string param, bool isTrue)
	{
		m_AnimatorSlot.SetBool(param, isTrue);
	}

	private void SetSlotAnimatorTrigger(string param, float delayTime = 0f, Action call = null)
	{
		m_AnimatorSlot.SetTrigger(param);
		if (!openDelay)
		{
			call?.Invoke();
		}
		else if (delayTime > 0f)
		{
			string timerName = param + "waitShow" + Info.Index;
			m_TimerComponent.RemoveTimer(timerName);
			m_TimerComponent.AddTimerOnce(timerName, (float _) =>
			{
				call?.Invoke();
			}, delayTime);
		}
		else
		{
			call?.Invoke();
		}
	}

	public void PerformClickPet()
	{
		if (Info != null)
		{
			if (Info.PetGuid != 0)
			{
				cellPixelPet?.PerformClick();
			}
			else
			{
				m_btnPet?.PerformClick();
			}
		}
	}

	public void PerformClickHero()
	{
		m_btnItem?.PerformClick();
	}
}
