using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbyssReappearDataSection : AbyssReappearDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		AbyssReappearDataSectionNtf abyssReappearDataSectionNtf = _1 as AbyssReappearDataSectionNtf;
		_0024Kcb((ushort)abyssReappearDataSectionNtf.Version, (ushort)abyssReappearDataSectionNtf.Version);
		foreach (ProAbyssReappearLevelInfo levelInfo in abyssReappearDataSectionNtf.LevelInfos)
		{
			AbyssReappearLevelInfo abyssReappearLevelInfo = PBTransformer._0024xvb(levelInfo);
			m_recordLevelInfoDict.Add(abyssReappearLevelInfo.LevelId, abyssReappearLevelInfo);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_recordLevelInfoDict.Clear();
	}
}
