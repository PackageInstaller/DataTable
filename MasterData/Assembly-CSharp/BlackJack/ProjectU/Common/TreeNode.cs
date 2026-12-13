using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TreeNode<T> : IEnumerable<TreeNode<T>>, IEnumerable
{
	[CompilerGenerated]
	private T _0024fYA;

	[CompilerGenerated]
	private TreeNode<T> _0024FYA;

	[CompilerGenerated]
	private ICollection<TreeNode<T>> _0024gYA;

	[CompilerGenerated]
	private ICollection<TreeNode<T>> _0024GYA;

	public T Data
	{
		[CompilerGenerated]
		get
		{
			return _0024fYA;
		}
		[CompilerGenerated]
		set
		{
			_0024fYA = value;
		}
	}

	public TreeNode<T> Parent
	{
		[CompilerGenerated]
		get
		{
			return _0024FYA;
		}
		[CompilerGenerated]
		set
		{
			_0024FYA = value;
		}
	}

	public ICollection<TreeNode<T>> Children
	{
		[CompilerGenerated]
		get
		{
			return _0024gYA;
		}
		[CompilerGenerated]
		set
		{
			_0024gYA = value;
		}
	}

	public bool IsRoot => Parent == null;

	public bool IsLeaf => Children.Count == 0;

	public int Level
	{
		get
		{
			if (IsRoot)
			{
				return 0;
			}
			return Parent.Level + 1;
		}
	}

	protected ICollection<TreeNode<T>> ElementsIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024GYA;
		}
		[CompilerGenerated]
		set
		{
			_0024GYA = value;
		}
	}

	public TreeNode()
	{
	}

	public TreeNode(T _1)
	{
		Data = _1;
		Children = new LinkedList<TreeNode<T>>();
		ElementsIndex = new LinkedList<TreeNode<T>>();
		ElementsIndex.Add(this);
	}

	public TreeNode<T> _0024wPb(T _1)
	{
		TreeNode<T> treeNode = new TreeNode<T>(_1)
		{
			Parent = this
		};
		Children.Add(treeNode);
		_0024xPb(treeNode);
		return treeNode;
	}

	public TreeNode<T> _0024WPb(TreeNode<T> _1)
	{
		_1.Parent = this;
		Children.Add(_1);
		_0024xPb(_1);
		return _1;
	}

	public override string ToString()
	{
		if (Data == null)
		{
			return "[data null]";
		}
		return Data.ToString();
	}

	protected void _0024xPb(TreeNode<T> _1)
	{
		ElementsIndex.Add(_1);
		if (Parent != null)
		{
			Parent._0024xPb(_1);
		}
	}

	public TreeNode<T> _0024XPb(Func<TreeNode<T>, bool> _1)
	{
		return ElementsIndex.FirstOrDefault(_1);
	}

	private IEnumerator _0024njd()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $njd
		return this._0024njd();
	}

	public IEnumerator<TreeNode<T>> GetEnumerator()
	{
		yield return this;
		foreach (TreeNode<T> child in Children)
		{
			foreach (TreeNode<T> item in child)
			{
				yield return item;
			}
		}
	}
}
