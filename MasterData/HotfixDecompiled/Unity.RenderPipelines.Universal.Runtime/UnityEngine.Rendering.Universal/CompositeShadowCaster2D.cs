namespace UnityEngine.Rendering.Universal
{
	[AddComponentMenu("Rendering/2D/Composite Shadow Caster 2D")]
	[ExecuteInEditMode]
	[MovedFrom("UnityEngine.Experimental.Rendering.Universal")]
	public class CompositeShadowCaster2D : ShadowCasterGroup2D
	{
		protected void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(853))
			{
				WrappersManagerImpl.GetPatch(853).__Gen_Wrap_1(this);
			}
			else
			{
				ShadowCasterGroup2DManager.AddGroup(this);
			}
		}

		protected void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(857))
			{
				WrappersManagerImpl.GetPatch(857).__Gen_Wrap_1(this);
			}
			else
			{
				ShadowCasterGroup2DManager.RemoveGroup(this);
			}
		}
	}
}
