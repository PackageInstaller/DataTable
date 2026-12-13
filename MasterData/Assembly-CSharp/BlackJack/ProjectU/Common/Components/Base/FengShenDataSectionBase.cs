using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class FengShenDataSectionBase : DataSection
{
	[CompilerGenerated]
	private FengShenRoundInfo _0024Qqb;

	public Dictionary<int, int> m_chiefFinishedRound = new Dictionary<int, int>();

	public FengShenRoundInfo RoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Qqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Qqb = value;
		}
	}

	public override void ClearInitedData()
	{
		RoundInfo = null;
		m_chiefFinishedRound.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_FengShen;
	}

	public void _0024OQc()
	{
		RoundInfo = null;
		m_chiefFinishedRound.Clear();
		_0024scd();
	}
}
