using UnityEngine;

namespace Azur.Gameplay.World;

public class WorldUnitGroupPlayableUnitInfo : WorldUnitGroupUnitInfoBase
{
	private int m_PlayableUnitId;

	public void SetPlayableUnitId(int playableUnitId)
	{
		m_PlayableUnitId = playableUnitId;
	}

	public override void InformWhenMasterInstanceAllCreated()
	{
	}

	public override void InformWhenMasterEntityDestroyed()
	{
	}

	public override bool TryGetUnitTransform(out Transform transform)
	{
		transform = null;
		return false;
	}

	public override bool HasCreateUnit()
	{
		return m_PlayableUnitId > 0;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_PlayableUnitId = 0;
	}
}
