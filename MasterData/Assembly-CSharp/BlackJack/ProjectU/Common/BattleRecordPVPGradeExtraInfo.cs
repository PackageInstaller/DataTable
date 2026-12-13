using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleRecordPVPGradeExtraInfo : BattleRecordExtraInfo
{
	[CompilerGenerated]
	private Dictionary<string, BiPVPGradeInfo> _0024mz;

	public Dictionary<string, BiPVPGradeInfo> PlayerBiGradeInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024mz;
		}
		[CompilerGenerated]
		private set
		{
			_0024mz = value;
		}
	}

	public BattleRecordPVPGradeExtraInfo()
	{
		PlayerBiGradeInfos = new Dictionary<string, BiPVPGradeInfo>();
	}

	public BiPVPGradeInfo _0024GEb(string _1)
	{
		BiPVPGradeInfo value = null;
		if (!PlayerBiGradeInfos.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public BiPVPGradeInfo _0024hEb(string _1)
	{
		BiPVPGradeInfo value = null;
		if (!PlayerBiGradeInfos.TryGetValue(_1, out value))
		{
			value = new BiPVPGradeInfo();
			PlayerBiGradeInfos.set_Item(_1, value);
		}
		return value;
	}

	public override int _0024Ehd()
	{
		return 4;
	}
}
