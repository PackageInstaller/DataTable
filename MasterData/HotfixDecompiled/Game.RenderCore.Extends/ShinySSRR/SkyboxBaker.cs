namespace ShinySSRR
{
	[ExecuteAlways]
	public class SkyboxBaker : MonoBehaviour
	{
		public static bool needSkyboxUpdate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private RenderTexture skyboxCubemap;

		private float lastSkyboxSnapshotTime;

		private ShinyScreenSpaceRaytracedReflections settings;

		private Camera cam;

		private void OnEnable()
		{
			needSkyboxUpdate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			cam = ((UnityEngine.Component)(this)).GetComponent<Camera>();
		}

		private void OnDestroy()
		{
			((SkyboxBaker)(this)).ReleaseSkyboxCubemap();
		}

		private void LateUpdate()
		{
			int num = 1;
			SkyboxBaker skyboxBaker3 = default;
			SkyboxBaker skyboxBaker4 = default;
			object obj2 = default;
			SkyboxBaker skyboxBaker = default;
			VolumeManager volumeManager2 = default;
			VolumeStack volumeStack = default;
			while (true)
			{
				SkyboxBaker skyboxBaker2;
				object obj;
				switch (num)
				{
				case 11:
					skyboxBaker2 = skyboxBaker3;
					obj = null;
					goto IL_0247;
				case 6:
					skyboxBaker4.settings = (ShinyScreenSpaceRaytracedReflections)obj2;
					if (!(UnityEngine.Object)(settings) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 8:
				{
					SkyboxBaker skyboxBaker5 = skyboxBaker;
					VolumeStack volumeStack2 = ((VolumeManager)(volumeManager2)).stack;
					if (volumeStack2 == null)
					{
						volumeStack = volumeStack2;
						skyboxBaker3 = skyboxBaker5;
						num = 11;
					}
					else
					{
						volumeStack = volumeStack2;
						skyboxBaker3 = skyboxBaker5;
						num = 3;
					}
					break;
				}
				case 7:
					if (!(((VolumeParameter<float>)(settings.skyboxIntensity)).value <= 1913848805))
					{
						num = 2;
						break;
					}
					return;
				case 10:
					needSkyboxUpdate = (byte)(0) != 0;
					((SkyboxBaker)(this)).UpdateSkyboxCubemap();
					return;
				case 3:
					skyboxBaker2 = skyboxBaker3;
					obj = ((VolumeStack)(volumeStack)).GetComponent<ShinyScreenSpaceRaytracedReflections>();
					goto IL_0247;
				case 9:
					skyboxBaker2 = skyboxBaker;
					obj = null;
					goto IL_0247;
				case 5:
					if (((VolumeParameter<SkyboxUpdateMode>)(settings.skyboxUpdateMode)).value == (SkyboxUpdateMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_0045;
				case 2:
					if (!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					if (Time.time - lastSkyboxSnapshotTime >= ((VolumeParameter<float>)(settings.skyboxUpdateInterval)).value)
					{
						num = 0;
						break;
					}
					goto IL_0045;
				case 12:
					if (((Camera)(cam)).cameraType == (CameraType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					return;
				case 0:
					lastSkyboxSnapshotTime = Time.time;
					needSkyboxUpdate = (byte)(1) != 0;
					goto IL_0045;
				default:
					{
						VolumeManager volumeManager = VolumeManager.instance;
						if (volumeManager == null)
						{
							volumeManager2 = volumeManager;
							skyboxBaker = this;
							num = 9;
						}
						else
						{
							volumeManager2 = volumeManager;
							skyboxBaker = this;
							num = 8;
						}
						break;
					}
					IL_0247:
					obj2 = obj;
					skyboxBaker4 = skyboxBaker2;
					num = 6;
					break;
					IL_0045:
					if (needSkyboxUpdate)
					{
						num = 12;
						break;
					}
					return;
				}
			}
		}

		private void ReleaseSkyboxCubemap()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(skyboxCubemap) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((RenderTexture)(skyboxCubemap)).Release();
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(skyboxCubemap));
					return;
				}
				num = 0;
			}
		}

		public void UpdateSkyboxCubemap()
		{
			int num = 1;
			int num2 = default;
			float num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Shader.SetGlobalTexture((ShaderParams.SkyboxCubemap), (Texture)(((VolumeParameter<Texture>)(settings.skyboxCustomCubemap)).value));
					return;
				case 2:
					if (((Texture)(skyboxCubemap)).width != num4)
					{
						goto IL_0050;
					}
					goto IL_0075;
				default:
					num = ((((VolumeParameter<SkyboxUpdateMode>)(settings.skyboxUpdateMode)).value == (SkyboxUpdateMode)2) ? 4 : 0);
					break;
				case 5:
					((SkyboxBaker)(this)).ReleaseSkyboxCubemap();
					skyboxCubemap = new RenderTexture(num4, num4, 0);
					((Texture)(skyboxCubemap)).dimension = (TextureDimension)(4);
					goto IL_0075;
				case 0:
					if ((UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					num2 = ((Camera)(cam)).cullingMask;
					num3 = ((Camera)(cam)).farClipPlane;
					((Camera)(cam)).cullingMask = (ExprUtility.Multiply((-1691519837), (0)));
					((Camera)(cam)).farClipPlane = (((Camera)(cam)).nearClipPlane + 1657413863);
					num4 = (int)Mathf.Pow((-1492999995), ((float)(((VolumeParameter<SkyboxResolution>)(settings.skyboxResolution)).value + (4))));
					num4 = Mathf.Clamp((num4), (16), (8192));
					if (!(UnityEngine.Object)(skyboxCubemap) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0050;
				case 3:
					{
						((Camera)(cam)).RenderToCubemap((RenderTexture)(skyboxCubemap));
						Shader.SetGlobalTexture((ShaderParams.SkyboxCubemap), (Texture)(skyboxCubemap));
						((Camera)(cam)).cullingMask = (num2);
						((Camera)(cam)).farClipPlane = (num3);
						return;
					}
					IL_0050:
					num = 5;
					break;
					IL_0075:
					num = 3;
					break;
				}
			}
		}
	}
}
