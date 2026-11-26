using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.CommonAction;

public class PlayAnimationByIndexAction : BaseCommonAction
{
	private const string IDLE = "Idle";

	private int m_EntityId;

	private string m_AnimName;

	private float m_WaitTime;

	private bool m_IsWait;

	private float m_CurWaitTime;

	private int m_Index;

	private List<CreateEntityActionData> m_CreateEntityActionDatas;

	protected override void OnExecute()
	{
		PlayAnimationByIndexActionData playAnimationByIndexActionData = GetConfigData<PlayAnimationByIndexActionData>();
		if (playAnimationByIndexActionData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!m_CommonBlackBoard.GetValue<List<CreateEntityActionData>>("createEntityIdList", out m_CreateEntityActionDatas))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_AnimName = playAnimationByIndexActionData.animName;
		m_Index = playAnimationByIndexActionData.index;
		m_IsWait = playAnimationByIndexActionData.isWait;
		m_WaitTime = playAnimationByIndexActionData.waitTime;
		SetStatus(ECommonActionStatus.Running);
		SetPlayAnimation(m_EntityId, m_AnimName);
		if (!m_IsWait)
		{
			SetStatus(ECommonActionStatus.Success);
		}
		else
		{
			AddAnimStateListener();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if ((!m_IsWait || GetStatus() == ECommonActionStatus.Running) && !(m_WaitTime <= 0f))
		{
			if (m_CurWaitTime >= m_WaitTime)
			{
				SetAnimBool(m_EntityId, m_AnimName, value: false);
			}
			m_CurWaitTime += deltaTime;
		}
	}

	protected override void OnDispose()
	{
		m_EntityId = 0;
		m_AnimName = string.Empty;
		m_WaitTime = 0f;
		m_IsWait = false;
		m_CurWaitTime = 0f;
	}

	protected override void OnStop()
	{
		RemoveAnimStateListener();
		SetAnimBool(m_EntityId, m_AnimName, value: false);
		SetStatus(ECommonActionStatus.End);
	}

	private bool GetEntityId()
	{
		for (int i = 0; i < m_CreateEntityActionDatas.Count; i++)
		{
			if (m_CreateEntityActionDatas.get_Item(i).index == m_Index)
			{
				m_EntityId = m_CreateEntityActionDatas.get_Item(i).entityId;
				return true;
			}
		}
		SetStatus(ECommonActionStatus.Fail);
		return false;
	}

	private void SetPlayAnimation(int entityId, string animName)
	{
		if (GetStatus() == ECommonActionStatus.Running)
		{
			SetAnimBool(entityId, animName, value: true);
		}
	}

	private void SetAnimBool(int entityId, string animName, bool value)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity != null && aliveEntity.entity != null && aliveEntity.entity is AliveEntity aliveEntity2)
		{
			aliveEntity2.SetAnimatorBool(AnimParamHash.ToHash(animName), value);
		}
	}

	private void AddAnimStateListener()
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_EntityId);
		if (aliveEntity != null && aliveEntity.entity != null)
		{
			aliveEntity.entity.handler.animatorStateChangeHandler.Add(OnStateChange);
		}
	}

	private void RemoveAnimStateListener()
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_EntityId);
		if (aliveEntity != null && aliveEntity.entity != null)
		{
			aliveEntity.entity.handler.animatorStateChangeHandler.Remove(OnStateChange);
		}
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer == 0 && type == StateNotifyType.Enter && name == "Idle")
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}
}
