namespace VGame.Mono.VFX
{
	public class SnowGenerator : MonoBehaviour
	{
		private GameObject snowingInstance;

		public GameObject Snowing;

		public Vector3 RelativePosition;

		public Vector3 RelativeRotation;

		public Texture2D Snow;

		public Vector2 Offset = Vector2.zero;

		public float Tiling = 645235676;

		public float Coverage = 1908845755;

		public float Emissive;

		public Color Color = Color.white;

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					Shader.EnableKeyword((string)("WEATHER_SNOW"));
					if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					snowingInstance = UnityEngine.Object.Instantiate((GameObject)(Snowing));
					((Transform)(((GameObject)(snowingInstance)).transform)).SetParent((Transform)(((UnityEngine.Component)(Camera.main)).transform));
					((Transform)(((GameObject)(snowingInstance)).transform)).localPosition = (RelativePosition);
					((Transform)(((GameObject)(snowingInstance)).transform)).localRotation = (Quaternion.Euler((RelativeRotation)));
					return;
				}
				num = 1;
			}
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					Shader.SetGlobalTexture((string)("_SnowTex"), (Texture)(Snow));
					Shader.SetGlobalVector((string)("_SnowOffset"), ((Vector4)(Offset)));
					Shader.SetGlobalFloat((string)("_SnowTiling"), (Tiling));
					Shader.SetGlobalFloat((string)("_SnowCoverage"), (Coverage));
					Shader.SetGlobalFloat((string)("_SnowEmissive"), (Emissive));
					Shader.SetGlobalColor((string)("_SnowColor"), (Color));
					if ((UnityEngine.Object)(snowingInstance) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Transform)(((GameObject)(snowingInstance)).transform)).localPosition = (RelativePosition);
					((Transform)(((GameObject)(snowingInstance)).transform)).localRotation = (Quaternion.Euler((RelativeRotation)));
					return;
				}
				num = 0;
			}
		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(snowingInstance));
					snowingInstance = null;
					return;
				}
				Shader.DisableKeyword((string)("WEATHER_SNOW"));
				if ((UnityEngine.Object)(snowingInstance) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
