using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouOpenedCardPackInfo
{
	[CompilerGenerated]
	private int _0024uWA;

	[CompilerGenerated]
	private int _0024UWA;

	public List<int> PackCards = new List<int>();

	[CompilerGenerated]
	private bool _0024vWA;

	public int PackId
	{
		[CompilerGenerated]
		get
		{
			return _0024uWA;
		}
		[CompilerGenerated]
		set
		{
			_0024uWA = value;
		}
	}

	public int SelectCount
	{
		[CompilerGenerated]
		get
		{
			return _0024UWA;
		}
		[CompilerGenerated]
		set
		{
			_0024UWA = value;
		}
	}

	public bool IsLucky
	{
		[CompilerGenerated]
		get
		{
			return _0024vWA;
		}
		[CompilerGenerated]
		set
		{
			_0024vWA = value;
		}
	}
}
