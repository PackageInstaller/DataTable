using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TreeNode<T> : IEnumerable<TreeNode<T>>, IEnumerable
{
	[CompilerGenerated]
	private T _0024oWA;

	[CompilerGenerated]
	private TreeNode<T> _0024OWA;

	[CompilerGenerated]
	private ICollection<TreeNode<T>> _0024pWA;

	[CompilerGenerated]
	private ICollection<TreeNode<T>> _0024PWA;

	public T Data
	{
		[CompilerGenerated]
		get
		{
			return _0024oWA;
		}
		[CompilerGenerated]
		set
		{
			_0024oWA = value;
		}
	}

	public TreeNode<T> Parent
	{
		[CompilerGenerated]
		get
		{
			return _0024OWA;
		}
		[CompilerGenerated]
		set
		{
			_0024OWA = value;
		}
	}

	public ICollection<TreeNode<T>> Children
	{
		[CompilerGenerated]
		get
		{
			return _0024pWA;
		}
		[CompilerGenerated]
		set
		{
			_0024pWA = value;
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
			return _0024PWA;
		}
		[CompilerGenerated]
		set
		{
			_0024PWA = value;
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

	public TreeNode<T> _0024SPb(T _1)
	{
		TreeNode<T> treeNode = new TreeNode<T>(_1)
		{
			Parent = this
		};
		Children.Add(treeNode);
		_0024TPb(treeNode);
		return treeNode;
	}

	public TreeNode<T> _0024tPb(TreeNode<T> _1)
	{
		_1.Parent = this;
		Children.Add(_1);
		_0024TPb(_1);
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

	protected void _0024TPb(TreeNode<T> _1)
	{
		ElementsIndex.Add(_1);
		if (Parent != null)
		{
			Parent._0024TPb(_1);
		}
	}

	public TreeNode<T> _0024uPb(Func<TreeNode<T>, bool> _1)
	{
		return ElementsIndex.FirstOrDefault(_1);
	}

	private IEnumerator _0024lEd()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lEd
		return this._0024lEd();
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
