[Serializable]
public struct StoragedLightBakingOutputInfo
{
	[Tooltip("Light在prefab中的路径")]
	public string lightPath;

	public int componentIndex;

	public VGameLightBakingOutputData bakingOutput;
}
