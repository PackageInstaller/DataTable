using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph.AzurGraph;

public class AzurBehaviourTreeGraph : AzurBaseGraph
{
	private AssetOperation m_Operation;

	private BehaviourTree m_BehaviourTree;

	private Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> m_LoadCb;

	protected override void OnCreateGraph(string graphPath)
	{
		if (m_AsyncLoad)
		{
			m_Operation = AssetManager.Instance.LoadAssetAsync<BehaviourTree>(graphPath, EAssetOperationModule.World, OnGraphLoaded, m_LoadPriority);
			return;
		}
		m_Operation = AssetManager.Instance.LoadAssetSync<BehaviourTree>(graphPath, EAssetOperationModule.World);
		OnGraphLoaded(m_Operation);
	}

	private void OnGraphLoaded(AssetOperation operation)
	{
		BehaviourTree asset = operation.GetAsset<BehaviourTree>();
		if (asset == null)
		{
			MJLog.LogError("行为树资源加载失败（拿到 null），路径: {0}", GetGraphPath(), ELogModule.Graph);
		}
		m_BehaviourTree = asset;
		m_LoadCb?.Invoke(asset);
		m_Operation.Dispose();
		m_Operation = default;
	}

	public override void LoadGraphAsync(Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> callback)
	{
		if (m_BehaviourTree != null)
		{
			callback(m_BehaviourTree);
		}
		else
		{
			m_LoadCb = callback;
		}
	}

	protected override bool OnGetGraph(out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = m_BehaviourTree;
		return m_BehaviourTree != null;
	}

	protected override void OnReleaseGraph()
	{
		m_BehaviourTree = null;
		m_LoadCb = null;
		m_Operation.Dispose();
		m_Operation = default;
	}
}
