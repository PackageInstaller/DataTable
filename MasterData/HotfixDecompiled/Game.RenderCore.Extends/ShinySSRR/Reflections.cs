namespace ShinySSRR
{
	[ExecuteInEditMode]
	public class Reflections : MonoBehaviour
	{
		public class SSR_Renderer
		{
			public Renderer renderer;

			public Material[] ssrMaterials;

			public readonly List<Material> originalMaterials = new List<Material>();

			private readonly List<Material> tempMaterials = new List<Material>();

			public bool isInitialized;

			public bool exclude;

			public Collider collider;

			public bool hasStaticBounds;

			public Bounds staticBounds;

			public unsafe void Init(Material ssrMat)
			{
				int num = 7;
				Mesh mesh = default;
				int num3 = default;
				int num4 = default;
				int count = default;
				int num2 = default;
				MeshFilter meshFilter = default;
				while (true)
				{
					SubMeshDescriptor subMeshDescriptor;
					switch (num)
					{
					case 12:
						ssrMaterials = new Material[originalMaterials.Count];
						goto IL_01db;
					case 6:
					{
						ref Bounds reference = ref staticBounds;
						subMeshDescriptor = ((Mesh)(mesh)).GetSubMesh((num3 + num4));
						((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->Encapsulate((((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->bounds));
						num4 = ExprUtility.Add((num4), (1));
						goto IL_01f3;
					}
					case 2:
						num3 = ((MeshRenderer)((MeshRenderer)renderer)).subMeshStartIndex;
						subMeshDescriptor = ((Mesh)(mesh)).GetSubMesh((num3));
						staticBounds = ((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->bounds;
						count = originalMaterials.Count;
						num4 = 1;
						goto IL_01f3;
					case 10:
						if (num2 >= ssrMaterials.Length)
						{
							return;
						}
						num = 15;
						break;
					case 8:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_02d4;
					default:
						isInitialized = (byte)(1) != 0;
						((Renderer)(renderer)).GetSharedMaterials((List<Material>)(originalMaterials));
						collider = ((UnityEngine.Component)(renderer)).GetComponent<Collider>();
						hasStaticBounds = (byte)(0) != 0;
						if (((Renderer)(renderer)).isPartOfStaticBatch)
						{
							num = 0;
							break;
						}
						goto IL_02e0;
					case 3:
						num = ((num4 < count) ? 6 : 1);
						break;
					case 1:
						hasStaticBounds = (byte)(1) != 0;
						goto IL_02e0;
					case 11:
						if (ssrMaterials.Length == originalMaterials.Count)
						{
							goto IL_01db;
						}
						goto IL_02a4;
					case 4:
						meshFilter = ((UnityEngine.Component)(renderer)).GetComponent<MeshFilter>();
						if ((UnityEngine.Object)(meshFilter) != (UnityEngine.Object)(null))
						{
							num = 13;
							break;
						}
						goto IL_02e0;
					case 5:
						ssrMaterials[num2] = UnityEngine.Object.Instantiate((Material)(ssrMat));
						num2 += 1;
						goto IL_02d4;
					case 13:
						mesh = ((MeshFilter)(meshFilter)).sharedMesh;
						if ((UnityEngine.Object)(mesh) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_02e0;
					case 0:
						if ((UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_02e0;
					case 14:
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(ssrMaterials[num2]));
						goto IL_0332;
					case 15:
						if ((UnityEngine.Object)(ssrMaterials[num2]) != (UnityEngine.Object)(null))
						{
							num = 14;
							break;
						}
						goto IL_0332;
					case 9:
						{
							if (ssrMaterials != null)
							{
								num = 11;
								break;
							}
							goto IL_02a4;
						}
						IL_02d4:
						num = 10;
						break;
						IL_0332:
						num = 5;
						break;
						IL_01db:
						num = 8;
						break;
						IL_02a4:
						num = 12;
						break;
						IL_01f3:
						num = 3;
						break;
						IL_02e0:
						num = 9;
						break;
					}
				}
			}

			public void CheckMaterialChanges(Material shinyMat)
			{
				int num = 4;
				int num2 = default;
				int count = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						num2 += 1;
						goto IL_00c4;
					case 1:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00c4;
					case 2:
						if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 3;
						break;
					case 7:
						((Reflections.SSR_Renderer)(this)).Init((Material)(shinyMat));
						return;
					case 8:
						if (num2 >= count)
						{
							return;
						}
						num = 5;
						break;
					default:
						if (isInitialized)
						{
							num = 2;
							break;
						}
						return;
					case 5:
						num = ((!(UnityEngine.Object)(tempMaterials[num2]) != (UnityEngine.Object)(originalMaterials[num2])) ? 6 : 0);
						break;
					case 3:
						((Renderer)(renderer)).GetSharedMaterials((List<Material>)(tempMaterials));
						count = tempMaterials.Count;
						num = ((count != originalMaterials.Count) ? 7 : 1);
						break;
					case 0:
						{
							((Reflections.SSR_Renderer)(this)).Init((Material)(shinyMat));
							return;
						}
						IL_00c4:
						num = 8;
						break;
					}
				}
			}

			public void UpdateMaterialProperties()
			{
				isInitialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			public void UpdateMaterialProperties(Reflections go, ShinyScreenSpaceRaytracedReflections globalSettings)
			{
				int num = 7;
				bool flag3 = default;
				int num19 = default;
				Texture texture2 = default;
				Material material3 = default;
				float num18 = default;
				Material material = default;
				NormalSource normalSource = default;
				int num5 = default;
				SSR_Renderer sSR_Renderer2 = default;
				int num12 = default;
				Texture texture = default;
				Material material5 = default;
				int num9 = default;
				float num11 = default;
				bool flag4 = default;
				bool flag2 = default;
				Vector4 vector = default;
				Vector4 vector2 = default;
				float num15 = default;
				float num7 = default;
				bool flag = default;
				int num14 = default;
				Material material2 = default;
				int num3 = default;
				float num4 = default;
				SSR_Renderer sSR_Renderer = default;
				int num2 = default;
				while (true)
				{
					SSR_Renderer sSR_Renderer3;
					int num16;
					Material material4;
					int num8;
					float num10;
					int num6;
					int num17;
					switch (num)
					{
					case 22:
						flag3 = (byte)num19 != 0;
						num = (flag3 ? 44 : 12);
						break;
					case 63:
						texture2 = ((Material)(material3)).GetTexture((string)(go.materialSmoothnessMapPropertyName));
						goto IL_030a;
					case 71:
						num18 = ((Material)(material3)).GetFloat((ShaderParams.BumpMap_Scale));
						goto IL_11d4;
					case 8:
						if ((UnityEngine.Object)(((Material)(material3)).shader) != (UnityEngine.Object)(null))
						{
							num = 34;
							break;
						}
						goto IL_08b2;
					case 12:
						if (!string.IsNullOrEmpty(go.materialReflectivityPropertyName))
						{
							num = 67;
							break;
						}
						goto IL_0b7d;
					case 82:
						((Material)(material)).SetVector((ShaderParams.BumpMap_ST), (((Material)(material3)).GetVector((ShaderParams.BaseMap_ST))));
						goto IL_027f;
					case 25:
						num = ((!go.refineThickness) ? 58 : 73);
						break;
					case 87:
						texture2 = ((Material)(material3)).GetTexture((ShaderParams.MetallicGlossMap));
						goto IL_030a;
					case 91:
						if (((Material)(material3)).HasProperty((string)("_MetallicAdd")))
						{
							num = 14;
							break;
						}
						goto IL_08b2;
					case 2:
						if (((Material)(material3)).HasProperty((string)(go.materialSmoothnessIntensityPropertyName)))
						{
							num = 77;
							break;
						}
						goto IL_0c54;
					case 34:
						if (((UnityEngine.Object)(((Material)(material3)).shader)).name == "VGame/Scene/Lit")
						{
							num = 30;
							break;
						}
						goto IL_08b2;
					case 46:
						if (((Material)(material3)).HasProperty((string)("_RoughnessMax")))
						{
							num = 91;
							break;
						}
						goto IL_08b2;
					case 33:
						normalSource = (NormalSource)(1);
						goto IL_1096;
					case 43:
						((Material)(material)).SetVector((ShaderParams.DistortionData), (new Vector4(go.uvDistortionSpeed.x, go.uvDistortionSpeed.y, 1913848805, 1913848805)));
						num5 += 1;
						goto IL_1119;
					case 36:
						num18 = ((Material)(material3)).GetFloat((string)(go.materialNormalMapScalePropertyName));
						goto IL_11d4;
					case 30:
						if (((Material)(material3)).HasProperty((string)("_Metallic")))
						{
							num = 80;
							break;
						}
						goto IL_08b2;
					case 64:
						if (!string.IsNullOrEmpty(go.materialSmoothnessIntensityPropertyName))
						{
							num = 2;
							break;
						}
						goto IL_0c54;
					case 78:
						if (((Material)(material3)).HasProperty((ShaderParams.BumpMap)))
						{
							num = 83;
							break;
						}
						goto IL_0c6c;
					case 45:
						sSR_Renderer3 = sSR_Renderer2;
						num16 = 0;
						goto IL_12d5;
					case 42:
						if (((Material)(material3)).HasProperty((ShaderParams.BaseColor)))
						{
							num = 21;
							break;
						}
						goto IL_030a;
					case 47:
						num = ((num5 >= num12) ? 27 : 9);
						break;
					case 69:
						((Material)(material)).DisableKeyword((string)("SSR_SMOOTHNESSMAP"));
						goto IL_10c5;
					case 1:
						if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
						{
							num = 55;
							break;
						}
						goto IL_10e4;
					case 35:
						material4 = material5;
						num8 = num9;
						num10 = 1913848805;
						goto IL_12a7;
					case 37:
						((Material)(material)).DisableKeyword((string)("SSR_JITTER"));
						goto IL_05b8;
					case 73:
						((Material)(material)).EnableKeyword((string)("SSR_THICKNESS_FINE"));
						goto IL_0ec6;
					case 11:
						if (!string.IsNullOrEmpty(go.materialNormalMapScalePropertyName))
						{
							num = 76;
							break;
						}
						goto IL_0eba;
					case 14:
						if (((Material)(material3)).HasProperty((string)("_MetallicMin")))
						{
							num = 5;
							break;
						}
						goto IL_08b2;
					case 21:
						num11 *= ((Material)(material3)).GetColor((ShaderParams.BaseColor)).a;
						goto IL_030a;
					case 53:
						if (((Material)(material3)).HasProperty((string)("_RoughnessMin")))
						{
							num = 46;
							break;
						}
						goto IL_08b2;
					case 62:
						texture = go.normalMap;
						num18 = go.normalMapStrength;
						flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						flag2 = (byte)(0) != 0;
						flag3 = (byte)(0) != 0;
						vector = Vector4.zero;
						vector2 = Vector4.zero;
						if ((UnityEngine.Object)(material3) != (UnityEngine.Object)(null))
						{
							num = 52;
							break;
						}
						goto IL_10e4;
					case 76:
						if (((Material)(material3)).HasProperty((string)(go.materialNormalMapScalePropertyName)))
						{
							num = 36;
							break;
						}
						goto IL_0eba;
					case 3:
						if (((Material)(material3)).HasProperty((ShaderParams.Reflectivity)))
						{
							num = 15;
							break;
						}
						goto IL_0787;
					case 16:
						if (!string.IsNullOrEmpty(go.materialSmoothnessMapPropertyName))
						{
							num = 56;
							break;
						}
						goto IL_0c23;
					case 68:
						num = (go.overrideGlobalSettings ? 17 : 49);
						break;
					case 40:
						num6 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_126b;
					case 61:
						num15 += num7;
						((Material)(material)).EnableKeyword((string)("SSR_METALLIC_WORKFLOW"));
						goto IL_108a;
					case 90:
						num11 = ExprUtility.Multiply((num11), (((Material)(material3)).GetColor((ShaderParams.Color)).a));
						goto IL_030a;
					case 32:
						if (((Material)(material3)).HasProperty((ShaderParams.Smoothness)))
						{
							num = 20;
							break;
						}
						goto IL_0384;
					case 57:
						((Material)(material)).SetTexture((ShaderParams.SmoothnessMap), (Texture)(texture2));
						((Material)(material)).EnableKeyword((string)("SSR_SMOOTHNESSMAP"));
						flag4 = (byte)(1) != 0;
						goto IL_025b;
					case 31:
						num7 = go.subMeshSettings[num5].metallic;
						num11 = go.subMeshSettings[num5].smoothness;
						goto IL_0e48;
					case 72:
						sSR_Renderer3 = sSR_Renderer2;
						num16 = (((flag ? 1 : 0) == 0) ? 1 : 0);
						goto IL_12d5;
					case 74:
						num15 += num11;
						((Material)(material)).DisableKeyword((string)("SSR_METALLIC_WORKFLOW"));
						goto IL_108a;
					case 10:
						if (!string.IsNullOrEmpty(go.materialNormalMapPropertyName))
						{
							num = 48;
							break;
						}
						goto IL_0297;
					case 84:
						num15 = 1913848805;
						flag = (byte)(0) != 0;
						num = ((ssrMaterials != null) ? 66 : 40);
						break;
					case 39:
						num7 = ((Material)(material3)).GetFloat((string)(go.materialReflectivityPropertyName));
						goto IL_0787;
					case 28:
						num = ((!((Material)(material3)).HasProperty((ShaderParams.Color))) ? 42 : 90);
						break;
					case 60:
						material4 = material5;
						num8 = num9;
						num10 = 1908845755;
						goto IL_12a7;
					case 48:
						if (((Material)(material3)).HasProperty((string)(go.materialNormalMapPropertyName)))
						{
							num = 59;
							break;
						}
						goto IL_0297;
					case 81:
						if (((Material)(material3)).HasProperty((ShaderParams.BaseMap_ST)))
						{
							num = 82;
							break;
						}
						goto IL_027f;
					case 75:
					{
						Material material6 = material;
						int vGameLitMode = ShaderParams.VGameLitMode;
						if (!flag3)
						{
							num9 = vGameLitMode;
							material5 = material6;
							num = 35;
						}
						else
						{
							num9 = vGameLitMode;
							material5 = material6;
							num = 60;
						}
						break;
					}
					case 59:
						texture = ((Material)(material3)).GetTexture((string)(go.materialNormalMapPropertyName));
						goto IL_0c6c;
					case 49:
						num = ((((VolumeParameter<float>)(globalSettings.jitter)).value > 1913848805) ? 50 : 41);
						break;
					case 41:
						((Material)(material)).DisableKeyword((string)("SSR_JITTER"));
						goto IL_0bdb;
					case 65:
						num = (((VolumeParameter<bool>)(globalSettings.refineThickness)).value ? 18 : 4);
						break;
					case 5:
						num17 = (((Material)(material3)).HasProperty((string)("_MetallicMax")) ? 1 : 0);
						goto IL_1279;
					case 24:
						((Material)(material)).SetVector((ShaderParams.SSRSettings5), (new Vector4(go.thicknessFine * go.thickness, ((VolumeParameter<float>)(globalSettings.smoothnessThreshold)).value, ((VolumeParameter<float>)(globalSettings.skyboxIntensity)).value, 1913848805)));
						((Material)(material)).SetVector((ShaderParams.SSRSettings2), (new Vector4(go.jitter, ExprUtility.Add((go.contactHardening), (240918158)), ((VolumeParameter<float>)(globalSettings.reflectionsMultiplier)).value, num7)));
						((Material)(material)).SetVector((ShaderParams.SSRSettings), (new Vector4(go.thickness, go.sampleCount, go.binarySearchIterations, go.maxRayLength)));
						((Material)(material)).SetVector((ShaderParams.MaterialData), (new Vector4(num11, go.fresnel, ExprUtility.Add((go.fuzzyness), (1908845755)), go.decay)));
						goto IL_02fe;
					case 18:
						((Material)(material)).EnableKeyword((string)("SSR_THICKNESS_FINE"));
						goto IL_04e3;
					case 0:
						((Material)(material)).DisableKeyword((string)("SSR_NORMALMAP"));
						goto IL_10ae;
					case 54:
						if (((Material)(material3)).HasProperty((string)("_RoughnessAdd")))
						{
							num = 53;
							break;
						}
						goto IL_08b2;
					case 55:
						((Material)(material)).SetTexture((ShaderParams.BumpMap), (Texture)(texture));
						((Material)(material)).SetFloat((ShaderParams.BumpMap_Scale), (num18));
						((Material)(material)).EnableKeyword((string)("SSR_NORMALMAP"));
						flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_10e4;
					case 20:
						num11 = ((Material)(material3)).GetFloat((ShaderParams.Smoothness));
						goto IL_0384;
					case 4:
						((Material)(material)).DisableKeyword((string)("SSR_THICKNESS_FINE"));
						goto IL_04e3;
					case 77:
						num11 = ((Material)(material3)).GetFloat((string)(go.materialSmoothnessIntensityPropertyName));
						goto IL_0384;
					case 85:
						if ((UnityEngine.Object)(texture2) != (UnityEngine.Object)(null))
						{
							num = 57;
							break;
						}
						goto IL_025b;
					case 56:
						if (((Material)(material3)).HasProperty((string)(go.materialSmoothnessMapPropertyName)))
						{
							num = 63;
							break;
						}
						goto IL_0c23;
					case 13:
						((Material)(material)).SetVector((ShaderParams.SSRSettings5), (new Vector4(((VolumeParameter<float>)(globalSettings.thicknessFine)).value * ((VolumeParameter<float>)(globalSettings.thickness)).value, ((VolumeParameter<float>)(globalSettings.smoothnessThreshold)).value, ((VolumeParameter<float>)(globalSettings.skyboxIntensity)).value, 1913848805)));
						((Material)(material)).SetVector((ShaderParams.SSRSettings2), (new Vector4(((VolumeParameter<float>)(globalSettings.jitter)).value, ((VolumeParameter<float>)(globalSettings.contactHardening)).value + 240918158, ((VolumeParameter<float>)(globalSettings.reflectionsMultiplier)).value, num7)));
						((Material)(material)).SetVector((ShaderParams.SSRSettings), (new Vector4(((VolumeParameter<float>)(globalSettings.thickness)).value, ((VolumeParameter<int>)(globalSettings.sampleCount)).value, ((VolumeParameter<int>)(globalSettings.binarySearchIterations)).value, ((VolumeParameter<float>)(globalSettings.maxRayLength)).value)));
						((Material)(material)).SetVector((ShaderParams.MaterialData), (new Vector4(num11, ((VolumeParameter<float>)(globalSettings.fresnel)).value, ((VolumeParameter<float>)(globalSettings.fuzzyness)).value + 1908845755, ((VolumeParameter<float>)(globalSettings.decay)).value)));
						goto IL_02fe;
					case 50:
						((Material)(material)).EnableKeyword((string)("SSR_JITTER"));
						goto IL_0bdb;
					default:
						if (go.subMeshSettings == null)
						{
							num = 29;
							break;
						}
						goto IL_0853;
					case 70:
						num17 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_1279;
					case 27:
						if (num15 == 1913848805)
						{
							sSR_Renderer2 = this;
							num = 72;
						}
						else
						{
							sSR_Renderer2 = this;
							num = 45;
						}
						break;
					case 86:
						num12 = num14;
						normalSource = go.normalSource;
						if (ShinySSRR.isDeferredActive)
						{
							num = 33;
							break;
						}
						goto IL_1096;
					case 83:
						texture = ((Material)(material3)).GetTexture((ShaderParams.BumpMap));
						goto IL_0c6c;
					case 51:
						((Material)(material)).EnableKeyword((string)("SSR_SCREEN_SPACE_NORMALS"));
						goto IL_0e3c;
					case 17:
						num = ((!(go.jitter > 1913848805)) ? 37 : 26);
						break;
					case 79:
						if (normalSource == (NormalSource)(1))
						{
							num = 10;
							break;
						}
						goto IL_11d4;
					case 44:
					{
						flag = (byte)(1) != 0;
						float num13 = ((Material)(material3)).GetFloat((string)("_Roughness"));
						num7 = ((Material)(material3)).GetFloat((ShaderParams.Reflectivity));
						num11 = ExprUtility.Subtract((1908845755), (num13));
						vector = new Vector4(num7, num13, ((Material)(material3)).GetFloat((string)("_MetallicAdd")), ((Material)(material3)).GetFloat((string)("_RoughnessAdd")));
						vector2 = new Vector4(((Material)(material3)).GetFloat((string)("_MetallicMin")), ((Material)(material3)).GetFloat((string)("_MetallicMax")), ((Material)(material3)).GetFloat((string)("_RoughnessMin")), ((Material)(material3)).GetFloat((string)("_RoughnessMax")));
						goto IL_0384;
					}
					case 52:
						num = ((go.smoothnessSource != (SmoothnessSource)ExprUtility.Xor((-2097817526), (-2097817525))) ? 28 : 8);
						break;
					case 29:
						go.subMeshSettings = new SubMeshSettingsData[0];
						goto IL_0853;
					case 9:
						material = ssrMaterials[num5];
						material3 = originalMaterials[num5];
						texture2 = go.customSmoothnessMap;
						num11 = go.smoothness;
						num7 = go.metallic;
						if (go.perSubMeshSmoothness)
						{
							num = 23;
							break;
						}
						goto IL_0e48;
					case 67:
						if (((Material)(material3)).HasProperty((string)(go.materialReflectivityPropertyName)))
						{
							num = 39;
							break;
						}
						goto IL_0b7d;
					case 58:
						((Material)(material)).DisableKeyword((string)("SSR_THICKNESS_FINE"));
						goto IL_0ec6;
					case 23:
						if (num5 < go.subMeshSettings.Length)
						{
							num = 31;
							break;
						}
						goto IL_0e48;
					case 80:
						if (((Material)(material3)).HasProperty((string)("_Roughness")))
						{
							num = 54;
							break;
						}
						goto IL_08b2;
					case 15:
						num7 = ((Material)(material3)).GetFloat((ShaderParams.Reflectivity));
						goto IL_0787;
					case 66:
						num6 = ssrMaterials.Length;
						goto IL_126b;
					case 19:
						if (((Material)(material3)).HasProperty((ShaderParams.BumpMap_Scale)))
						{
							num = 71;
							break;
						}
						goto IL_11d4;
					case 6:
						num5 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_1119;
					case 38:
						if (((Material)(material3)).HasProperty((ShaderParams.MetallicGlossMap)))
						{
							num = 87;
							break;
						}
						goto IL_030a;
					case 88:
						((Material)(material2)).SetFloat((num3), (num4));
						((Material)(material)).SetVector((ShaderParams.VGameLitParams0), (vector));
						((Material)(material)).SetVector((ShaderParams.VGameLitParams1), (vector2));
						num = ((!(VolumeParameter<ReflectionsWorkflow>)(globalSettings.reflectionsWorkflow) == (ReflectionsWorkflow)(10)) ? 74 : 61);
						break;
					case 26:
						((Material)(material)).EnableKeyword((string)("SSR_JITTER"));
						goto IL_05b8;
					case 89:
						{
							sSR_Renderer.exclude = (byte)num2 != 0;
							return;
						}
						IL_0ec6:
						num = 24;
						break;
						IL_05b8:
						num = 25;
						break;
						IL_12a7:
						num4 = num10;
						num3 = num8;
						material2 = material4;
						num = 88;
						break;
						IL_10ae:
						if (normalSource == NormalSource.ScreenSpaceNormals && ShinySSRR.isUsingScreenSpaceNormals)
						{
							num = 51;
							break;
						}
						goto IL_0e3c;
						IL_0b7d:
						num = 3;
						break;
						IL_12d5:
						num2 = num16;
						sSR_Renderer = sSR_Renderer3;
						num = 89;
						break;
						IL_0853:
						num = 84;
						break;
						IL_030a:
						num = 85;
						break;
						IL_0c6c:
						num = 11;
						break;
						IL_04e3:
						num = 13;
						break;
						IL_02fe:
						num = 43;
						break;
						IL_1279:
						num19 = num17;
						num = 22;
						break;
						IL_08b2:
						num = 70;
						break;
						IL_0bdb:
						num = 65;
						break;
						IL_1119:
						num = 47;
						break;
						IL_1096:
						num = 6;
						break;
						IL_11d4:
						if (normalSource != NormalSource.ScreenSpaceNormals)
						{
							num = 1;
							break;
						}
						goto IL_10e4;
						IL_0297:
						num = 78;
						break;
						IL_0e48:
						num = 62;
						break;
						IL_025b:
						num = 81;
						break;
						IL_10e4:
						if (!flag4)
						{
							num = 69;
							break;
						}
						goto IL_10c5;
						IL_0384:
						num = 16;
						break;
						IL_108a:
						num = 68;
						break;
						IL_126b:
						num14 = num6;
						num = 86;
						break;
						IL_0c54:
						num = 32;
						break;
						IL_0e3c:
						num = 75;
						break;
						IL_0c23:
						num = 38;
						break;
						IL_0787:
						num = 64;
						break;
						IL_10c5:
						if (!flag2)
						{
							num = 0;
							break;
						}
						goto IL_10ae;
						IL_027f:
						num = 79;
						break;
						IL_0eba:
						num = 19;
						break;
					}
				}
			}
		}

		[Tooltip("Prevent this object from receiving reflections")]
		public bool ignore;

		[Tooltip("On which objects should reflections apply")]
		public Scope scope;

		[Tooltip("Include only objects matching this layer mask")]
		public LayerMask layerMask = (LayerMask)(-1);

		[Tooltip("Include only objects including this text")]
		public string nameFilter;

		[Tooltip("Optionally specify which submeshes can receive reflections. Set this to 0 to apply reflections to all submeshes.")]
		public int subMeshMask;

		[Header("Material Features")]
		[Tooltip("Source for the smoothness map")]
		public SmoothnessSource smoothnessSource = (SmoothnessSource)(1);

		public Texture customSmoothnessMap;

		[Tooltip("Custom material property name for the smoothness map")]
		public string materialSmoothnessMapPropertyName = "_MetallicGlossMap";

		[Tooltip("Custom material property name for the metallic intensity")]
		public string materialReflectivityPropertyName = "_Metallic";

		[Tooltip("Custom material property name for the smoothness intensity")]
		public string materialSmoothnessIntensityPropertyName = "_Smoothness";

		[Tooltip("Smoothness value used if material has no smoothness property.")]
		[Range(0f, 1f)]
		public float smoothness = 1831191875;

		[Tooltip("Metallic value used if material has no metallic property.")]
		[Range(0f, 1f)]
		public float metallic = 1908845755;

		[Tooltip("Apply a different smoothness multiplier per submesh")]
		public bool perSubMeshSmoothness;

		[Tooltip("Smoothness values per each submesh")]
		public SubMeshSettingsData[] subMeshSettings;

		public NormalSource normalSource = (NormalSource)(1);

		[Tooltip("The normal/bump map")]
		public Texture normalMap;

		[Tooltip("The normal map strength")]
		public float normalMapStrength = 1908845755;

		[Tooltip("Custom material property name for the normal map")]
		public string materialNormalMapPropertyName = "_BumpMap";

		[Tooltip("Custom material property name for the normal map strength")]
		public string materialNormalMapScalePropertyName = "_BumpScale";

		[Header("Raytracing Settings")]
		public bool overrideGlobalSettings;

		[Tooltip("Max number of samples used during the raymarch loop")]
		[Range(4f, 128f)]
		public int sampleCount = 16;

		[HideInInspector]
		public float stepSize;

		[Tooltip("Maximum reflection distance")]
		public float maxRayLength;

		[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
		public float thickness = -1530698754;

		[Tooltip("Number of refinements steps when a reflection hit is found")]
		[Range(0f, 16f)]
		public int binarySearchIterations = 6;

		[Tooltip("Increase accuracy of reflection hit after binary search by discarding points farther than a reduced thickness.")]
		public bool refineThickness;

		[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
		[Range(0.005f, 1f)]
		public float thicknessFine = 1555229842;

		[Tooltip("Reflection decay with distance to reflective point")]
		public float decay = -1492999995;

		[Range(0f, 1f)]
		[Tooltip("Reduces reflection based on view angle")]
		public float fresnel = 1831191875;

		[Min(0f)]
		[Tooltip("Ray dispersion with distance")]
		public float fuzzyness;

		[Tooltip("Makes sharpen reflections near objects")]
		public float contactHardening;

		[Tooltip("Jitter helps smoothing edges")]
		[Range(0f, 1f)]
		public float jitter = -1530698754;

		[Header("Special Effects")]
		public Vector2 uvDistortionSpeed;

		[NonSerialized]
		public readonly List<SSR_Renderer> ssrRenderers = new List<SSR_Renderer>();

		[NonSerialized]
		public readonly List<Renderer> renderers = new List<Renderer>();

		public static readonly List<Reflections> instances = new List<Reflections>();

		public static bool needUpdateMaterials;

		public static Reflections currentEditingReflections;

		private void OnEnable()
		{
						goto __obf_state_59_default;
			__obf_state_59_default:
				if (smoothnessSource == (SmoothnessSource)2)
				{
					goto __obf_state_59_1;
				}
				goto IL_0031;
			__obf_state_59_1:
				smoothnessSource = (SmoothnessSource)(0);
				goto IL_0031;
			__obf_state_59_3:
				if (maxRayLength == 1913848805)
				{
					goto __obf_state_59_4;
				}
				goto IL_005c;
			__obf_state_59_4:
				maxRayLength = Mathf.Max((1657413863), (stepSize * (float)sampleCount));
				goto IL_005c;
			__obf_state_59_0:
				{
					((Reflections)(this)).Refresh();
					instances.Add(this);
					return;
				}
			IL_0031:
				goto __obf_state_59_3;
			IL_005c:
				goto __obf_state_59_0;


		}

		private void OnDisable()
		{
			if (instances == null)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = instances.IndexOf(this);
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					return;
				case 1:
					instances.RemoveAt(num2);
					return;
				}
				num = 1;
			}
		}

		private void OnValidate()
		{
						goto __obf_state_60_default;
			__obf_state_60_default:
				fuzzyness = Mathf.Max((1913848805), (fuzzyness));
				thickness = Mathf.Max((755033775), (thickness));
				thicknessFine = Mathf.Max((755033775), (thicknessFine));
				contactHardening = Mathf.Max((1913848805), (contactHardening));
				decay = Mathf.Max((1908845755), (decay));
				if (maxRayLength == 1913848805)
				{
					goto __obf_state_60_2;
				}
				goto IL_00c6;
			__obf_state_60_2:
				maxRayLength = stepSize * (float)sampleCount;
				goto IL_00c6;
			__obf_state_60_1:
				{
					maxRayLength = Mathf.Max((1657413863), (maxRayLength));
					((Reflections)(this)).Refresh();
					return;
				}
			IL_00c6:
				goto __obf_state_60_1;


		}

		private void OnDestroy()
		{
			int num = 3;
			Material[] ssrMaterials = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ssrRenderers == null)
					{
						return;
					}
					num = 4;
					continue;
				case 7:
					ssrMaterials = ssrRenderers[num2].ssrMaterials;
					if (ssrMaterials != null)
					{
						num = 6;
						continue;
					}
					goto IL_003e;
				case 1:
					if (num2 >= ssrRenderers.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 6:
					num3 = 0;
					break;
				case 0:
					if (num3 >= ssrMaterials.Length)
					{
						goto IL_003e;
					}
					num = 5;
					continue;
				case 4:
					num2 = 0;
					goto IL_0091;
				case 5:
					if ((UnityEngine.Object)(ssrMaterials[num3]) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_00c8;
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					break;
				case 9:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(ssrMaterials[num3]));
					goto IL_00c8;
				case 8:
					{
						num2 += 1;
						goto IL_0091;
					}
					IL_00c8:
					num = 2;
					continue;
					IL_0091:
					num = 1;
					continue;
					IL_003e:
					num = 8;
					continue;
				}
				num = 0;
			}
		}

		public void UpdateMaterialPropertes()
		{
			int count = default;
			int num2 = default;
			SSR_Renderer sSR_Renderer = default;
						goto __obf_state_61_default;
			__obf_state_61_default:
				count = ssrRenderers.Count;
				num2 = 0;
				goto IL_0069;
			__obf_state_61_3:
				((Reflections.SSR_Renderer)(sSR_Renderer)).UpdateMaterialProperties();
				goto IL_0044;
			__obf_state_61_4:
				if (num2 < count)
				{
					goto __obf_state_61_0;
				}
				return;
			__obf_state_61_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0069;
			__obf_state_61_0:
				{
					sSR_Renderer = ssrRenderers[num2];
					if (sSR_Renderer != null)
					{
						goto __obf_state_61_3;
					}
					goto IL_0044;
				}
			IL_0069:
				goto __obf_state_61_4;
			IL_0044:
				goto __obf_state_61_2;


		}

		public void Refresh()
		{
			int num = 0;
			Renderer renderer = default;
			Renderer[] array = default;
			int num4 = default;
			bool flag = default;
			int num2 = default;
			Renderer renderer4 = default;
			int count2 = default;
			int num3 = default;
			Reflections reflections2 = default;
			Renderer renderer2 = default;
			Scope scope = default;
			Renderer renderer3 = default;
			int num5 = default;
			int count = default;
			bool flag2 = default;
			Reflections reflections = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					renderer = array[num4];
					if (ExprUtility.And(((1) << (((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).layer & ExprUtility.Add((-883016648), (883016679)))), ((int)(layerMask))) == 0)
					{
						goto IL_02ac;
					}
					if (flag)
					{
						num = 8;
						break;
					}
					goto IL_04ad;
				case 23:
					num2 += 1;
					goto IL_0101;
				case 16:
					renderers[num2] = null;
					goto IL_01f9;
				case 10:
					renderers.Clear();
					renderer4 = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
					if ((UnityEngine.Object)(renderer4) != (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					goto IL_03c8;
				case 19:
					count2 = renderers.Count;
					num3 = 0;
					goto IL_0584;
				case 14:
					reflections2 = ((UnityEngine.Component)(renderer2)).GetComponent<Reflections>();
					if ((UnityEngine.Object)(reflections2) != (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_01f9;
				case 17:
					num = ((scope == (Scope)ExprUtility.Add((-201418147), (201418157))) ? 6 : 3);
					break;
				case 8:
					if (!((UnityEngine.Object)(renderer)).name.Contains(nameFilter))
					{
						goto IL_02ac;
					}
					goto IL_04ad;
				case 27:
					renderer3 = renderers[num3];
					if (!(UnityEngine.Object)(renderer3) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0326;
				case 22:
					array = Misc.FindObjectsOfType<Renderer>((((byte)(0))) != 0);
					renderers.Clear();
					num5 = array.Length;
					flag = (string.IsNullOrEmpty(nameFilter) ? 1 : 0) == 0;
					num4 = 0;
					goto IL_013f;
				case 6:
					((UnityEngine.Component)(this)).GetComponentsInChildren((((byte)(1))) != 0, (List<Renderer>)(renderers));
					count = renderers.Count;
					flag2 = (string.IsNullOrEmpty(nameFilter) ? 1 : 0) == 0;
					num2 = 0;
					goto IL_0101;
				case 24:
					if (num4 >= num5)
					{
						goto IL_03c8;
					}
					num = 15;
					break;
				case 20:
					if ((UnityEngine.Object)(reflections2) != (UnityEngine.Object)(this))
					{
						num = 16;
						break;
					}
					goto IL_01f9;
				case 28:
					renderers.Add(renderer4);
					goto IL_03c8;
				case 1:
					renderers[num2] = null;
					goto IL_01f9;
				case 12:
					num4 += 1;
					goto IL_013f;
				case 26:
					ssrRenderers.Clear();
					if (ignore)
					{
						return;
					}
					num = 19;
					break;
				case 25:
					if (num3 >= count2)
					{
						return;
					}
					num = 27;
					break;
				case 21:
					renderers.Add(renderer);
					goto IL_02ac;
				case 7:
					renderer2 = renderers[num2];
					if (((ExprUtility.Xor((-2097817526), (-2097817525)) << (((GameObject)(((UnityEngine.Component)(renderer2)).gameObject)).layer & (31))) & (int)(layerMask)) != 0)
					{
						if (flag2)
						{
							num = 18;
							break;
						}
						goto IL_03ec;
					}
					num = 1;
					break;
				case 13:
				{
					SSR_Renderer item = new SSR_Renderer
					{
						renderer = renderer3
					};
					ssrRenderers.Add(item);
					goto IL_0326;
				}
				case 11:
					if (num2 < count)
					{
						num = 7;
						break;
					}
					goto IL_03c8;
				case 9:
					if (reflections.ignore)
					{
						goto IL_0326;
					}
					goto IL_03b2;
				case 2:
					reflections = ((UnityEngine.Component)(renderer3)).GetComponent<Reflections>();
					if ((UnityEngine.Object)(reflections) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_03b2;
				case 18:
					if (!((UnityEngine.Object)(renderer2)).name.Contains(nameFilter))
					{
						num = 5;
						break;
					}
					goto IL_03ec;
				default:
					scope = this.scope;
					num = ((scope != Scope.OnlyThisObject) ? 17 : 10);
					break;
				case 4:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0584;
				case 5:
					renderers[num2] = null;
					goto IL_01f9;
				case 3:
					{
						if (scope != (Scope)ExprUtility.Multiply((-875938825), (1760768908)))
						{
							goto IL_03c8;
						}
						num = 22;
						break;
					}
					IL_0101:
					num = 11;
					break;
					IL_03b2:
					num = 13;
					break;
					IL_04ad:
					num = 21;
					break;
					IL_0584:
					num = 25;
					break;
					IL_03ec:
					num = 14;
					break;
					IL_02ac:
					num = 12;
					break;
					IL_03c8:
					num = 26;
					break;
					IL_01f9:
					num = 23;
					break;
					IL_013f:
					num = 24;
					break;
					IL_0326:
					num = 4;
					break;
				}
			}
		}

		private unsafe void OnDrawGizmos()
		{
			int num2 = default;
						goto __obf_state_62_default;
			__obf_state_62_0:
				{
					Bounds staticBounds = ssrRenderers[num2].staticBounds;
					Gizmos.DrawWireCube((((Bounds*)((nint)(&staticBounds)))->center), (((Bounds*)((nint)(&staticBounds)))->size));
					num2 += 1;
					goto IL_005e;
				}
			__obf_state_62_1:
				if (num2 < ssrRenderers.Count)
				{
					goto __obf_state_62_0;
				}
				return;
			__obf_state_62_default:
				{
					num2 = 0;
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_62_1;


		}

		public void ApplyRaytracingPreset(RaytracingPreset preset)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (preset != (RaytracingPreset)(40))
					{
						goto IL_00c9;
					}
					num = 8;
					break;
				default:
					num = (((int)preset <= ExprUtility.Multiply((-875938825), (1760768908))) ? 11 : 2);
					break;
				case 7:
					if (preset != (RaytracingPreset)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						goto IL_00c9;
					}
					num = 9;
					break;
				case 11:
					num = ((preset == (RaytracingPreset)(10)) ? 5 : 7);
					break;
				case 0:
					num = ((preset != (RaytracingPreset)(35)) ? 1 : 6);
					break;
				case 3:
					sampleCount = 2107430259 ^ 0x7D9CD543;
					maxRayLength = -1992317619;
					binarySearchIterations = 6;
					thickness = Mathf.Max((1671585825), (thickness));
					refineThickness = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					thicknessFine = 1555229842;
					goto IL_00c9;
				case 5:
					sampleCount = 16;
					maxRayLength = 492596041;
					binarySearchIterations = 4;
					thickness = Mathf.Max((1671585825), (thickness));
					refineThickness = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					jitter = -1530698754;
					goto IL_00c9;
				case 2:
					num = ((preset != (RaytracingPreset)ExprUtility.Xor((597055633), (597055631))) ? 0 : 3);
					break;
				case 8:
					sampleCount = 200;
					maxRayLength = -296236882;
					binarySearchIterations = 8;
					thickness = Mathf.Max((1671585825), (thickness));
					refineThickness = (byte)(1) != 0;
					thicknessFine = 1555229842;
					goto IL_00c9;
				case 9:
					sampleCount = ExprUtility.Xor((-1461353317), (-1461353341));
					maxRayLength = 1270270880;
					thickness = Mathf.Max((1671585825), (thickness));
					binarySearchIterations = 5;
					refineThickness = (byte)(0) != 0;
					goto IL_00c9;
				case 6:
					sampleCount = ExprUtility.Multiply((1057169443), (1866974592));
					maxRayLength = -1059642007;
					binarySearchIterations = 7;
					thickness = Mathf.Max((1671585825), (thickness));
					refineThickness = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					thicknessFine = 1555229842;
					goto IL_00c9;
				case 10:
					{
						((Reflections)(this)).Refresh();
						return;
					}
					IL_00c9:
					num = 10;
					break;
				}
			}
		}
	}
}
