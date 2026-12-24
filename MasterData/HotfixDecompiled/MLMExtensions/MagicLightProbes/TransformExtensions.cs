namespace MagicLightProbes
{
	public static class TransformExtensions
	{
		public static bool MLP_IsVisibleFrom(this Transform transform, Camera camera)
		{
			return GeometryUtility.TestPlanesAABB(bounds: new Bounds(transform.position, transform.localScale), planes: GeometryUtility.CalculateFrustumPlanes(camera));
		}
	}
}
