using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MountainCurrentNodeState
{
	[CompilerGenerated]
	private MountainNodeInfo _0024XJA;

	[CompilerGenerated]
	private int _0024yJA;

	[CompilerGenerated]
	private int _0024YJA;

	[CompilerGenerated]
	private int _0024zJA;

	[CompilerGenerated]
	private bool _0024ZJA;

	[CompilerGenerated]
	private int _0024akA;

	public List<int> ShopBoughtIndexes = new List<int>();

	public MountainNodeInfo NodeInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XJA;
		}
		[CompilerGenerated]
		set
		{
			_0024XJA = value;
		}
	}

	public int NodeIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024yJA;
		}
		[CompilerGenerated]
		set
		{
			_0024yJA = value;
		}
	}

	public int NodeSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024YJA;
		}
		[CompilerGenerated]
		set
		{
			_0024YJA = value;
		}
	}

	public int DialogNodeSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024zJA;
		}
		[CompilerGenerated]
		set
		{
			_0024zJA = value;
		}
	}

	public bool BattleIsAngry
	{
		[CompilerGenerated]
		get
		{
			return _0024ZJA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZJA = value;
		}
	}

	public int CurBattleUseArtifact
	{
		[CompilerGenerated]
		get
		{
			return _0024akA;
		}
		[CompilerGenerated]
		set
		{
			_0024akA = value;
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
