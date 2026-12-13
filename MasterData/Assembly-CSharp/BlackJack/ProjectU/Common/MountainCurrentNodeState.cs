using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MountainCurrentNodeState
{
	[CompilerGenerated]
	private MountainNodeInfo _0024iKA;

	[CompilerGenerated]
	private int _0024IKA;

	[CompilerGenerated]
	private int _0024jKA;

	[CompilerGenerated]
	private int _0024JKA;

	[CompilerGenerated]
	private bool _0024kKA;

	[CompilerGenerated]
	private int _0024KKA;

	public List<int> ShopBoughtIndexes = new List<int>();

	public MountainNodeInfo NodeInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024iKA;
		}
		[CompilerGenerated]
		set
		{
			_0024iKA = value;
		}
	}

	public int NodeIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024IKA;
		}
		[CompilerGenerated]
		set
		{
			_0024IKA = value;
		}
	}

	public int NodeSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024jKA;
		}
		[CompilerGenerated]
		set
		{
			_0024jKA = value;
		}
	}

	public int DialogNodeSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024JKA;
		}
		[CompilerGenerated]
		set
		{
			_0024JKA = value;
		}
	}

	public bool BattleIsAngry
	{
		[CompilerGenerated]
		get
		{
			return _0024kKA;
		}
		[CompilerGenerated]
		set
		{
			_0024kKA = value;
		}
	}

	public int CurBattleUseArtifact
	{
		[CompilerGenerated]
		get
		{
			return _0024KKA;
		}
		[CompilerGenerated]
		set
		{
			_0024KKA = value;
		}
	}

	public MountainCurrentNodeState(int _1)
	{
		NodeIndex = _1;
		NodeSelectIndex = -1;
		DialogNodeSelectIndex = -1;
		BattleIsAngry = false;
	}
}
