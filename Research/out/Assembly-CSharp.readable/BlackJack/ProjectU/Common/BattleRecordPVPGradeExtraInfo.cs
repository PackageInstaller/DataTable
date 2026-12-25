using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleRecordPVPGradeExtraInfo : BattleRecordExtraInfo
{
	[CompilerGenerated]
	private Dictionary<string, BiPVPGradeInfo> _0024eZ;

	public Dictionary<string, BiPVPGradeInfo> PlayerBiGradeInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024eZ;
		}
		[CompilerGenerated]
		private set
		{
			_0024eZ = value;
		}
	}

	public BattleRecordPVPGradeExtraInfo()
	{
		PlayerBiGradeInfos = new Dictionary<string, BiPVPGradeInfo>();
	}

	public BiPVPGradeInfo _0024Mfb(string p1)
	{
		BiPVPGradeInfo value = null;
		if (!PlayerBiGradeInfos.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public BiPVPGradeInfo _0024nfb(string p1)
	{
		BiPVPGradeInfo value = null;
		if (!PlayerBiGradeInfos.TryGetValue(p1, out value))
		{
			value = new BiPVPGradeInfo();
			PlayerBiGradeInfos.set_Item(p1, value);
		}
		return value;
	}

	public override int _0024Gid()
	{
		return 4;
	}
}
