using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportInfoBase
{
	[CompilerGenerated]
	private ulong _0024Oz;

	[CompilerGenerated]
	private long _0024pz;

	[CompilerGenerated]
	private int _0024Pz;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024Oz;
		}
		[CompilerGenerated]
		set
		{
			_0024Oz = value;
		}
	}

	public long CreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024pz;
		}
		[CompilerGenerated]
		set
		{
			_0024pz = value;
		}
	}

	public int BattleReportVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024Pz;
		}
		[CompilerGenerated]
		set
		{
			_0024Pz = value;
		}
	}

	public virtual BattleRecordType BattleRecordType => BattleRecordType.None;

	public virtual string _0024ACd(string _1)
	{
		return null;
	}
}
