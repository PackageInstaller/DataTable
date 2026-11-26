using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadAsyncComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadAsyncComponent";

	public static PreloadAsyncComponent Create(int entityID, int configID)
	{
		PreloadAsyncComponent preloadAsyncComponent = ClassManager.Get<PreloadAsyncComponent>();
		preloadAsyncComponent.EntityID = entityID;
		preloadAsyncComponent.configID = configID;
		return preloadAsyncComponent;
	}
}
