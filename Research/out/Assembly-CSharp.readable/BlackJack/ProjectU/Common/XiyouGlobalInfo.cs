using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouGlobalInfo
{
	[CompilerGenerated]
	private int _0024HxA;

	[CompilerGenerated]
	private int _0024ixA;

	public List<int> UnlockedInitRelicIds = new List<int>();

	public List<int> UnlockedInitMonsterRefinerIds = new List<int>();

	public List<int> UnlockedCanByCardPackIds = new List<int>();

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024HxA;
		}
		[CompilerGenerated]
		set
		{
			_0024HxA = value;
		}
	}

	public int HighestPassedLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ixA;
		}
		[CompilerGenerated]
		set
		{
			_0024ixA = value;
		}
	}
}
