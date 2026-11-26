using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct CatchCacheData
{
	public int m_catchItemId;

	public uint m_catchKey;

	public Quaternion m_catchRotation;

	public Vector3 m_catchPosition;

	public Vector3 m_catchDirection;

	public EntityHandle m_catcher;
}
