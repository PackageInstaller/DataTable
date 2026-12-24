namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class Texture3DParameter : VolumeParameter<Texture>
	{
		public Texture3DParameter(Texture value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1804))
			{
				return WrappersManagerImpl.GetPatch(1804).__Gen_Wrap_18(this);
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
