using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Azur.Gameplay.UI;

public class cellAbbysRoleItem : UIModule
{
	protected const string BTN_ROLE_SELECT = "btn_roleSelect";

	protected const string TXT_ROLE_LEVEL = "txt_roleLevel";

	protected const string ACTIVE_HERO_LEVEL = "active_heroLevel";

	protected const string ACTIVE_ROLE_LIGHT = "active_roleLight";

	protected const string ACTIVE_PET_LIGHT = "active_petLight";

	protected const string GO_ROLE_NODE = "go_roleNode";

	protected const string IMG_ROLE_ICON = "img_roleIcon";

	protected const string IMG_ICON = "img_icon";

	protected const string LEVEL = "level";

	protected const string IMG_ROLE_EMPTY = "img_roleEmpty";

	protected const string GO_HERO_FX_SELECT = "go_heroFxSelect";

	protected const string GO_HERO_FX_CHANGE = "go_heroFxChange";

	protected const string GO_PET_FX_SELECT = "go_petFxSelect";

	protected const string GO_PET_FX_CHANGE = "go_petFxChange";

	protected LButtonBinderWrap<UnityAction> m_btnRoleSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRoleLevel;

	protected GameObjectBinderWrapBool m_activeHeroLevel;

	protected GameObjectBinderWrapBool m_activeRoleLight;

	protected GameObjectBinderWrapBool m_activePetLight;

	protected GameObjectBinderWrapBool m_goRoleNode;

	protected LImageBinderWrap<string> m_imgRoleIcon;

	protected LImageBinderWrapBool m_imgIcon;

	protected LTextMeshProUGUIBinderWrapColor m_level;

	protected GameObjectBinderWrapBool m_imgRoleEmpty;

	protected GameObjectBinderWrapBool m_goHeroFxSelect;

	protected GameObjectBinderWrapBool m_goHeroFxChange;

	protected GameObjectBinderWrapBool m_goPetFxSelect;

	protected GameObjectBinderWrapBool m_goPetFxChange;

	protected const string IMG_ROLE_ICON_COMPONENT = "img_roleIcon_component";

	protected const string IMG_PET_ICON_COMPONENT = "img_petIcon_component";

	protected const string RECT_PET_CELL = "rect_petCell";

	protected const string GO_ROLE = "go_role";

	protected const string GO_PET = "go_pet";

	protected const string STATUS_CTRL = "status_Ctrl";

	protected const string ANIM_ROLE = "anim_role";

	protected const string ANIM_PET = "anim_pet";

	protected const string ANIM_CHAINPLAYER = "anim_ChainPlayer";

	protected LPhotoImage m_imgRoleIconComponent;

	protected LFrameAnimSpriteImage m_imgPetIconComponent;

	protected RectTransform m_rectPetCell;

	protected RectTransform m_goRole;

	protected RectTransform m_goPet;

	protected LStatusCtrl m_statusCtrl;

	protected Animation m_animRole;

	protected Animation m_animPet;

	protected LAnimationChainPlayer m_animChainPlayer;

	private int m_levelIndex;

	private int m_teamIndex;

	private int m_slotIndex;

	private CellPixelPetFormation m_petCell;

	private LImageCacheComponent _imageCache;

	private AbbysStore m_abbysStore;

	private AbyssModeType m_mode;

	private ulong heroGuid;

	private ulong lastHeroGuid;

	private ulong petGuid;

	private ulong lastPetGuid;

	private bool isCanEdit;

	private ETeamEditMode dragSlot;

	private bool m_isHeroDead;

	private bool isCanPlayAnim;

	private TimerComponent m_timer;

	private const string DEFAULT_AREA_NAME = "PreparationArea";

	private const string PET_AREA_NAME = "PreparationPet";

	private const string ROLE_AREA_NAME = "PreparationRole";

	public ulong HeroGuid => heroGuid;

	public ulong PetGuid => petGuid;

	public int SlotIndex => m_slotIndex;

	public ETeamEditMode DragSlot => dragSlot;

	public int TeamIndex => m_teamIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRoleIconComponent = bind.GetComponent<LPhotoImage>("img_roleIcon_component");
		m_imgPetIconComponent = bind.GetComponent<LFrameAnimSpriteImage>("img_petIcon_component");
		m_rectPetCell = bind.GetComponent<RectTransform>("rect_petCell");
		m_goRole = bind.GetComponent<RectTransform>("go_role");
		m_goPet = bind.GetComponent<RectTransform>("go_pet");
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("status_Ctrl");
		m_animRole = bind.GetComponent<Animation>("anim_role");
		m_animPet = bind.GetComponent<Animation>("anim_pet");
		m_animChainPlayer = bind.GetComponent<LAnimationChainPlayer>("anim_ChainPlayer");
		m_btnRoleSelect = new LButtonBinderWrap<UnityAction>("btn_roleSelect", bind);
		m_txtRoleLevel = new LTextMeshProUGUIBinderWrap<string>("txt_roleLevel", bind);
		m_activeHeroLevel = new GameObjectBinderWrapBool("active_heroLevel", bind);
		m_activeRoleLight = new GameObjectBinderWrapBool("active_roleLight", bind);
		m_activePetLight = new GameObjectBinderWrapBool("active_petLight", bind);
		m_goRoleNode = new GameObjectBinderWrapBool("go_roleNode", bind);
		m_imgRoleIcon = new LImageBinderWrap<string>("img_roleIcon", bind);
		m_imgIcon = new LImageBinderWrapBool("img_icon", bind);
		m_level = new LTextMeshProUGUIBinderWrapColor("level", bind);
		m_imgRoleEmpty = new GameObjectBinderWrapBool("img_roleEmpty", bind);
		m_goHeroFxSelect = new GameObjectBinderWrapBool("go_heroFxSelect", bind);
		m_goHeroFxChange = new GameObjectBinderWrapBool("go_heroFxChange", bind);
		m_goPetFxSelect = new GameObjectBinderWrapBool("go_petFxSelect", bind);
		m_goPetFxChange = new GameObjectBinderWrapBool("go_petFxChange", bind);
	}

	public override void Created()
	{
		m_petCell = AddModule<CellPixelPetFormation, GameObject>(this, m_rectPetCell.gameObject);
		m_btnRoleSelect.Add = OnSelectRole;
		_imageCache = new LImageCacheComponent(3);
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_statusCtrl.Bind(bind);
		m_timer = AddComponent<TimerComponent>();
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ESyncHeroServerData, OnSyncHeroServerData);
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ERefreshMainPlayer, OnRefreshMainPlayer);
	}

	public override void OnClose()
	{
		base.OnClose();
		_imageCache?.Destroy();
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ESyncHeroServerData, OnSyncHeroServerData);
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ERefreshMainPlayer, OnRefreshMainPlayer);
	}

	private void OnRefreshMainPlayer(EHeroEvent id, VarList args)
	{
		if (heroGuid == AzurWorld.heroMgr.GetDefaultHeroGuid())
		{
			ShowHeroNormalDialog(heroGuid);
		}
	}

	private void OnSyncHeroServerData(EHeroEvent id, VarList args)
	{
		if (heroGuid != 0L && args.GetObject(0) is Azur.Gameplay.PlayerModule.HeroData heroData && heroData.guid == heroGuid)
		{
			ShowHeroNormalDialog(heroGuid);
		}
	}

	private void OnSelectPet(LuaTable table)
	{
		pageAbbysLevelPreparation pageAbbysLevelPreparation2 = GetSourcePage() as pageAbbysLevelPreparation;
		if ((pageAbbysLevelPreparation2 != null && pageAbbysLevelPreparation2.TryHandleRotationExpired()) || !isCanEdit)
		{
			return;
		}
		m_goPetFxSelect.Value = true;
		m_activePetLight.Value = true;
		m_animPet.Play("anim_AbbysTeamItem_selectPet");
		RefreshSelectLightState(state: true, ETeamEditMode.Pet);
		AzurWorld.abbysManager.DispatchEditTeam(2, m_teamIndex, m_slotIndex, parent.parent as moduleAbbysLevelTeam);
		if (pageAbbysLevelPreparation2 != null && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "PreparationArea" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(pageAbbysLevelPreparation2.name, "PreparationPet", isReplace: true);
			m_timer.AddTimerOnce("ResetPetArea", (float _) =>
			{
				navigationBinding?.ResetCurrentArea();
			}, 0.25f);
		}
	}

	private void OnSelectRole()
	{
		pageAbbysLevelPreparation pageAbbysLevelPreparation2 = GetSourcePage() as pageAbbysLevelPreparation;
		if ((pageAbbysLevelPreparation2 != null && pageAbbysLevelPreparation2.TryHandleRotationExpired()) || !isCanEdit)
		{
			return;
		}
		m_goHeroFxSelect.Value = true;
		m_activeRoleLight.Value = true;
		m_animRole.Play("anim_AbbysTeamItem_selectRole");
		RefreshSelectLightState(state: true, ETeamEditMode.Hero);
		AzurWorld.abbysManager.DispatchEditTeam(1, m_teamIndex, m_slotIndex, parent.parent as moduleAbbysLevelTeam);
		if (pageAbbysLevelPreparation2 != null && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "PreparationArea" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(pageAbbysLevelPreparation2.name, "PreparationRole", isReplace: true);
			m_timer.AddTimerOnce("ResetRoleArea", (float _) =>
			{
				navigationBinding?.ResetCurrentArea();
			}, 0.25f);
		}
	}

	public void OnRefreshCell(AbyssModeType mode, int levelindex, int teamIndex, ulong heroGuid, ulong petGuid, int slot, bool isCanEdit, bool isHeroDead = false)
	{
		m_mode = mode;
		m_levelIndex = levelindex;
		m_teamIndex = teamIndex;
		m_slotIndex = slot;
		this.isCanEdit = isCanEdit;
		m_isHeroDead = (heroGuid != 0) & isHeroDead;
		RefreshHeroUI(heroGuid);
		RefreshPetUI(petGuid);
		isCanPlayAnim = true;
	}

	public void RefreshPresetTeamSlot(AbbysSlotNode slotNode)
	{
		bool isHeroDead = m_isHeroDead && heroGuid == slotNode.HeroSlot.Guid;
		heroGuid = slotNode.HeroSlot.Guid;
		petGuid = slotNode.PetSlot.Guid;
		OnRefreshCell(m_mode, m_levelIndex, m_teamIndex, heroGuid, petGuid, m_slotIndex, isCanEdit, isHeroDead);
	}

	public void OnSetSlotLocelValue()
	{
		AbbysSlotNode slotNode = m_abbysStore.AbbysRootNode.GetSlotNode(m_mode, m_levelIndex, m_teamIndex, m_slotIndex);
		slotNode.HeroSlot.OnSetLocelKey();
		slotNode.PetSlot.OnSetLocelKey();
	}

	public void RefreshHeroUI(ulong heroGuid)
	{
		this.heroGuid = heroGuid;
		bool flag = heroGuid != 0;
		if (flag)
		{
			if (lastHeroGuid != heroGuid)
			{
				ShowHeroNormalDialog(heroGuid);
				if (isCanPlayAnim)
				{
					m_goHeroFxChange.Value = true;
					AnimPlay root = new AnimPlay(m_animRole, "anim_AbbysTeamItem_changeRole", 0f, () =>
					{
						m_goHeroFxChange.Value = false;
					});
					m_animChainPlayer.PlayAnimChain(root);
				}
			}
		}
		else
		{
			m_isHeroDead = false;
			m_imgRoleIcon.Value = "";
		}
		m_activeHeroLevel.Value = flag;
		m_goRoleNode.Value = flag;
		m_imgRoleEmpty.Value = !flag;
		lastHeroGuid = heroGuid;
		RefreshHeroDeadState(heroGuid != 0 && m_isHeroDead);
		m_abbysStore.AbbysRootNode.AddOrUpdateSlotNode(m_mode, m_levelIndex, m_teamIndex, m_slotIndex, heroGuid, petGuid);
		AzurWorld.abbysManager.DispatchSlotUIChange();
	}

	private void RefreshHeroDeadState(bool isDead)
	{
		m_imgPetIconComponent.desaturate = isDead;
		m_statusCtrl.ChangeStatus(isDead ? 1 : 0);
	}

	public void RefreshPetUI(ulong petGuid)
	{
		this.petGuid = petGuid;
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (petGuid != 0 && pet != null)
		{
			if (lastPetGuid != petGuid)
			{
				m_petCell.SyncBindData(5, pet.configId, petGuid, OnSelectPet, OnSelectPet);
				if (isCanPlayAnim)
				{
					m_goPetFxChange.Value = true;
					AnimPlay root = new AnimPlay(m_animPet, "anim_AbbysTeamItem_changePet", 0f, () =>
					{
						m_goPetFxChange.Value = false;
					});
					m_animChainPlayer.PlayAnimChain(root);
				}
			}
		}
		else
		{
			m_petCell.SyncBindData(5, 0, 0uL, OnSelectPet, OnSelectPet);
		}
		lastPetGuid = petGuid;
		m_petCell.RefreshView();
		m_abbysStore.AbbysRootNode.AddOrUpdateSlotNode(m_mode, m_levelIndex, m_teamIndex, m_slotIndex, heroGuid, petGuid);
		AzurWorld.abbysManager.DispatchSlotUIChange();
	}

	private void ShowHeroNormalDialog(ulong guid)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(guid);
		int configId;
		if (hero == null)
		{
			m_txtRoleLevel.Value = string.Empty;
			if (EntityManager.GetAliveEntityByUUID(guid) == null)
			{
				return;
			}
			configId = EntityManager.GetAliveEntityByUUID(guid).entity.data.configId;
		}
		else
		{
			m_txtRoleLevel.Value = hero.lv.ToString();
			configId = hero.configId;
		}
		if (!TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetData(configId).Equals(null) && configId != 0)
		{
			string img_head = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(guid, configId)).avatarTexture[1];
			InsertArray(configId, img_head);
		}
	}

	private void InsertArray(int _heroId, string img_head)
	{
		int defaultHeroId = GetDefaultHeroId();
		if (_heroId == defaultHeroId)
		{
			string photoName = LuaShitManager.L_PlayerStore.DoFunc<int, string>("getAvatarTexturePath", 6);
			m_imgRoleIconComponent.LoadPhoto(photoName);
		}
		else
		{
			m_imgRoleIcon.Value = img_head;
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	public cellAbbysRoleItem GetEditorHoldInfo(GameObject go, bool isChange)
	{
		if (!isCanEdit)
		{
			return null;
		}
		if (go == null)
		{
			dragSlot = ETeamEditMode.None;
			return null;
		}
		if (m_goRole != null)
		{
			if (go == m_goRole.gameObject)
			{
				if (!isChange && heroGuid == 0L)
				{
					dragSlot = ETeamEditMode.None;
					return null;
				}
				dragSlot = ETeamEditMode.Hero;
				return this;
			}
			if (go.transform.IsChildOf(m_goPet.gameObject.transform))
			{
				if (!isChange && petGuid == 0L)
				{
					dragSlot = ETeamEditMode.None;
					return null;
				}
				dragSlot = ETeamEditMode.Pet;
				return this;
			}
		}
		dragSlot = ETeamEditMode.None;
		return null;
	}

	public void RefreshSelectLightState(bool state, ETeamEditMode mode = ETeamEditMode.None)
	{
		bool flag = state && mode == ETeamEditMode.Hero;
		bool flag2 = state && mode == ETeamEditMode.Pet;
		if (!flag)
		{
			m_animRole.Stop("anim_AbbysTeamItem_selectRole");
		}
		if (!flag2)
		{
			m_animPet.Stop("anim_AbbysTeamItem_selectPet");
		}
		m_goHeroFxSelect.Value = flag;
		m_activeRoleLight.Value = flag;
		m_goPetFxSelect.Value = flag2;
		m_activePetLight.Value = flag2;
	}
}
