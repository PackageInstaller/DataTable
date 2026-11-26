using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemDataAggregate : MonoBehaviour
{
	private ulong m_WorldUnitId;

	public ulong WorldUnitId => m_WorldUnitId;

	public void SetWorldUnitId(ulong worldUnitId)
	{
		m_WorldUnitId = worldUnitId;
	}
}
