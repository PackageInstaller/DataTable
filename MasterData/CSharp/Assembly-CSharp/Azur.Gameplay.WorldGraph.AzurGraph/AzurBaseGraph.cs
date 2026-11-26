using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using YooAsset;

namespace Azur.Gameplay.WorldGraph.AzurGraph;

public abstract class AzurBaseGraph : IAzurGraph, IClass
{
	private string m_GraphPath;

	private int m_Id;

	private int m_ConfigId;

	protected LoadPriority m_LoadPriority = LoadPriority.High;

	protected bool m_AsyncLoad = true;

	protected int GetId => m_Id;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void CreateGraph(int configId, string graphPath, LoadPriority priority = LoadPriority.High, bool asyncLoad = true)
	{
		m_ConfigId = configId;
		m_GraphPath = graphPath;
		m_LoadPriority = priority;
		m_AsyncLoad = asyncLoad;
		OnCreateGraph(graphPath);
	}

	public void SetId(int id)
	{
		m_Id = id;
	}

	protected int GetConfigID()
	{
		return m_ConfigId;
	}

	public string GetGraphPath()
	{
		return m_GraphPath;
	}

	protected virtual void OnCreateGraph(string graphPath)
	{
	}

	public bool GetGraph(out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		return OnGetGraph(out graph);
	}

	public virtual void LoadGraphAsync(Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> callback)
	{
	}

	protected virtual bool OnGetGraph(out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = null;
		return false;
	}

	public void ReleaseGraph()
	{
		OnReleaseGraph();
		m_Id = 0;
		m_GraphPath = string.Empty;
		m_ConfigId = 0;
		m_LoadPriority = LoadPriority.High;
		m_AsyncLoad = true;
	}

	protected virtual void OnReleaseGraph()
	{
	}

	public void OnReset()
	{
		OnReleaseGraph();
		m_Id = 0;
		m_GraphPath = string.Empty;
		m_ConfigId = 0;
		m_LoadPriority = LoadPriority.High;
		m_AsyncLoad = true;
	}
}
