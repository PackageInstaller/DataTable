using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBossBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024rgA;

	[CompilerGenerated]
	private string _0024RgA;

	[CompilerGenerated]
	private Dictionary<int, List<GDTribulationBattleRecordInfo>> _0024sgA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024rgA;
		}
		[CompilerGenerated]
		set
		{
			_0024rgA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024RgA;
		}
		[CompilerGenerated]
		set
		{
			_0024RgA = value;
		}
	}

	public Dictionary<int, List<GDTribulationBattleRecordInfo>> LevelRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024sgA;
		}
		[CompilerGenerated]
		set
		{
			_0024sgA = value;
		}
	}

	public GDTribulationBossBattleCompletedInfo()
	{
		LevelRecordInfos = new Dictionary<int, List<GDTribulationBattleRecordInfo>>();
	}
}
