using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Gameplay.World.DensityLevelMarker.Runtime;

namespace Lens.Gameplay.Modules.Azur;

public class AllMapVisibleAOIRangeGetter : AOIRangeGetter
{
	private ParamReader m_ParamReader = new ParamReader();

	public void InitAllMapVisibleParam()
	{
		string text = TDGameTable.QueryString(ConstType.DUNGEON_ACTIVE_AOI_PARAM);
		m_ParamReader.SetStr(text);
		m_Data.visibleRange = m_ParamReader.ReadInt();
		m_Data.enemyVisibleRange = m_ParamReader.ReadInt();
		m_Data.invisibleTime = m_ParamReader.ReadInt();
		m_Data.invisibleHeight = m_ParamReader.ReadInt();
		m_Data.npcLevel = (DensityLevelMarkerData.EDensitySettingLevel)m_ParamReader.ReadInt();
		m_Data.ignoreCondCheck = true;
		m_Data.InitDefQualityDict();
	}
}
