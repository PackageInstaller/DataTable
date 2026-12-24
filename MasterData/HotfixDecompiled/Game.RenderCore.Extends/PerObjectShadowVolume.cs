public class PerObjectShadowVolume : VolumeComponent, IPostProcessComponent
{
	[Serializable]
	public sealed class TextureSizeParameter : VolumeParameter<PerObjectShadowFeature.PerObjectShadowSettings.TextureSize>
	{
		public TextureSizeParameter(PerObjectShadowFeature.PerObjectShadowSettings.TextureSize value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	public BoolParameter specialControl = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);

	public ClampedIntParameter largeTileCount = new ClampedIntParameter(4, 2, 6, (byte)(0) != 0);

	public TextureSizeParameter largeRoleTextureSize = new TextureSizeParameter((PerObjectShadowFeature.PerObjectShadowSettings.TextureSize)512, (byte)(0) != 0);

	public ClampedIntParameter smallTileCount = new ClampedIntParameter(8, 4, ExprUtility.Multiply((-875938825), (1760768908)), (byte)(0) != 0);

	public TextureSizeParameter smallRoleTextureSize = new TextureSizeParameter((PerObjectShadowFeature.PerObjectShadowSettings.TextureSize)(256), (byte)(0) != 0);

	public ClampedFloatParameter shadowIntensity = new ClampedFloatParameter(1908845755, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter depthBias = new ClampedFloatParameter(128890694, -601172789, -1148162845, (byte)(0) != 0);

	public ClampedFloatParameter normalBias = new ClampedFloatParameter(943836882, 128890694, 454113491, (byte)(0) != 0);

	public bool IsActive()
	{
		return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}

	public bool IsTileCompatible()
	{
		return (byte)(1) != 0;
	}
}
