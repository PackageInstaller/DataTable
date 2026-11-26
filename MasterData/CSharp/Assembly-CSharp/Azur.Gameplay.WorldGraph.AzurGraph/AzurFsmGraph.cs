using System;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

namespace Azur.Gameplay.WorldGraph.AzurGraph;

public class AzurFsmGraph : AzurBaseGraph
{
	private FSM m_Fsm;

	private string m_FsmName;

	private Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> m_LoadCb;

	private AssetOperation m_AssetHandle;

	protected override void OnCreateGraph(string graphPath)
	{
		m_FsmName = graphPath;
		if (m_AsyncLoad)
		{
			m_AssetHandle = AssetManager.Instance.LoadAssetAsync<FSM>(graphPath, EAssetOperationModule.World, OnFsmAssetLoaded, m_LoadPriority);
			return;
		}
		m_AssetHandle = AssetManager.Instance.LoadAssetSync<FSM>(graphPath, EAssetOperationModule.World);
		OnFsmAssetLoaded(m_AssetHandle);
	}

	public override void LoadGraphAsync(Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> callback)
	{
		if (m_Fsm != null)
		{
			callback(m_Fsm);
		}
		else
		{
			m_LoadCb = callback;
		}
	}

	private void OnFsmAssetLoaded(AssetOperation operation)
	{
		FSM asset = operation.GetAsset<FSM>();
		m_Fsm = asset;
		if (m_LoadCb != null)
		{
			m_LoadCb?.Invoke(m_Fsm);
		}
		m_AssetHandle.Dispose();
		m_AssetHandle = default;
	}

	protected override bool OnGetGraph(out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graph = m_Fsm;
		return m_Fsm != null;
	}

	protected override void OnReleaseGraph()
	{
		m_Fsm = null;
		m_LoadCb = null;
		m_AssetHandle.Dispose();
		m_AssetHandle = default;
	}
}
