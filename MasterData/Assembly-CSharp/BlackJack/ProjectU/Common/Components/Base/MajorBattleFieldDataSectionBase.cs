using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class MajorBattleFieldDataSectionBase : DataSection
{
	[CompilerGenerated]
	private Dictionary<int, MajorBattleFieldEntryInfo> _0024nTb = new Dictionary<int, MajorBattleFieldEntryInfo>();

	internal Dictionary<int, MajorBattleFieldEntryInfo> Entries
	{
		[CompilerGenerated]
		get
		{
			return _0024nTb;
		}
		[CompilerGenerated]
		set
		{
			_0024nTb = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_MajorBattleField;
	}

	public override void ClearInitedData()
	{
		Entries = new Dictionary<int, MajorBattleFieldEntryInfo>();
	}
}
