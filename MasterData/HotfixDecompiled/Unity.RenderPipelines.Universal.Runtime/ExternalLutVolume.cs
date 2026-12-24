[Serializable]
[VolumeComponentMenu("Custom/ExternalLut")]
public class ExternalLutVolume : VolumeComponent, IPostProcessComponent
{
	public BoolParameter useExternalLut = new BoolParameter(value: false);

	public TextureParameter externalLut = new TextureParameter(null);

	public bool IsActive()
	{
		if (WrappersManagerImpl.IsPatched(2))
		{
			return WrappersManagerImpl.GetPatch(2).__Gen_Wrap_0(this);
		}
		if (useExternalLut.value)
		{
			return externalLut.value != null;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		if (WrappersManagerImpl.IsPatched(3))
		{
			return WrappersManagerImpl.GetPatch(3).__Gen_Wrap_0(this);
		}
		return true;
	}
}
