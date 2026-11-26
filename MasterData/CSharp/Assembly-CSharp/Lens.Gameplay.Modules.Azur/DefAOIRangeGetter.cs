using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class DefAOIRangeGetter : AOIRangeGetter
{
	public DefAOIRangeGetter()
	{
	}

	public DefAOIRangeGetter(DefAOIRangeGetter rangeGetter)
	{
		m_Data = new AOIQualityData(rangeGetter.GetQualityData());
	}

	public void SetVisibleRange(int range)
	{
		m_Data.visibleRange = GetCurMaxRange(range);
	}

	public void SetVisibleHeight(int height)
	{
		m_Data.invisibleHeight = GetCurMaxHeight(height);
	}

	private int GetCurMaxRange(int range)
	{
		int num = range;
		foreach (KeyValuePair<EAOICheckType, SingleQualityData> item in m_Data.qualityDataDict)
		{
			if (item.Value.range > num)
			{
				num = item.Value.range;
			}
		}
		return num;
	}

	private int GetCurMaxHeight(int height)
	{
		int num = height;
		foreach (KeyValuePair<EAOICheckType, SingleQualityData> item in m_Data.qualityDataDict)
		{
			if (item.Value.height > num)
			{
				num = item.Value.height;
			}
		}
		return num;
	}

	public void SetSpecialRange(int range)
	{
		m_Data.enemyVisibleRange = range;
	}

	public void SetSingleQualityData(EAOICheckType checkType, SingleQualityData qualityData)
	{
		m_Data.SetSingleQualityData(checkType, in qualityData);
		m_Data.visibleRange = GetCurMaxRange(0);
		m_Data.invisibleHeight = GetCurMaxHeight(0);
	}

	public void SetLODLvData(int kiboMonsterMaxLODLv, int worldItemMaxLODLv, int humanoidNPCMaxLODLv)
	{
		m_Data.SetLODLvData(kiboMonsterMaxLODLv, worldItemMaxLODLv, humanoidNPCMaxLODLv);
	}
}
