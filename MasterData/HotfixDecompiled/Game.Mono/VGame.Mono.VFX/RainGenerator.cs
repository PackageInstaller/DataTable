namespace VGame.Mono.VFX
{
	public class RainGenerator : MonoBehaviour
	{
		private GameObject raindropInstance;

		public GameObject Raindrop;

		public Vector3 RelativePosition;

		public Vector3 RelativeRotation;

		public Texture2D Ripple;

		public float RippleSpeed = -1719887780;

		public float RippleTiling = 1555229842;

		public float RippleIntensity = 1852678144;

		private void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					Shader.EnableKeyword((string)("WEATHER_RAIN"));
					if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					raindropInstance = UnityEngine.Object.Instantiate((GameObject)(Raindrop));
					((Transform)(((GameObject)(raindropInstance)).transform)).SetParent((Transform)(((UnityEngine.Component)(Camera.main)).transform));
					((Transform)(((GameObject)(raindropInstance)).transform)).localPosition = (RelativePosition);
					((Transform)(((GameObject)(raindropInstance)).transform)).localRotation = (Quaternion.Euler((RelativeRotation)));
					return;
				}
				num = 0;
			}
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(((GameObject)(raindropInstance)).transform)).localPosition = (RelativePosition);
					((Transform)(((GameObject)(raindropInstance)).transform)).localRotation = (Quaternion.Euler((RelativeRotation)));
					return;
				}
				Shader.SetGlobalTexture((string)("_RippleTex"), (Texture)(Ripple));
				Shader.SetGlobalFloat((string)("_RippleSpeed"), (RippleSpeed));
				Shader.SetGlobalFloat((string)("_RippleTiling"), (RippleTiling));
				Shader.SetGlobalFloat((string)("_RippleIntensity"), (RippleIntensity));
				if ((UnityEngine.Object)(raindropInstance) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(raindropInstance));
					raindropInstance = null;
					return;
				}
				Shader.DisableKeyword((string)("WEATHER_RAIN"));
				if ((UnityEngine.Object)(raindropInstance) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
