using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class DDGMgr : MonoBehaviour
{
	public static readonly string DDG_OBJECT_TAG = "DDGO";

	private DungeonDesignGraph _nowGraph;

	private Dictionary<string, GameObject> _dictGraphReferencedObject = new Dictionary<string, GameObject>();

	private bool _inited;

	private void Awake()
	{
		initNodeObject();
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(sig_Dungeon__EndConditionResult);
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__update>(sig_DungeonDesignGraph_update);
	}

	private void OnDestroy()
	{
		destroyNowDungeonDesignGraph();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(sig_Dungeon__EndConditionResult);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__update>(sig_DungeonDesignGraph_update);
	}

	private void Update()
	{
		if (!(_nowGraph == null) && !_nowGraph.UpdateMe())
		{
			destroyNowDungeonDesignGraph();
		}
	}

	public string GetNowGraphIndexString()
	{
		string result = "NA";
		if (_nowGraph != null)
		{
			result = "";
			for (int i = 0; i < _nowGraph.ListCurrentNode.Count; i++)
			{
				DDGN dDGN = _nowGraph.ListCurrentNode.get_Item(i);
				result += _nowGraph.GetMyCount(dDGN);
				if (dDGN is DDGN_do)
				{
					DDGN_do dDGN_do = dDGN as DDGN_do;
					result += "(";
					for (int j = 0; j < dDGN_do.ListElement.Count; j++)
					{
						result += dDGN_do.ListElement.get_Item(j).MyType;
						if (j != dDGN_do.ListElement.Count - 1)
						{
							result += "  ";
						}
					}
					result += ")";
				}
				else if (dDGN is DDGN_wait)
				{
					DDGN_wait dDGN_wait = dDGN as DDGN_wait;
					result += "(";
					for (int k = 0; k < dDGN_wait.ListElement.Count; k++)
					{
						result += dDGN_wait.ListElement.get_Item(k).MyType;
						if (k != dDGN_wait.ListElement.Count - 1)
						{
							result += " ";
						}
					}
					result += ")";
				}
				result = ((i == _nowGraph.ListCurrentNode.Count - 1) ? (result + " | ") : (result + " - "));
			}
			result = result + " / " + _nowGraph.nodes.Count;
		}
		return result;
	}

	public GameObject GetNodeObject(string in_name)
	{
		initNodeObject();
		if (!string.IsNullOrEmpty(in_name) && _dictGraphReferencedObject.ContainsKey(in_name))
		{
			return _dictGraphReferencedObject.get_Item(in_name);
		}
		return null;
	}

	public bool SetNodeObject(GameObject in_obj)
	{
		if (in_obj == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(in_obj.name))
		{
			return false;
		}
		if (_dictGraphReferencedObject.ContainsKey(in_obj.name))
		{
			if (_dictGraphReferencedObject.get_Item(in_obj.name) != in_obj)
			{
				_dictGraphReferencedObject.set_Item(in_obj.name, in_obj);
			}
		}
		else
		{
			_dictGraphReferencedObject.Add(in_obj.name, in_obj);
		}
		return true;
	}

	public void CreateNowDungeonDesignGraph(string in_graphName)
	{
		if (_nowGraph != null)
		{
			destroyNowDungeonDesignGraph();
		}
		DungeonDesignGraph dungeonDesignGraph = Singleton<AssetsManager>.Get().Load<DungeonDesignGraph>(in_graphName);
		if (dungeonDesignGraph == null)
		{
			Debug.LogError("load DDG fail: " + in_graphName);
			return;
		}
		_nowGraph = (DungeonDesignGraph)dungeonDesignGraph.Copy();
		if (_nowGraph != null)
		{
			_nowGraph.InitMe();
		}
	}

	public BoxCollider GetNowDungeonDesignGraphBaseCollider()
	{
		if (_nowGraph != null)
		{
			return _nowGraph.BaseCollider;
		}
		return null;
	}

	private void initNodeObject()
	{
		if (_inited)
		{
			return;
		}
		_inited = true;
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tag == DDG_OBJECT_TAG)
			{
				string text = componentsInChildren[i].gameObject.name;
				if (!string.IsNullOrEmpty(text) && !_dictGraphReferencedObject.ContainsKey(text))
				{
					_dictGraphReferencedObject.Add(text, componentsInChildren[i].gameObject);
				}
			}
		}
	}

	private void destroyNowDungeonDesignGraph()
	{
		if (_nowGraph != null)
		{
			_nowGraph.Dispose();
			Object.Destroy(_nowGraph);
			_nowGraph = null;
		}
	}

	private void sig_Dungeon__EndConditionResult(bool win, int conditionFlag)
	{
		destroyNowDungeonDesignGraph();
	}

	private void sig_DungeonDesignGraph_update()
	{
		if (_nowGraph != null)
		{
			_nowGraph.UpdateMe();
		}
	}
}
