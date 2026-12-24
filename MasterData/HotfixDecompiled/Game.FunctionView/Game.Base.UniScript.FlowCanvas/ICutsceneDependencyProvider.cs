namespace Game.Base.UniScript.FlowCanvas
{
	public interface ICutsceneDependencyProvider
	{
		CutsceneResourceManifest GetCutsceneDependencies(CutsceneNodeBase nodeBase, List<string> lstRes, List<Func<ETTask>> lstExtra);
	}
}
