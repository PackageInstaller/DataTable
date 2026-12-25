using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TreeNode<T> : IEnumerable<TreeNode<T>>, IEnumerable
{
	[CompilerGenerated]
	private T _0024CzA;

	[CompilerGenerated]
	private TreeNode<T> _0024dzA;

	[CompilerGenerated]
	private ICollection<TreeNode<T>> _0024DzA;

	[CompilerGenerated]
	private ICollection<TreeNode<T>> _0024ezA;

	public T Data
	{
		[CompilerGenerated]
		get
		{
			return _0024CzA;
		}
		[CompilerGenerated]
		set
		{
			_0024CzA = value;
		}
	}

	public TreeNode<T> Parent
	{
		[CompilerGenerated]
		get
		{
			return _0024dzA;
		}
		[CompilerGenerated]
		set
		{
			_0024dzA = value;
		}
	}

	public ICollection<TreeNode<T>> Children
	{
		[CompilerGenerated]
		get
		{
			return _0024DzA;
		}
		[CompilerGenerated]
		set
		{
			_0024DzA = value;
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
			return _0024ezA;
		}
		[CompilerGenerated]
		set
		{
			_0024ezA = value;
		}
	}

	public TreeNode()
	{
	}

	public TreeNode(T p1)
	{
		Data = p1;
		Children = new LinkedList<TreeNode<T>>();
		ElementsIndex = new LinkedList<TreeNode<T>>();
		ElementsIndex.Add(this);
	}

	public TreeNode<T> _0024DQb(T p1)
	{
		TreeNode<T> treeNode = new TreeNode<T>(p1)
		{
			Parent = this
		};
		Children.Add(treeNode);
		_0024EQb(treeNode);
		return treeNode;
	}

	public TreeNode<T> _0024eQb(TreeNode<T> p1)
	{
		p1.Parent = this;
		Children.Add(p1);
		_0024EQb(p1);
		return p1;
	}

	public override string ToString()
	{
		if (Data == null)
		{
			return "[data null]";
		}
		return Data.ToString();
	}

	protected void _0024EQb(TreeNode<T> p1)
	{
		ElementsIndex.Add(p1);
		if (Parent != null)
		{
			Parent._0024EQb(p1);
		}
	}

	public TreeNode<T> _0024fQb(Func<TreeNode<T>, bool> p1)
	{
		return ElementsIndex.FirstOrDefault(p1);
	}

	private IEnumerator _0024pkd()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pkd
		return this._0024pkd();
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
