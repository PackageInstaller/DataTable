namespace MagicLightProbes
{
	[ExecuteInEditMode]
	[HelpURL("https://motion-games-studio.gitbook.io/magic-light-probes/system-components/mlp-combined-volume")]
	public class MLPCombinedVolume : MonoBehaviour
	{
		[HideInInspector]
		public static MLPCombinedVolume Instance;

		[HideInInspector]
		public List<Vector3> customPositions = new List<Vector3>();

		[HideInInspector]
		public List<Vector3> customProbesToRemove = new List<Vector3>();

		[HideInInspector]
		public float distanceFromGeometry;

		[HideInInspector]
		public bool pressed;

		[HideInInspector]
		public MagicLightProbes magicLightProbes;

		public bool combined;

		public bool quickEditing;

		[HideInInspector]
		public LightProbeGroup targetProbeGroup;

		[HideInInspector]
		public static bool forceRecombine;

		[HideInInspector]
		public bool warningShow;

		[HideInInspector]
		public int prevProbesCount;
	}
}
