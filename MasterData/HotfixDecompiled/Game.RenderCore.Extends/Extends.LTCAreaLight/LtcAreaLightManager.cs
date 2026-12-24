namespace Extends.LTCAreaLight
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class LtcAreaLightManager : MonoBehaviour
	{
		private static readonly List<VGameLtcAreaLight> ActiveLights = new List<VGameLtcAreaLight>(8);

		private static readonly Dictionary<VGameLtcAreaLight, int> LightToIndex = new Dictionary<VGameLtcAreaLight, int>();

		private static readonly VGameLtcAreaLight[] IndexToLight = new VGameLtcAreaLight[4];

		private static readonly List<VGameLtcAreaLight> StaleLights = new List<VGameLtcAreaLight>(4);

		private static readonly Plane[] SharedFrustumPlanes = new Plane[6];

		private const float InfluenceThreshold = 0.01f;

		private const float VolumeSafetyScale = 1.1f;

		private static bool _hasUploadCache;

		private static int _snapActiveCount;

		private static int _snapMaxLights;

		private static int _snapFilterLevels;

		private static int _snapCameraId;

		private static bool _snapHasCamera;

		private static Matrix4x4 _snapWorldToCamera;

		private static Matrix4x4 _snapProjection;

		private static Texture _snapLut1;

		private static Texture _snapLut2;

		private static Texture _snapDiffuse;

		private static Texture _snapSpecular;

		[Header("Filtered Texture Arrays")]
		[Min(16f)]
		public int filteredResolution = 512;

		[Range(1f, 16f)]
		public int filterLevelCount = 8;

		public Texture2DArray filteredDiffuseTextureArray;

		public Texture2DArray filteredSpecularTextureArray;

		public string outputFolder = string.Empty;

		public string textureArrayNamePrefix = string.Empty;

		[Header("Dual Kawase")]
		[Range(0.25f, 4f)]
		public float downsampleOffset = 1908845755;

		[Range(0.25f, 4f)]
		public float upsampleOffset = 1908845755;

		[Range(0f, 8f)]
		public int diffuseExtraIterations = 2;

		public static LtcAreaLightManager Instance { get; private set; }

		public static IReadOnlyList<VGameLtcAreaLight> Lights => ActiveLights;

		public static int UploadedSceneLightCount { get; private set; }

		public static int UploadedCharacterLightCount { get; private set; }

		public static bool TryGetUploadedVolume(int index, out Vector3 center, out float radius)
		{
						goto __obf_state_84_default;
			__obf_state_84_3:
				center = Vector3.zero;
				radius = 1913848805;
				return (byte)(0) != 0;
			__obf_state_84_1:
				if (index < LtcAreaLightManager.UploadedSceneLightCount)
				{
					goto __obf_state_84_0;
				}
				goto IL_0051;
			__obf_state_84_default:
				if (index >= 0)
				{
					goto __obf_state_84_1;
				}
				goto IL_0051;
			__obf_state_84_0:
				{
					Vector4 vector = LtcAreaLightData.Scene.PosSize[index];
					center = new Vector3(vector.x, vector.y, vector.z);
					radius = LtcAreaLightData.Scene.RangeParams[index].y;
					return radius > 1913848805;
				}
			IL_0051:
				goto __obf_state_84_3;


		}

		private void OnEnable()
		{
			LtcAreaLightManager.Instance = (LtcAreaLightManager)(this);
			((LtcAreaLightManager)(this)).RebuildIndices();
		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					LtcAreaLightManager.Instance = (LtcAreaLightManager)(null);
					return;
				}
				if ((UnityEngine.Object)(LtcAreaLightManager.Instance) == (UnityEngine.Object)(this))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDestroy()
		{
						goto __obf_state_85_default;
			__obf_state_85_2:
				LtcAreaLightManager.Instance = (LtcAreaLightManager)(null);
				goto IL_002f;
			__obf_state_85_default:
				if ((UnityEngine.Object)(LtcAreaLightManager.Instance) == (UnityEngine.Object)(this))
				{
					goto __obf_state_85_2;
				}
				goto IL_002f;
			__obf_state_85_0:
				{
					LtcAreaLightManager.ClearRegisteredLights();
					LtcAreaLightManager.ClearShaderData();
					return;
				}
			IL_002f:
				goto __obf_state_85_0;


		}

		private void OnValidate()
		{
			filteredResolution = Mathf.Max((16), (filteredResolution));
			filterLevelCount = Mathf.Clamp((filterLevelCount), (1), (16));
			((LtcAreaLightManager)(this)).RebuildIndices();
		}

		private static void ClearRegisteredLights()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= IndexToLight.Length)
					{
						return;
					}
					num = 1;
					continue;
				default:
					ActiveLights.Clear();
					LightToIndex.Clear();
					num2 = 0;
					break;
				case 1:
					IndexToLight[num2] = null;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				num = 0;
			}
		}

		private static void PruneDestroyedLights()
		{
			int num = 4;
			int num4 = default;
			KeyValuePair<VGameLtcAreaLight, int> current = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(ActiveLights[num4]) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00af;
				case 0:
					ActiveLights.RemoveAt(num4);
					goto IL_00af;
				case 3:
					num4 -= 1;
					goto IL_004b;
				default:
					num4 = ActiveLights.Count - (1);
					goto IL_004b;
				case 2:
					num = ((num4 >= 0) ? 1 : 5);
					break;
				case 5:
					{
						StaleLights.Clear();
						Dictionary<VGameLtcAreaLight, int>.Enumerator enumerator = LightToIndex.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0141:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										StaleLights.Add(current.Key);
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e5;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.Key) == (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0141;
									continue;
									end_IL_00e5:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 7;
						while (true)
						{
							switch (num)
							{
							case 6:
								num2 = 0;
								break;
							case 5:
								LightToIndex.Remove(StaleLights[num3]);
								num3 += 1;
								goto IL_020b;
							case 1:
								if ((UnityEngine.Object)(IndexToLight[num2]) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								goto IL_027f;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_020b;
							case 0:
								num2 = ExprUtility.Add((num2), (1));
								break;
							case 2:
								num = ((num3 < StaleLights.Count) ? 5 : 6);
								continue;
							case 4:
								if (num2 < IndexToLight.Length)
								{
									num = 1;
									continue;
								}
								return;
							case 3:
								{
									IndexToLight[num2] = null;
									goto IL_027f;
								}
								IL_027f:
								num = 0;
								continue;
								IL_020b:
								num = 2;
								continue;
							}
							num = 4;
						}
					}
					IL_004b:
					num = 2;
					break;
					IL_00af:
					num = 3;
					break;
				}
			}
		}

		public static void Register(VGameLtcAreaLight light)
		{
			int num = 0;
			LtcAreaLightManager ltcAreaLightManager2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					LtcAreaLightManager.PruneDestroyedLights();
					if ((UnityEngine.Object)(light) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 4:
					((LtcAreaLightManager)(ltcAreaLightManager2)).AssignIndex((VGameLtcAreaLight)(light));
					goto case 2;
				case 2:
					num = 5;
					break;
				case 1:
					if (ActiveLights.Contains(light))
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					ActiveLights.Add(light);
					LtcAreaLightManager ltcAreaLightManager = LtcAreaLightManager.Instance;
					if ((object)ltcAreaLightManager == null)
					{
						ltcAreaLightManager2 = ltcAreaLightManager;
						num = 2;
					}
					else
					{
						ltcAreaLightManager2 = ltcAreaLightManager;
						num = 4;
					}
					break;
				}
				case 5:
					LtcAreaLightManager.MarkDirty();
					return;
				}
			}
		}

		public static void Unregister(VGameLtcAreaLight light)
		{
						goto __obf_state_86_default;
			__obf_state_86_2:
				LtcAreaLightManager.UploadAllActive((8), (Texture)(null), (Texture)(null), (Texture)(null), (Texture)(null), (1), (Camera)(null));
				return;
			__obf_state_86_default:
				if ((UnityEngine.Object)(light) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_86_0;
			__obf_state_86_0:
				ActiveLights.Remove(light);
				LtcAreaLightManager.ReleaseIndex((VGameLtcAreaLight)(light));
				LtcAreaLightManager.MarkDirty();
				if ((UnityEngine.Object)(LtcAreaLightManager.Instance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_86_2;
				}
				return;


		}

		public static void MarkDirty()
		{
			_hasUploadCache = (byte)(0) != 0;
		}

		public void RebuildIndices()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					LtcAreaLightManager.PruneDestroyedLights();
					LightToIndex.Clear();
					num2 = 0;
					goto IL_0060;
				case 2:
					IndexToLight[num2] = null;
					num2 += 1;
					goto IL_0060;
				case 0:
					num = ((num2 < IndexToLight.Length) ? 2 : 3);
					break;
				case 3:
					{
						List<VGameLtcAreaLight>.Enumerator enumerator = ActiveLights.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c8:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0097;
									}
									VGameLtcAreaLight current = enumerator.Current;
									((LtcAreaLightManager)(this)).AssignIndex((VGameLtcAreaLight)(current));
									goto IL_00c8;
									continue;
									end_IL_0097:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						LtcAreaLightManager.MarkDirty();
						return;
					}
					IL_0060:
					num = 0;
					break;
				}
			}
		}

		public int AssignIndex(VGameLtcAreaLight light)
		{
			int num = 6;
			int value = default;
			int num3 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					LtcAreaLightManager.PromoteTextureIndexOwner((VGameLtcAreaLight)(light), (value));
					goto IL_00a3;
				case 17:
					num = (((VGameLtcAreaLight)(light)).HasBakedTexture ? 4 : 28);
					break;
				case 2:
					if ((UnityEngine.Object)(IndexToLight[value]) == (UnityEngine.Object)(light))
					{
						num = 31;
						break;
					}
					goto IL_00a3;
				case 11:
					if (value >= 0)
					{
						num = 29;
						break;
					}
					goto IL_00a3;
				case 13:
					num = ((!(UnityEngine.Object)(IndexToLight[num3]) != (UnityEngine.Object)(null)) ? 23 : 0);
					break;
				case 19:
					if (value >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_0325;
				case 30:
					IndexToLight[value] = light;
					goto IL_0325;
				case 14:
					vGameLtcAreaLight = IndexToLight[num2];
					if (!(UnityEngine.Object)(vGameLtcAreaLight) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_053c;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_024a;
				case 8:
					num3 = 0;
					goto IL_024a;
				default:
					if (!(UnityEngine.Object)(light) == (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					return -1;
				case 7:
					LightToIndex[light] = num2;
					((VGameLtcAreaLight)(light)).SetTextureIndex((num2));
					((VGameLtcAreaLight)(light)).MarkTextureBaked((Texture2D)(light.texture));
					return num2;
				case 1:
					((VGameLtcAreaLight)(light)).SetTextureIndex((value));
					return value;
				case 5:
					num = ((num3 < ExprUtility.Add((2018297415), (-2018297411))) ? 13 : 27);
					break;
				case 20:
					LightToIndex[light] = num4;
					IndexToLight[num4] = light;
					((VGameLtcAreaLight)(light)).SetTextureIndex((num4));
					return num4;
				case 15:
					num4 = LtcAreaLightManager.FindFreeTextureIndex();
					num = ((num4 >= 0) ? 11 : 25);
					break;
				case 12:
					if (!(UnityEngine.Object)(vGameLtcAreaLight.texture) != (UnityEngine.Object)(light.texture))
					{
						num = 22;
						break;
					}
					goto IL_053c;
				case 16:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0232;
				case 23:
					IndexToLight[num3] = light;
					LightToIndex[light] = num3;
					((VGameLtcAreaLight)(light)).SetTextureIndex((num3));
					return num3;
				case 21:
					if (light.enableTexture)
					{
						num = 9;
						break;
					}
					goto IL_03f3;
				case 26:
					if ((UnityEngine.Object)(IndexToLight[value]) == (UnityEngine.Object)(null))
					{
						num = 30;
						break;
					}
					goto IL_0325;
				case 22:
					if (((VGameLtcAreaLight)(vGameLtcAreaLight)).HasBakedTexture)
					{
						num = 7;
						break;
					}
					goto IL_053c;
				case 28:
					num = ((!LtcAreaLightManager.IsIndexShared((VGameLtcAreaLight)(light), (value))) ? 19 : 15);
					break;
				case 10:
					if (value < IndexToLight.Length)
					{
						num = 26;
						break;
					}
					goto IL_0325;
				case 9:
					if ((UnityEngine.Object)(light.texture) == (UnityEngine.Object)(null))
					{
						goto IL_03f3;
					}
					num = 24;
					break;
				case 25:
					LightToIndex.Remove(light);
					((VGameLtcAreaLight)(light)).SetTextureIndex((-1));
					UnityEngine.Debug.LogWarning(($"LTC textured-light slots are full ({ExprUtility.Add((2018297415), (-2018297411))}). {((UnityEngine.Object)(light)).name} will render as a solid-color LTC light."), (UnityEngine.Object)(light));
					return -1;
				case 4:
					((VGameLtcAreaLight)(light)).SetTextureIndex((value));
					return value;
				case 24:
					num = (LightToIndex.TryGetValue(light, out value) ? 17 : 32);
					break;
				case 32:
					num2 = 0;
					goto IL_0232;
				case 3:
					num = ((num2 < 4) ? 14 : 8);
					break;
				case 29:
					if (value < IndexToLight.Length)
					{
						num = 2;
						break;
					}
					goto IL_00a3;
				case 18:
					((VGameLtcAreaLight)(light)).SetTextureIndex((-1));
					return -1;
				case 27:
					{
						((VGameLtcAreaLight)(light)).SetTextureIndex((-1));
						UnityEngine.Debug.LogWarning(($"LTC textured-light slots are full ({4}). {((UnityEngine.Object)(light)).name} will render as a solid-color LTC light."), (UnityEngine.Object)(light));
						return -1;
					}
					IL_024a:
					num = 5;
					break;
					IL_053c:
					num = 16;
					break;
					IL_03f3:
					num = 18;
					break;
					IL_0232:
					num = 3;
					break;
					IL_0325:
					num = 1;
					break;
					IL_00a3:
					num = 20;
					break;
				}
			}
		}

		private static bool IsIndexShared(VGameLtcAreaLight owner, int index)
		{
			switch (0)
			{
			default:
			{
				Dictionary<VGameLtcAreaLight, int>.Enumerator enumerator = LightToIndex.GetEnumerator();
				try
				{
					KeyValuePair<VGameLtcAreaLight, int> current = default;
					while (true)
					{
						IL_009b:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (current.Value == index)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(owner))
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0030;
								}
								num = 2;
								continue;
							case 1:
								return (byte)(1) != 0;
							}
							goto IL_009b;
							continue;
							end_IL_0030:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static int FindFreeTextureIndex()
		{
			int num2 = default;
						goto __obf_state_87_default;
			__obf_state_87_0:
				if (num2 < IndexToLight.Length)
				{
					goto __obf_state_87_1;
				}
				return -1;
			__obf_state_87_default:
				num2 = 0;
				goto IL_001e;
			__obf_state_87_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_001e;
			__obf_state_87_1:
				{
					if (!(UnityEngine.Object)(IndexToLight[num2]) == (UnityEngine.Object)(null))
					{
						goto __obf_state_87_3;
					}
					return num2;
				}
			IL_001e:
				goto __obf_state_87_0;


		}

		private static void PromoteTextureIndexOwner(VGameLtcAreaLight excludedLight, int index)
		{
			switch (0)
			{
			default:
			{
				IndexToLight[index] = null;
				Dictionary<VGameLtcAreaLight, int>.Enumerator enumerator = LightToIndex.GetEnumerator();
				try
				{
					KeyValuePair<VGameLtcAreaLight, int> current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 2:
								if (current.Value == index)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current.Key) == (UnityEngine.Object)(excludedLight))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								IndexToLight[index] = current.Key;
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void ReleaseIndex(VGameLtcAreaLight light)
		{
			int value = default;
						goto __obf_state_88_default;
			__obf_state_88_2:
				if (value >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_88_6;
				}
				goto IL_00c0;
			__obf_state_88_3:
				if ((UnityEngine.Object)(IndexToLight[value]) == (UnityEngine.Object)(light))
				{
					goto __obf_state_88_5;
				}
				goto IL_00c0;
			__obf_state_88_5:
				LtcAreaLightManager.PromoteTextureIndexOwner((VGameLtcAreaLight)(light), (value));
				goto IL_00c0;
			__obf_state_88_default:
				if (!(UnityEngine.Object)(light) == (UnityEngine.Object)(null))
				{
					goto __obf_state_88_0;
				}
				return;
			__obf_state_88_6:
				if (value < IndexToLight.Length)
				{
					goto __obf_state_88_3;
				}
				goto IL_00c0;
			__obf_state_88_0:
				if (LightToIndex.TryGetValue(light, out value))
				{
					goto __obf_state_88_2;
				}
				goto IL_00c0;
			__obf_state_88_4:
				{
					LightToIndex.Remove(light);
					((VGameLtcAreaLight)(light)).SetTextureIndex((-1));
					return;
				}
			IL_00c0:
				goto __obf_state_88_4;


		}

		public unsafe static void UploadAllActive(int maxLightCount, Texture ltcLut1, Texture ltcLut2, Texture filteredDiffuse, Texture filteredSpecular, int filterLevelCount, Camera camera = null)
		{
			int num = 25;
			bool flag2 = default;
			int num16 = default;
			bool flag = default;
			Vector3 vector2 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			float num7 = default;
			float num9 = default;
			Color color = default;
			Plane[] array = default;
			Vector3 vector = default;
			float num10 = default;
			int num18 = default;
			LtcAreaLightManager ltcAreaLightManager = default;
			int num15 = default;
			int num14 = default;
			int num8 = default;
			int num17 = default;
			int num2 = default;
			int num19 = default;
			float num11 = default;
			float num12 = default;
			int num5 = default;
			while (true)
			{
				int num4;
				int num3;
				int num13;
				int num6;
				switch (num)
				{
				case 12:
					flag2 = (byte)num16 != 0;
					if (flag || flag2)
					{
						num = 37;
						break;
					}
					goto IL_0218;
				case 16:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_082f;
				case 4:
					vector2 = (((VGameLtcAreaLight)(vGameLtcAreaLight)).Right) * (((VGameLtcAreaLight)(vGameLtcAreaLight)).HalfWidth);
					vector3 = (((VGameLtcAreaLight)(vGameLtcAreaLight)).Up) * (((VGameLtcAreaLight)(vGameLtcAreaLight)).HalfHeight);
					vector4 = ((VGameLtcAreaLight)(vGameLtcAreaLight)).Normal;
					num7 = ExprUtility.Divide((1908845755), (Mathf.Max((ExprUtility.Multiply((num9), (num9))), (-1114971619))));
					color = ((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref vGameLtcAreaLight.color)))->linear;
					num = ((!(UnityEngine.Object)(filteredDiffuse) != (UnityEngine.Object)(null)) ? 16 : 23);
					break;
				case 18:
					if (!GeometryUtility.TestPlanesAABB((array), (new Bounds(vector, (Vector3.one) * (num10 * -1492999995)))))
					{
						goto IL_0218;
					}
					goto IL_0572;
				case 22:
					array = null;
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_058a;
				case 13:
					num9 = ((VGameLtcAreaLight)(vGameLtcAreaLight)).EffectiveAttenuationRange;
					if (!(num9 <= 1913848805))
					{
						num = 14;
						break;
					}
					goto IL_0218;
				case 20:
					num = ((!vGameLtcAreaLight.affectScene) ? 29 : 24);
					break;
				case 35:
					if (num18 != 0)
					{
						num = 30;
						break;
					}
					goto IL_077b;
				case 8:
					((LtcAreaLightManager)(ltcAreaLightManager)).AssignIndex((VGameLtcAreaLight)(vGameLtcAreaLight));
					goto case 19;
				case 34:
					if (((Behaviour)(vGameLtcAreaLight)).isActiveAndEnabled)
					{
						num = 38;
						break;
					}
					goto IL_0218;
				case 37:
				{
					LtcAreaLightManager ltcAreaLightManager2 = LtcAreaLightManager.Instance;
					if ((object)ltcAreaLightManager2 == null)
					{
						ltcAreaLightManager = ltcAreaLightManager2;
						num = 19;
					}
					else
					{
						ltcAreaLightManager = ltcAreaLightManager2;
						num = 8;
					}
					break;
				}
				case 2:
					flag = (byte)num15 != 0;
					num = ((!vGameLtcAreaLight.affectCharacter) ? 36 : 15);
					break;
				case 27:
					((LtcAreaLightGpuBuffer)(LtcAreaLightData.Scene)).Write((num14), (vector), (vector2), (vector3), (vector4), (color), (vGameLtcAreaLight.intensity), ((vGameLtcAreaLight.doubleSide ? ((byte)1) : ((byte)0))) != 0, (num7), (vGameLtcAreaLight.additionalRoughness), (num8), (num9), (num10), (1913848805), (1913848805));
					num14 += 1;
					goto IL_041f;
				case 3:
					if ((UnityEngine.Object)(ltcLut2) != (UnityEngine.Object)(null))
					{
						num = 26;
						break;
					}
					goto IL_02f6;
				case 14:
					vector = ((Transform)(((UnityEngine.Component)(vGameLtcAreaLight)).transform)).position;
					num10 = ((VGameLtcAreaLight)(vGameLtcAreaLight)).GetAttenuationVolumeRadius((num9), (1783088847));
					if (array != null)
					{
						num = 18;
						break;
					}
					goto IL_0572;
				case 11:
					Shader.SetGlobalTexture((LtcAreaLightData.FilteredSpecularArrayId), (Texture)(filteredSpecular));
					goto IL_01a6;
				case 30:
					if (!((VGameLtcAreaLight)(vGameLtcAreaLight)).HasBakedTexture)
					{
						goto IL_077b;
					}
					num = 31;
					break;
				case 26:
					Shader.SetGlobalTexture((LtcAreaLightData.Lut2Id), (Texture)(ltcLut2));
					goto IL_02f6;
				case 9:
					if (num17 < ActiveLights.Count)
					{
						num = 21;
						break;
					}
					goto IL_0544;
				case 33:
					num17 += 1;
					goto IL_03c6;
				case 21:
					if (num14 >= num2)
					{
						num = 17;
						break;
					}
					goto IL_0464;
				case 0:
					Shader.SetGlobalInt((LtcAreaLightData.FilterLevelCountId), (Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (filterLevelCount))));
					if ((UnityEngine.Object)(filteredDiffuse) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0458;
				case 28:
					num8 = num19;
					num11 = Mathf.Clamp((vGameLtcAreaLight.characterSoftness), (1913848805), (1671585825));
					num12 = Mathf.Clamp((vGameLtcAreaLight.characterRimIntensity), (1913848805), (1908845755));
					if (flag)
					{
						num = 27;
						break;
					}
					goto IL_041f;
				case 38:
					if (!(vGameLtcAreaLight.intensity <= 1913848805))
					{
						num = 20;
						break;
					}
					goto IL_0218;
				case 32:
					LtcAreaLightData.Clear();
					num14 = 0;
					num5 = 0;
					num17 = 0;
					goto IL_03c6;
				case 19:
					num = 13;
					break;
				case 41:
					vGameLtcAreaLight = ActiveLights[num17];
					if (!(UnityEngine.Object)(vGameLtcAreaLight) == (UnityEngine.Object)(null))
					{
						num = 34;
						break;
					}
					goto IL_0218;
				case 15:
					num3 = ((num5 < num2) ? 1 : 0);
					goto IL_0805;
				case 1:
					Shader.SetGlobalTexture((LtcAreaLightData.Lut1Id), (Texture)(ltcLut1));
					goto IL_0437;
				default:
					num2 = Mathf.Clamp((maxLightCount), (ExprUtility.Xor((-2097817526), (-2097817525))), (8));
					LtcAreaLightManager.PruneDestroyedLights();
					if (!LtcAreaLightManager.CanSkipUpload((Camera)(camera), (num2), (Texture)(ltcLut1), (Texture)(ltcLut2), (Texture)(filteredDiffuse), (Texture)(filteredSpecular), (filterLevelCount)))
					{
						num = 22;
						break;
					}
					return;
				case 24:
					num13 = ((num14 < num2) ? 1 : 0);
					goto IL_07f7;
				case 40:
					LtcAreaLightManager.UploadedSceneLightCount = (num14);
					LtcAreaLightManager.UploadedCharacterLightCount = (num5);
					((LtcAreaLightGpuBuffer)(LtcAreaLightData.Scene)).ApplyToShader((num14));
					((LtcAreaLightGpuBuffer)(LtcAreaLightData.Character)).ApplyToShader((num5));
					if ((UnityEngine.Object)(ltcLut1) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0437;
				case 29:
					num13 = 0;
					goto IL_07f7;
				case 10:
					((LtcAreaLightGpuBuffer)(LtcAreaLightData.Character)).Write((num5), (vector), (vector2), (vector3), (vector4), (color), (vGameLtcAreaLight.intensity), ((vGameLtcAreaLight.doubleSide ? ((byte)1) : ((byte)0))) != 0, (num7), (vGameLtcAreaLight.additionalRoughness), (num8), (num9), (num10), (num11), (num12));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0218;
				case 31:
					num6 = ((VGameLtcAreaLight)(vGameLtcAreaLight)).TextureIndex;
					goto IL_083d;
				case 39:
					if ((UnityEngine.Object)(filteredSpecular) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01a6;
				case 6:
					GeometryUtility.CalculateFrustumPlanes((Camera)(camera), (SharedFrustumPlanes));
					array = SharedFrustumPlanes;
					goto IL_058a;
				case 17:
					if (num5 < num2)
					{
						goto IL_0464;
					}
					goto IL_0544;
				case 5:
					Shader.SetGlobalTexture((LtcAreaLightData.FilteredDiffuseArrayId), (Texture)(filteredDiffuse));
					goto IL_0458;
				case 23:
					num4 = ((UnityEngine.Object)(filteredSpecular) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_082f;
				case 36:
					num3 = 0;
					goto IL_0805;
				case 7:
					{
						LtcAreaLightManager.CaptureUploadCache((Camera)(camera), (num2), (Texture)(ltcLut1), (Texture)(ltcLut2), (Texture)(filteredDiffuse), (Texture)(filteredSpecular), (filterLevelCount));
						return;
					}
					IL_0572:
					num = 4;
					break;
					IL_07f7:
					num15 = num13;
					num = 2;
					break;
					IL_0437:
					num = 3;
					break;
					IL_0805:
					num16 = num3;
					num = 12;
					break;
					IL_077b:
					num6 = -1;
					goto IL_083d;
					IL_0458:
					num = 39;
					break;
					IL_083d:
					num19 = num6;
					num = 28;
					break;
					IL_0464:
					num = 41;
					break;
					IL_03c6:
					num = 9;
					break;
					IL_0544:
					num = 40;
					break;
					IL_01a6:
					num = 7;
					break;
					IL_0218:
					num = 33;
					break;
					IL_02f6:
					num = 0;
					break;
					IL_041f:
					if (flag2)
					{
						num = 10;
						break;
					}
					goto IL_0218;
					IL_082f:
					num18 = num4;
					num = 35;
					break;
					IL_058a:
					num = 32;
					break;
				}
			}
		}

		private static bool CanSkipUpload(Camera camera, int maxLights, Texture lut1, Texture lut2, Texture diffuse, Texture specular, int filterLevels)
		{
			int num;
			if (_hasUploadCache)
			{
				num = 14;
				goto IL_000b;
			}
			goto IL_0199;
			IL_0199:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (!(UnityEngine.Object)(lut1) != (UnityEngine.Object)(_snapLut1))
					{
						num = 13;
						continue;
					}
					break;
				case 11:
					num2 += 1;
					goto IL_013a;
				case 5:
					if (!(UnityEngine.Object)(specular) != (UnityEngine.Object)(_snapSpecular))
					{
						num = 15;
						continue;
					}
					break;
				case 13:
					if (!(UnityEngine.Object)(lut2) != (UnityEngine.Object)(_snapLut2))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (filterLevels == _snapFilterLevels)
					{
						num = 9;
						continue;
					}
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					if (maxLights == _snapMaxLights)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (!(UnityEngine.Object)(diffuse) != (UnityEngine.Object)(_snapDiffuse))
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num = ((num2 >= ActiveLights.Count) ? 4 : 6);
					continue;
				case 12:
					num2 = 0;
					goto IL_013a;
				case 10:
					if (LtcAreaLightManager.IsSameCamera((Camera)(camera)))
					{
						num = 12;
						continue;
					}
					break;
				case 7:
					return (byte)(0) != 0;
				case 15:
					if (ActiveLights.Count == _snapActiveCount)
					{
						num = 10;
						continue;
					}
					break;
				case 8:
					if (((VGameLtcAreaLight)(vGameLtcAreaLight)).IsTransformUnchanged())
					{
						num = 11;
						continue;
					}
					goto IL_0070;
				case 6:
					vGameLtcAreaLight = ActiveLights[num2];
					if (!(UnityEngine.Object)(vGameLtcAreaLight) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_0070;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_0070:
					num = 7;
					continue;
					IL_013a:
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0199;
		}

		private static bool IsSameCamera(Camera camera)
		{
						goto __obf_state_89_default;
			__obf_state_89_default:
				if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					if (_snapHasCamera)
					{
						goto __obf_state_89_4;
					}
					goto IL_002f;
				}
				goto __obf_state_89_0;
			__obf_state_89_3:
				return (((Camera)(camera)).nonJitteredProjectionMatrix) == (_snapProjection);
			__obf_state_89_0:
				return (_snapHasCamera ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			__obf_state_89_4:
				if (((UnityEngine.Object)(camera)).GetInstanceID() == _snapCameraId)
				{
					goto __obf_state_89_1;
				}
				goto IL_002f;
			__obf_state_89_1:
				if ((((Camera)(camera)).worldToCameraMatrix) == (_snapWorldToCamera))
				{
					goto __obf_state_89_3;
				}
				goto IL_002f;
			__obf_state_89_5:
				{
					return (byte)(0) != 0;
				}
			IL_002f:
				goto __obf_state_89_5;


		}

		private static void CaptureUploadCache(Camera camera, int maxLights, Texture lut1, Texture lut2, Texture diffuse, Texture specular, int filterLevels)
		{
			int num = 5;
			int num2 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < ActiveLights.Count) ? 3 : 2);
					break;
				case 6:
					((VGameLtcAreaLight)(vGameLtcAreaLight)).CacheTransform();
					goto IL_0039;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0049;
				case 7:
					num2 = 0;
					goto IL_0049;
				case 0:
					_snapCameraId = ((UnityEngine.Object)(camera)).GetInstanceID();
					_snapWorldToCamera = ((Camera)(camera)).worldToCameraMatrix;
					_snapProjection = ((Camera)(camera)).nonJitteredProjectionMatrix;
					goto IL_0031;
				default:
					_snapMaxLights = maxLights;
					_snapFilterLevels = filterLevels;
					_snapLut1 = lut1;
					_snapLut2 = lut2;
					_snapDiffuse = diffuse;
					_snapSpecular = specular;
					_snapActiveCount = ActiveLights.Count;
					_snapHasCamera = (UnityEngine.Object)(camera) != (UnityEngine.Object)(null);
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0031;
				case 3:
					vGameLtcAreaLight = ActiveLights[num2];
					if ((UnityEngine.Object)(vGameLtcAreaLight) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0039;
				case 2:
					{
						_hasUploadCache = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0039:
					num = 4;
					break;
					IL_0031:
					num = 7;
					break;
					IL_0049:
					num = 1;
					break;
				}
			}
		}

		public static void ClearShaderData()
		{
			LtcAreaLightData.Clear();
			LtcAreaLightManager.UploadedSceneLightCount = (0);
			LtcAreaLightManager.UploadedCharacterLightCount = (0);
			((LtcAreaLightGpuBuffer)(LtcAreaLightData.Scene)).ApplyToShader((0));
			((LtcAreaLightGpuBuffer)(LtcAreaLightData.Character)).ApplyToShader((ExprUtility.Multiply((-1691519837), (0))));
			_hasUploadCache = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
