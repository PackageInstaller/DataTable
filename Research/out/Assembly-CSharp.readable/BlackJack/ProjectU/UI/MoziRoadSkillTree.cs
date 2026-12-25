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

	public static int ResolveMapid(int p1, int p2, List<int> p3, List<int> p4)
	{
		if (p3 == null)
		{
			p3 = m_emptyList;
		}
		return ResolveMapid(GetOrCreateTree(p1, p2), p3, p4);
	}

	public static int ChangeCore(int p1, int p2, List<int> p3, List<int> p4)
	{
		if (p3 == null)
		{
			p3 = m_emptyList;
		}
		TreeNode<NodeData> orCreateTree = GetOrCreateTree(p1, p2);
		ChangeCore(orCreateTree, p3);
		return ResolveMapid(orCreateTree, p3, p4);
	}

	public static void Dispose()
	{
		m_tempIntList.Clear();
		m_skillTrees.Clear();
		m_Sb.Length = 0;
	}

	private static int ConvertToKey(int p1, int p2)
	{
		return p1 + 100 * p2;
	}

	private static TreeNode<NodeData> GetOrCreateTree(int p1, int p2)
	{
		if (m_skillTrees.TryGetValue(ConvertToKey(p1, p2), out var value))
		{
			return value;
		}
		return BuildTree(p1, p2);
	}

	private static TreeNode<NodeData> BuildTree(int p1, int p2)
	{
		Dictionary<int, ArrayGroup> dictionary = new Dictionary<int, ArrayGroup>();
		TreeNode<NodeData> treeNode = new TreeNode<NodeData>(new NodeData
		{
			skill = p2
		});
		foreach (ConfigDataMoziBossInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziBossInfo().Values)
		{
			if (value.ContentId == p1 && value.Core == p2)
			{
				AddConfigToTree(treeNode, value, dictionary);
			}
		}
		m_skillTrees.set_Item(ConvertToKey(p1, p2), treeNode);
		dictionary.Clear();
		return treeNode;
	}

	private static void AddConfigToTree(TreeNode<NodeData> p1, ConfigDataMoziBossInfo p2, Dictionary<int, ArrayGroup> p3)
	{
		if (p2 != null)
		{
			m_tempIntList.Clear();
			if (p2.Unit1 > 0)
			{
				m_tempIntList.Add(p2.Unit1);
			}
			if (p2.Unit2 > 0)
			{
				m_tempIntList.Add(p2.Unit2);
			}
			if (p2.Unit3 > 0)
			{
				m_tempIntList.Add(p2.Unit3);
			}
			int count = m_tempIntList.Count;
			if (!p3.TryGetValue(count, out var value))
			{
				value = new ArrayGroup
				{
					a = new int[count],
					book = new int[count],
					skills = new int[count]
				};
				p3.Add(count, value);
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
			int mapid = p2.ID;
			TreeNode<NodeData> root = p1;
			DFS(a, book, count, 0, () =>
			{
				AddTreePath(root, a, skills, mapid);
			});
		}
	}

	private static void DFS(int[] p1, int[] p2, int p3, int p4, Action p5)
	{
		if (p4 == p3)
		{
			p5?.Invoke();
			return;
		}
		for (int i = 0; i < p3; i++)
		{
			if (p2[i] == 0)
			{
				p1[p4] = i;
				p2[i] = 1;
				DFS(p1, p2, p3, p4 + 1, p5);
				p2[i] = 0;
			}
		}
	}

	private static void AddTreePath(TreeNode<NodeData> p1, int[] p2, int[] p3, int p4)
	{
		TreeNode<NodeData> treeNode = p1;
		if (p2.Length == 0)
		{
			treeNode.Data.mapid = p4;
			return;
		}
		for (int i = 0; i < p2.Length; i++)
		{
			bool flag = false;
			int num = p3[p2[i]];
			foreach (TreeNode<NodeData> child in treeNode.Children)
			{
				if (child.Data.skill == num)
				{
					flag = true;
					treeNode = child;
					if (i == p2.Length - 1)
					{
						treeNode.Data.mapid = p4;
					}
					break;
				}
			}
			if (!flag)
			{
				TreeNode<NodeData> treeNode2 = new TreeNode<NodeData>(new NodeData
				{
					skill = num,
					mapid = ((i == p2.Length - 1) ? p4 : 0)
				});
				treeNode._0024eQb(treeNode2);
				treeNode = treeNode2;
			}
		}
	}

	private static void DisplayTreePath(TreeNode<NodeData> p1, TreeNode<NodeData> p2)
	{
		if (p1.Data.mapid > 0)
		{
			Debug.Log($"{GetTreePath(p1, p2)} : {p1.Data.mapid.ToString()}");
		}
		foreach (TreeNode<NodeData> child in p1.Children)
		{
			DisplayTreePath(child, p2);
		}
	}

	private static string GetTreePath(TreeNode<NodeData> p1, TreeNode<NodeData> p2)
	{
		if (p1.IsRoot || p1 == p2)
		{
			if (p1.Data.skill > 0)
			{
				return $"{p1.Data.skill,5}";
			}
			return string.Empty;
		}
		return GetTreePath(p1.Parent, p2) + $"{p1.Data.skill,5}";
	}

	private static void DisplayTreeNode(TreeNode<NodeData> p1, int p2)
	{
		m_Sb.Length = 0;
		for (int i = 0; i < p2; i++)
		{
			m_Sb.Append(">");
		}
		m_Sb.Append(p1.ToString());
		Debug.Log(m_Sb);
		foreach (TreeNode<NodeData> child in p1.Children)
		{
			DisplayTreeNode(child, p2 + 1);
		}
	}

	private static int ResolveMapid(TreeNode<NodeData> p1, List<int> p2, List<int> p3)
	{
		if (p1 == null)
		{
			return 0;
		}
		TreeNode<NodeData> treeNode = p1;
		for (int i = 0; i < p2.Count; i++)
		{
			bool flag = false;
			foreach (TreeNode<NodeData> child in treeNode.Children)
			{
				if (child.Data.skill == p2.get_Item(i))
				{
					treeNode = child;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Debug.LogError("错误，路径失败，找不到子节点:" + p2.get_Item(i));
				return 0;
			}
		}
		if (p3 != null)
		{
			p3.Clear();
			foreach (TreeNode<NodeData> child2 in treeNode.Children)
			{
				p3.Add(child2.Data.skill);
			}
		}
		return treeNode.Data.mapid;
	}

	private static void ChangeCore(TreeNode<NodeData> p1, List<int> p2)
	{
		if (p1 == null || !p1.IsRoot)
		{
			p2.Clear();
			return;
		}
		List<int> optionalSkills = m_tempIntList;
		optionalSkills.Clear();
		for (int i = 0; i < p2.Count; i++)
		{
			foreach (TreeNode<NodeData> child in p1.Children)
			{
				if (child.Data.skill == p2.get_Item(i))
				{
					optionalSkills.Add(p2.get_Item(i));
					break;
				}
			}
		}
		p2.Clear();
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
				isFind = IsConbinationMatch(p1, optionalSkills, a, j);
				if (isFind)
				{
					for (int k = 0; k < j; k++)
					{
						p2.Add(optionalSkills.get_Item(a[k]));
					}
				}
			}, () => isFind);
		}
	}

	private static void DFS4Combination(int[] p1, int p2, int p3, int p4, int p5, Action p6, Func<bool> p7)
	{
		if (p4 == p3)
		{
			p6?.Invoke();
		}
		else if (p5 < p2 && (p7 == null || !p7()))
		{
			p1[p4] = p5;
			DFS4Combination(p1, p2, p3, p4 + 1, p5 + 1, p6, p7);
			DFS4Combination(p1, p2, p3, p4, p5 + 1, p6, p7);
		}
	}

	private static bool IsConbinationMatch(TreeNode<NodeData> p1, List<int> p2, int[] p3, int p4)
	{
		TreeNode<NodeData> treeNode = p1;
		for (int i = 0; i < p4; i++)
		{
			bool flag = false;
			int num = p2.get_Item(p3[i]);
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
