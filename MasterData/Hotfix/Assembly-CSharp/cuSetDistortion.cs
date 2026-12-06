using Naninovel;
using UnityEngine;

public class cuSetDistortion : Command
{
	public BooleanParameter open;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		ICameraManager service = Engine.GetService<ICameraManager>();
		if (service != null && service.Camera != null)
		{
			Camera camera = service.Camera;
			camera.SetRenderFeatureActive(ScenarioManager.POST_EFFECT_DISTORTION1, open.HasValue && open.Value);
			camera.SetRenderFeatureActive(ScenarioManager.POST_EFFECT_DISTORTION2, open.HasValue && open.Value);
		}
		return UniTask.CompletedTask;
	}
}
