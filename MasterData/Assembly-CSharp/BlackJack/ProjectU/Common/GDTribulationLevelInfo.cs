using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024JgA;

	[CompilerGenerated]
	private bool _0024kgA;

	[CompilerGenerated]
	private readonly Dictionary<int, bool> _0024KgA;

	[CompilerGenerated]
	private readonly List<GDTribulationBattleRecordInfo> _0024lgA;

	public int LevelID
	{
		[CompilerGenerated]
		get
		{
			return _0024JgA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024kgA;
		}
		[CompilerGenerated]
		set
		{
			_0024kgA = value;
		}
	}

	public Dictionary<int, bool> LimitTreasureInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024KgA;
		}
	}

	public List<GDTribulationBattleRecordInfo> BattleRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024lgA;
		}
	}

	public GDTribulationLevelInfo(int _1)
	{
		_0024JgA = _1;
		FirstPass = false;
		_0024KgA = new Dictionary<int, bool>();
		_0024lgA = new List<GDTribulationBattleRecordInfo>();
	}

	public int _0024zib()
	{
		int num = 0;
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			num += battleRecordInfo.Score;
		}
		return num;
	}

	public void _0024Zib(HashSet<int> _1)
	{
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			foreach (CharSimpleInfo charInfo in battleRecordInfo.CharInfos)
			{
				_1.Add(charInfo.CharId);
			}
		}
	}

	public int _0024aIb()
	{
		int num = 0;
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			num += battleRecordInfo.TurnCount;
		}
		return num;
	}

	public bool _0024AIb(int _1)
	{
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			if (battleRecordInfo.Difficulty == _1)
			{
				return true;
			}
		}
		return false;
	}
}
