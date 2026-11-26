using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pagePamiMailbox")]
public class PagePamiMailbox : Page, ICheckable, IUpdateSystem
{
	private class PamiLetterGroupComparer : IComparer<PamiLetterGroup>
	{
		public int Compare(PamiLetterGroup a, PamiLetterGroup b)
		{
			if (a.redDot && !b.redDot)
			{
				return -1;
			}
			if (!a.redDot && b.redDot)
			{
				return 1;
			}
			return -a.letters.get_Item(0).timestamp.CompareTo(b.letters.get_Item(0).timestamp);
		}
	}

	private const string ON_CLOSE = "on_close";

	private const string ON_CLICK_TALK = "on_clickTalk";

	private const string RECT_TALK = "rect_talk";

	private const string TXT_TALK = "txt_pami_talk";

	private const string ON_TAB_GROUP = "on_tab_group";

	private const string TAB_GROUP_ID = "tab_group_id";

	protected ActionBinderWrap p_btnClose;

	protected ActionBinderWrap p_talkClick;

	protected BinderWrap<bool> p_rectPamiTalk;

	protected BinderWrap<string> p_pamiTalk;

	protected ActionBinderWrap<int> p_tabGroupClick;

	protected BinderWrap<int> p_tabGroupSelect;

	private const string MENU_LIST = "menu_list";

	private const string MODULE_PAMI_LETTER_SCROLL = "pamiMailScroll";

	private const string BUBBLE_ANIM = "bubble_anim";

	private const string LIST_ANIM = "list_anim";

	private const string SUBMIT = "Submit";

	protected LList p_menuList;

	protected ModulePamiLetterGroupScroll p_letterGroupScroll;

	protected TimerComponent p_timer;

	protected Animation p_bubbleAnim;

	protected Animation p_listAnim;

	private const int PAMI_SPAWNER_ID = 700101;

	private const float PAMI_SHOW_DISTANCE = 10f;

	private const float PAMI_MAX_DISTANCE = 100f;

	protected TableComponent<CellPamiMenuTab> p_tabList;

	protected int p_menuId;

	protected readonly List<PamiLetterGroup> p_sourceList = new List<PamiLetterGroup>();

	protected EntityHandle p_pamiWorldEntityHandle;

	protected WorldNpc p_pamiDynamicNpc;

	protected bool p_hasVirtualCamera;

	protected CancellationTokenSource p_talkTaskToken;

	protected UniTask p_talkTask;

	protected int p_talkPhase;

	protected int p_talkCount;

	protected int p_maxTalkOrder;

	private UINPCLightModule npcLight;

	private readonly PamiLetterGroupComparer m_comparer = new PamiLetterGroupComparer();

	private const int PamiTalkEnd = 15073;

	private int m_currentSelectedMailIndex = -1;

	private const float GAMEPAD_REPEAT_START_DELAY = 0.4f;

	private const float GAMEPAD_REPEAT_INTERVAL = 0.1f;

	private int m_repeatDirection;

	private float m_repeatHoldTime;

	private float m_repeatTimer;

	private const string GAMEPADUI_NAV_LEFT = "GamepadUI_NavigateLeft";

	private const string GAMEPADUI_NAV_RIGHT = "GamepadUI_NavigateRight";

	public override void BindComponent()
	{
		base.BindComponent();
		p_btnClose = new ActionBinderWrap("on_close", bind);
		p_talkClick = new ActionBinderWrap("on_clickTalk", bind);
		p_rectPamiTalk = new BinderWrap<bool>("rect_talk", bind);
		p_pamiTalk = new BinderWrap<string>("txt_pami_talk", bind);
		p_tabGroupClick = new ActionBinderWrap<int>("on_tab_group", bind);
		p_tabGroupSelect = new BinderWrap<int>("tab_group_id", bind);
		p_menuList = bind.GetComponent<LList>("menu_list");
		p_bubbleAnim = bind.GetComponent<Animation>("bubble_anim");
		p_listAnim = bind.GetComponent<Animation>("list_anim");
		p_timer = AddComponent<TimerComponent>();
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.PamiMailBox, isRefuseReq: true))
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(60))
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		PlayerUnitAdapter myPlayerUnitAdapter = AzurWorld.playerMgr.myPlayerUnitAdapter;
		if ((controllingEntity != null && controllingEntity.entity.data is AliveData aliveData && (!aliveData.characterControlProperty.IsOnGround() || aliveData.skillSyncInfo.curSkillSlot == 4)) || (myPlayerUnitAdapter != null && AzurWorld.playerMgr.myPlayerData.isMountMainControl))
		{
			WorldAdapter.ShowFlyMsg("tips_pamiletter_cannot_open", isWordsKey: true);
			return false;
		}
		return true;
	}

	public override void Created()
	{
		p_btnClose += new UnityAction(Close);
		p_talkClick += new UnityAction(OnClickPami);
		p_tabGroupClick += new UnityAction<int>(OnClickMenuTab);
		p_tabList = AddComponent<TableComponent<CellPamiMenuTab>>();
		p_letterGroupScroll = AddModule<ModulePamiLetterGroupScroll, GameObject>(this, bind.GetComponent<RectTransform>("pamiMailScroll").gameObject);
	}

	public override void Destroy()
	{
		p_btnClose -= new UnityAction(Close);
		p_talkClick -= new UnityAction(OnClickPami);
		p_tabGroupClick -= new UnityAction<int>(OnClickMenuTab);
		base.Destroy();
	}

	private void RefreshMenu()
	{
		List<TDPamiLetterCategory> dataList = TDPamiLetterCategoryTable.GetDataList();
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		p_menuList.totalCount = dataList.Count;
		p_menuList.ReloadData();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameObject gameObject = p_menuList.transform.GetChild(i).gameObject;
			TDPamiLetterCategory menuData = dataList.get_Item(i);
			if (!store.GetSystemIsOpen(menuData.systemId))
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			p_tabList.GetCells().TryGetValue(gameObject, out var value);
			if (value == null)
			{
				value = p_tabList.Spawn(gameObject, i);
			}
			value.parent = this;
			value.SetMenuData(menuData);
		}
	}

	public override void OnPreOpen()
	{
		if (options is LuaUIOptions luaUIOptions)
		{
			p_pamiWorldEntityHandle = luaUIOptions.Get<EntityHandle>("entity");
			if (p_pamiWorldEntityHandle != null)
			{
				AzurWorld.Instance.ResumeWorld();
				LoadVirtualCamera(p_pamiWorldEntityHandle);
			}
		}
		else if (!TrySetCameraByPamiNearby())
		{
			LoadPamiAndSetCamera();
		}
		if (p_pamiWorldEntityHandle != null && p_pamiDynamicNpc == null)
		{
			npcLight = UINPCLightModule.CreateLight(p_pamiWorldEntityHandle.entity.transform?.gameObject);
		}
		p_sourceList.Clear();
		p_rectPamiTalk.value = false;
		p_pamiTalk.value = "";
		p_talkCount = 0;
		p_talkPhase = -1;
		p_maxTalkOrder = 0;
		p_menuId = 0;
		RefreshMenu();
		int value = 1;
		foreach (CellPamiMenuTab value2 in p_tabList.GetCells().Values)
		{
			if (value2.isRed)
			{
				value = value2.menuId;
				break;
			}
		}
		p_tabGroupSelect.value = value;
		p_letterGroupScroll.SetDragParam(new Vector2(0.8f, 0.6f));
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiLetterSync, OnDataSync);
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiToDayChangedCheck, ChangeToDay);
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiNewGroup, OnNewGroup);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroFavorChange, OnHeroFavorChange);
		AudioManager.Play("Play_SFX_System_UI_PamiPost_Enter");
		UIManager.RegisterEvent(EUIStatus.Hide, OnOtherPageHide);
		UISceneManager.SetUISceneEntryType(EUISceneType.PamiMailbox);
	}

	public override void OnShow()
	{
		base.OnShow();
		UISceneManager.SetUISceneEntryType(EUISceneType.PamiMailbox);
		ResetNavigation();
	}

	public override void OnHide()
	{
		base.OnHide();
		EndRepeat();
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnNavigateLeft);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnNavigateRight);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Down, OnNavigateLeftHold);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Up, OnNavigateLeftHold);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Down, OnNavigateRightHold);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Up, OnNavigateRightHold);
		EndRepeat();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnOtherPageHide);
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiLetterSync, OnDataSync);
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiToDayChangedCheck, ChangeToDay);
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiNewGroup, OnNewGroup);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroFavorChange, OnHeroFavorChange);
		p_timer.RemoveTimer("clickMenu");
		p_talkTaskToken?.Cancel();
		p_talkTaskToken?.Dispose();
		p_talkTaskToken = null;
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnEntityChanged);
		if (p_pamiDynamicNpc != null)
		{
			UnloadVirtualCamera(p_pamiDynamicNpc.GetInstance<WorldEntity>()?.BindHandle);
			AzurWorld.worldNpcMgr.RemoveDynamicNpc(p_pamiDynamicNpc);
			if (p_pamiWorldEntityHandle != null)
			{
				(p_pamiWorldEntityHandle.entity as WorldEntity)?.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
		}
		else
		{
			UnloadVirtualCamera(p_pamiWorldEntityHandle);
		}
		UINPCLightModule.ReleaseLightObj(npcLight);
		npcLight = null;
		p_pamiDynamicNpc = null;
		p_pamiWorldEntityHandle = null;
		OnCloseCallback();
	}

	public void OnClickMenuTab(int menuId)
	{
		if (p_menuId == 0)
		{
			p_menuId = menuId;
			RefreshLetterGroupList(isReset: true);
			return;
		}
		p_menuId = menuId;
		p_timer.RemoveTimer("clickMenu");
		p_listAnim.Stop("anim_pamimail_switch");
		p_listAnim.Play("anim_pamimail_switch");
		p_timer.AddTimerOnce("clickMenu", ClickMenuAnim, 0.1f);
	}

	protected void ClickMenuAnim(float interval)
	{
		RefreshLetterGroupList(isReset: true);
		p_listAnim.Play("anim_pamimail_switch_2");
		ResetNavigation();
	}

	private void OnDataSync(EPamiStoreEvent eventName, VarList data)
	{
		RefreshMenu();
		RefreshLetterGroupList(isReset: false);
	}

	private void OnHeroFavorChange(EWorldEvent eventName, VarList data)
	{
		p_letterGroupScroll.RefreshMails();
	}

	private void OnNewGroup(EPamiStoreEvent eventName, VarList data)
	{
		RefreshMenu();
		Dictionary<int, PamiLetterGroup> pamiLetterGroups = StoreManager.GetStore<PamiStore>().GetPamiLetterGroups(p_menuId);
		if (pamiLetterGroups == null)
		{
			return;
		}
		for (int i = 0; i < data.count; i++)
		{
			int key = data.GetInt(i);
			if (pamiLetterGroups.TryGetValue(key, out var value))
			{
				p_sourceList.Add(value);
				if (Filter(value))
				{
					p_letterGroupScroll.AddMail(value);
				}
			}
		}
	}

	private void RefreshLetterGroupList(bool isReset)
	{
		if (isReset)
		{
			Dictionary<int, PamiLetterGroup> pamiLetterGroups = StoreManager.GetStore<PamiStore>().GetPamiLetterGroups(p_menuId);
			p_sourceList.Clear();
			if (pamiLetterGroups != null)
			{
				foreach (KeyValuePair<int, PamiLetterGroup> item in pamiLetterGroups)
				{
					p_sourceList.Add(item.Value);
				}
			}
			Sort();
		}
		p_letterGroupScroll.RefreshMails(isReset);
	}

	private void Sort()
	{
		List<PamiLetterGroup> letterGroupList = p_letterGroupScroll.letterGroupList;
		letterGroupList.Clear();
		foreach (PamiLetterGroup p_source in p_sourceList)
		{
			if (Filter(p_source))
			{
				letterGroupList.Add(p_source);
			}
		}
		letterGroupList.Sort(m_comparer);
	}

	private bool Filter(PamiLetterGroup group)
	{
		return true;
	}

	public override void OnOpen()
	{
		float num = GameTime.GetSceneTimeOfDay() / 100f;
		TDPamiTalk talk = default;
		bool flag = false;
		p_maxTalkOrder = 0;
		foreach (KeyValuePair<int, TDPamiTalk> item in TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance())
		{
			TDPamiTalk value = item.Value;
			if (value.type == 1)
			{
				int num2 = value.endTime - value.startTime;
				if (num2 < 0)
				{
					num2 += 24;
				}
				float num3 = num - (float)value.startTime;
				if (num3 < 0f)
				{
					num3 += 24f;
				}
				if (num3 < (float)num2)
				{
					talk = value;
					flag = true;
				}
			}
			else if (value.type == 2)
			{
				p_maxTalkOrder = Math.Max(p_maxTalkOrder, value.order);
			}
		}
		p_talkPhase = 0;
		p_talkTaskToken = new CancellationTokenSource();
		if (flag)
		{
			p_talkTask = ShowTalk(talk, p_talkTaskToken.Token);
		}
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnNavigateLeft);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnNavigateRight);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Down, OnNavigateLeftHold);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Up, OnNavigateLeftHold);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Down, OnNavigateRightHold);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Up, OnNavigateRightHold);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnClickPami()
	{
		if (p_talkPhase == -1 || p_talkPhase == 1 || p_talkPhase == 4)
		{
			return;
		}
		p_talkCount++;
		TDPamiTalk talk = default;
		bool flag = false;
		int num = 0;
		foreach (KeyValuePair<int, TDPamiTalk> item in TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance())
		{
			TDPamiTalk value = item.Value;
			if (value.type == 2 && value.order == p_talkCount && value.weight > 0)
			{
				num += value.weight;
				if (UnityEngine.Random.Range(0, num) < value.weight)
				{
					talk = value;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			p_talkCount--;
			return;
		}
		ClosePreviousAndShow(talk).Forget();
		bool flag2 = talk.order == p_maxTalkOrder;
		VarList args = VarList.Get() < p_talkCount < (flag2 ? 1 : 0) < string.Empty;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EPamiLetterClick, args);
	}

	private async UniTask ClosePreviousAndShow(TDPamiTalk talk)
	{
		if (p_talkPhase == 3)
		{
			p_talkPhase = 1;
			await p_talkTask;
		}
		else if (p_talkPhase != 0)
		{
			p_talkPhase = 1;
			p_talkTaskToken.Cancel();
			p_talkTaskToken.Dispose();
			p_talkTaskToken = new CancellationTokenSource();
			await HideTalk(p_talkTaskToken.Token);
		}
		p_talkTask = ShowTalk(talk, p_talkTaskToken.Token);
	}

	private async UniTask ShowTalk(TDPamiTalk talk, CancellationToken token)
	{
		p_talkPhase = 1;
		p_rectPamiTalk.value = true;
		p_pamiTalk.value = talk.text.value;
		AnimationClip clip = p_bubbleAnim.GetClip("anim_PamiMail_talk_show");
		if (clip != null)
		{
			p_bubbleAnim.Play(clip.name);
			AudioManager.Play("Play_SFX_System_UI_PamiPost_DialogBox_PopUp");
			await UniTask.WaitForSeconds(clip.length, ignoreTimeScale: true, PlayerLoopTiming.Update, token);
		}
		p_talkPhase = ((talk.order == p_maxTalkOrder) ? 4 : 2);
		await UniTask.WaitForSeconds(4, ignoreTimeScale: true, PlayerLoopTiming.Update, token);
		string value = talk.desc.value;
		if (!string.IsNullOrEmpty(value))
		{
			WorldAdapter.ShowFlyMsg(value);
		}
		if (p_talkPhase == 4)
		{
			ReportAchievePamiKickKick();
			Close();
		}
		else
		{
			await HideTalk(token);
		}
	}

	private async UniTask HideTalk(CancellationToken token)
	{
		if (p_talkPhase == 2)
		{
			p_talkPhase = 3;
		}
		AnimationClip clip = p_bubbleAnim.GetClip("anim_PamiMail_talk_hide");
		if (clip != null)
		{
			p_bubbleAnim.Play(clip.name);
			await UniTask.WaitForSeconds(clip.length, ignoreTimeScale: true, PlayerLoopTiming.Update, token);
		}
		p_rectPamiTalk.value = false;
		if (p_talkPhase == 3)
		{
			p_talkPhase = 0;
		}
	}

	private void ReportAchievePamiKickKick()
	{
		AchievementStore.GetStore().Req_clientBehaviourRecord(15073, new int[1] { 1 }, null);
	}

	private void LoadVirtualCamera(EntityHandle entityHandle)
	{
		float fov = 42f;
		float x = -0.08f;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			fov = 36f;
			x = -0.06f;
		}
		if (entityHandle?.GetEntity<WorldEntity>() != null)
		{
			entityHandle.GetEntity<WorldEntity>().Transmit(ETransmitType.DisableNPCLookAtPlayer, null);
			entityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetHeadWeight(0f);
			CameraManager.ActivateTactics(ECameraType.NpcShop, CinemachineBlendDefinition.Style.EaseIn, 1000);
			(CameraManager.GetTactics(ECameraType.NpcShop) as NpcShopCameraTacticsManager)?.SetCustomShopView(entityHandle.GetEntity<WorldEntity>().GetTransform(), 700101, fov, 1.5f, new Vector3(x, 0.65f, 0f));
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: false, "PagePamiMailbox");
			p_hasVirtualCamera = true;
		}
	}

	private void UnloadVirtualCamera(EntityHandle entityHandle)
	{
		if (entityHandle?.GetEntity<WorldEntity>() != null)
		{
			entityHandle.GetEntity<WorldEntity>().Transmit(ETransmitType.EnableNPCLookAtPlayer, null);
			entityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetHeadWeight(1f);
		}
		if (p_hasVirtualCamera)
		{
			CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom, 1000);
			CameraManager.DeactivateTactics(ECameraType.NpcShop);
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: true, "PagePamiMailbox");
		}
	}

	private void LoadPamiAndSetCamera()
	{
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.spawnerId = 700101;
		Camera mainCamera = CameraManager.mainCamera;
		worldUnitCreateData.rot = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
		worldUnitCreateData.pos = AzurWorld.playerMgr.myPlayerData.mainControlPosition + worldUnitCreateData.rot * Vector3.back * 0.5f;
		worldUnitCreateData.alwaysShow = true;
		worldUnitCreateData.noFadeIn = true;
		p_pamiDynamicNpc = AzurWorld.worldNpcMgr.CreateDynamicNpc(worldUnitCreateData);
		if (p_pamiDynamicNpc != null)
		{
			EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnEntityChanged);
		}
	}

	private void OnEntityChanged(EWorldObjectEvent worldObjectEvent, VarList varList)
	{
		if (varList.GetUlong(0) == p_pamiDynamicNpc.id && varList.GetInt(1) == 0 && varList.GetBool(2))
		{
			LoadVirtualCamera(p_pamiDynamicNpc.GetInstance<WorldEntity>()?.BindHandle);
			if (npcLight == null && p_pamiDynamicNpc != null && isShowed)
			{
				npcLight = UINPCLightModule.CreateLight(p_pamiDynamicNpc.GetInstance<WorldEntity>().GetTransform().gameObject);
			}
			EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnEntityChanged);
		}
	}

	private bool TrySetCameraByPamiNearby()
	{
		foreach (int item in TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId))
		{
			TDWorldmap data = TDWorldmapTable.GetData(item, AzurWorld.Instance.CurWorldId);
			if (data.spawnerId == 700101 && AzurWorld.worldNpcMgr.TryGetEntity(data.id, out var entityHandle))
			{
				float num = Vector3.Distance(entityHandle.entity.transform.position, AzurWorld.playerMgr.myPlayerData.mainControlPosition);
				if (num < 10f)
				{
					p_pamiWorldEntityHandle = entityHandle;
					LoadVirtualCamera(p_pamiWorldEntityHandle);
					return true;
				}
				if (num < 100f)
				{
					p_pamiWorldEntityHandle = entityHandle;
					(p_pamiWorldEntityHandle.entity as WorldEntity)?.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
					return false;
				}
			}
		}
		return false;
	}

	public void Close()
	{
		UIManager.Close<PagePamiMailbox>();
	}

	public void ChangeToDay(EPamiStoreEvent eventName, VarList data)
	{
		Close();
	}

	private void ResetNavigation()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return;
		}
		UINavigationBinding component = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		if (component == null)
		{
			return;
		}
		if (!component.IsInitialized)
		{
			component.OnInitCompleted += OnNavInitCompleted;
			return;
		}
		component.ResetCurrentArea();
		if (m_currentSelectedMailIndex < 0)
		{
			m_currentSelectedMailIndex = 0;
		}
		else
		{
			m_currentSelectedMailIndex = Mathf.Clamp(m_currentSelectedMailIndex, p_letterGroupScroll.startIndex, p_letterGroupScroll.startIndex + p_letterGroupScroll.maxShowCount - 1);
		}
		p_letterGroupScroll.RebuildNavAndSelect(m_currentSelectedMailIndex);
	}

	private void OnNavInitCompleted()
	{
		UINavigationBinding component = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		if (component != null)
		{
			component.OnInitCompleted -= OnNavInitCompleted;
		}
		ResetNavigation();
	}

	private void OnOtherPageHide(EUIStatus id, VarList args)
	{
		if (!args.GetString(0).Equals(name, StringComparison.CurrentCultureIgnoreCase) && UIManager.GetTopPage(EUIGroup.Stack) != null && UIManager.GetTopPage(EUIGroup.Stack).name.Equals(name))
		{
			ResetNavigation();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name) && InputManager.IsEnableGamePad)
		{
			int startIndex = p_letterGroupScroll.startIndex;
			int count = p_letterGroupScroll.letterGroupList.Count;
			int maxShowCount = p_letterGroupScroll.maxShowCount;
			Math.Min(count, startIndex + maxShowCount);
			int dataIndex = (m_currentSelectedMailIndex = ((startIndex != 0) ? ((startIndex != count - maxShowCount) ? (startIndex + 2) : (count - 1)) : 0));
			p_letterGroupScroll.RebuildNavAndSelect(dataIndex);
		}
	}

	private bool CanGamepadNavigate()
	{
		UIGroupBase uIGroupBase = UIManager.GetGroup(EUIGroup.Stack);
		if (uIGroupBase?.top != null)
		{
			return uIGroupBase.top.name == name;
		}
		return false;
	}

	private void OnNavigateLeft(bool isPress)
	{
		if (isPress && CanGamepadNavigate())
		{
			TryNavigateStep(-1);
		}
	}

	private void OnNavigateRight(bool isPress)
	{
		if (isPress && CanGamepadNavigate())
		{
			TryNavigateStep(1);
		}
	}

	private bool TryNavigateStep(int direction)
	{
		int count = p_letterGroupScroll.letterGroupList.Count;
		if (count == 0 || m_currentSelectedMailIndex < 0)
		{
			return false;
		}
		int num = m_currentSelectedMailIndex + direction;
		if (num < 0 || num >= count)
		{
			return false;
		}
		m_currentSelectedMailIndex = num;
		NavigateToMail(num);
		return true;
	}

	private void OnNavigateLeftHold(bool isPress)
	{
		OnNavigateHold(-1, isPress);
	}

	private void OnNavigateRightHold(bool isPress)
	{
		OnNavigateHold(1, isPress);
	}

	private void OnNavigateHold(int direction, bool isPress)
	{
		if (isPress)
		{
			if (m_repeatDirection != direction)
			{
				m_repeatDirection = direction;
				m_repeatHoldTime = 0f;
				m_repeatTimer = 0f;
			}
		}
		else if (m_repeatDirection == direction)
		{
			EndRepeat();
		}
	}

	private void EndRepeat()
	{
		m_repeatDirection = 0;
		m_repeatHoldTime = 0f;
		m_repeatTimer = 0f;
	}

	public void OnUpdate(float time)
	{
		if (m_repeatDirection == 0)
		{
			return;
		}
		if (!CanGamepadNavigate())
		{
			EndRepeat();
			return;
		}
		m_repeatHoldTime += time;
		if (m_repeatHoldTime < 0.4f)
		{
			return;
		}
		m_repeatTimer -= time;
		if (!(m_repeatTimer > 0f))
		{
			m_repeatTimer = 0.1f;
			if (!TryNavigateStep(m_repeatDirection))
			{
				EndRepeat();
			}
		}
	}

	private void NavigateToMail(int index)
	{
		p_letterGroupScroll.ScrollToAndSelect(index);
	}
}
