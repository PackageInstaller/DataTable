using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainNodeInfo
{
	[CompilerGenerated]
	private MountainNodeType _0024EKA;

	[CompilerGenerated]
	private int _0024fKA;

	public MountainNodeType NodeType
	{
		[CompilerGenerated]
		get
		{
			return _0024EKA;
		}
		[CompilerGenerated]
		set
		{
			_0024EKA = value;
		}
	}

	public int NodeId
	{
		[CompilerGenerated]
		get
		{
			return _0024fKA;
		}
		[CompilerGenerated]
		set
		{
			_0024fKA = value;
		}
	}
}
