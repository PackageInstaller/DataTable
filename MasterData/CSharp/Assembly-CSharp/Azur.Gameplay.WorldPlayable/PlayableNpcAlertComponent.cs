using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable.TaskTrace;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableNpcAlertComponent : PlayableObjectComponent
{
	private NpcEntity m_NPCEntity;

	private NpcAlertData m_AlertData;

	private EAlertType m_PrevAlertType;

	private EAlertType m_CurAlertType;

	private Action<EAlertType, EAlertType> m_OnAlertTypeChange;

	private PlayableObjectSpawner belongObject => m_Target as PlayableObjectSpawner;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		ResetData();
		UnRegisterEntity();
		m_OnAlertTypeChange = null;
	}

	public void Initialize(NpcAlertData alertData, Action<EAlertType, EAlertType> onAlertTypeChange)
	{
		m_AlertData = alertData;
		m_OnAlertTypeChange = onAlertTypeChange;
	}

	public void SetActivate(bool isActivate)
	{
		NpcAlertSystemHandleArgs npcAlertSystemHandleArgs = ClassManager.Get<NpcAlertSystemHandleArgs>();
		npcAlertSystemHandleArgs.isActivate = isActivate;
		if (npcAlertSystemHandleArgs.isActivate)
		{
			npcAlertSystemHandleArgs.strongAlertRadius = m_AlertData.strongAlertRadius;
			npcAlertSystemHandleArgs.weakAlertRadius = m_AlertData.weakAlertRadius;
			npcAlertSystemHandleArgs.weakAlertAngle = m_AlertData.weakAlertAngle;
			npcAlertSystemHandleArgs.alertHeight = m_AlertData.alertHeight;
			npcAlertSystemHandleArgs.alertValueKeepTime = m_AlertData.alertValueKeepTime;
			npcAlertSystemHandleArgs.weakAlertValueAdd = m_AlertData.weakAlertValueAdd;
			npcAlertSystemHandleArgs.strongAlertValueAdd = m_AlertData.strongAlertValueAdd;
			npcAlertSystemHandleArgs.commonAlertValueDel = m_AlertData.commonAlertValueDel;
			npcAlertSystemHandleArgs.strongAlertValueEdge = m_AlertData.strongAlertValueEdge;
			npcAlertSystemHandleArgs.showMode = m_AlertData.hudShowMode;
		}
		if (!belongObject.TryGetWorldEntity(out var entityHandle))
		{
			MJLog.LogError("PlayableNpcAlertComponent SetActivate failed, targetEntity is null");
			return;
		}
		NpcEntity npcEntity = entityHandle.entity as NpcEntity;
		npcEntity.Transmit(ETransmitType.HandleNpcAlertSystem, npcAlertSystemHandleArgs);
		ClassManager.Free(npcAlertSystemHandleArgs);
		if (isActivate)
		{
			RegisterEntity(npcEntity);
		}
		else
		{
			UnRegisterEntity(npcEntity);
		}
	}

	private void RegisterEntity(NpcEntity tarNPC)
	{
		ResetData();
		if (tarNPC != null)
		{
			if (m_NPCEntity != null)
			{
				m_NPCEntity.handler.onAlertStateChanged.Remove(OnAlertTypeChange);
				m_NPCEntity = null;
			}
			tarNPC.handler.onAlertStateChanged.Add(OnAlertTypeChange);
			m_NPCEntity = tarNPC;
		}
	}

	private void UnRegisterEntity(NpcEntity tarNPC = null)
	{
		tarNPC?.handler.onAlertStateChanged.Remove(OnAlertTypeChange);
		m_NPCEntity?.handler.onAlertStateChanged.Remove(OnAlertTypeChange);
		m_NPCEntity = null;
	}

	private void ResetData()
	{
		m_PrevAlertType = EAlertType.None;
		m_CurAlertType = EAlertType.None;
	}

	private void OnAlertTypeChange(AlertTypeChangeInfo info)
	{
		m_PrevAlertType = info.prevAlertType;
		m_CurAlertType = info.curAlertType;
		m_OnAlertTypeChange?.Invoke(m_CurAlertType, m_CurAlertType);
	}
}
