using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SecretsDailyCopyDataSectionBase : DataSection
{
	public int m_dailySweepTimes;

	public Dictionary<SecretsCopyType, SecretsDailyCopyInfo> m_dailyCopyInfos = new Dictionary<SecretsCopyType, SecretsDailyCopyInfo>(EqualityComparer.m_secretsCopyTypeComparer);

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_SecretsDailyCopy;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_dailyCopyInfos.Clear();
	}
}
