namespace RadiantGI.Universal
{
	[ExecuteInEditMode]
	public class RadiantProbe : MonoBehaviour
	{
		private ReflectionProbe probe;

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(3015))
			{
				WrappersManagerImpl.GetPatch(3015).__Gen_Wrap_1(this);
				return;
			}
			probe = GetComponent<ReflectionProbe>();
			RadiantRenderFeature.RegisterReflectionProbe(probe);
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(3017))
			{
				WrappersManagerImpl.GetPatch(3017).__Gen_Wrap_1(this);
			}
			else
			{
				RadiantRenderFeature.UnregisterReflectionProbe(probe);
			}
		}
	}
}
