using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouGlobalInfo
{
	[CompilerGenerated]
	private int _0024vUA;

	[CompilerGenerated]
	private int _0024VUA;

	public List<int> UnlockedInitRelicIds = new List<int>();

	public List<int> UnlockedInitMonsterRefinerIds = new List<int>();

	public List<int> UnlockedCanByCardPackIds = new List<int>();

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024vUA;
		}
		[CompilerGenerated]
		set
		{
			_0024vUA = value;
		}
	}

	public int HighestPassedLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024VUA;
		}
		[CompilerGenerated]
		set
		{
			_0024VUA = value;
		}
	}
}
