using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Service.BigWorld.AnimatorService;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.NetWork.Component;

public class AnimatorSyncNetwork : BaseNetwork
{
	private Animator m_animator;

	private AnimatorSnapShot m_shot;

	private AnimatorService m_Sender => ServiceProxy.Instance.Get<AnimatorService>();

	private AnimatorServiceStore m_Store => StoreManager.GetStore<AnimatorServiceStore>();

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		m_animator = entity.model.Get<Animator>();
		TryInitAnimatorShot();
	}

	private void TryInitAnimatorShot()
	{
		if (!(m_animator == null) && m_animator.layerCount > 0 && (m_shot == null || m_shot.stateInfo == null || m_shot.stateInfo.Length != m_animator.layerCount || m_shot.paramInfo == null || m_shot.paramInfo.Length != m_animator.parameterCount))
		{
			m_shot = new AnimatorSnapShot
			{
				stateInfo = new AnimStateSyncInfo[m_animator.layerCount],
				paramInfo = new AnimParamInfo[m_animator.parameterCount],
				speed = 1f
			};
			for (int i = 0; i < m_animator.layerCount; i++)
			{
				m_shot.stateInfo[i] = new AnimStateSyncInfo
				{
					layerIndex = i
				};
			}
			for (int j = 0; j < m_animator.parameterCount; j++)
			{
				AnimatorControllerParameter animatorControllerParameter = m_animator.parameters[j];
				m_shot.paramInfo[j] = new AnimParamInfo
				{
					paramHash = animatorControllerParameter.nameHash,
					paramName = animatorControllerParameter.name,
					paramType = (int)animatorControllerParameter.type
				};
				m_shot.paramInfo[j].PopulateParam(animatorControllerParameter, m_animator);
			}
			m_Store.GetAnimatorShot(m_entity.data.UUID);
		}
	}

	public override void Dispose()
	{
		m_animator = null;
		m_shot = null;
		base.Dispose();
	}

	public override void ChangePlayerNetworkState()
	{
		base.ChangePlayerNetworkState();
	}

	public void CheckAnimChanged()
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode || m_entity == null || m_animator == null || !m_entity.data.isMainControl)
		{
			return;
		}
		TryInitAnimatorShot();
		if (m_shot?.stateInfo == null || m_shot.stateInfo.Length == 0)
		{
			return;
		}
		for (int i = 0; i < m_animator.layerCount; i++)
		{
			UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(i);
			AnimStateSyncInfo animStateSyncInfo = m_shot.stateInfo[i];
			animStateSyncInfo.PopulateParam(currentAnimatorStateInfo, m_animator);
			if (animStateSyncInfo.dirty)
			{
				m_Sender.AddAnimatorSyncData(m_entity.data.UUID, animStateSyncInfo);
				animStateSyncInfo.dirty = false;
			}
		}
		if (!Mathf.Approximately(m_animator.speed, m_shot.speed))
		{
			m_shot.speed = m_animator.speed;
			m_Sender.AddAnimatorSyncData(m_entity.data.UUID, m_shot.speed);
		}
		for (int j = 0; j < m_animator.parameterCount; j++)
		{
			AnimatorControllerParameter param = m_animator.parameters[j];
			AnimParamInfo animParamInfo = m_shot.paramInfo[j];
			animParamInfo.PopulateParam(param, m_animator);
			if (animParamInfo.dirty)
			{
				m_Sender.AddParamSyncData(m_entity.data.UUID, animParamInfo);
				animParamInfo.dirty = false;
			}
		}
	}

	public void OnAnimClipSync(AnimatorInfo animatorInfo)
	{
		if (m_entity == null || m_animator == null || m_entity.data.isMainControl)
		{
			return;
		}
		foreach (Protocal.Cs.AnimatorStateInfo stateInfo in animatorInfo.stateInfoes)
		{
			m_animator.CrossFade(stateInfo.stateHash, 0.2f, stateInfo.layerIndex, stateInfo.normalizedTime);
		}
	}

	public void OnAnimParamSync(FsmParamChange paramChange)
	{
		if (m_entity != null && !(m_animator == null) && !m_entity.data.isMainControl)
		{
			switch ((AnimatorControllerParameterType)paramChange.paramType)
			{
			default:
				_ = 9;
				break;
			case AnimatorControllerParameterType.Bool:
				m_animator.SetBool(paramChange.paramName, paramChange.boolValue);
				break;
			case AnimatorControllerParameterType.Int:
				m_animator.SetInteger(paramChange.paramName, paramChange.intValue);
				break;
			case AnimatorControllerParameterType.Float:
				m_animator.SetFloat(paramChange.paramName, paramChange.floatValue);
				break;
			case (AnimatorControllerParameterType)2:
				break;
			}
		}
	}
}
