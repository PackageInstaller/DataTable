using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024BGA;

	[CompilerGenerated]
	private bool _0024cGA;

	[CompilerGenerated]
	private readonly Dictionary<int, bool> _0024CGA;

	[CompilerGenerated]
	private readonly List<GDTribulationBattleRecordInfo> _0024dGA;

	public int LevelID
	{
		[CompilerGenerated]
		get
		{
			return _0024BGA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024cGA;
		}
		[CompilerGenerated]
		set
		{
			_0024cGA = value;
		}
	}

	public Dictionary<int, bool> LimitTreasureInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024CGA;
		}
	}

	public List<GDTribulationBattleRecordInfo> BattleRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024dGA;
		}
	}

	public GDTribulationLevelInfo(int p1)
	{
		_0024BGA = p1;
		FirstPass = false;
		_0024CGA = new Dictionary<int, bool>();
		_0024dGA = new List<GDTribulationBattleRecordInfo>();
	}

	public int _0024fjb()
	{
		int num = 0;
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			num += battleRecordInfo.Score;
		}
		return num;
	}

	public void _0024Fjb(HashSet<int> p1)
	{
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			foreach (CharSimpleInfo charInfo in battleRecordInfo.CharInfos)
			{
				p1.Add(charInfo.CharId);
			}
		}
	}

	public int _0024gjb()
	{
		int num = 0;
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			num += battleRecordInfo.TurnCount;
		}
		return num;
	}

	public bool _0024Gjb(int p1)
	{
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in BattleRecordInfos)
		{
			if (battleRecordInfo.Difficulty == p1)
			{
				return true;
			}
		}
		return false;
	}
}
