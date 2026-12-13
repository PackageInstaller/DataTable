using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportInfoBase
{
	[CompilerGenerated]
	private ulong _0024Rz;

	[CompilerGenerated]
	private long _0024sz;

	[CompilerGenerated]
	private int _0024Sz;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024Rz;
		}
		[CompilerGenerated]
		set
		{
			_0024Rz = value;
		}
	}

	public long CreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024sz;
		}
		[CompilerGenerated]
		set
		{
			_0024sz = value;
		}
	}

	public int BattleReportVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024Sz;
		}
		[CompilerGenerated]
		set
		{
			_0024Sz = value;
		}
	}

	public virtual BattleRecordType BattleRecordType => BattleRecordType.None;

	public virtual string _0024Chd(string _1)
	{
		return null;
	}
}
