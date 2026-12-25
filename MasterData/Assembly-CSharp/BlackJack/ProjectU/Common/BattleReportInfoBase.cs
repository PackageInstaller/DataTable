using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportInfoBase
{
	[CompilerGenerated]
	private ulong _0024JZ;

	[CompilerGenerated]
	private long _0024kZ;

	[CompilerGenerated]
	private int _0024KZ;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024JZ;
		}
		[CompilerGenerated]
		set
		{
			_0024JZ = value;
		}
	}

	public long CreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kZ;
		}
		[CompilerGenerated]
		set
		{
			_0024kZ = value;
		}
	}

	public int BattleReportVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024KZ;
		}
		[CompilerGenerated]
		set
		{
			_0024KZ = value;
		}
	}

	public virtual BattleRecordType BattleRecordType => BattleRecordType.None;

	public virtual string _0024Eid(string p1)
	{
		return null;
	}
}
