using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBossBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024ugA;

	[CompilerGenerated]
	private string _0024UgA;

	[CompilerGenerated]
	private Dictionary<int, List<GDTribulationBattleRecordInfo>> _0024vgA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024ugA;
		}
		[CompilerGenerated]
		set
		{
			_0024ugA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024UgA;
		}
		[CompilerGenerated]
		set
		{
			_0024UgA = value;
		}
	}

	public Dictionary<int, List<GDTribulationBattleRecordInfo>> LevelRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024vgA;
		}
		[CompilerGenerated]
		set
		{
			_0024vgA = value;
		}
	}

	public GDTribulationBossBattleCompletedInfo()
	{
		LevelRecordInfos = new Dictionary<int, List<GDTribulationBattleRecordInfo>>();
	}
}
