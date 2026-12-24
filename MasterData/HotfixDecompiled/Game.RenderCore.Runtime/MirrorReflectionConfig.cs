[Serializable]
public class MirrorReflectionConfig
{
	public bool enable;

	public bool simplePass;

	public LayerMask layer;

	public float renderScale;

	[Tooltip("反射里不画 Outline 和 CharacterEye Pass")]
	[PlatformOverridable]
	public bool skipOutlineAndEye;

	[Tooltip("忽略场景标记的 ForceFullResolution")]
	[PlatformOverridable]
	public bool ignoreForceFullResolution;

	public MirrorReflectionConfig()
	{
		enable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		simplePass = (byte)(0) != 0;
		renderScale = 1671585825;
	}
}
