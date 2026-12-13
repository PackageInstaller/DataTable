using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BuddhaDataSectionBase : DataSection
{
	public Dictionary<int, BuddhaUnitInfo> m_buddhaId2Infos = new Dictionary<int, BuddhaUnitInfo>();

	public List<BuddhaHighestInfo> m_buddhaHighestInfos = new List<BuddhaHighestInfo>();

	[CompilerGenerated]
	private bool _0024mqb;

	public bool m_isHighestInfosInit
	{
		[CompilerGenerated]
		get
		{
			return _0024mqb;
		}
		[CompilerGenerated]
		set
		{
			_0024mqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Buddha;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}
