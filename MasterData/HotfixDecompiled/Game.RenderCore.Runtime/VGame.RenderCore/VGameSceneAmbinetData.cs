namespace VGame.RenderCore
{
	[Serializable]
	public struct VGameSceneAmbinetData
	{
		[SerializeField]
		public AmbientMode AmbientMode;

		[SerializeField]
		public DefaultReflectionMode DefaultReflectionMode;

		[SerializeField]
		public float AmbientIntensity;

		[SerializeField]
		public float ReflectionIntensity;

		[SerializeField]
		public Material SkyBox;

		[SerializeField]
		public Color AmbientEquatorColor;

		[SerializeField]
		public Color AmbientGroundColor;

		[SerializeField]
		public Color AmbientLight;

		[SerializeField]
		public Color AmbientSkyColor;

		public bool Dirty;

		public void SetSkybox(Material skybox)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					SkyBox = skybox;
					Dirty = (byte)(1) != 0;
					return;
				}
				if ((UnityEngine.Object)(SkyBox) != (UnityEngine.Object)(skybox))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetAmbientMode(AmbientMode mode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (AmbientMode != mode)
					{
						break;
					}
					return;
				case 1:
					AmbientMode = mode;
					Dirty = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public void SetAmbientLight(Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					AmbientLight = color;
					Dirty = (byte)(1) != 0;
					return;
				}
				if ((AmbientLight) != (color))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetAmbientSkyColor(Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					AmbientSkyColor = color;
					Dirty = (byte)(1) != 0;
					return;
				}
				if ((AmbientSkyColor) != (color))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetAmbientEquatorColor(Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					AmbientEquatorColor = color;
					Dirty = (byte)(1) != 0;
					return;
				}
				if ((AmbientEquatorColor) != (color))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetAmbientGroundColor(Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((AmbientGroundColor) != (color))
					{
						break;
					}
					return;
				case 1:
					AmbientGroundColor = color;
					Dirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 1;
			}
		}

		public void SetAmbientIntensity(float intensity)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Mathf.Approximately((AmbientIntensity), (intensity)))
					{
						break;
					}
					return;
				case 1:
					AmbientIntensity = intensity;
					Dirty = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public void SetDefaultReflectionMode(DefaultReflectionMode mode)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					DefaultReflectionMode = mode;
					Dirty = (byte)(1) != 0;
					return;
				}
				if (DefaultReflectionMode != mode)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetReflectionIntensity(float intensity)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Mathf.Approximately((ReflectionIntensity), (intensity)))
					{
						break;
					}
					return;
				case 0:
					ReflectionIntensity = intensity;
					Dirty = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}
	}
}
