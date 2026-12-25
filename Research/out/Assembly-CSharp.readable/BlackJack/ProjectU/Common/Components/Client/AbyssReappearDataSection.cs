using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbyssReappearDataSection : AbyssReappearDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		AbyssReappearDataSectionNtf abyssReappearDataSectionNtf = p1 as AbyssReappearDataSectionNtf;
		_0024PCb((ushort)abyssReappearDataSectionNtf.Version, (ushort)abyssReappearDataSectionNtf.Version);
		foreach (ProAbyssReappearLevelInfo levelInfo in abyssReappearDataSectionNtf.LevelInfos)
		{
			AbyssReappearLevelInfo abyssReappearLevelInfo = PBTransformer._0024Ewb(levelInfo);
			m_recordLevelInfoDict.Add(abyssReappearLevelInfo.LevelId, abyssReappearLevelInfo);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_recordLevelInfoDict.Clear();
	}
}
