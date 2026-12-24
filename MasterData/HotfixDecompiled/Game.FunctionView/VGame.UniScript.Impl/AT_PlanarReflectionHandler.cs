namespace VGame.UniScript.Impl
{
	public class AT_PlanarReflectionHandler : ASimpleTaskHandler<AT_PlanarReflection>
	{
		protected override void OnExecute(AT_PlanarReflection task)
		{
			MirrorReflectionRenderFeature.RuntimePlaneOffsetAddOverride = task.clipPlaneOffset;
		}
	}
}
