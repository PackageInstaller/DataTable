using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class RedPointNode
{
	public delegate void OnPointNumChangeCB(RedPointNode p1);

	[CompilerGenerated]
	private string _0024CYA;

	[CompilerGenerated]
	private int _0024dYA;

	public bool Recursive = true;

	[CompilerGenerated]
	private OnPointNumChangeCB _0024DYA;

	[CompilerGenerated]
	private TreeNode<RedPointNode> _0024eYA;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024CYA;
		}
		[CompilerGenerated]
		set
		{
			_0024CYA = value;
		}
	}

	public int PointNum
	{
		[CompilerGenerated]
		get
		{
			return _0024dYA;
		}
		[CompilerGenerated]
		set
		{
			_0024dYA = value;
		}
	}

	public TreeNode<RedPointNode> Tree
	{
		[CompilerGenerated]
		get
		{
			return _0024eYA;
		}
		[CompilerGenerated]
		set
		{
			_0024eYA = value;
		}
	}

	public event OnPointNumChangeCB ChangeFunc
	{
		[CompilerGenerated]
		add
		{
			OnPointNumChangeCB onPointNumChangeCB = _0024DYA;
			OnPointNumChangeCB onPointNumChangeCB2;
			do
			{
				onPointNumChangeCB2 = onPointNumChangeCB;
				OnPointNumChangeCB value2 = (OnPointNumChangeCB)Delegate.Combine(onPointNumChangeCB2, value);
				onPointNumChangeCB = Interlocked.CompareExchange(ref _0024DYA, value2, onPointNumChangeCB2);
			}
			while ((object)onPointNumChangeCB != onPointNumChangeCB2);
		}
		[CompilerGenerated]
		remove
		{
			OnPointNumChangeCB onPointNumChangeCB = _0024DYA;
			OnPointNumChangeCB onPointNumChangeCB2;
			do
			{
				onPointNumChangeCB2 = onPointNumChangeCB;
				OnPointNumChangeCB value2 = (OnPointNumChangeCB)Delegate.Remove(onPointNumChangeCB2, value);
				onPointNumChangeCB = Interlocked.CompareExchange(ref _0024DYA, value2, onPointNumChangeCB2);
			}
			while ((object)onPointNumChangeCB != onPointNumChangeCB2);
		}
	}

	public RedPointNode _0024QPb(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		foreach (TreeNode<RedPointNode> child in Tree.Children)
		{
			if (child.Data.Name.Equals(p1))
			{
				return child.Data;
			}
		}
		return null;
	}

	public RedPointNode _0024rPb(RedPointNode p1)
	{
		if (p1 == null)
		{
			return null;
		}
		Tree._0024eQb(p1.Tree);
		return p1;
	}

	public RedPointNode(string p1)
	{
		Name = p1;
		Tree = new TreeNode<RedPointNode>(this);
	}

	public void _0024RPb()
	{
		if (_0024DYA != null)
		{
			_0024DYA(this);
		}
	}

	public void _0024sPb(int p1, int p2 = int.MaxValue)
	{
		if (PointNum == p1)
		{
			return;
		}
		PointNum = p1;
		Recursive = p2 > 0;
		_0024RPb();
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
			Tree.Parent.Data._0024sPb(num, (p2 <= 0) ? int.MaxValue : (--p2));
		}
	}

	public void _0024SPb()
	{
		if (PointNum == 0)
		{
			return;
		}
		PointNum = 0;
		_0024RPb();
		if (Tree.Parent != null)
		{
			int num = 0;
			foreach (TreeNode<RedPointNode> child in Tree.Parent.Children)
			{
				num += child.Data.PointNum;
			}
			if (num != Tree.Parent.Data.PointNum)
			{
				Tree.Parent.Data._0024sPb(num);
			}
		}
		foreach (TreeNode<RedPointNode> child2 in Tree.Children)
		{
			_0024tPb(child2.Data);
		}
	}

	public void _0024tPb(RedPointNode p1)
	{
		if (p1.PointNum == 0)
		{
			return;
		}
		p1.PointNum = 0;
		_0024RPb();
		foreach (TreeNode<RedPointNode> child in p1.Tree.Children)
		{
			_0024tPb(child.Data);
		}
	}
}
