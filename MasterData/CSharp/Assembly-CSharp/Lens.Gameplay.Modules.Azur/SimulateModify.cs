using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class SimulateModify : IClass
{
	private EntityHandle m_EntityHandle;

	private bool m_Connect;

	private ProviderNavigator m_ProviderNavigator;

	private bool m_LastNavigatorMatched;

	private AliveEntity m_AliveEntityGet => m_EntityHandle.GetEntity<AliveEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Disconnect();
		m_EntityHandle = null;
	}

	public void Init(EntityHandle entity)
	{
		m_EntityHandle = entity;
	}

	public void Connect()
	{
		if (!m_Connect)
		{
			m_Connect = true;
			m_ProviderNavigator = new ProviderNavigator();
			AliveEntity aliveEntityGet = m_AliveEntityGet;
			aliveEntityGet.data.characterControlProperty.navigator = m_ProviderNavigator;
			m_ProviderNavigator.StateCheckHandler = StateCheck;
			aliveEntityGet.SetMovementControlType(EMovementDirectionType.NavAgent);
			m_LastNavigatorMatched = aliveEntityGet.data.characterControlProperty.navigator == m_ProviderNavigator;
		}
	}

	public void Disconnect()
	{
		if (m_Connect)
		{
			m_Connect = false;
			AliveEntity aliveEntityGet = m_AliveEntityGet;
			if (aliveEntityGet.data.characterControlProperty.navigator == m_ProviderNavigator)
			{
				aliveEntityGet.data.characterControlProperty.navigator = null;
				aliveEntityGet.SetMovementControlType(EMovementDirectionType.Rocker);
			}
			m_ProviderNavigator = null;
			m_LastNavigatorMatched = false;
		}
	}

	public void ApplySimulateDir(Vector3 dir)
	{
		if (m_Connect)
		{
			bool flag = m_AliveEntityGet?.data?.characterControlProperty?.navigator == m_ProviderNavigator;
			if (flag != m_LastNavigatorMatched)
			{
				m_LastNavigatorMatched = flag;
			}
			m_ProviderNavigator.Displacement = dir;
			m_ProviderNavigator.Running = true;
		}
	}

	private bool StateCheck(EntityHandle entity)
	{
		return true;
	}
}
