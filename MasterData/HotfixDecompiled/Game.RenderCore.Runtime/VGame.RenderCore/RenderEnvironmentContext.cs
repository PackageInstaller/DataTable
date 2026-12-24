namespace VGame.RenderCore
{
	public class RenderEnvironmentContext
	{
		public RenderEnvironmentManager Manager { get; }

		public RenderEnvironmentProfile Profile { get; }

		public GameObject Owner { get; }

		public Transform Root { get; }

		public Camera Camera { get; }

		public Light MainLight { get; }

		public Volume Volume { get; }

		public bool HasMainLight => (UnityEngine.Object)(((RenderEnvironmentContext)(this)).MainLight) != (UnityEngine.Object)(null);

		public bool HasCamera => (UnityEngine.Object)(((RenderEnvironmentContext)(this)).Camera) != (UnityEngine.Object)(null);

		public bool HasVolume => (UnityEngine.Object)(((RenderEnvironmentContext)(this)).Volume) != (UnityEngine.Object)(null);

		public RenderEnvironmentContext(RenderEnvironmentManager manager, RenderEnvironmentProfile profile, GameObject owner, Transform root, Camera camera, Light mainLight, Volume volume)
		{
			Manager = manager;
			Profile = profile;
			Owner = owner;
			Root = root;
			Camera = camera;
			MainLight = mainLight;
			Volume = volume;
		}

		public void SetMainLightColor(Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Light)(((RenderEnvironmentContext)(this)).MainLight)).color = (color);
					return;
				}
				if ((UnityEngine.Object)(((RenderEnvironmentContext)(this)).MainLight) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetMainLightIntensity(float intensity)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((RenderEnvironmentContext)(this)).MainLight) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Light)(((RenderEnvironmentContext)(this)).MainLight)).intensity = (intensity);
					return;
				}
				num = 0;
			}
		}

		public void SetMainLightRotation(Quaternion rotation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((RenderEnvironmentContext)(this)).MainLight) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Transform)(((UnityEngine.Component)(((RenderEnvironmentContext)(this)).MainLight)).transform)).rotation = (rotation);
					return;
				}
				num = 0;
			}
		}

		public unsafe void SetSkybox(Material skybox)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetSkybox((Material)(skybox));
		}

		public void FlushAmbient()
		{
			VGameSceneLightingSettings.FlushAmbient();
		}

		public unsafe void SetAmbientMode(AmbientMode mode)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetAmbientMode((AmbientMode)((int)mode));
		}

		public unsafe void SetAmbientLight(Color color)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetAmbientLight((color));
		}

		public unsafe void SetAmbientSkyColor(Color color)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetAmbientSkyColor((color));
		}

		public unsafe void SetAmbientEquatorColor(Color color)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetAmbientEquatorColor((color));
		}

		public unsafe void SetAmbientGroundColor(Color color)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetAmbientGroundColor((color));
		}

		public unsafe void SetAmbientIntensity(float intensity)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetAmbientIntensity((intensity));
		}

		public unsafe void SetDefaultReflectionMode(DefaultReflectionMode mode)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetDefaultReflectionMode((DefaultReflectionMode)((int)mode));
		}

		public unsafe void SetReflectionIntensity(float intensity)
		{
			((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VGameSceneLightingSettings.GetSceneAmbinetData())))->SetReflectionIntensity((intensity));
		}

		public void SetFog(bool enabled, Color color, float density)
		{
			RenderSettings.fog = ((enabled ? ((byte)1) : ((byte)0))) != 0;
			RenderSettings.fogColor = (color);
			RenderSettings.fogDensity = (density);
		}

		public void SetGlobalFloat(int propertyId, float value)
		{
			Shader.SetGlobalFloat((propertyId), (value));
		}

		public void SetGlobalColor(int propertyId, Color value)
		{
			Shader.SetGlobalColor((propertyId), (value));
		}

		public void SetGlobalVector(int propertyId, Vector4 value)
		{
			Shader.SetGlobalVector((propertyId), (value));
		}

		public void SetGlobalTexture(int propertyId, Texture value)
		{
			Shader.SetGlobalTexture((propertyId), (Texture)(value));
		}
	}
}
