using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskNpcBubbleListControl : TaskBaseCommonControl
{
	private const int BUBBLE_INTERACT_CONFIG_ID = 26;

	private const float M_REFAREA_COUNT = 1f;

	private float m_RefreshTimer = 1f;

	private float m_NextTriggerTime;

	private bool m_WasInRange;

	private bool m_HasShowBubble;

	private bool m_ShowingBubbles;

	private int m_nextBubbleIndex;

	private float m_BubbleTimer;

	private bool m_HudMessageStopRequested;

	private readonly Dictionary<int, string> m_OriginBubbleParamsByNpcId = new Dictionary<int, string>();

	private TaskNpcBubbleListController m_Data => TryGetControllerData<TaskNpcBubbleListController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		m_HasShowBubble = false;
		m_WasInRange = false;
		m_NextTriggerTime = 0f;
		m_HudMessageStopRequested = false;
		RefreshBubbles();
	}

	public override void UpdateObject()
	{
		UpdateBubbles(Time.deltaTime);
		if (m_RefreshTimer > 0f)
		{
			m_RefreshTimer -= Time.deltaTime;
			return;
		}
		m_RefreshTimer = 1f;
		RefreshBubbles();
	}

	public override void ResetObject()
	{
		base.ResetObject();
		List<TaskNpcBubbleItem> list = m_Data?.bubbles;
		if (!m_HudMessageStopRequested && list != null)
		{
			m_HudMessageStopRequested = true;
			for (int i = 0; i < list.Count; i++)
			{
				WorldHelper.HideBubbleMsg(GetNpcEntity(list.get_Item(i)));
			}
		}
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		RestoreBubbleInteracts();
		m_HasShowBubble = false;
		m_ShowingBubbles = false;
		m_WasInRange = false;
		m_NextTriggerTime = 0f;
	}

	public override bool IsStopObject()
	{
		return false;
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override void OnReset()
	{
		ResetObject();
		base.OnReset();
	}

	private bool CheckTaskBubbleCanSuppress()
	{
		if (!base.CheckStateIsAlive())
		{
			return false;
		}
		if (!CheckNowTransTask())
		{
			return false;
		}
		TaskNpcBubbleListController data = m_Data;
		if (data == null || data.bubbles == null)
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		return data.mapId == curWorldId;
	}

	public override bool CheckStateIsAlive()
	{
		if (!CheckTaskBubbleCanSuppress())
		{
			return false;
		}
		bool isInRange;
		return TryGetTriggerRange(out isInRange) & isInRange;
	}

	private bool TryGetTriggerRange(out bool isInRange)
	{
		isInRange = false;
		TaskNpcBubbleListController data = m_Data;
		Vector3 playerPos = GetPlayerPos();
		foreach (TaskNpcBubbleItem bubble in data.bubbles)
		{
			EntityHandle npcEntity = GetNpcEntity(bubble);
			if (npcEntity == null)
			{
				return false;
			}
			AliveEntity entity = npcEntity.GetEntity<AliveEntity>();
			if (entity == null)
			{
				return false;
			}
			if (Vector3.SqrMagnitude(entity.data.GetPosition() - playerPos) <= data.triggerRange * data.triggerRange)
			{
				isInRange = true;
				break;
			}
		}
		return true;
	}

	private Vector3 GetPlayerPos()
	{
		Vector3 zero = Vector3.zero;
		if (EntityManager.ControllingEntity == null)
		{
			return zero;
		}
		if (!(EntityManager.ControllingEntity.entity is AliveEntity aliveEntity))
		{
			return AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
		}
		return aliveEntity.transform.position;
	}

	private EntityHandle GetNpcEntity(TaskNpcBubbleItem bubbleInfo)
	{
		TaskNpcBubbleListController data = m_Data;
		if (data == null)
		{
			return null;
		}
		return TaskHelper.GetNpcEntity(m_taskId, ETaskNpcSelectType.SelectCreateNpc, data.mapId, bubbleInfo.npcId);
	}

	private EntityHandle GetNpcEntity(int npcId)
	{
		TaskNpcBubbleListController data = m_Data;
		if (data == null)
		{
			return null;
		}
		return TaskHelper.GetNpcEntity(m_taskId, ETaskNpcSelectType.SelectCreateNpc, data.mapId, npcId);
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		RestoreBubbleInteracts();
		m_HasShowBubble = false;
		m_ShowingBubbles = false;
		m_nextBubbleIndex = 0;
		m_BubbleTimer = 0f;
		m_RefreshTimer = 1f;
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		if (!CheckStateIsFinished())
		{
			RefreshBubbles();
		}
	}

	private void RefreshBubbles()
	{
		if (CheckTaskBubbleCanSuppress())
		{
			SuppressBubbleInteracts();
			if (TryGetTriggerRange(out var isInRange))
			{
				bool num = isInRange && !m_WasInRange;
				m_WasInRange = isInRange;
				if (num)
				{
					StartShowBubbles();
				}
				else if (!isInRange && !m_ShowingBubbles)
				{
					m_HasShowBubble = false;
				}
			}
		}
		else
		{
			RestoreBubbleInteracts();
			if (!m_ShowingBubbles)
			{
				m_HasShowBubble = false;
			}
		}
	}

	private void StartShowBubbles()
	{
		if (Time.time < m_NextTriggerTime)
		{
			return;
		}
		foreach (TaskNpcBubbleItem bubble in m_Data.bubbles)
		{
			WorldHelper.HideBubbleMsg(GetNpcEntity(bubble));
		}
		m_NextTriggerTime = Time.time + m_Data.triggerCooldown;
		m_HasShowBubble = true;
		m_ShowingBubbles = true;
		m_nextBubbleIndex = 0;
		m_BubbleTimer = 0f;
	}

	private void SuppressBubbleInteracts()
	{
		TaskNpcBubbleListController data = m_Data;
		if (data?.bubbles == null)
		{
			return;
		}
		foreach (TaskNpcBubbleItem bubble in data.bubbles)
		{
			EntityHandle npcEntity = GetNpcEntity(bubble);
			if (npcEntity == null)
			{
				continue;
			}
			int interactSidWithConfigId = AzurWorld.InteractMgr.GetInteractSidWithConfigId(npcEntity, 26);
			if (interactSidWithConfigId > 0)
			{
				WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(interactSidWithConfigId);
				if (!m_OriginBubbleParamsByNpcId.ContainsKey(bubble.npcId))
				{
					m_OriginBubbleParamsByNpcId.set_Item(bubble.npcId, worldInteract?.GetData()?.overrideParam);
				}
				AzurWorld.InteractMgr.RemoveInteractByConfigId(npcEntity, 26);
			}
		}
	}

	private void RestoreBubbleInteracts()
	{
		if (m_OriginBubbleParamsByNpcId.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in m_OriginBubbleParamsByNpcId)
		{
			EntityHandle npcEntity = GetNpcEntity(item.Key);
			if (npcEntity != null)
			{
				AzurWorld.InteractMgr.RemoveInteractByConfigId(npcEntity, 26);
				AzurWorld.InteractMgr.AddInteractByConfigId(npcEntity, 26, item.Value);
			}
		}
		m_OriginBubbleParamsByNpcId.Clear();
	}

	private void UpdateBubbles(float deltaTime)
	{
		if (!m_ShowingBubbles)
		{
			return;
		}
		if (m_BubbleTimer > 0f)
		{
			m_BubbleTimer -= deltaTime;
			return;
		}
		TaskNpcBubbleListController data = m_Data;
		if (m_nextBubbleIndex >= data.bubbles.Count)
		{
			m_ShowingBubbles = false;
			return;
		}
		TaskNpcBubbleItem taskNpcBubbleItem = data.bubbles.get_Item(m_nextBubbleIndex);
		float num = taskNpcBubbleItem.duration;
		TDWorldText data2 = TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetData(taskNpcBubbleItem.textId);
		if (data2 != null && !string.IsNullOrEmpty(data2.voiceEventId))
		{
			float audioLengthByPlayEventName = AudioManager.GetAudioLengthByPlayEventName(data2.voiceEventId);
			if (audioLengthByPlayEventName > 0f)
			{
				num = audioLengthByPlayEventName;
			}
		}
		m_BubbleTimer = num;
		m_nextBubbleIndex++;
		EntityHandle npcEntity = GetNpcEntity(taskNpcBubbleItem);
		if (npcEntity != null)
		{
			WorldHelper.ShowBubbleMsg(npcEntity, taskNpcBubbleItem.textId, num);
		}
	}
}
