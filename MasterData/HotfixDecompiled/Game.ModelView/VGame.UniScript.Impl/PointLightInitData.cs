namespace VGame.UniScript.Impl
{
	[CreateAssetMenu(fileName = "PointLightInitData", menuName = "ScriptableObjects/PointLightInitData", order = 1)]
	public class PointLightInitData : ScriptableObject
	{
		public Color color;

		public float range;

		public float intensity;

		public LightShadows shadows;

		public float shadowStrength;

		public LightShadowResolution shadowResolution;

		public float shadowBias;

		public float shadowNormalBias;

		public float shadowNearPlane;

		public Vector3 localPosition;

		public Vector3 localRotation;
	}
}
