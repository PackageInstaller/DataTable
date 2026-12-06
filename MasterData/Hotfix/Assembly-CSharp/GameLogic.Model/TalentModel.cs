using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Model;

public class TalentModel : IDataModel
{
	private static readonly int SAFE_LOOP = 100;

	private int _loop;

	private List<TalentNode>[] _arrTalentNodes = new List<TalentNode>[3];

	private List<int> _listLearn = new List<int>();

	public Buddy CurrentBuddy { get; set; }

	public UIComponent_talent Talent { get; set; }

	public TalentNode Select
	{
		get
		{
			if (!(Talent != null))
			{
				return null;
			}
			return Talent.Current;
		}
	}

	public int Stage
	{
		get
		{
			if (!(Talent != null))
			{
				return 0;
			}
			return Talent.Stage;
		}
	}

	public int Graph { get; set; }

	public List<int> LearnCache => _listLearn;

	public void InitAllTalentGraph()
	{
		_listLearn.Clear();
		for (int i = 0; i < _arrTalentNodes.Length; i++)
		{
			InitNodeData(i, ref _arrTalentNodes[i]);
			List<TalentNode> list = _arrTalentNodes[i];
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j).Active && !_listLearn.Contains(list.get_Item(j).Data.ID))
				{
					_listLearn.Add(list.get_Item(j).Data.ID);
				}
			}
		}
	}

	public Dictionary<int, List<TalentNode>> GetTalentNodeData(int group)
	{
		if (group < 0 || group > _arrTalentNodes.Length - 1)
		{
			return null;
		}
		List<TalentNode> list = _arrTalentNodes[group];
		Dictionary<int, List<TalentNode>> dictionary = new Dictionary<int, List<TalentNode>>();
		for (int i = 0; i < list.Count; i++)
		{
			int subGroup = list.get_Item(i).Data.subGroup;
			if (!dictionary.ContainsKey(subGroup))
			{
				dictionary.Add(subGroup, new List<TalentNode>());
			}
			dictionary.get_Item(subGroup).Add(list.get_Item(i));
		}
		return dictionary;
	}

	public int GetActiveTalentInGroup(int group)
	{
		if (group < 0 || group > _arrTalentNodes.Length - 1)
		{
			return 0;
		}
		int num = 0;
		List<TalentNode> list = _arrTalentNodes[group];
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Active)
			{
				num++;
			}
		}
		return num;
	}

	public void LearnTalent()
	{
		if (Select != null && !Select.Active && !_listLearn.Contains(Select.Data.ID))
		{
			_listLearn.Add(Select.Data.ID);
		}
	}

	public void UndoTalent()
	{
		if (Select != null && Select.Active)
		{
			RemoveChildrenFromCache(Select);
		}
	}

	public void UndoAllTalent()
	{
		_listLearn.Clear();
	}

	private void InitNodeData(int group, ref List<TalentNode> listNode)
	{
		if (listNode == null)
		{
			listNode = new List<TalentNode>();
		}
		else
		{
			listNode.Clear();
		}
		if (CurrentBuddy == null)
		{
			return;
		}
		TalentNode rootNode = CurrentBuddy.Talent.GetRootNode(group);
		if (rootNode != null)
		{
			_loop = 0;
			Graph = rootNode.Data.graph;
			AddChildrenToList(rootNode, ref listNode);
			listNode.Sort((TalentNode x, TalentNode y) => x.Data.ID - y.Data.ID);
		}
	}

	private void AddChildrenToList(TalentNode parent, ref List<TalentNode> listNode)
	{
		if (_loop > SAFE_LOOP || parent == null)
		{
			return;
		}
		listNode.Add(parent);
		_loop++;
		if (parent.Children == null)
		{
			return;
		}
		for (int i = 0; i < parent.Children.Count; i++)
		{
			if (!listNode.Contains(parent.Children.get_Item(i)))
			{
				AddChildrenToList(parent.Children.get_Item(i), ref listNode);
			}
		}
	}

	private void RemoveChildrenFromCache(TalentNode parent)
	{
		if (_loop > SAFE_LOOP || parent == null)
		{
			return;
		}
		_listLearn.Remove(parent.Data.ID);
		_loop++;
		if (parent.Children != null)
		{
			for (int i = 0; i < parent.Children.Count; i++)
			{
				RemoveChildrenFromCache(parent.Children.get_Item(i));
			}
		}
	}

	public void Reset()
	{
		_loop = 0;
	}

	public void Dispose()
	{
		CurrentBuddy = null;
		Talent = null;
		_loop = 0;
		for (int i = 0; i < _arrTalentNodes.Length; i++)
		{
			_arrTalentNodes[i].Clear();
		}
		_listLearn.Clear();
		_listLearn = null;
	}
}
