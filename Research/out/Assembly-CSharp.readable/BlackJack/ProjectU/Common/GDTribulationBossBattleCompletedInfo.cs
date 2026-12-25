using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBossBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024mGA;

	[CompilerGenerated]
	private string _0024MGA;

	[CompilerGenerated]
	private Dictionary<int, List<GDTribulationBattleRecordInfo>> _0024nGA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024mGA;
		}
		[CompilerGenerated]
		set
		{
			_0024mGA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024MGA;
		}
		[CompilerGenerated]
		set
		{
			_0024MGA = value;
		}
	}

	public Dictionary<int, List<GDTribulationBattleRecordInfo>> LevelRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024nGA;
		}
		[CompilerGenerated]
		set
		{
			_0024nGA = value;
		}
	}

	public GDTribulationBossBattleCompletedInfo()
	{
		LevelRecordInfos = new Dictionary<int, List<GDTribulationBattleRecordInfo>>();
	}
}
