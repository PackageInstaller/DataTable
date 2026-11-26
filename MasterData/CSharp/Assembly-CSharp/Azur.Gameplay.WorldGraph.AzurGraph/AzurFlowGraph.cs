using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph.AzurGraph;

public class AzurFlowGraph : AzurBaseGraph
{
	private AssetOperation m_Operation;

	private FlowScript m_FlowScript;

	private Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> m_LoadCb;

	protected override void OnCreateGraph(string graphPath)
	{
		if (m_AsyncLoad)
		{
			m_Operation = AssetManager.Instance.LoadAssetAsync<FlowScript>(graphPath, EAssetOperationModule.World, OnGraphLoaded, m_LoadPriority);
			return;
		}
		m_Operation = AssetManager.Instance.LoadAssetSync<FlowScript>(graphPath, EAssetOperationModule.World);
		OnGraphLoaded(m_Operation);
	}

	private void OnGraphLoaded(AssetOperation operation)
	{
		FlowScript asset = operation.GetAsset<FlowScript>();
		if (asset == null)
		{
			MJLog.LogError("蓝图资源加载失败（拿到 null），路径: {0}", GetGraphPath(), ELogModule.Graph);
		}
		m_FlowScript = asset;
		m_LoadCb?.Invoke(m_FlowScript);
		m_Operation.Dispose();
		m_Operation = default;
	}

	public override void LoadGraphAsync(Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> callback)
	{
		if (m_FlowScript != null)
		{
			callback(m_FlowScript);
		}
		else
		{
			m_LoadCb = callback;
		}
	}

	protected override void OnReleaseGraph()
	{
		m_FlowScript = null;
		m_LoadCb = null;
		m_Operation.Dispose();
		m_Operation = default;
	}

	protected override bool OnGetGraph(out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = m_FlowScript;
		return m_FlowScript != null;
	}
}
