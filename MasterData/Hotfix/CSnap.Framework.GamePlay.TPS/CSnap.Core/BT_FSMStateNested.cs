using System.Collections.Generic;
using NodeCanvas.Framework;
using NodeCanvas.Framework.Internal;
using UnityEngine;

namespace CSnap.Core;

public abstract class BT_FSMStateNested<T> : BT_FSMState, IGraphAssignable<T>, IGraphAssignable, IGraphElement where T : Graph
{
	[SerializeField]
	private List<BBMappingParameter> _variablesMap;

	public abstract T subGraph { get; set; }

	public abstract BBParameter subGraphParameter { get; }

	public T currentInstance { get; set; }

	public Dictionary<Graph, Graph> instances { get; set; }

	public List<BBMappingParameter> variablesMap
	{
		get
		{
			return _variablesMap;
		}
		set
		{
			_variablesMap = value;
		}
	}

	Graph IGraphAssignable.subGraph
	{
		get
		{
			return subGraph;
		}
		set
		{
			subGraph = (T)value;
		}
	}

	Graph IGraphAssignable.currentInstance
	{
		get
		{
			return currentInstance;
		}
		set
		{
			currentInstance = (T)value;
		}
	}
}
