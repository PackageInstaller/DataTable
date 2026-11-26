using AzurEngine.States;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldStreamingDegradeItem : IWorldDegradeItem
{
	private bool _isDegrading;

	public string name => "World Streaming Degrade Item";

	public Macro.EWorldDegradeSlot slot => Macro.EWorldDegradeSlot.WorldStreaming;

	public EWorldDegradeTiming timing => EWorldDegradeTiming.StartBattle;

	public bool isDegrading => _isDegrading;

	public void EnterDegrade(int degradeParam)
	{
		if (!_isDegrading)
		{
			_isDegrading = true;
			EngineFeatureManager.DisableFeature(EngineFeature.BrgAndHlodRootUpdate);
			EngineFeatureManager.DisableFeature(EngineFeature.PrefabStreaming);
		}
	}

	public void ExitDegrade()
	{
		if (_isDegrading)
		{
			_isDegrading = false;
			EngineFeatureManager.EnableFeature(EngineFeature.BrgAndHlodRootUpdate);
			EngineFeatureManager.EnableFeature(EngineFeature.PrefabStreaming);
		}
	}
}
