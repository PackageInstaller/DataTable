using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouOpenedCardPackInfo
{
	[CompilerGenerated]
	private int _0024YwA;

	[CompilerGenerated]
	private int _0024zwA;

	public List<int> PackCards = new List<int>();

	[CompilerGenerated]
	private bool _0024ZwA;

	public int PackId
	{
		[CompilerGenerated]
		get
		{
			return _0024YwA;
		}
		[CompilerGenerated]
		set
		{
			_0024YwA = value;
		}
	}

	public int SelectCount
	{
		[CompilerGenerated]
		get
		{
			return _0024zwA;
		}
		[CompilerGenerated]
		set
		{
			_0024zwA = value;
		}
	}

	public bool IsLucky
	{
		[CompilerGenerated]
		get
		{
			return _0024ZwA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZwA = value;
		}
	}
}
