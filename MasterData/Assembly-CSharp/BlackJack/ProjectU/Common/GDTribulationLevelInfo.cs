using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024GgA;

	[CompilerGenerated]
	private bool _0024hgA;

	[CompilerGenerated]
	private readonly Dictionary<int, bool> _0024HgA;

	[CompilerGenerated]
	private readonly List<GDTribulationBattleRecordInfo> _0024igA;

	public int LevelID
	{
		[CompilerGenerated]
		get
		{
			return _0024GgA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024hgA;
		}
		[CompilerGenerated]
		set
		{
			_0024hgA = value;
		}
	}

	public Dictionary<int, bool> LimitTreasureInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024HgA;
		}
	}

	public List<GDTribulationBattleRecordInfo> BattleRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024igA;
		}
	}

	public GDTribulationLevelInfo(int _1)
	{
		_0024GgA = _1;
		FirstPass = false;
		_0024HgA = new Dictionary<int, bool>();
		_0024igA = new List<GDTribulationBattleRecordInfo>();
	}

	public int _0024Wib()
	{
		int num = 0;
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			num += battleRecordInfo.Score;
		}
		return num;
	}

	public void _0024xib(HashSet<int> _1)
	{
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			foreach (CharSimpleInfo charInfo in battleRecordInfo.CharInfos)
			{
				_1.Add(charInfo.CharId);
			}
		}
	}

	public int _0024Xib()
	{
		int num = 0;
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			num += battleRecordInfo.TurnCount;
		}
		return num;
	}

	public bool _0024yib(int _1)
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
