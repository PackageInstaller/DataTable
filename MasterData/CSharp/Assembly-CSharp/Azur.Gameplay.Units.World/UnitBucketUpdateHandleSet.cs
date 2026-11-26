namespace Azur.Gameplay.Units.World;

internal struct UnitBucketUpdateHandleSet
{
	private UpdateHandle m_PreUpdateHandle;

	private UpdateHandle m_UpdateHandle;

	private UpdateHandle m_LateUpdateHandle;

	private UpdateHandle m_WorldUpdateHandle;

	internal bool hasAnyValidHandle
	{
		get
		{
			if (!m_PreUpdateHandle.isValid && !m_UpdateHandle.isValid && !m_LateUpdateHandle.isValid)
			{
				return m_WorldUpdateHandle.isValid;
			}
			return true;
		}
	}

	internal bool TrySet(EUnitUpdateType updateType, in UpdateHandle handle)
	{
		if (!handle.isValid)
		{
			return false;
		}
		switch (updateType)
		{
		case EUnitUpdateType.UnitPreUpdate:
		case EUnitUpdateType.UnitComponentPreUpdate:
			if (m_PreUpdateHandle.isValid)
			{
				return false;
			}
			m_PreUpdateHandle = handle;
			return true;
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitComponentUpdate:
			if (m_UpdateHandle.isValid)
			{
				return false;
			}
			m_UpdateHandle = handle;
			return true;
		case EUnitUpdateType.UnitLateUpdate:
		case EUnitUpdateType.UnitComponentLateUpdate:
			if (m_LateUpdateHandle.isValid)
			{
				return false;
			}
			m_LateUpdateHandle = handle;
			return true;
		case EUnitUpdateType.UnitWorldUpdate:
		case EUnitUpdateType.UnitComponentWorldUpdate:
			if (m_WorldUpdateHandle.isValid)
			{
				return false;
			}
			m_WorldUpdateHandle = handle;
			return true;
		default:
			return false;
		}
	}

	internal UpdateHandle Take(EUnitUpdateType updateType)
	{
		switch (updateType)
		{
		case EUnitUpdateType.UnitPreUpdate:
		case EUnitUpdateType.UnitComponentPreUpdate:
		{
			UpdateHandle preUpdateHandle = m_PreUpdateHandle;
			m_PreUpdateHandle = default;
			return preUpdateHandle;
		}
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitComponentUpdate:
		{
			UpdateHandle updateHandle = m_UpdateHandle;
			m_UpdateHandle = default;
			return updateHandle;
		}
		case EUnitUpdateType.UnitLateUpdate:
		case EUnitUpdateType.UnitComponentLateUpdate:
		{
			UpdateHandle lateUpdateHandle = m_LateUpdateHandle;
			m_LateUpdateHandle = default;
			return lateUpdateHandle;
		}
		case EUnitUpdateType.UnitWorldUpdate:
		case EUnitUpdateType.UnitComponentWorldUpdate:
		{
			UpdateHandle worldUpdateHandle = m_WorldUpdateHandle;
			m_WorldUpdateHandle = default;
			return worldUpdateHandle;
		}
		default:
			return default;
		}
	}
}
