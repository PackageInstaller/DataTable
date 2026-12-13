using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouOpenedCardPackInfo
{
	[CompilerGenerated]
	private int _0024HUA;

	[CompilerGenerated]
	private int _0024iUA;

	public List<int> PackCards = new List<int>();

	[CompilerGenerated]
	private bool _0024IUA;

	public int PackId
	{
		[CompilerGenerated]
		get
		{
			return _0024HUA;
		}
		[CompilerGenerated]
		set
		{
			_0024HUA = value;
		}
	}

	public int SelectCount
	{
		[CompilerGenerated]
		get
		{
			return _0024iUA;
		}
		[CompilerGenerated]
		set
		{
			_0024iUA = value;
		}
	}

	public bool IsLucky
	{
		[CompilerGenerated]
		get
		{
			return _0024IUA;
		}
		[CompilerGenerated]
		set
		{
			_0024IUA = value;
		}
	}
}
