namespace ShinySSRR
{
	[ExecuteAlways]
	public class ExcludeReflections : MonoBehaviour
	{
		[NonSerialized]
		public Renderer[] renderers;

		private void OnEnable()
		{
			((ExcludeReflections)(this)).Refresh();
			global::ShinySSRR.ShinySSRR.RegisterExcludeReflections((ExcludeReflections)(this));
		}

		private void OnDisable()
		{
			global::ShinySSRR.ShinySSRR.UnregisterExcludeReflections((ExcludeReflections)(this));
		}

		public void Refresh()
		{
			renderers = ((UnityEngine.Component)(this)).GetComponentsInChildren<Renderer>();
		}
	}
}
