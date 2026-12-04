#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BossBDSelPanelController : APanelController
{
	private MonoBossBDSelPanelController monoData;

	private World currentWorld;

	private IMessageSystem messageService;

	private PlayerOldBDDataRepComponent m_bdDataComponent;

	private string path = "Assets/GameRes/UI/Common/Atlas/iconBuff/";

	private string path2 = "Assets/GameRes/UI/Common/Atlas/iconBD/";

	private string baseAniName = "Ani_BuffQuality0";

	private string baseAniName1 = "Ani_BossBDItem_BuffQuality0";

	private TbGameModesConfig tbModeSceneConfig;

	private TbPassiveSkillGroup _tbPassiveSkillGroup;

	public List<int> _showBossBDCards;

	private bool isSelected;

	private uint _timerId;

	private HudState _hudState = HudState.PlayerDead | HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (currentWorld != null)
		{
			Tables tables = currentWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
			if (_tbPassiveSkillGroup == null)
			{
				_tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
			}
			if (tbModeSceneConfig == null)
			{
				tbModeSceneConfig = tables.TbGameModesConfig;
			}
			Entity entity = PawnUtil.LocalPlayerEntity(currentWorld);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent, Game>();
			}
		}
		_showBossBDCards = CollectionPool<List<int>, int>.Get();
		_showBossBDCards.Clear();
		if (Data != null)
		{
			UIBossBDSelectViewData uIBossBDSelectViewData = (UIBossBDSelectViewData)Data;
			if (uIBossBDSelectViewData != null && uIBossBDSelectViewData.mShowBossBDCards != null)
			{
				_showBossBDCards.AddRange(uIBossBDSelectViewData.mShowBossBDCards);
				CollectionPool<List<int>, int>.Release(uIBossBDSelectViewData.mShowBossBDCards);
			}
		}
		Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
		DrawBossBDItems();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnShow()
	{
		base.OnShow();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.FullScreenHideUI, value: true);
	}

	protected override void OnHide()
	{
		base.OnHide();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.FullScreenHideUI, value: false);
	}

	protected override void OnClose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		if (_showBossBDCards != null)
		{
			CollectionPool<List<int>, int>.Release(_showBossBDCards);
		}
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	public void DrawBossBDItems()
	{
		isSelected = false;
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Entity? entity = PawnUtil.LocalRoleEntity(currentWorld);
		RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent>();
		uint playerRoleId = component.m_PlayerRoleId;
		uint iD = entity.ID;
		uint playerEntityId = component.PlayerEntityId;
		List<int> showBossBDCards = _showBossBDCards;
		if (_showBossBDCards == null)
		{
			Log.Error($"[BossBDSelectWindowController]:{playerEntityId}_{iD}_{playerRoleId}  playerBdDataComponent._showBossBDCards == null when Open ");
			return;
		}
		int count = showBossBDCards.Count;
		if (count != 0)
		{
			if (m_bdDataComponent.CurBossBDSelectd != 0)
			{
				Log.Error($"[BossBDSelectWindowController]:{playerEntityId}_{iD}_{playerRoleId}  playerBdDataComponent.CurBossBDSelectd {m_bdDataComponent.CurBossBDSelectd} when Open ");
			}
			else
			{
				InitBDItemViewList(count);
				DrawBossBDItemViews(count, showBossBDCards, playerEntityId, iD, playerRoleId);
			}
		}
	}

	private void DrawBossBDItemViews(int itemNumReal, List<int> curBossBdSelectableList, uint playerEntityId, uint roleEntityID, uint roleID)
	{
		for (int i = 0; i < itemNumReal; i++)
		{
			monoData.listMainInfo.GetItemByIndex(i).GetComponent<BossBDItem>().ShowItemView(i, curBossBdSelectableList.get_Item(i), roleID, OnClickBD);
		}
	}

	private void InitBDItemViewList(int itemNumReal)
	{
		int itemCount = monoData.listMainInfo.GetItemCount();
		if (itemCount != itemNumReal)
		{
			monoData.listMainInfo.Clear();
		}
		if (itemCount == 0)
		{
			for (int i = 0; i < itemNumReal; i++)
			{
				monoData.listMainInfo.AddListItem();
			}
		}
	}

	private void DelayHide()
	{
		Hide();
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalPlayerEntity(currentWorld);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent, Game>();
			}
		}
	}

	private void onBossBDListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (newValue.Count == 0)
		{
			CloseRequest(this);
			return;
		}
		_showBossBDCards.Clear();
		_showBossBDCards.AddRange(newValue);
		DrawBossBDItems();
	}

	private void OnBtnReturnClick()
	{
	}

	private void OnClickBD(int index, int skillID, uint roleID)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(currentWorld);
		if (entity != null)
		{
			Entity entity2 = PawnUtil.LocalRoleEntity(currentWorld);
			if (entity2 != null)
			{
				AddPassiveSkill(index, skillID, entity.ID, entity2.ID, roleID);
			}
		}
	}

	public void AddPassiveSkill(int index, int skillID, uint playerEntityId, uint roleEntityID, uint roleID)
	{
		Entity entity = PawnUtil.LocalRoleEntity(currentWorld);
		if (entity == null)
		{
			Log.Error($"[BossBDSelPanelController]:{playerEntityId}_{roleEntityID} get localRoleEntity NULL, _{roleID} ，Role Changed Whet ClientSendBossBDShowSelectedC2SReliableMsg DrawBossBDItems");
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<BossBDShowSelectedC2SReliableMsg>.Index) as BossBDShowSelectedC2SReliableMsg;
		_ = entity.ID;
		if (bossBDShowSelectedC2SReliableMsg != null)
		{
			bossBDShowSelectedC2SReliableMsg.RequestFrame = world.CommandFrame;
			bossBDShowSelectedC2SReliableMsg.BdIndex = index;
			bossBDShowSelectedC2SReliableMsg.SkillID = skillID;
			bossBDShowSelectedC2SReliableMsg.playerEntityId = playerEntityId;
			bossBDShowSelectedC2SReliableMsg.roleEntityId = roleEntityID;
			ReliableEventUtil.ClientSendReliableEvent(world, bossBDShowSelectedC2SReliableMsg);
			isSelected = true;
			monoData.listMainInfo.GetItemByIndex(index).GetComponent<BossBDItem>().PlaySelectAni();
			if (_timerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
				_timerId = 0u;
			}
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(DelayHide, 0.5f);
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBossBDSelPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
