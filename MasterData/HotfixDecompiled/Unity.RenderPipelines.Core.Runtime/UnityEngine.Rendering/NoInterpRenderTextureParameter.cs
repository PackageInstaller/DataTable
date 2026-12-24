namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpRenderTextureParameter : VolumeParameter<RenderTexture>
	{
		public NoInterpRenderTextureParameter(RenderTexture value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1806))
			{
				return WrappersManagerImpl.GetPatch(1806).__Gen_Wrap_18(this);
			}
			int result = base.GetHashCode();
			if (value != null)
			{
				result = 23 * CoreUtils.GetTextureHash(value);
			}
			return result;
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return GetHashCode();
		}
	}
}
