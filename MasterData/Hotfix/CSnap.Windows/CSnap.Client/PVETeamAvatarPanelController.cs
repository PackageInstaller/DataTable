#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PVETeamAvatarPanelController : BattleBasePanelController
{
	public class TraceData
	{
		public uint playerEntityId;

		public uint playerUid;

		public uint groupId;

		public uint index;

		public UIListPVPPlayerTemplateItemView itemView;
	}

	private MonoPVETeamAvatarPanelController monoData;

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private List<TraceData> m_listTraceData;

	private bool m_refreshList;

	private uint m_playerGroup;

	private uint m_gameMode;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<OnGMEPlayerAudioStatusChanged>().AddListener(OnGMEAudioStatusChanged);
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		if (Data is UIPVETeamAvatarData uIPVETeamAvatarData)
		{
			m_gameMode = uIPVETeamAvatarData.gameMode;
		}
		else
		{
			m_gameMode = 1001u;
		}
		m_listTraceData = CollectionPool<List<TraceData>, TraceData>.Get();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.AddListenerCB<uint>(7000u, OnPlayerCreate);
			service?.AddListenerCB<uint>(7001u, OnPlayerDead);
			service?.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			service?.AddListenerCB<uint, uint>(5002u, OnCharacterChangeNotify);
			foreach (IEntityActor item in world.GetAllEntityActor())
			{
				EntityActor entityActor = item as EntityActor;
				if (entityActor != null && entityActor.OwnerEntity != null && entityActor.OwnerEntity.GetComponent<PlayerPropertyAvartarComponent, Game>() != null)
				{
					OnPlayerCreate(entityActor.OwnerEntity.ID);
				}
			}
			m_refreshList = true;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<OnGMEPlayerAudioStatusChanged>().RemoveListener(OnGMEAudioStatusChanged);
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.itemView != null)
			{
				listTraceDatum.itemView.hud_hp.Recycle();
			}
			GenericPool<TraceData>.Release(listTraceDatum);
		}
		CollectionPool<List<TraceData>, TraceData>.Release(m_listTraceData);
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB<uint>(7000u, OnPlayerCreate);
			service?.RemoveListenerCB<uint>(7001u, OnPlayerDead);
			service?.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			service?.RemoveListenerCB<uint, uint>(5002u, OnCharacterChangeNotify);
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		m_listTraceData = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void OnPlayerCreate(uint playerEntityId)
	{
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.playerEntityId == playerEntityId)
			{
				if (listTraceDatum.itemView != null)
				{
					listTraceDatum.itemView.img_death.gameObject.SetActive(value: false);
				}
				return;
			}
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			Log.Error($"playerEntity Null {playerEntityId}");
			return;
		}
		PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent>();
		PlayerIdComponent component2 = entity.GetComponent<PlayerIdComponent>();
		if (entity.HasTag(1))
		{
			m_playerGroup = component.GroupId;
		}
		TraceData traceData = GenericPool<TraceData>.Get();
		traceData.playerEntityId = playerEntityId;
		traceData.playerUid = component2.PlayerId;
		traceData.groupId = component.GroupId;
		traceData.index = component.PlayerIndex;
		m_listTraceData.Add(traceData);
		m_refreshList = true;
	}

	private void OnPlayerDead(uint entityId)
	{
		for (int num = m_listTraceData.Count - 1; num >= 0; num--)
		{
			TraceData traceData = m_listTraceData.get_Item(num);
			if (traceData.playerEntityId == entityId)
			{
				if (traceData.itemView != null)
				{
					traceData.itemView.hud_hp.Recycle();
					traceData.itemView = null;
				}
				m_listTraceData.RemoveAt(num);
				GenericPool<TraceData>.Release(traceData);
			}
		}
		m_refreshList = true;
	}

	private void OnGMEAudioStatusChanged(bool open, uint playerUid)
	{
		if (m_listTraceData == null)
		{
			return;
		}
		for (int i = 0; i < m_listTraceData.Count; i++)
		{
			if (m_listTraceData.get_Item(i).playerUid == playerUid)
			{
				if (!(m_listTraceData.get_Item(i).itemView == null))
				{
					m_listTraceData.get_Item(i).itemView.SetVoiceIconVisibility(open);
				}
				break;
			}
		}
	}

	private void UpdateList()
	{
		if (!m_refreshList)
		{
			return;
		}
		m_refreshList = false;
		m_listTraceData.Sort(SortListTraceData);
		monoData.listOneself.IdleAll();
		monoData.listFriend.IdleAll();
		monoData.listEnemy.IdleAll();
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (m_gameMode == 1001)
			{
				CreatePlayerListItem(listTraceDatum, monoData.listOneself, isEnemy: false);
			}
			else if (listTraceDatum.groupId == m_playerGroup)
			{
				CreatePlayerListItem(listTraceDatum, monoData.listFriend, isEnemy: false);
			}
			else
			{
				CreatePlayerListItem(listTraceDatum, monoData.listEnemy, isEnemy: true);
			}
		}
		monoData.listOneself.SetListReposition(immediately: true);
		monoData.listFriend.SetListReposition(immediately: true);
		monoData.listEnemy.SetListReposition(immediately: true);
	}

	private void UpdateData()
	{
		if (m_listTraceData == null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.itemView != null)
			{
				listTraceDatum.itemView.DoRefresh(deltaTime);
				bool flag = listTraceDatum.itemView.hud_hp.slider_hpBar.ControlLerp > 0f;
				UIUtils.SetActive(listTraceDatum.itemView.img_death.gameObject, !flag);
			}
		}
	}

	private int SortListTraceData(TraceData l, TraceData r)
	{
		return (int)(l.index - r.index);
	}

	private UIListPVPPlayerTemplateItemView CreatePlayerListItem(TraceData traceData, UIList uilist, bool isEnemy)
	{
		UIListPVPPlayerTemplateItemView component = uilist.AddListItem().GetComponent<UIListPVPPlayerTemplateItemView>();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return null;
		}
		Entity entity = world.GetEntity(traceData.playerEntityId);
		if (entity == null)
		{
			Log.Error($"Entity Null {traceData.playerEntityId}");
			return null;
		}
		PlayerCurrentRoleComponent component2 = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
		PlayerPropertyAvartarComponent component3 = entity.GetComponent<PlayerPropertyAvartarComponent>();
		Entity entity2 = world.GetEntity(component2.CurrentRoleEntityId);
		if (entity2 == null)
		{
			Log.Error($"roleEntity Null {component2.CurrentRoleEntityId}");
			return null;
		}
		RoleAvatarInfoComponent component4 = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get((int)component4.m_PlayerRoleId);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, component.img_avatar);
		int num = (int)(component3.PlayerIndex % 5);
		ColorUtility.TryParseHtmlString(UIUtils.s_ARY_UI_PLAYER_COLOR[num], out var color);
		component.img_number_bg.color = color;
		component.txt_number.SetText(IntToStringCache.ToStringCached(num + 1));
		component.img_death.gameObject.SetActive(value: false);
		component.hud_hp.Recycle();
		component.hud_hp.OnCreate(component2.CurrentRoleEntityId);
		if (isEnemy)
		{
			ColorUtility.TryParseHtmlString(string.Format("#{0}", "ff6f6f"), out var _);
			component.go_selfFrame.SetActive(value: false);
		}
		else if (entity.HasTag(1))
		{
			ColorUtility.TryParseHtmlString(string.Format("#{0}", "00ffd9"), out var _);
			component.go_selfFrame.SetActive(value: true);
		}
		else
		{
			ColorUtility.TryParseHtmlString(string.Format("#{0}", "00ffd9"), out var _);
			component.go_selfFrame.SetActive(value: false);
		}
		traceData.itemView = component;
		return component;
	}

	private void OnCharacterChangeNotify(uint oldEntityID, uint newEntityID)
	{
		m_refreshList = true;
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		UpdateList();
		UpdateData();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPVETeamAvatarPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
