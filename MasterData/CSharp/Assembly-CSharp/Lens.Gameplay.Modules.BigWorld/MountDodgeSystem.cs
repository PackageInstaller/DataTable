using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountDodgeSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_entity;

	private float m_dismountGlobalTime = -1f;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "PetDodgeSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	void IClass.OnReset()
	{
		m_dismountGlobalTime = -1f;
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) && m_entity.GetEntity<MountEntity>().data.dodgeCoolDown.InCD())
		{
			m_entity.GetEntity<MountEntity>().data.dodgeCoolDown.RefreshCoolTime(deltaTime);
		}
	}

	public void OnLateUpdate()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.LeaveRide:
			m_dismountGlobalTime = TimeManager.globalTime;
			break;
		case ETransmitType.EnterRide:
		{
			if (!(m_dismountGlobalTime >= 0f))
			{
				break;
			}
			MountEntity entity = m_entity.GetEntity<MountEntity>();
			if (entity?.data != null)
			{
				CoolDown dodgeCoolDown = entity.data.dodgeCoolDown;
				if (dodgeCoolDown.InCD())
				{
					float num = TimeManager.globalTime - m_dismountGlobalTime;
					if (num > 0f)
					{
						dodgeCoolDown.RefreshCoolTime(num);
					}
				}
			}
			m_dismountGlobalTime = -1f;
			break;
		}
		}
	}
}
