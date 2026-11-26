using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class AIUpdateSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_playerEntity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AIUpdateSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	void IClass.OnReset()
	{
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("AIUpdateSystem::OnUpdate"))
		{
			if (m_playerEntity.GetEntity<AliveEntity>().ai != null && m_playerEntity.GetEntity<AliveEntity>().ai.isRunning)
			{
				m_playerEntity.GetEntity<AliveEntity>().ai.UpdateBehaviour(m_playerEntity.entity.timeScale * deltaTime);
			}
		}
	}

	void IUpdate.OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}
}
