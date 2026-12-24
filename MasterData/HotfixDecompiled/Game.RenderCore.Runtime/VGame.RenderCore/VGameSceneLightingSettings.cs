namespace VGame.RenderCore
{
	internal static class VGameSceneLightingSettings
	{
		private static Vector3[] _tempPositions = new Vector3[1];

		private static SphericalHarmonicsL2[] _tempSH = new SphericalHarmonicsL2[ExprUtility.Xor((-2097817526), (-2097817525))];

		private static Vector4[] _tempOcclusion = new Vector4[1];

		private static MaterialPropertyBlock _tempBlock = new MaterialPropertyBlock();

		private static VGameSceneLightingData _sceneLightingData;

		private static VGameSceneAmbinetData _ambientData = default;

		private static bool _dirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		private static bool _ambientSynced = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		internal static void SetLightingSettings(VGameSceneLightingData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((VGameSceneLightingData)(data)).IsCollectd)
					{
						return;
					}
					break;
				case 0:
					_sceneLightingData = data;
					VGameSceneLightingSettings.UpdateLightmap((VGameSceneLightmapData)(data.SceneLightmapData));
					VGameSceneLightingSettings.SetLightProbe((LightProbes)(data.SceneLightProbes));
					VGameSceneLightingSettings.SetLightBakingOutputs((VGameSceneLightingData)(data));
					VGameSceneLightingSettings.UpdateLightProbes((((byte)(1))) != 0);
					VGameSceneLightingSettings.UpdateAmbient((data.AmbinetData));
					return;
				}
				num = 0;
			}
		}

		internal static void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					VGameSceneLightingSettings.UpdateLightProbes((((byte)(0))) != 0);
					_dirty |= _ambientData.Dirty;
					if (_dirty)
					{
						break;
					}
					return;
				case 1:
					_ambientData.Dirty = (byte)(0) != 0;
					_dirty = (byte)(0) != 0;
					RenderSettings.ambientMode = (AmbientMode)((int)_ambientData.AmbientMode);
					RenderSettings.ambientEquatorColor = (_ambientData.AmbientEquatorColor);
					RenderSettings.ambientGroundColor = (_ambientData.AmbientGroundColor);
					RenderSettings.ambientLight = (_ambientData.AmbientLight);
					RenderSettings.skybox = (Material)(_ambientData.SkyBox);
					RenderSettings.ambientIntensity = (_ambientData.AmbientIntensity);
					RenderSettings.defaultReflectionMode = (DefaultReflectionMode)((int)_ambientData.DefaultReflectionMode);
					RenderSettings.reflectionIntensity = (_ambientData.ReflectionIntensity);
					RenderSettings.ambientSkyColor = (_ambientData.AmbientSkyColor);
					return;
				}
				num = 1;
			}
		}

		internal static void SetLightProbe(LightProbes lightProbes)
		{
			LightmapSettings.lightProbes = (LightProbes)(lightProbes);
			VGameSceneLightingSettings.UpdateLightProbes((((byte)(1))) != 0);
		}

		private unsafe static void SetLightBakingOutputs(VGameSceneLightingData data)
		{
			VGameSceneLightBakingOutputInfo vGameSceneLightBakingOutputInfo = default;
			ReadOnlySpan<VGameSceneLightBakingOutputInfo> readOnlySpan = default;
			int num2 = default;
						goto __obf_state_86_default;
			__obf_state_86_0:
				vGameSceneLightBakingOutputInfo = readOnlySpan[num2];
				if ((UnityEngine.Object)(vGameSceneLightBakingOutputInfo.Target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_86_1;
				}
				goto IL_007b;
			__obf_state_86_default:
				readOnlySpan = ((VGameSceneLightingData)(data)).GetLightBakingOutputs();
				num2 = 0;
				goto IL_0067;
			__obf_state_86_3:
				if (num2 < readOnlySpan.Length)
				{
					goto __obf_state_86_0;
				}
				return;
			__obf_state_86_1:
				((Light)(vGameSceneLightBakingOutputInfo.Target)).bakingOutput = (((VGameLightBakingOutputData*)((nint)(&vGameSceneLightBakingOutputInfo.BakingOutput)))->ToLightBakingOutput());
				goto IL_007b;
			__obf_state_86_2:
				{
					num2 += 1;
					goto IL_0067;
				}
			IL_007b:
				goto __obf_state_86_2;
			IL_0067:
				goto __obf_state_86_3;


		}

		internal unsafe static void SetLightBakingOutputs(Transform root, List<StoragedLightBakingOutputInfo> bakingOutputs)
		{
			int num = 9;
			StoragedLightBakingOutputInfo storagedLightBakingOutputInfo = default;
			int num2 = default;
			Light[] array = default;
			Transform transform2 = default;
			Transform transform3 = default;
			while (true)
			{
				Transform transform;
				switch (num)
				{
				case 0:
					storagedLightBakingOutputInfo = bakingOutputs[num2];
					if (string.IsNullOrEmpty(storagedLightBakingOutputInfo.lightPath))
					{
						transform = root;
						break;
					}
					num = 5;
					continue;
				case 4:
					array = ((UnityEngine.Component)(transform2)).GetComponents<Light>();
					if (storagedLightBakingOutputInfo.componentIndex >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_0076;
				case 5:
					transform = ((Transform)(root)).Find((string)(storagedLightBakingOutputInfo.lightPath));
					break;
				case 1:
					transform2 = transform3;
					if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0076;
				case 3:
					if (num2 >= bakingOutputs.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 7:
					num2 = 0;
					goto IL_00e1;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e1;
				case 2:
					((Light)(array[storagedLightBakingOutputInfo.componentIndex])).bakingOutput = (((VGameLightBakingOutputData*)((nint)(&storagedLightBakingOutputInfo.bakingOutput)))->ToLightBakingOutput());
					goto IL_0076;
				case 6:
					if (storagedLightBakingOutputInfo.componentIndex < array.Length)
					{
						num = 2;
						continue;
					}
					goto IL_0076;
				default:
					{
						if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null) || bakingOutputs == null)
						{
							return;
						}
						num = 7;
						continue;
					}
					IL_0076:
					num = 8;
					continue;
					IL_00e1:
					num = 3;
					continue;
				}
				transform3 = transform;
				num = 1;
			}
		}

		internal static void UpdateLightmap(VGameSceneLightmapData lightmapData)
		{
			if (_sceneLightingData == null)
			{
				return;
			}
			int num = 23;
			int num6 = default;
			ReadOnlySpan<VGameObjectLightmapData> readOnlySpan4 = default;
			Terrain terrain = default;
			VGameObjectLightmapData vGameObjectLightmapData = default;
			ReadOnlySpan<VGameObjectLightmapData> readOnlySpan3 = default;
			int num4 = default;
			int num3 = default;
			LightmapData[] array = default;
			ReadOnlySpan<Terrain> readOnlySpan = default;
			ReadOnlySpan<Renderer> readOnlySpan2 = default;
			VGameObjectLightmapData vGameObjectLightmapData2 = default;
			int num5 = default;
			Renderer renderer = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					if (num6 >= readOnlySpan4.Length)
					{
						return;
					}
					num = 8;
					break;
				case 13:
					if (lightmapData.LightmapColor != null)
					{
						num = 18;
						break;
					}
					goto IL_03ac;
				case 21:
					((Terrain)(terrain)).lightmapIndex = (vGameObjectLightmapData.LightmapIndex);
					((Terrain)(terrain)).lightmapScaleOffset = (vGameObjectLightmapData.LightmapST);
					goto IL_00fb;
				case 20:
					readOnlySpan3 = ((VGameSceneLightmapData)(lightmapData)).GetObjectLightmapDatas();
					if (readOnlySpan3 != null)
					{
						num = 19;
						break;
					}
					goto IL_0210;
				case 9:
					if (lightmapData.ShadowMask.Length > num4)
					{
						num = 25;
						break;
					}
					goto IL_035b;
				case 31:
					if (num3 >= readOnlySpan3.Length)
					{
						goto IL_0210;
					}
					num = 3;
					break;
				case 10:
					((LightmapData)(array[num4])).lightmapDir = (Texture2D)(lightmapData.LightmapDir[num4]);
					goto IL_0388;
				case 7:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_045d;
				case 4:
					num2 = 1;
					goto IL_059c;
				case 8:
					vGameObjectLightmapData = readOnlySpan4[num6];
					if (vGameObjectLightmapData.RendererIndex >= 0)
					{
						num = 1;
						break;
					}
					goto IL_00fb;
				case 27:
					readOnlySpan = ((VGameSceneLightingData)(_sceneLightingData)).GetTerrains();
					readOnlySpan4 = ((VGameSceneLightmapData)(lightmapData)).GetTerrainLightmapDatas();
					if (readOnlySpan4 != null)
					{
						num = 14;
						break;
					}
					return;
				case 25:
					((LightmapData)(array[num4])).shadowMask = (Texture2D)(lightmapData.ShadowMask[num4]);
					goto IL_035b;
				case 6:
					num2 = 0;
					goto IL_059c;
				default:
					readOnlySpan2 = ((VGameSceneLightingData)(_sceneLightingData)).GetRenderers();
					if (readOnlySpan2 == null)
					{
						return;
					}
					num = 22;
					break;
				case 24:
					LightmapSettings.lightmaps = (array);
					num = ((lightmapData.LightmapDir.Length != 0) ? 4 : 6);
					break;
				case 3:
					vGameObjectLightmapData2 = readOnlySpan3[num3];
					if (vGameObjectLightmapData2.RendererIndex >= 0)
					{
						num = 15;
						break;
					}
					goto IL_0098;
				case 16:
					num = ((num4 < array.Length) ? 28 : 24);
					break;
				case 17:
					num6 = 0;
					goto IL_0440;
				case 18:
					if (lightmapData.LightmapColor.Length != 0)
					{
						num = 0;
						break;
					}
					goto IL_03ac;
				case 2:
					num6 += 1;
					goto IL_0440;
				case 5:
					num3 += 1;
					goto IL_0514;
				case 1:
					if (vGameObjectLightmapData.RendererIndex < readOnlySpan.Length)
					{
						num = 11;
						break;
					}
					goto IL_00fb;
				case 22:
					if (!((VGameSceneLightingData)(_sceneLightingData)).IsCollectd)
					{
						return;
					}
					num = 13;
					break;
				case 28:
					array[num4] = new LightmapData();
					((LightmapData)(array[num4])).lightmapColor = (Texture2D)(lightmapData.LightmapColor[num4]);
					if (lightmapData.LightmapDir.Length > num4)
					{
						num = 10;
						break;
					}
					goto IL_0388;
				case 15:
					if (vGameObjectLightmapData2.RendererIndex < readOnlySpan2.Length)
					{
						num = 30;
						break;
					}
					goto IL_0098;
				case 26:
					LightmapSettings.lightmapsMode = (LightmapsMode)(num5);
					goto IL_03ac;
				case 29:
					((Renderer)(renderer)).lightmapIndex = (vGameObjectLightmapData2.LightmapIndex);
					((Renderer)(renderer)).lightmapScaleOffset = (vGameObjectLightmapData2.LightmapST);
					goto IL_0098;
				case 14:
					if (readOnlySpan.Length > 0)
					{
						num = 17;
						break;
					}
					return;
				case 30:
					renderer = readOnlySpan2[vGameObjectLightmapData2.RendererIndex];
					if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					goto IL_0098;
				case 0:
					array = new LightmapData[lightmapData.LightmapColor.Length];
					num4 = 0;
					goto IL_045d;
				case 19:
					num3 = 0;
					goto IL_0514;
				case 11:
					{
						terrain = readOnlySpan[vGameObjectLightmapData.RendererIndex];
						if ((UnityEngine.Object)(terrain) != (UnityEngine.Object)(null))
						{
							num = 21;
							break;
						}
						goto IL_00fb;
					}
					IL_059c:
					num5 = num2;
					num = 26;
					break;
					IL_045d:
					num = 16;
					break;
					IL_0388:
					num = 9;
					break;
					IL_0514:
					num = 31;
					break;
					IL_0440:
					num = 12;
					break;
					IL_035b:
					num = 7;
					break;
					IL_0098:
					num = 5;
					break;
					IL_03ac:
					num = 20;
					break;
					IL_0210:
					num = 27;
					break;
					IL_00fb:
					num = 2;
					break;
				}
			}
		}

		internal static ref VGameSceneAmbinetData GetSceneAmbinetData()
		{
			VGameSceneLightingSettings.EnsureAmbientSynced();
			return ref _ambientData;
		}

		internal static void FlushAmbient()
		{
			VGameSceneLightingSettings.EnsureAmbientSynced();
			VGameSceneLightingSettings.Update();
		}

		internal static void UpdateAmbient(VGameSceneAmbinetData data)
		{
			_ambientData = data;
			_dirty = (byte)(1) != 0;
			_ambientSynced = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private static void EnsureAmbientSynced()
		{
			if (!_ambientSynced)
			{
				switch (0)
				{
				}
				_ambientData.AmbientMode = RenderSettings.ambientMode;
				_ambientData.DefaultReflectionMode = RenderSettings.defaultReflectionMode;
				_ambientData.AmbientIntensity = RenderSettings.ambientIntensity;
				_ambientData.ReflectionIntensity = RenderSettings.reflectionIntensity;
				_ambientData.SkyBox = RenderSettings.skybox;
				_ambientData.AmbientEquatorColor = RenderSettings.ambientEquatorColor;
				_ambientData.AmbientGroundColor = RenderSettings.ambientGroundColor;
				_ambientData.AmbientLight = RenderSettings.ambientLight;
				_ambientData.AmbientSkyColor = RenderSettings.ambientSkyColor;
				_ambientData.Dirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_ambientSynced = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		private static void UpdateLightProbes(bool force = false)
		{
			if (_sceneLightingData == null)
			{
				return;
			}
			Renderer renderer = default;
			ReadOnlySpan<Renderer> readOnlySpan = default;
			Span<VGameSceneDynamicRenderer> span = default;
			int num2 = default;
			Vector3 vector = default;
						goto __obf_state_87_default;
			__obf_state_87_10:
				renderer = readOnlySpan[span[num2].RendererIndex];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_87_8;
				}
				goto IL_0133;
			__obf_state_87_2:
				if (!VGameSceneLightingSettings.CheckisOutside((span[num2].LastPosition), ((vector) - (Vector3.one)), ((vector) + (Vector3.one))))
				{
					goto IL_0133;
				}
				goto IL_0237;
			__obf_state_87_8:
				if (((Renderer)(renderer)).isVisible)
				{
					goto __obf_state_87_4;
				}
				goto IL_0133;
			__obf_state_87_6:
				readOnlySpan = ((VGameSceneLightingData)(_sceneLightingData)).GetRenderers();
				if (readOnlySpan == null)
				{
					return;
				}
				goto __obf_state_87_5;
			__obf_state_87_4:
				vector = ((Transform)(((UnityEngine.Component)(renderer)).transform)).position;
				if (!force)
				{
					goto __obf_state_87_2;
				}
				goto IL_0237;
			__obf_state_87_default:
				if ((UnityEngine.Object)(LightmapSettings.lightProbes) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_87_6;
			__obf_state_87_1:
				num2 += 1;
				goto IL_022b;
			__obf_state_87_7:
				_tempPositions[0] = vector;
				LightProbes.CalculateInterpolatedLightAndOcclusionProbes((_tempPositions), (_tempSH), (_tempOcclusion));
				((MaterialPropertyBlock)(_tempBlock)).Clear();
				((MaterialPropertyBlock)(_tempBlock)).CopySHCoefficientArraysFrom((_tempSH));
				((MaterialPropertyBlock)(_tempBlock)).CopyProbeOcclusionArrayFrom((_tempOcclusion));
				((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(_tempBlock));
				span[num2].LastPosition = vector;
				goto IL_0133;
			__obf_state_87_5:
				span = ((VGameSceneLightingData)(_sceneLightingData)).GetDynamicRendererData();
				if (!(span == null))
				{
					goto __obf_state_87_9;
				}
				return;
			__obf_state_87_9:
				num2 = 0;
				goto IL_022b;
			__obf_state_87_3:
				{
					if (num2 < span.Length)
					{
						goto __obf_state_87_10;
					}
					return;
				}
			IL_0133:
				goto __obf_state_87_1;
			IL_022b:
				goto __obf_state_87_3;
			IL_0237:
				goto __obf_state_87_7;


		}

		private static bool CheckisOutside(Vector3 pos, Vector3 boundMin, Vector3 boundMax)
		{
						goto __obf_state_88_default;
			__obf_state_88_1:
				if (!(pos.x > boundMax.x))
				{
					goto __obf_state_88_5;
				}
				goto IL_00c5;
			__obf_state_88_0:
				if (!(pos.z < boundMin.z))
				{
					goto __obf_state_88_6;
				}
				goto IL_00c5;
			__obf_state_88_4:
				if (!(pos.y > boundMax.y))
				{
					goto __obf_state_88_0;
				}
				goto IL_00c5;
			__obf_state_88_5:
				if (!(pos.y < boundMin.y))
				{
					goto __obf_state_88_4;
				}
				goto IL_00c5;
			__obf_state_88_default:
				if (!(pos.x < boundMin.x))
				{
					goto __obf_state_88_1;
				}
				goto IL_00c5;
			__obf_state_88_6:
				return pos.z > boundMax.z;
			__obf_state_88_2:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_00c5:
				goto __obf_state_88_2;


		}
	}
}
