using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.Montage;

namespace Lens.Gameplay.Modules.BigWorld;

public class MontageSystem : ISystem, IClass, IUpdate, ITransmit
{
	private MontagePlayer m_MontagePlayer;

	private EntityHandle m_Entity;

	private float m_PauseSpeed = 1f;

	public string className { get; set; } = "MontageSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_Entity = entity;
		if (entity.GetEntity<AliveEntity>().transform.GetRawTransform().TryGetComponent<MontagePlayer>(out m_MontagePlayer))
		{
			m_MontagePlayer.CanAutoUpdate = false;
			m_MontagePlayer.Init();
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (!m_MontagePlayer)
		{
			return;
		}
		if (type == ETransmitType.PlayMontage && args is PlayMontageTransmitArgs playMontageTransmitArgs)
		{
			if ((bool)m_MontagePlayer)
			{
				m_MontagePlayer.Play(playMontageTransmitArgs.animName, playMontageTransmitArgs.stopAll);
			}
			return;
		}
		switch (type)
		{
		case ETransmitType.Pause:
			if ((bool)m_MontagePlayer)
			{
				m_PauseSpeed = m_MontagePlayer.Speed;
				m_MontagePlayer.SetSpeed(0f);
				m_MontagePlayer.Tick(0f);
			}
			break;
		case ETransmitType.Resume:
			if ((bool)m_MontagePlayer)
			{
				m_MontagePlayer.SetSpeed(m_PauseSpeed);
			}
			break;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if ((bool)m_MontagePlayer)
		{
			m_MontagePlayer.SetSpeed(m_Entity.GetEntity<AliveEntity>().timeScale);
			m_MontagePlayer.Tick(deltaTime * m_Entity.GetEntity<AliveEntity>().timeScale);
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		if ((bool)m_MontagePlayer)
		{
			m_MontagePlayer.Reset();
			m_MontagePlayer = null;
		}
		m_Entity = null;
	}
}
