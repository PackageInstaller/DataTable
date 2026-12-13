using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class ArenaDefensiveInfo
{
	[CompilerGenerated]
	private int _0024eY;

	[CompilerGenerated]
	private int _0024EY;

	public List<ArenaPlayerCharActionInfo> CharActionInfos = new List<ArenaPlayerCharActionInfo>();

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024eY;
		}
		[CompilerGenerated]
		set
		{
			_0024eY = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024EY;
		}
		[CompilerGenerated]
		set
		{
			_0024EY = value;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\n");
		stringBuilder.Append("ArenaBattleId:");
		stringBuilder.Append(ArenaBattleId);
		stringBuilder.Append("\n");
		foreach (ArenaPlayerCharActionInfo charActionInfo in CharActionInfos)
		{
			stringBuilder.Append(charActionInfo.ToString());
		}
		return stringBuilder.ToString();
	}
}
