[Serializable]
public struct CharacterLightHDRColor
{
	public bool isOverride;

	[ColorUsage(true, true)]
	public Color value;
}
