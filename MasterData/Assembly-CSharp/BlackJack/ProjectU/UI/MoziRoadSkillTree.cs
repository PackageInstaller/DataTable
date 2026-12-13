using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class MoziRoadSkillTree
{
	public class NodeData
	{
		public int skill;

		public int mapid;

		public override string ToString()
		{
			return $"node:{skill}-{mapid}";
		}
	}

	private struct ArrayGroup
	{
		public int[] a;

		public int[] book;

		public int[] skills;
	}

	private static List<int> m_emptyList = new List<int>(0);

	private static List<int> m_tempIntList = new List<int>(3);

	private static Dictionary<int, TreeNode<NodeData>> m_skillTrees = new Dictionary<int, TreeNode<NodeData>>();

	private static StringBuilder m_Sb = new StringBuilder();

	public static int ResolveMapid(int _1, int _1, List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = m_emptyList;
		}
		return ResolveMapid(GetOrCreateTree(_1, _1), _1, _1);
	}

	public static int ChangeCore(int _1, int _1, List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = m_emptyList;
		}
		TreeNode<NodeData> orCreateTree = GetOrCreateTree(_1, _1);
		ChangeCore(orCreateTree, _1);
		return ResolveMapid(orCreateTree, _1, _1);
	}

	public static void Dispose()
	{
		m_tempIntList.Clear();
		m_skillTrees.Clear();
		m_Sb.Length = 0;
	}

	private static int ConvertToKey(int _1, int _1)
	{
		return _1 + 100 * _1;
	}

	private static TreeNode<NodeData> GetOrCreateTree(int _1, int _1)
	{
		if (m_skillTrees.TryGetValue(ConvertToKey(_1, _1), out var value))
		{
			return value;
		}
		return BuildTree(_1, _1);
	}

	private static TreeNode<NodeData> BuildTree(int _1, int _1)
	{
		Dictionary<int, ArrayGroup> dictionary = new Dictionary<int, ArrayGroup>();
		TreeNode<NodeData> treeNode = new TreeNode<NodeData>(new NodeData
		{
			skill = _1
		});
		foreach (ConfigDataMoziBossInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziBossInfo().Values)
		{
			if (value.ContentId == _1 && value.Core == _1)
			{
				AddConfigToTree(treeNode, value, dictionary);
			}
		}
		m_skillTrees.set_Item(ConvertToKey(_1, _1), treeNode);
		dictionary.Clear();
		return treeNode;
	}

	private static void AddConfigToTree(TreeNode<NodeData> _1, ConfigDataMoziBossInfo _1, Dictionary<int, ArrayGroup> _1)
	{
		if (_1 != null)
		{
			m_tempIntList.Clear();
			if (_1.Unit1 > 0)
			{
				m_tempIntList.Add(_1.Unit1);
			}
			if (_1.Unit2 > 0)
			{
				m_tempIntList.Add(_1.Unit2);
			}
			if (_1.Unit3 > 0)
			{
				m_tempIntList.Add(_1.Unit3);
			}
			int count = m_tempIntList.Count;
			if (!_1.TryGetValue(count, out var value))
			{
				value = new ArrayGroup
				{
					a = new int[count],
					book = new int[count],
					skills = new int[count]
				};
				_1.Add(count, value);
			}
			for (int i = 0; i < count; i++)
			{
				value.a[i] = 0;
				value.book[i] = 0;
				value.skills[i] = m_tempIntList.get_Item(i);
			}
			int[] skills = value.skills;
			int[] a = value.a;
			int[] book = value.book;
			int mapid = _1.ID;
			TreeNode<NodeData> root = _1;
			DFS(a, book, count, 0, () =>
			{
				AddTreePath(root, a, skills, mapid);
			});
		}
	}

	private static void DFS(int[] _1, int[] _1, int _1, int _1, Action _1)
	{
		if (_1 == _1)
		{
			_1?.Invoke();
			return;
		}
		for (int i = 0; i < _1; i++)
		{
			if (_1[i] == 0)
			{
				_1[_1] = i;
				_1[i] = 1;
				DFS(_1, _1, _1, _1 + 1, _1);
				_1[i] = 0;
			}
		}
	}

	private static void AddTreePath(TreeNode<NodeData> _1, int[] _1, int[] _1, int _1)
	{
		TreeNode<NodeData> treeNode = _1;
		if (_1.Length == 0)
		{
			treeNode.Data.mapid = _1;
			return;
		}
		for (int i = 0; i < _1.Length; i++)
		{
			bool flag = false;
			int num = _1[_1[i]];
			foreach (TreeNode<NodeData> child in treeNode.Children)
			{
				if (child.Data.skill == num)
				{
					flag = true;
					treeNode = child;
					if (i == _1.Length - 1)
					{
						treeNode.Data.mapid = _1;
					}
					break;
				}
			}
			if (!flag)
			{
				TreeNode<NodeData> treeNode2 = new TreeNode<NodeData>(new NodeData
				{
					skill = num,
					mapid = ((i == _1.Length - 1) ? _1 : 0)
				});
				treeNode._0024WPb(treeNode2);
				treeNode = treeNode2;
			}
		}
	}

	private static void DisplayTreePath(TreeNode<NodeData> _1, TreeNode<NodeData> _1)
	{
		if (_1.Data.mapid > 0)
		{
			Debug.Log($"{GetTreePath(_1, _1)} : {_1.Data.mapid.ToString()}");
		}
		foreach (TreeNode<NodeData> child in _1.Children)
		{
			DisplayTreePath(child, _1);
		}
	}

	private static string GetTreePath(TreeNode<NodeData> _1, TreeNode<NodeData> _1)
	{
		if (_1.IsRoot || _1 == _1)
		{
			if (_1.Data.skill > 0)
			{
				return $"{_1.Data.skill,5}";
			}
			return string.Empty;
		}
		return GetTreePath(_1.Parent, _1) + $"{_1.Data.skill,5}";
	}

	private static void DisplayTreeNode(TreeNode<NodeData> _1, int _1)
	{
		m_Sb.Length = 0;
		for (int i = 0; i < _1; i++)
		{
			m_Sb.Append(">");
		}
		m_Sb.Append(_1.ToString());
		Debug.Log(m_Sb);
		foreach (TreeNode<NodeData> child in _1.Children)
		{
			DisplayTreeNode(child, _1 + 1);
		}
	}

	private static int ResolveMapid(TreeNode<NodeData> _1, List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		TreeNode<NodeData> treeNode = _1;
		for (int i = 0; i < _1.Count; i++)
		{
			bool flag = false;
			foreach (TreeNode<NodeData> child in treeNode.Children)
			{
				if (child.Data.skill == _1.get_Item(i))
				{
					treeNode = child;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Debug.LogError("错误，路径失败，找不到子节点:" + _1.get_Item(i));
				return 0;
			}
		}
		if (_1 != null)
		{
			_1.Clear();
			foreach (TreeNode<NodeData> child2 in treeNode.Children)
			{
				_1.Add(child2.Data.skill);
			}
		}
		return treeNode.Data.mapid;
	}

	private static void ChangeCore(TreeNode<NodeData> _1, List<int> _1)
	{
		if (_1 == null || !_1.IsRoot)
		{
			_1.Clear();
			return;
		}
		List<int> optionalSkills = m_tempIntList;
		optionalSkills.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			foreach (TreeNode<NodeData> child in _1.Children)
			{
				if (child.Data.skill == _1.get_Item(i))
				{
					optionalSkills.Add(_1.get_Item(i));
					break;
				}
			}
		}
		_1.Clear();
		if (optionalSkills.Count <= 0)
		{
			return;
		}
		bool isFind = false;
		int count = optionalSkills.Count;
		int[] a = new int[count];
		int j;
		for (j = count; j >= 1; j--)
		{
			DFS4Combination(a, count, j, 0, 0, () =>
			{
				isFind = IsConbinationMatch(_1, optionalSkills, a, j);
				if (isFind)
				{
					for (int k = 0; k < j; k++)
					{
						_1.Add(optionalSkills.get_Item(a[k]));
					}
				}
			}, () => isFind);
		}
	}

	private static void DFS4Combination(int[] _1, int _1, int _1, int _1, int _1, Action _1, Func<bool> _1)
	{
		if (_1 == _1)
		{
			_1?.Invoke();
		}
		else if (_1 < _1 && (_1 == null || !_1()))
		{
			_1[_1] = _1;
			DFS4Combination(_1, _1, _1, _1 + 1, _1 + 1, _1, _1);
			DFS4Combination(_1, _1, _1, _1, _1 + 1, _1, _1);
		}
	}

	private static bool IsConbinationMatch(TreeNode<NodeData> _1, List<int> _1, int[] _1, int _1)
	{
		TreeNode<NodeData> treeNode = _1;
		for (int i = 0; i < _1; i++)
		{
			bool flag = false;
			int num = _1.get_Item(_1[i]);
			foreach (TreeNode<NodeData> child in treeNode.Children)
			{
				if (child.Data.skill == num)
				{
					treeNode = child;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}
