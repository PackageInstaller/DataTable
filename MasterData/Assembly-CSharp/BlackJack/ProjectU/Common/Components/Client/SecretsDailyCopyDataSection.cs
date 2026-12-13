using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SecretsDailyCopyDataSection : SecretsDailyCopyDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		SecretsDailyCopyDataSectionNtf secretsDailyCopyDataSectionNtf = _1 as SecretsDailyCopyDataSectionNtf;
		_0024Kcb((ushort)secretsDailyCopyDataSectionNtf.Version, (ushort)secretsDailyCopyDataSectionNtf.Version);
		ClearInitedData();
		m_dailySweepTimes = secretsDailyCopyDataSectionNtf.DailySweepTimes;
		foreach (ProSecretsDailyCopyInfo copyInfo in secretsDailyCopyDataSectionNtf.CopyInfos)
		{
			m_dailyCopyInfos.Add((SecretsCopyType)copyInfo.CopyType, PBTransformer._0024nDB(copyInfo));
		}
	}
}
