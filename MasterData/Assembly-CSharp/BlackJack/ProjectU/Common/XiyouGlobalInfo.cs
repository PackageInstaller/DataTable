using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouGlobalInfo
{
	[CompilerGenerated]
	private int _0024mWA;

	[CompilerGenerated]
	private int _0024MWA;

	public List<int> UnlockedInitRelicIds = new List<int>();

	public List<int> UnlockedInitMonsterRefinerIds = new List<int>();

	public List<int> UnlockedCanByCardPackIds = new List<int>();

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024mWA;
		}
		[CompilerGenerated]
		set
		{
			_0024mWA = value;
		}
	}

	public int HighestPassedLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024MWA;
		}
		[CompilerGenerated]
		set
		{
			_0024MWA = value;
		}
	}
}
