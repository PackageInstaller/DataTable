using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private bool _0024Hz;

	[CompilerGenerated]
	private bool _0024iz;

	[CompilerGenerated]
	private ArenaBattleReportStatus _0024Iz;

	[CompilerGenerated]
	private ArenaOpponentDifficulty _0024jz;

	[CompilerGenerated]
	private int _0024Jz;

	[CompilerGenerated]
	private ArenaReportPlayerSimpleInfo _0024kz;

	[CompilerGenerated]
	private ArenaReportPlayerSimpleInfo _0024Kz;

	public bool IsFought
	{
		[CompilerGenerated]
		get
		{
			return _0024Hz;
		}
		[CompilerGenerated]
		set
		{
			_0024Hz = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024iz;
		}
		[CompilerGenerated]
		set
		{
			_0024iz = value;
		}
	}

	public ArenaBattleReportStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024Iz;
		}
		[CompilerGenerated]
		set
		{
			_0024Iz = value;
		}
	}

	public ArenaOpponentDifficulty Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024jz;
		}
		[CompilerGenerated]
		set
		{
			_0024jz = value;
		}
	}

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024Jz;
		}
		[CompilerGenerated]
		set
		{
			_0024Jz = value;
		}
	}

	public ArenaReportPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024kz;
		}
		[CompilerGenerated]
		set
		{
			_0024kz = value;
		}
	}

	public ArenaReportPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Kz;
		}
		[CompilerGenerated]
		set
		{
			_0024Kz = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.ArenaBattle;

	public ArenaBattleReportInfo()
	{
		IsFought = true;
		IsAutoBattle = false;
		Difficulty = ArenaOpponentDifficulty.Low;
	}

	public ArenaBattleReportInfo(ArenaBattleReportInfo p1)
	{
		InstanceId = p1.InstanceId;
		IsFought = p1.IsFought;
		IsAutoBattle = p1.IsAutoBattle;
		Status = p1.Status;
		Difficulty = p1.Difficulty;
		AttackerInfo = p1.AttackerInfo;
		DefenderInfo = p1.DefenderInfo;
		CreateTime = p1.CreateTime;
		ArenaBattleId = p1.ArenaBattleId;
		BattleReportVersion = p1.BattleReportVersion;
	}

	public ArenaBattleReportInfo _0024Ieb()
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

	public override string _0024Eid(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}
}
