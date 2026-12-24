namespace VGame.Mono.Graphics
{
	[Serializable]
	public class TunnelBendProbeGroupPose
	{
		public string path;

		public Vector3[] modulePositions = Array.Empty<Vector3>();

		[NonSerialized]
		internal Vector3[] bentPositions;
	}
}
