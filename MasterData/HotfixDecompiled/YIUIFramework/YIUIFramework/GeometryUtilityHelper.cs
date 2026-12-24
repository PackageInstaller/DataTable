namespace YIUIFramework
{
	public static class GeometryUtilityHelper
	{
		private static readonly Action<Plane[], Matrix4x4> ExtractPlanesDelegate;

		static GeometryUtilityHelper()
		{
			MethodInfo method = typeof(GeometryUtility).GetMethod("Internal_ExtractPlanes", BindingFlags.Static | BindingFlags.NonPublic);
			if (method != null)
			{
				ExtractPlanesDelegate = (Action<Plane[], Matrix4x4>)Delegate.CreateDelegate(typeof(Action<Plane[], Matrix4x4>), method, throwOnBindFailure: false);
			}
		}

		[IDTag(1)]
		public static void ExtractPlanes(Plane[] planes, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2440))
			{
				WrappersManagerImpl.GetPatch(2440).__Gen_Wrap_12(planes, camera);
				return;
			}
			Matrix4x4 worldToProjectionMatrix = camera.projectionMatrix * camera.worldToCameraMatrix;
			ExtractPlanes(planes, worldToProjectionMatrix);
		}

		[IDTag(0)]
		public static void ExtractPlanes(Plane[] planes, Matrix4x4 worldToProjectionMatrix)
		{
			if (WrappersManagerImpl.IsPatched(2441))
			{
				WrappersManagerImpl.GetPatch(2441).__Gen_Wrap_459(planes, worldToProjectionMatrix);
			}
			else if (ExtractPlanesDelegate != null)
			{
				ExtractPlanesDelegate(planes, worldToProjectionMatrix);
			}
			else
			{
				GeometryUtility.CalculateFrustumPlanes(worldToProjectionMatrix, planes);
			}
		}
	}
}
