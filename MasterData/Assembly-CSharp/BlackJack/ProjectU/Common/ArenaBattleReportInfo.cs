using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private bool _0024oY;

	[CompilerGenerated]
	private bool _0024OY;

	[CompilerGenerated]
	private ArenaBattleReportStatus _0024pY;

	[CompilerGenerated]
	private ArenaOpponentDifficulty _0024PY;

	[CompilerGenerated]
	private int _0024qY;

	[CompilerGenerated]
	private ArenaReportPlayerSimpleInfo _0024QY;

	[CompilerGenerated]
	private ArenaReportPlayerSimpleInfo _0024rY;

	public bool IsFought
	{
		[CompilerGenerated]
		get
		{
			return _0024oY;
		}
		[CompilerGenerated]
		set
		{
			_0024oY = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024OY;
		}
		[CompilerGenerated]
		set
		{
			_0024OY = value;
		}
	}

	public ArenaBattleReportStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024pY;
		}
		[CompilerGenerated]
		set
		{
			_0024pY = value;
		}
	}

	public ArenaOpponentDifficulty Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024PY;
		}
		[CompilerGenerated]
		set
		{
			_0024PY = value;
		}
	}

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024qY;
		}
		[CompilerGenerated]
		set
		{
			_0024qY = value;
		}
	}

	public ArenaReportPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QY;
		}
		[CompilerGenerated]
		set
		{
			_0024QY = value;
		}
	}

	public ArenaReportPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rY;
		}
		[CompilerGenerated]
		set
		{
			_0024rY = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.ArenaBattle;

	public ArenaBattleReportInfo()
	{
		IsFought = true;
		IsAutoBattle = false;
		Difficulty = ArenaOpponentDifficulty.Low;
	}

	public ArenaBattleReportInfo(ArenaBattleReportInfo _1)
	{
		InstanceId = _1.InstanceId;
		IsFought = _1.IsFought;
		IsAutoBattle = _1.IsAutoBattle;
		Status = _1.Status;
		Difficulty = _1.Difficulty;
		AttackerInfo = _1.AttackerInfo;
		DefenderInfo = _1.DefenderInfo;
		CreateTime = _1.CreateTime;
		ArenaBattleId = _1.ArenaBattleId;
		BattleReportVersion = _1.BattleReportVersion;
	}

	public ArenaBattleReportInfo _0024BDb()
	{
		ArenaBattleReportInfo arenaBattleReportInfo = new ArenaBattleReportInfo();
		arenaBattleReportInfo.InstanceId = InstanceId;
		arenaBattleReportInfo.IsFought = IsFought;
		arenaBattleReportInfo.IsAutoBattle = IsAutoBattle;
		arenaBattleReportInfo.Status = Status;
		arenaBattleReportInfo.Difficulty = Difficulty;
		arenaBattleReportInfo.CreateTime = CreateTime;
		arenaBattleReportInfo.ArenaBattleId = ArenaBattleId;
		arenaBattleReportInfo.AttackerInfo = new ArenaReportPlayerSimpleInfo();
		arenaBattleReportInfo.AttackerInfo.UserId = AttackerInfo.UserId;
		arenaBattleReportInfo.AttackerInfo.Level = AttackerInfo.Level;
		arenaBattleReportInfo.AttackerInfo.Name = AttackerInfo.Name;
		arenaBattleReportInfo.AttackerInfo.HeadIcon = AttackerInfo.HeadIcon;
		arenaBattleReportInfo.AttackerInfo.BattleShowIcon = AttackerInfo.BattleShowIcon;
		arenaBattleReportInfo.AttackerInfo.GotArenaPoints = AttackerInfo.GotArenaPoints;
		arenaBattleReportInfo.AttackerInfo.EquipTitle = AttackerInfo.EquipTitle;
		arenaBattleReportInfo.DefenderInfo = new ArenaReportPlayerSimpleInfo();
		arenaBattleReportInfo.DefenderInfo.UserId = DefenderInfo.UserId;
		arenaBattleReportInfo.DefenderInfo.Level = DefenderInfo.Level;
		arenaBattleReportInfo.DefenderInfo.Name = DefenderInfo.Name;
		arenaBattleReportInfo.DefenderInfo.HeadIcon = DefenderInfo.HeadIcon;
		arenaBattleReportInfo.DefenderInfo.BattleShowIcon = DefenderInfo.BattleShowIcon;
		arenaBattleReportInfo.DefenderInfo.GotArenaPoints = DefenderInfo.GotArenaPoints;
		arenaBattleReportInfo.DefenderInfo.EquipTitle = DefenderInfo.EquipTitle;
		arenaBattleReportInfo.BattleReportVersion = BattleReportVersion;
		return arenaBattleReportInfo;
	}

	public override string _0024ACd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}
}
