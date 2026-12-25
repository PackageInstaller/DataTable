using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MountainCurrentNodeState
{
	[CompilerGenerated]
	private MountainNodeInfo _0024blA;

	[CompilerGenerated]
	private int _0024BlA;

	[CompilerGenerated]
	private int _0024clA;

	[CompilerGenerated]
	private int _0024ClA;

	[CompilerGenerated]
	private bool _0024dlA;

	[CompilerGenerated]
	private int _0024DlA;

	public List<int> ShopBoughtIndexes = new List<int>();

	public MountainNodeInfo NodeInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024blA;
		}
		[CompilerGenerated]
		set
		{
			_0024blA = value;
		}
	}

	public int NodeIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024BlA;
		}
		[CompilerGenerated]
		set
		{
			_0024BlA = value;
		}
	}

	public int NodeSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024clA;
		}
		[CompilerGenerated]
		set
		{
			_0024clA = value;
		}
	}

	public int DialogNodeSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024ClA;
		}
		[CompilerGenerated]
		set
		{
			_0024ClA = value;
		}
	}

	public bool BattleIsAngry
	{
		[CompilerGenerated]
		get
		{
			return _0024dlA;
		}
		[CompilerGenerated]
		set
		{
			_0024dlA = value;
		}
	}

	public int CurBattleUseArtifact
	{
		[CompilerGenerated]
		get
		{
			return _0024DlA;
		}
		[CompilerGenerated]
		set
		{
			_0024DlA = value;
		}
	}

	public MountainCurrentNodeState(int p1)
	{
		NodeIndex = p1;
		NodeSelectIndex = -1;
		DialogNodeSelectIndex = -1;
		BattleIsAngry = false;
	}
}
