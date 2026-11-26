using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Item;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideSettle")]
public class PageRogueInsideSettle : Page, IEscSystem, IUISystem
{
	private const string ACTIVE_SUCCESS = "active_success";

	private const string ACTIVE_FAIL = "active_fail";

	private const string BTN_BACK = "btn_back";

	private const string BTN_CHECK_DRAGON = "btn_checkDragon";

	private const string ACTIVE_REWARDS = "active_rewards";

	private const string ACTIVE_REWARDS_DESC = "active_rewards_desc";

	private const string ACTIVE_TABLE_REMAINING = "active_table_Remaining";

	private const string TABLE_VIEW_ITEM = "table_view_item";

	private GameObjectBinderWrapBool m_activeSuccess;

	private GameObjectBinderWrapBool m_activeFail;

	private LButtonBinderWrap<UnityAction> m_btnBack;

	private LButtonBinderWrap<UnityAction> m_btnCheckDragon;

	private GameObjectBinderWrapBool m_activeRewards;

	private GameObjectBinderWrapBool m_activeRewardsDesc;

	private GameObjectBinderWrapBool m_activeTableRemaining;

	private LGridViewBinderModuleWrap<CellRogueSettleItem> m_tableViewItem;

	private const string JUMP_BTN1 = "JumpBtn1";

	private const string JUMP_BTN2 = "JumpBtn2";

	private const string JUMP_BTN3 = "JumpBtn3";

	private const string JUMP_BTN4 = "JumpBtn4";

	private const string LIST_REWARDS = "list_rewards";

	private const string MODULE_ROGUE_SETTLE_ITEM = "moduleRogueSettleItem";

	private const string ROGUE_SETTLE_DIRECTOR = "RogueSettleDirector";

	private const string ROGUE_SETTLE_SIGNAL_RECEIVER = "RogueSettleSignalReceiver";

	private const string RECT_TRANSFORM_BOTTOM_GROUND = "RectTransform_Bottom_Ground";

	private const string LIST_PIXEL_ANIM_HERO = "List_PixelAnim_Hero";

	private const string LIST_PIXEL_ANIM_PET = "List_PixelAnim_Pet";

	private RectTransform m_jumpBtn1;

	private RectTransform m_jumpBtn2;

	private RectTransform m_jumpBtn3;

	private RectTransform m_jumpBtn4;

	private LList m_listRewards;

	private RectTransform m_moduleRogueSettleItem;

	private PlayableDirector m_rogueSettleDirector;

	private SignalReceiver m_rogueSettleSignalReceiver;

	private RectTransform m_rectTransformBottomGround;

	private LList m_listPixelAnimHero;

	private LList m_listPixelAnimPet;

	private RogueLikeDungeon m_dungeon;

	private LuaTable m_DungeonStore = LuaShitManager.GetTable("L_DungeonStore");

	private TableComponent<CellEntrustDungeonReward> m_ChestRewardTable;

	private TableComponent<ModulePixelImg> tablePixelAnim;

	private SignalAsset m_signalAsset;

	private UnityEvent m_unityEvent = new UnityEvent();

	private bool m_isShow = true;

	private int m_nowCount;

	private const int m_maxCount = 17;

	private List<int> m_dragonLst = new List<int>();

	private List<int> m_carpLst = new List<int>();

	private List<string> pixelAnimHero;

	private List<string> pixelAnimPet;

	private const string PIXEL_HERO_IDLE = "UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{0}_Idle_4.png";

	private const string PIXEL_HERO_WALK = "UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{0}_Walk_6.png";

	private TimerComponent _timer;

	private static int ROGUE_FAILURE_CONFIG_ID = 20001;

	public override void BindComponent()
	{
		base.BindComponent();
		m_jumpBtn1 = bind.GetComponent<RectTransform>("JumpBtn1");
		m_jumpBtn2 = bind.GetComponent<RectTransform>("JumpBtn2");
		m_jumpBtn3 = bind.GetComponent<RectTransform>("JumpBtn3");
		m_jumpBtn4 = bind.GetComponent<RectTransform>("JumpBtn4");
		m_listRewards = bind.GetComponent<LList>("list_rewards");
		m_moduleRogueSettleItem = bind.GetComponent<RectTransform>("moduleRogueSettleItem");
		m_rogueSettleDirector = bind.GetComponent<PlayableDirector>("RogueSettleDirector");
		m_rogueSettleSignalReceiver = bind.GetComponent<SignalReceiver>("RogueSettleSignalReceiver");
		m_rectTransformBottomGround = bind.GetComponent<RectTransform>("RectTransform_Bottom_Ground");
		m_listPixelAnimHero = bind.GetComponent<LList>("List_PixelAnim_Hero");
		m_listPixelAnimPet = bind.GetComponent<LList>("List_PixelAnim_Pet");
		m_activeSuccess = new GameObjectBinderWrapBool("active_success", bind);
		m_activeFail = new GameObjectBinderWrapBool("active_fail", bind);
		m_btnBack = new LButtonBinderWrap<UnityAction>("btn_back", bind);
		m_btnCheckDragon = new LButtonBinderWrap<UnityAction>("btn_checkDragon", bind);
		m_activeRewards = new GameObjectBinderWrapBool("active_rewards", bind);
		m_activeRewardsDesc = new GameObjectBinderWrapBool("active_rewards_desc", bind);
		m_activeTableRemaining = new GameObjectBinderWrapBool("active_table_Remaining", bind);
		m_tableViewItem = new LGridViewBinderModuleWrap<CellRogueSettleItem>("table_view_item", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tableViewItem.Dispose();
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_listRewards = bind.GetComponent<LList>("list_rewards");
		tablePixelAnim = AddComponent<TableComponent<ModulePixelImg>>();
		m_ChestRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		m_btnBack.Add = OnClickBack;
		m_btnCheckDragon.Add = OnClickCheck;
		LList listRewards = m_listRewards;
		listRewards.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listRewards.onAddHandler, new Action<GameObject, int, bool>(AddRewards));
		LList listPixelAnimHero = m_listPixelAnimHero;
		listPixelAnimHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listPixelAnimHero.onAddHandler, new Action<GameObject, int, bool>(OnAddPixelAnim_Hero));
		LList listPixelAnimPet = m_listPixelAnimPet;
		listPixelAnimPet.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listPixelAnimPet.onAddHandler, new Action<GameObject, int, bool>(OnAddPixelAnim_Pet));
		m_tableViewItem.SetOnAddAction(OnUseCarpOrDragonCell);
		m_unityEvent.AddListener(EventSignal);
	}

	public override void OnPreOpen()
	{
		AudioManager.Play("Set_State_InGameBattleState_NoneBattle");
		RefreshPage();
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_rogueSettleDirector != null)
		{
			m_rogueSettleDirector.time = 3.0;
			m_rogueSettleDirector.playOnAwake = false;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnBack.Remove = OnClickBack;
		m_btnCheckDragon.Remove = OnClickCheck;
		LList listRewards = m_listRewards;
		listRewards.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listRewards.onAddHandler, new Action<GameObject, int, bool>(AddRewards));
		LList listPixelAnimHero = m_listPixelAnimHero;
		listPixelAnimHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listPixelAnimHero.onAddHandler, new Action<GameObject, int, bool>(OnAddPixelAnim_Hero));
		LList listPixelAnimPet = m_listPixelAnimPet;
		listPixelAnimPet.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listPixelAnimPet.onAddHandler, new Action<GameObject, int, bool>(OnAddPixelAnim_Pet));
		m_unityEvent.RemoveListener(EventSignal);
		if (m_signalAsset != null)
		{
			m_rogueSettleSignalReceiver.Remove(m_signalAsset);
		}
		_timer.ClearTimer();
		OnCloseCallback();
	}

	private void RefreshPage()
	{
		m_dungeon = options as RogueLikeDungeon;
		if (m_dungeon == null)
		{
			return;
		}
		if (!AppConfigManager.IsPcPlatformForUI && m_dungeon.m_Dungeon_Succ == 1)
		{
			m_moduleRogueSettleItem.anchoredPosition = new Vector2(-7f, -112f);
		}
		if (m_dungeon.m_Dungeon_Succ == 1)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_ChallengeSuccess");
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_ChallengeFailed");
		}
		m_activeSuccess.Value = m_dungeon.m_Dungeon_Succ == 1;
		m_activeFail.Value = m_dungeon.m_Dungeon_Succ == 0;
		ShowTimeAsset(m_dungeon.m_Dungeon_Succ == 1);
		if (m_dungeon.m_Dungeon_Dragons != null)
		{
			foreach (int dungeon_Dragon in m_dungeon.m_Dungeon_Dragons)
			{
				m_dragonLst.Add(dungeon_Dragon);
			}
		}
		if (m_dungeon.m_Dungeon_Carps != null)
		{
			foreach (int dungeon_Carp in m_dungeon.m_Dungeon_Carps)
			{
				m_carpLst.Add(dungeon_Carp);
			}
		}
		m_nowCount = m_dragonLst.Count + m_carpLst.Count;
		if (m_nowCount > 17)
		{
			m_tableViewItem.Count = 17;
			m_activeTableRemaining.Value = true;
		}
		else
		{
			m_activeTableRemaining.Value = false;
			m_tableViewItem.Count = m_nowCount;
		}
		m_activeRewards.Value = m_dungeon.m_Dungeon_Rewards != null && m_dungeon.m_Dungeon_Rewards.rewards.Count > 0;
		m_activeRewardsDesc.Value = m_dungeon.m_Dungeon_Rewards != null && m_dungeon.m_Dungeon_Rewards.rewards.Count > 0;
		_timer.AddTimerOnce("ShowRewards", ShowRewards, 1.8f);
		pixelAnimHero = new List<string>();
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		List<ulong> formationPosData = AzurWorld.formationMgr.GetFormationPosData(curFormationType);
		if (formationPosData != null)
		{
			Dictionary<ulong, HeroData> hero = AzurWorld.heroMgr.GetHero();
			for (int i = 0; i < formationPosData.Count; i++)
			{
				if (hero.ContainsKey(formationPosData.get_Item(i)))
				{
					int configId = hero.get_Item(formationPosData.get_Item(i)).configId;
					pixelAnimHero.Add($"UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{configId}_Walk_6.png");
				}
			}
		}
		else
		{
			MJLog.LogError("获取 Rouge 编队失败");
			ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
			int configId2 = AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid).configId;
			pixelAnimHero.Add($"UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{configId2}_Walk_6.png");
		}
		m_listPixelAnimHero.totalCount = pixelAnimHero.Count;
		m_listPixelAnimHero.ReloadData();
		pixelAnimPet = new List<string>();
		for (int j = 0; j < formationPosData.Count; j++)
		{
			if (formationPosData.get_Item(j) != 0)
			{
				ulong petByFormationPosIndex = AzurWorld.formationMgr.GetPetByFormationPosIndex(curFormationType, AzurWorld.formationMgr.GetUsingTeamIndex(curFormationType), j);
				PetData petData = StoreManager.GetStore<PetStore>()?.GetPet(petByFormationPosIndex);
				if (petData != null)
				{
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petData.configId);
					List<string> list = pixelAnimPet;
					string text = data.petPixelIcon[0];
					list.Add(text.Substring(0, text.Length - 5) + "8.png");
				}
			}
		}
		m_listPixelAnimPet.totalCount = pixelAnimPet.Count;
		m_listPixelAnimPet.ReloadData();
		InitJumpButton();
	}

	private void ShowRewards(float deltaTime)
	{
		if (m_dungeon.m_Dungeon_Rewards != null)
		{
			m_listRewards.totalCount = m_dungeon.m_Dungeon_Rewards.rewards.Count;
			m_listRewards.ReloadData();
		}
	}

	private void AddListDragon(GameObject go, int index, bool isAnim, CellRogueCommonTxtImg cell)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_dragonLst.get_Item(index));
		if (data != null)
		{
			cell.SetDragonId(data.id);
		}
	}

	private void AddListCarp(GameObject go, int index, bool isAnim, PageRogueInsideCheckDragon.CellRogueUniversalCarpItem cell)
	{
		cell.SetCarpId(m_carpLst.get_Item(index));
	}

	public void OnUseCarpOrDragonCell(GameObject go, int index, bool isAnim, CellRogueSettleItem cell)
	{
		if (index < m_dragonLst.Count)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_dragonLst.get_Item(index));
			if (data != null)
			{
				cell.RefreshModule(data.id, ERogueItemType.DragonItem);
			}
		}
		else
		{
			index -= m_dragonLst.Count;
			cell.RefreshModule(m_carpLst.get_Item(index), ERogueItemType.CarpItem);
		}
	}

	private string GetCellPageReuseIdentifier(int index)
	{
		if (index < 0 || index >= m_nowCount)
		{
			return string.Empty;
		}
		if (index < m_dragonLst.Count)
		{
			return "cellRogueDragonSmall";
		}
		return "cellCarpItem";
	}

	private void OnClickCheck()
	{
		UIManager.Open("PageRogueInsideCheckDragon");
	}

	private void AddRewards(GameObject go, int index, bool isAnim)
	{
		uint itemtype = m_dungeon.m_Dungeon_Rewards.rewards.get_Item(index).itemtype;
		uint itemid = m_dungeon.m_Dungeon_Rewards.rewards.get_Item(index).itemid;
		uint itemnum = m_dungeon.m_Dungeon_Rewards.rewards.get_Item(index).itemnum;
		CellEntrustDungeonReward cellEntrustDungeonReward = m_ChestRewardTable.Spawn(go, index);
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Settlement_Gain_Rewards");
		cellEntrustDungeonReward.Refresh(itemid, itemtype, itemnum, 0u, playFx: true, null, notShowAccess: false, m_dungeon.m_Dungeon_Rewards.rewards.get_Item(index).guid);
	}

	private void OnClickBack()
	{
		if (!m_isShow)
		{
			AzurWorld.rogueMgr.ClearRogueFlow();
			PlayerTimeLine();
			AzurWorld.DungeonMgr.ReqExitDungeon();
			UIManager.Close(name);
		}
	}

	private void PlayerTimeLine()
	{
		m_rogueSettleDirector.time = 3.0;
		m_rogueSettleDirector.Play();
	}

	private void EventSignal()
	{
		if (m_isShow)
		{
			m_rogueSettleDirector.Stop();
			m_isShow = false;
		}
	}

	private void ShowTimeAsset(bool isVictory)
	{
		int index = (isVictory ? 1 : 0);
		TimelineAsset timelineAsset = m_rogueSettleDirector.playableAsset as TimelineAsset;
		if (!(timelineAsset != null))
		{
			return;
		}
		_ = timelineAsset.rootTrackCount;
		List<TrackAsset> list = timelineAsset.GetRootTracks().ToList();
		TrackAsset trackAsset = list.get_Item(index);
		trackAsset.muted = true;
		foreach (TrackAsset item in list)
		{
			if (item != trackAsset)
			{
				item.muted = false;
				foreach (TrackAsset childTrack in item.GetChildTracks())
				{
					if (!(childTrack is SignalTrack))
					{
						continue;
					}
					foreach (SignalEmitter item2 in GetAllEmittersOnTrack(childTrack as SignalTrack))
					{
						if (!(item2.asset == null))
						{
							m_signalAsset = item2.asset;
							m_rogueSettleSignalReceiver.AddReaction(m_signalAsset, m_unityEvent);
							break;
						}
					}
					break;
				}
			}
			if (m_signalAsset != null)
			{
				break;
			}
		}
	}

	private List<SignalEmitter> GetAllEmittersOnTrack(SignalTrack track)
	{
		List<SignalEmitter> list = new List<SignalEmitter>();
		foreach (IMarker marker in track.GetMarkers())
		{
			if (marker is SignalEmitter item)
			{
				list.Add(item);
			}
		}
		list.Sort((SignalEmitter a, SignalEmitter b) => a.time.CompareTo(b.time));
		return list;
	}

	public void OnUpdate(float time)
	{
		if (m_rectTransformBottomGround != null)
		{
			m_rectTransformBottomGround.Rotate(new Vector3(0f, 0f, time * 2f));
		}
	}

	private void OnAddPixelAnim_Hero(GameObject go, int index, bool _)
	{
		string endImg = pixelAnimHero.get_Item(index);
		ModulePixelImg modulePixelImg = tablePixelAnim.Spawn(go, -index);
		modulePixelImg.SetEndImg(endImg);
		modulePixelImg.Play();
	}

	private void OnAddPixelAnim_Pet(GameObject go, int index, bool _)
	{
		string endImg = pixelAnimPet.get_Item(index);
		ModulePixelImg modulePixelImg = tablePixelAnim.Spawn(go, -index);
		modulePixelImg.SetEndImg(endImg);
		modulePixelImg.Play();
		modulePixelImg.m_img_icon.flipHorizontal = true;
	}

	public void OnEsc()
	{
	}

	private void InitJumpButton()
	{
		TDFightLoseButtons data = TDBaseTable<TDFightLoseButtonsTable, TDFightLoseButtons, int>.GetData(ROGUE_FAILURE_CONFIG_ID);
		List<RectTransform> list = new List<RectTransform>(4) { m_jumpBtn1, m_jumpBtn2, m_jumpBtn3, m_jumpBtn4 };
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = list.get_Item(i).gameObject;
			if (i > data.common_jump.Count)
			{
				gameObject.SetActive(value: false);
				continue;
			}
			int id = data.common_jump.get_Item(i);
			gameObject.SetActive(value: true);
			PageFailureJumpItem pageFailureJumpItem = new PageFailureJumpItem();
			pageFailureJumpItem.Initialize(gameObject);
			pageFailureJumpItem.SetCellID(id, canJum: true);
			UIEntityRegistry.RunBevSystem(pageFailureJumpItem, EUIStatus.Opened);
			UIEntityRegistry.RunBevSystem(pageFailureJumpItem, EUIStatus.Showed);
		}
	}
}
