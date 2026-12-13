using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleRecordPVPGradeExtraInfo : BattleRecordExtraInfo
{
	[CompilerGenerated]
	private Dictionary<string, BiPVPGradeInfo> _0024jz;

	public Dictionary<string, BiPVPGradeInfo> PlayerBiGradeInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024jz;
		}
		[CompilerGenerated]
		private set
		{
			_0024jz = value;
		}
	}

	public BattleRecordPVPGradeExtraInfo()
	{
		PlayerBiGradeInfos = new Dictionary<string, BiPVPGradeInfo>();
	}

	public BiPVPGradeInfo _0024fEb(string _1)
	{
		BiPVPGradeInfo value = null;
		if (!PlayerBiGradeInfos.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public BiPVPGradeInfo _0024FEb(string _1)
	{
		BiPVPGradeInfo value = null;
		if (!PlayerBiGradeInfos.TryGetValue(_1, out value))
		{
			value = new BiPVPGradeInfo();
			PlayerBiGradeInfos.set_Item(_1, value);
		}
		return value;
	}

	public override int _0024CCd()
	{
		return 4;
	}
}
