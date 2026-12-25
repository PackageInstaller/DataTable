using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class FengShenDataSectionBase : DataSection
{
	[CompilerGenerated]
	private FengShenRoundInfo _0024JTb;

	public Dictionary<int, int> m_chiefFinishedRound = new Dictionary<int, int>();

	public FengShenRoundInfo RoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024JTb;
		}
		[CompilerGenerated]
		set
		{
			_0024JTb = value;
		}
	}

	public override void ClearInitedData()
	{
		RoundInfo = null;
		m_chiefFinishedRound.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_FengShen;
	}

	public void _0024Ewc()
	{
		RoundInfo = null;
		m_chiefFinishedRound.Clear();
		_0024wHd();
	}
}
