#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BattlePvpTeamHeadItem : AUIItemView
{
	[SerializeField]
	private UIList_New listTeamHead_left;

	[SerializeField]
	private UIList_New listTeamHead_right;

	[SerializeField]
	private StaticLayoutGroup layout_left;

	[SerializeField]
	private StaticLayoutGroup layout_lright;

	private bool m_needRefresh;

	private uint _localTeamId;

	private List<TraceData> m_listTraceData;

	public void InitPlayerData()
	{
		Signals.Get<OnGMEPlayerAudioStatusChanged>().AddListener(OnGMEAudioStatusChanged);
		m_listTraceData = CollectionPool<List<TraceData>, TraceData>.Get();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		service?.AddListenerCB<uint>(7000u, OnPlayerCreate);
		service?.AddListenerCB<uint>(7001u, OnPlayerDead);
		service?.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
		service?.AddListenerCB<uint, uint>(5002u, OnCharacterChangeNotify);
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		_localTeamId = TeamUtils.GetTeamGroupId(world, entity);
		foreach (IEntityActor item in world.GetAllEntityActor())
		{
			EntityActor entityActor = item as EntityActor;
			if (entityActor != null && entityActor.OwnerEntity != null && entityActor.OwnerEntity.GetComponent<PlayerPropertyAvartarComponent, Game>() != null)
			{
				OnPlayerCreate(entityActor.OwnerEntity.ID);
			}
		}
		m_needRefresh = true;
	}

	public void Release()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB<uint>(7000u, OnPlayerCreate);
			service?.RemoveListenerCB<uint>(7001u, OnPlayerDead);
			service?.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			service?.RemoveListenerCB<uint, uint>(5002u, OnCharacterChangeNotify);
		}
		Signals.Get<OnGMEPlayerAudioStatusChanged>().RemoveListener(OnGMEAudioStatusChanged);
		if (m_listTraceData == null)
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
		m_listTraceData = null;
	}

	private int SortListTraceData(TraceData l, TraceData r)
	{
		return (int)(l.index - r.index);
	}

	public void UpdateTeam()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		if (!m_needRefresh)
		{
			for (int i = 0; i < m_listTraceData.Count; i++)
			{
				TraceData traceData = m_listTraceData.get_Item(i);
				Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, traceData.playerEntityId);
				if (traceData.itemView != null)
				{
					traceData.itemView.SetRespawn(world, playerControlRole);
				}
			}
			return;
		}
		m_needRefresh = false;
		m_listTraceData.Sort(SortListTraceData);
		listTeamHead_left.BeginPreloadedItemsUsage();
		listTeamHead_right.BeginPreloadedItemsUsage();
		for (int j = 0; j < m_listTraceData.Count; j++)
		{
			TraceData traceData2 = m_listTraceData.get_Item(j);
			if (traceData2.groupId == _localTeamId)
			{
				CreatePlayerListItem(traceData2, listTeamHead_left, isEnemy: false);
			}
			else
			{
				CreatePlayerListItem(traceData2, listTeamHead_right, isEnemy: true);
			}
		}
		listTeamHead_left.FinishPreloadedItemsUsage();
		layout_left.RefreshLayout();
		listTeamHead_right.FinishPreloadedItemsUsage();
		layout_lright.RefreshLayout();
	}

	private UIListPVPPlayerTemplateItemView CreatePlayerListItem(TraceData traceData, UIList_New uilist, bool isEnemy)
	{
		GameObject nextPreloadedItem = uilist.GetNextPreloadedItem();
		if (nextPreloadedItem == null)
		{
			Log.Error($"listItem Null {traceData.playerEntityId}");
			return null;
		}
		UIListPVPPlayerTemplateItemView component = nextPreloadedItem.GetComponent<UIListPVPPlayerTemplateItemView>();
		if (component == null)
		{
			Log.Error($"UIListPVPPlayerTemplateItemView Null {traceData.playerEntityId}");
			return null;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return null;
		}
		Entity entity = world.GetEntity(traceData.playerEntityId);
		if (entity == null)
		{
			Log.Error($"playerEntity Null {traceData.playerEntityId}");
			return null;
		}
		component.OnCreate(traceData.playerEntityId);
		if (component.hud_hp != null)
		{
			if (isEnemy)
			{
				component.hud_hp.SetHpColor("ff6f6f", 0.8f);
			}
			else if (entity.HasTag(1))
			{
				component.hud_hp.SetHpColor("00ffd9", 0.8f);
			}
			else
			{
				component.hud_hp.SetHpColor("00ffd9", 0.8f);
			}
		}
		traceData.itemView = component;
		return component;
	}

	private void OnPlayerCreate(uint playerEntityId)
	{
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.playerEntityId == playerEntityId)
			{
				if (listTraceDatum.itemView != null && listTraceDatum.itemView.img_death != null)
				{
					listTraceDatum.itemView.img_death.gameObject.SetActive(value: false);
				}
				return;
			}
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = world.GetEntity(playerEntityId);
			if (entity == null)
			{
				Log.Error($"playerEntity Null {playerEntityId}");
				return;
			}
			PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent>();
			PlayerIdComponent component2 = entity.GetComponent<PlayerIdComponent>();
			TraceData traceData = GenericPool<TraceData>.Get();
			traceData.playerEntityId = playerEntityId;
			traceData.playerUid = component2.PlayerId;
			traceData.groupId = component.GroupId;
			traceData.index = component.PlayerIndex;
			m_listTraceData.Add(traceData);
			m_needRefresh = true;
		}
	}

	private void OnPlayerDead(uint entityId)
	{
		if (m_listTraceData == null)
		{
			return;
		}
		for (int num = m_listTraceData.Count - 1; num >= 0; num--)
		{
			TraceData traceData = m_listTraceData.get_Item(num);
			if (traceData.playerEntityId == entityId)
			{
				if (traceData.itemView != null && traceData.itemView != null)
				{
					if (traceData.itemView.hud_hp != null)
					{
						traceData.itemView.hud_hp.Recycle();
					}
					traceData.itemView = null;
				}
				m_listTraceData.RemoveAt(num);
				GenericPool<TraceData>.Release(traceData);
			}
		}
		m_needRefresh = true;
	}

	private void OnCharacterChangeNotify(uint oldEntityID, uint newEntityID)
	{
		m_needRefresh = true;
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
}
