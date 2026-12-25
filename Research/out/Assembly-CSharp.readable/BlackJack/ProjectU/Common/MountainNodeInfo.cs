using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainNodeInfo
{
	[CompilerGenerated]
	private MountainNodeType _0024XKA;

	[CompilerGenerated]
	private int _0024yKA;

	public MountainNodeType NodeType
	{
		[CompilerGenerated]
		get
		{
			return _0024XKA;
		}
		[CompilerGenerated]
		set
		{
			_0024XKA = value;
		}
	}

	public int NodeId
	{
		[CompilerGenerated]
		get
		{
			return _0024yKA;
		}
		[CompilerGenerated]
		set
		{
			_0024yKA = value;
		}
	}
}
