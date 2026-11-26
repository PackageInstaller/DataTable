using Gameplay.World.DensityLevelMarker.Runtime;

namespace Lens.Gameplay.Modules.Azur;

public abstract class AOIRangeGetter : IAOIRangeGetter
{
	protected AOIQualityData m_Data;

	public void RefreshParam()
	{
		AzurWorld.AOI.CondMgr.ApplyParam(m_Data);
	}

	public AOIQualityData GetQualityData()
	{
		return m_Data;
	}

	public void SetVisibleParam(AOIQualityData data)
	{
		m_Data = new AOIQualityData(data);
	}

	public int GetAOIVisibleRange()
	{
		return m_Data.visibleRange;
	}

	public int GetEnemyVisibleRange()
	{
		return m_Data.enemyVisibleRange;
	}

	public int GetEnemyInvisibleDist()
	{
		return m_Data.invisibleTime;
	}

	public DensityLevelMarkerData.EDensitySettingLevel GetNpcLevel()
	{
		return m_Data.npcLevel;
	}

	public override string ToString()
	{
		return base.ToString() + m_Data.ToString();
	}
}
