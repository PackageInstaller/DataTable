using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class RedPointNode
{
	public delegate void OnPointNumChangeCB(RedPointNode _1);

	[CompilerGenerated]
	private string _0024fyA;

	[CompilerGenerated]
	private int _0024FyA;

	public bool Recursive = true;

	[CompilerGenerated]
	private OnPointNumChangeCB _0024gyA;

	[CompilerGenerated]
	private TreeNode<RedPointNode> _0024GyA;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024fyA;
		}
		[CompilerGenerated]
		set
		{
			_0024fyA = value;
		}
	}

	public int PointNum
	{
		[CompilerGenerated]
		get
		{
			return _0024FyA;
		}
		[CompilerGenerated]
		set
		{
			_0024FyA = value;
		}
	}

	public TreeNode<RedPointNode> Tree
	{
		[CompilerGenerated]
		get
		{
			return _0024GyA;
		}
		[CompilerGenerated]
		set
		{
			_0024GyA = value;
		}
	}

	public event OnPointNumChangeCB ChangeFunc
	{
		[CompilerGenerated]
		add
		{
			OnPointNumChangeCB onPointNumChangeCB = _0024gyA;
			OnPointNumChangeCB onPointNumChangeCB2;
			do
			{
				onPointNumChangeCB2 = onPointNumChangeCB;
				OnPointNumChangeCB value2 = (OnPointNumChangeCB)Delegate.Combine(onPointNumChangeCB2, value);
				onPointNumChangeCB = Interlocked.CompareExchange(ref _0024gyA, value2, onPointNumChangeCB2);
			}
			while ((object)onPointNumChangeCB != onPointNumChangeCB2);
		}
		[CompilerGenerated]
		remove
		{
			OnPointNumChangeCB onPointNumChangeCB = _0024gyA;
			OnPointNumChangeCB onPointNumChangeCB2;
			do
			{
				onPointNumChangeCB2 = onPointNumChangeCB;
				OnPointNumChangeCB value2 = (OnPointNumChangeCB)Delegate.Remove(onPointNumChangeCB2, value);
				onPointNumChangeCB = Interlocked.CompareExchange(ref _0024gyA, value2, onPointNumChangeCB2);
			}
			while ((object)onPointNumChangeCB != onPointNumChangeCB2);
		}
	}

	public RedPointNode _0024jpb(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		foreach (TreeNode<RedPointNode> child in Tree.Children)
		{
			if (child.Data.Name.Equals(_1))
			{
				return child.Data;
			}
		}
		return null;
	}

	public RedPointNode _0024Jpb(RedPointNode _1)
	{
		if (_1 == null)
		{
			return null;
		}
		Tree._0024WPb(_1.Tree);
		return _1;
	}

	public RedPointNode(string _1)
	{
		Name = _1;
		Tree = new TreeNode<RedPointNode>(this);
	}

	public void _0024kpb()
	{
		if (_0024gyA != null)
		{
			_0024gyA(this);
		}
	}

	public void _0024Kpb(int _1, int _1 = int.MaxValue)
	{
		if (PointNum == _1)
		{
			return;
		}
		PointNum = _1;
		Recursive = _1 > 0;
		_0024kpb();
		if (Tree.Parent == null)
		{
			return;
		}
		int num = 0;
		foreach (TreeNode<RedPointNode> child in Tree.Parent.Children)
		{
			if (child.Data.Recursive)
			{
				num += child.Data.PointNum;
			}
		}
		if (num != Tree.Parent.Data.PointNum)
		{
			Tree.Parent.Data._0024Kpb(num, (_1 <= 0) ? int.MaxValue : (--_1));
		}
	}

	public void _0024lpb()
	{
		if (PointNum == 0)
		{
			return;
		}
		PointNum = 0;
		_0024kpb();
		if (Tree.Parent != null)
		{
			int num = 0;
			foreach (TreeNode<RedPointNode> child in Tree.Parent.Children)
			{
				num += child.Data.PointNum;
			}
			if (num != Tree.Parent.Data.PointNum)
			{
				Tree.Parent.Data._0024Kpb(num);
			}
		}
		foreach (TreeNode<RedPointNode> child2 in Tree.Children)
		{
			_0024Lpb(child2.Data);
		}
	}

	public void _0024Lpb(RedPointNode _1)
	{
		if (_1.PointNum == 0)
		{
			return;
		}
		_1.PointNum = 0;
		_0024kpb();
		foreach (TreeNode<RedPointNode> child in _1.Tree.Children)
		{
			_0024Lpb(child.Data);
		}
	}
}
