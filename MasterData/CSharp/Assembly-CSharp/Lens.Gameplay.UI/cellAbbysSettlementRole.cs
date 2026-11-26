using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class cellAbbysSettlementRole : UIModule
{
	protected const string GO_PET_NODE = "go_petNode";

	protected const string TXT_ROLE_LEVEL = "txt_roleLevel";

	protected const string BTN_CONTENT = "btn_content";

	protected const string IMG_PET_ELM_ICON = "img_petElmIcon";

	protected const string IMG_BASE = "img_base";

	protected const string IMG_FRAME_BG = "img_frameBg";

	protected const string IMG_ROLE_ICON = "img_roleIcon";

	protected const string IMG_ROLE_MASK = "img_roleMask";

	protected const string IMG_ROLE_BG = "img_roleBg";

	protected const string COLOR_PET_LEVEL = "color_petLevel";

	protected const string IMG_ROLEPHTOTOCPN = "img_rolePhotoIcon";

	protected GameObjectBinderWrapBool m_goPetNode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRoleLevel;

	protected LButtonBinderWrapBool m_btnContent;

	protected LImageBinderWrapBool m_imgPetElmIcon;

	protected LImageBinderWrapBool m_imgBase;

	protected LImageBinderWrapBool m_imgFrameBg;

	protected LImageBinderWrapBool m_imgRoleIcon;

	protected LImageBinderWrapBool m_imgRoleMask;

	protected LImageBinderWrapBool m_imgRoleBg;

	protected LTextMeshProUGUIBinderWrapColor m_colorPetLevel;

	protected LImageBinderWrap<string> m_imgRolePhotoIcon;

	protected const string RECT_PET_CELL = "rect_petCell";

	protected const string IMG_PET_ICON = "img_petIcon";

	protected const string IMG_ROLE_HEAD = "img_roleHead";

	protected const string STATUS_CTRL = "status_Ctrl";

	protected RectTransform m_rectPetCell;

	protected LFrameAnimSpriteImage m_imgPetIcon;

	protected LPhotoImage m_imgRoleHead;

	protected LStatusCtrl m_statusCtrl;

	private CellPixelPetFormation m_petCell;

	private AbbysStore m_abbysStore;

	private LTextMeshProUGUI m_txtPetLevel;

	private ulong heroGuid;

	private ulong m_petGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectPetCell = bind.GetComponent<RectTransform>("rect_petCell");
		m_imgPetIcon = bind.GetComponent<LFrameAnimSpriteImage>("img_petIcon");
		m_imgRoleHead = bind.GetComponent<LPhotoImage>("img_roleHead");
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("status_Ctrl");
		m_goPetNode = new GameObjectBinderWrapBool("go_petNode", bind);
		m_txtRoleLevel = new LTextMeshProUGUIBinderWrap<string>("txt_roleLevel", bind);
		m_btnContent = new LButtonBinderWrapBool("btn_content", bind);
		m_imgPetElmIcon = new LImageBinderWrapBool("img_petElmIcon", bind);
		m_imgBase = new LImageBinderWrapBool("img_base", bind);
		m_imgFrameBg = new LImageBinderWrapBool("img_frameBg", bind);
		m_imgRoleIcon = new LImageBinderWrapBool("img_roleIcon", bind);
		m_imgRoleMask = new LImageBinderWrapBool("img_roleMask", bind);
		m_imgRoleBg = new LImageBinderWrapBool("img_roleBg", bind);
		m_colorPetLevel = new LTextMeshProUGUIBinderWrapColor("color_petLevel", bind);
		m_imgRolePhotoIcon = new LImageBinderWrap<string>("img_rolePhotoIcon", bind);
	}

	public override void Created()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_btnContent.Value = false;
		m_statusCtrl.Bind(bind);
		m_petCell = AddModule<CellPixelPetFormation, GameObject>(this, m_rectPetCell.gameObject);
		UIBinding uIBinding = m_petCell.bind.Get<UIBinding>("module_cellPixelPet");
		if (uIBinding != null)
		{
			int num = Array.IndexOf(uIBinding.labels, "module_petLevel");
			if (num >= 0 && uIBinding.bindConfigs[num].obj is UIBinding uIBinding2)
			{
				int num2 = Array.IndexOf(uIBinding2.labels, "levelValue");
				if (num2 >= 0)
				{
					m_txtPetLevel = uIBinding2.bindConfigs[num2].obj as LTextMeshProUGUI;
				}
			}
		}
		if (m_txtPetLevel == null)
		{
			m_txtPetLevel = bind.Get<LTextMeshProUGUI>("color_petLevel");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshPetUI(m_petGuid);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void RefreshUI(AbyssHeroUnitHP data)
	{
		if (data != null && data.hero != null)
		{
			RefreshUI(data.hero.heroGuid, data.hero.petGuid, data.hp == 0, isPetDead: false);
		}
	}

	public void RefreshUI(ulong heroGuid, ulong petGuid, bool isHeroDead, bool isPetDead)
	{
		RefreshHeroUI(heroGuid);
		RefreshPetUI(petGuid);
		RefreshDeadState(isHeroDead, isPetDead);
	}

	public void RefreshPetUI(ulong petGuid)
	{
		m_petGuid = petGuid;
		ulong dungeonPetDisplayGuid = GetDungeonPetDisplayGuid(petGuid);
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(dungeonPetDisplayGuid);
		if (dungeonPetDisplayGuid == 0L || pet == null)
		{
			m_goPetNode.Value = false;
			m_petCell.SetDungeonPetData(null);
			m_petCell.SyncBindData(5, 0, 0uL);
			m_petCell.RefreshView();
			RefreshDungeonLevels();
		}
		else
		{
			m_goPetNode.Value = true;
			m_petCell.SetDungeonPetData(pet);
			m_petCell.SyncBindData(5, pet.configId, dungeonPetDisplayGuid, null, null, notSelectGray: false, showGameplayStatus: false);
			m_petCell.RefreshView();
			RefreshDungeonLevels();
		}
	}

	private ulong GetDungeonPetDisplayGuid(ulong petGuid)
	{
		if (petGuid == 0L)
		{
			return 0uL;
		}
		using (LuaTable luaTable = LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", petGuid))
		{
			if (luaTable != null)
			{
				return petGuid;
			}
		}
		ulong dungeonFormationPetGuid = m_abbysStore.GetDungeonFormationPetGuid(heroGuid);
		if (dungeonFormationPetGuid != 0L)
		{
			using LuaTable luaTable2 = LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", dungeonFormationPetGuid);
			if (luaTable2 != null)
			{
				return dungeonFormationPetGuid;
			}
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		if (store.GetPet(petGuid) != null)
		{
			return petGuid;
		}
		if (dungeonFormationPetGuid == 0L || store.GetPet(dungeonFormationPetGuid) == null)
		{
			return 0uL;
		}
		return dungeonFormationPetGuid;
	}

	private void RefreshDungeonLevels()
	{
		uint dungeonHeroLevel = m_abbysStore.GetDungeonHeroLevel(heroGuid);
		m_txtRoleLevel.Value = ((dungeonHeroLevel != 0) ? dungeonHeroLevel.ToString() : string.Empty);
		if (m_txtPetLevel != null)
		{
			uint num = ((m_petGuid != 0L) ? m_abbysStore.GetDungeonPetLevel(heroGuid, m_petGuid) : 0u);
			m_txtPetLevel.text = ((num != 0) ? StringTool.Format("Lv.{0}", num) : string.Empty);
		}
	}

	public void RefreshHeroUI(ulong heroGuid)
	{
		this.heroGuid = heroGuid;
		if (heroGuid != 0)
		{
			ShowHeroNormalDialog(heroGuid);
			return;
		}
		m_imgRolePhotoIcon.Value = "";
		m_txtRoleLevel.Value = string.Empty;
	}

	private void ShowHeroNormalDialog(ulong guid)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(guid);
		uint dungeonHeroLevel = m_abbysStore.GetDungeonHeroLevel(guid);
		m_txtRoleLevel.Value = ((dungeonHeroLevel != 0) ? dungeonHeroLevel.ToString() : string.Empty);
		int configId;
		if (hero == null)
		{
			if (EntityManager.GetAliveEntityByUUID(guid) == null)
			{
				return;
			}
			configId = EntityManager.GetAliveEntityByUUID(guid).entity.data.configId;
		}
		else
		{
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
			m_imgRoleHead.LoadPhoto(photoName);
		}
		else
		{
			m_imgRolePhotoIcon.Value = img_head;
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	private void RefreshDeadState(bool isHeroDead, bool isPetDead)
	{
		m_imgPetIcon.SetGray(isHeroDead | isPetDead);
		m_statusCtrl.ChangeStatus(isHeroDead ? 1 : 0);
	}
}
