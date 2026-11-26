using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldGraph.AzurGraph;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph;

public class GraphManager
{
	private AzurGraphFactory m_Factory;

	private Dictionary<int, IAzurGraph> m_UseAzurGraphDict = new Dictionary<int, IAzurGraph>();

	private static int m_rid;

	public uint objIndex { get; set; }

	public int version { get; set; }

	private static int m_getRid()
	{
		m_rid++;
		return m_rid;
	}

	public void Init()
	{
		m_Factory = new AzurGraphFactory();
		m_Factory.Init();
		TypeConverter.customConverter -= TypeConverterOnCustomConverter;
		TypeConverter.customConverter += TypeConverterOnCustomConverter;
	}

	private Func<object, object> TypeConverterOnCustomConverter(Type fromType, Type toType)
	{
		if ((fromType == typeof(int) || fromType == typeof(float)) && toType.IsEnum)
		{
			return (object value) => (int)value;
		}
		return null;
	}

	public bool GetAzurGraph(AzurGraphCreateDataBase data, out int graphRid)
	{
		graphRid = 0;
		if (!GetAzurGraph(data.GetGraphPath, out var azurGraph))
		{
			azurGraph = m_Factory.CreateGraph(data);
			if (azurGraph == null)
			{
				return false;
			}
		}
		graphRid = m_getRid();
		azurGraph.SetId(graphRid);
		AddAzurGraphToUse(graphRid, data, azurGraph);
		return true;
	}

	public bool CreateGraph(string graphPath, out int graphRid)
	{
		graphRid = 0;
		return false;
	}

	private bool AddUseList(int graphRid, string path, Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		return false;
	}

	private bool AddAzurGraphToUse(int graphRid, AzurGraphCreateDataBase data, IAzurGraph azurGraph)
	{
		if (m_UseAzurGraphDict.TryGetValue(graphRid, out var value))
		{
			value.ReleaseGraph();
			m_UseAzurGraphDict.Remove(graphRid);
		}
		m_UseAzurGraphDict.Add(graphRid, azurGraph);
		return true;
	}

	public bool OnDispose()
	{
		return true;
	}

	public bool GetGraph(int graphRid, out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = null;
		return false;
	}

	public bool ReleaseGraph(int graphRid)
	{
		if (!GetAzurGraph(graphRid, out var azurGraph))
		{
			return false;
		}
		m_UseAzurGraphDict.Remove(graphRid);
		azurGraph.ReleaseGraph();
		m_Factory.RecycleGraph(azurGraph);
		return true;
	}

	protected virtual bool CreateGraph(string graphPath, out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = null;
		return false;
	}

	private bool GetGraph(string graphPath, out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = null;
		return true;
	}

	public bool GetAzurGraph(int graphId, out IAzurGraph azurGraph)
	{
		return m_UseAzurGraphDict.TryGetValue(graphId, out azurGraph);
	}

	private bool GetAzurGraph(string graphPath, out IAzurGraph azurGraph)
	{
		azurGraph = null;
		return false;
	}

	private bool AddGraphToCache(string graphPath, Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		return true;
	}

	private bool AddAzurGraphToCache(IAzurGraph azurGraph)
	{
		return true;
	}

	public string GetGraphPath(int id)
	{
		return OnGetGraphPath(id);
	}

	protected virtual string OnGetGraphPath(int id)
	{
		return null;
	}

	public void OnReset()
	{
		if (m_UseAzurGraphDict != null)
		{
			foreach (KeyValuePair<int, IAzurGraph> item in m_UseAzurGraphDict)
			{
				item.Value.ReleaseGraph();
			}
			m_UseAzurGraphDict.Clear();
		}
		m_Factory.OnReset();
		m_Factory = null;
	}
}
