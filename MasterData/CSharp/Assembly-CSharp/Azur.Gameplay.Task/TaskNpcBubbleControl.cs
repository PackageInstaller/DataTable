using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskNpcBubbleControl : TaskBaseCommonControl
{
	private const int BUBBLE_INTERACT_CONFIG_ID = 26;

	private const float M_REFAREA_COUNT = 0.3f;

	private float m_Timer = 0.3f;

	private float m_NextTriggerTime;

	private bool m_WasInRange;

	private bool m_HasShowBubble;

	private bool m_HudMessageStopRequested;

	private string m_OriginBubbleParams;

	private bool m_HasSuppressedBubbleInteract;

	private TaskNpcBubbleController m_Data => TryGetControllerData<TaskNpcBubbleController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		m_HasShowBubble = false;
		m_HudMessageStopRequested = false;
		m_WasInRange = false;
		m_NextTriggerTime = 0f;
		RefreshBubble();
	}

	public override void UpdateObject()
	{
		if (m_Timer > 0f)
		{
			m_Timer -= Time.deltaTime;
			return;
		}
		m_Timer = 0.3f;
		RefreshBubble();
	}

	public override void ResetObject()
	{
		base.ResetObject();
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		if (!m_HudMessageStopRequested)
		{
			m_HudMessageStopRequested = true;
			WorldHelper.HideBubbleMsg(GetNpcEntity());
		}
		RestoreBubbleInteract();
		m_HasShowBubble = false;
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

	public override bool CheckStateIsAlive()
	{
		if (!CheckTaskBubbleCanSuppress())
		{
			return false;
		}
		EntityHandle npcEntity = GetNpcEntity();
		if (npcEntity == null)
		{
			return false;
		}
		AliveEntity entity = npcEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		TaskNpcBubbleController data = m_Data;
		Vector3 position = entity.data.GetPosition();
		Vector3 playerPos = GetPlayerPos();
		return Vector3.SqrMagnitude(position - playerPos) <= data.triggerRange * data.triggerRange;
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
		TaskNpcBubbleController data = m_Data;
		if (data != null)
		{
			return data.mapId == AzurWorld.Instance.CurWorldId;
		}
		return false;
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

	private EntityHandle GetNpcEntity()
	{
		TaskNpcBubbleController data = m_Data;
		return TaskHelper.GetNpcEntity(m_taskId, (ETaskNpcSelectType)data.npcType, data.mapId, data.npcId);
	}

	public bool ShouldBlockWorldDefaultBubble(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid() || !CheckTaskBubbleCanSuppress())
		{
			return false;
		}
		TaskNpcBubbleController data = m_Data;
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity == null)
		{
			return false;
		}
		if (data.npcType == 0)
		{
			return entity.worldData.worldMapId == data.npcId;
		}
		EntityHandle npcEntity = GetNpcEntity();
		if (npcEntity != null)
		{
			return npcEntity.entity.data.entityId == entity.data.entityId;
		}
		return false;
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		RestoreBubbleInteract();
		m_HasShowBubble = false;
		m_Timer = 0.3f;
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		if (!CheckStateIsFinished())
		{
			RefreshBubble();
		}
	}

	private void ShowBubble()
	{
		if (!(Time.time < m_NextTriggerTime))
		{
			EntityHandle npcEntity = GetNpcEntity();
			if (npcEntity != null)
			{
				TaskNpcBubbleController data = m_Data;
				m_HasShowBubble = true;
				m_NextTriggerTime = Time.time + data.triggerCooldown;
				WorldHelper.HideBubbleMsg(npcEntity);
				WorldHelper.ShowBubbleMsg(npcEntity, data.textId, data.duration);
			}
		}
	}

	private void SuppressBubbleInteract()
	{
		EntityHandle npcEntity = GetNpcEntity();
		if (npcEntity == null)
		{
			return;
		}
		int interactSidWithConfigId = AzurWorld.InteractMgr.GetInteractSidWithConfigId(npcEntity, 26);
		if (interactSidWithConfigId > 0)
		{
			if (!m_HasSuppressedBubbleInteract)
			{
				m_OriginBubbleParams = AzurWorld.InteractMgr.GetWorldInteract(interactSidWithConfigId)?.GetData()?.overrideParam;
				m_HasSuppressedBubbleInteract = true;
			}
			AzurWorld.InteractMgr.RemoveInteractByConfigId(npcEntity, 26);
		}
	}

	private void RestoreBubbleInteract()
	{
		if (m_HasSuppressedBubbleInteract)
		{
			EntityHandle npcEntity = GetNpcEntity();
			if (npcEntity != null)
			{
				AzurWorld.InteractMgr.RemoveInteractByConfigId(npcEntity, 26);
				AzurWorld.InteractMgr.AddInteractByConfigId(npcEntity, 26, m_OriginBubbleParams);
				m_HasSuppressedBubbleInteract = false;
				m_OriginBubbleParams = null;
			}
		}
	}

	private void RefreshBubble()
	{
		if (CheckTaskBubbleCanSuppress())
		{
			SuppressBubbleInteract();
			AliveEntity aliveEntity = GetNpcEntity()?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				TaskNpcBubbleController data = m_Data;
				Vector3 position = aliveEntity.data.GetPosition();
				Vector3 playerPos = GetPlayerPos();
				bool flag = Vector3.SqrMagnitude(position - playerPos) <= data.triggerRange * data.triggerRange;
				bool num = flag && !m_WasInRange;
				m_WasInRange = flag;
				if (num)
				{
					ShowBubble();
				}
				else if (!flag)
				{
					m_HasShowBubble = false;
				}
			}
		}
		else
		{
			RestoreBubbleInteract();
			m_HasShowBubble = false;
		}
	}
}
