namespace VGame.Mono.Graphics
{
	public class CharMatIDParamsMono : MonoBehaviour
	{
		public List<MatIDParamsData> shaderDatas = new List<MatIDParamsData>();

		public bool isVaild;

		private CharMaterialController.CharacterRendererData curRendererData;

		[NonSerialized]
		private int outlineColorOverrideMask;

		[NonSerialized]
		private Vector4[] outlineColorOverrideValues;

		[NonSerialized]
		private int shadowColorOverrideMask;

		[NonSerialized]
		private Vector4[] shadowColorOverrideValues;

		[NonSerialized]
		private Vector4[] vectorBuffer;

		private const string BaseShaderName = "VGame/Character/Base";

		private const string BaseTransparentShaderName = "VGame/Character/BaseTranparent";

		private static Shader s_BaseTransparentShader;

		private static readonly List<Material> s_Materials = new List<Material>(4);

		private static readonly List<Material> s_BeforeInstancing = new List<Material>(ExprUtility.Add((2018297415), (-2018297411)));

		[NonSerialized]
		private List<Material> shadowMaterialInstances;

		private void OnEnable()
		{
			((MatIDParamsMonoManager)(SingletonMono<MatIDParamsMonoManager>.Instance)).AddMono((CharMatIDParamsMono)(this));
		}

		private void OnDisable()
		{
			((MatIDParamsMonoManager)(SingletonMono<MatIDParamsMonoManager>.Instance)).RemoveMono((CharMatIDParamsMono)(this));
		}

		private void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (curRendererData != null)
					{
						break;
					}
					return;
				case 1:
					((CharMatIDParamsMono)(this)).ReleaseShadowMaterialInstances((CharMaterialController.CharacterRendererData)(curRendererData), (CharMateialTransfer)(null), (((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static bool IsCopiedMaterial(CharMaterialController.CharacterRendererData data, Material material)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Array.IndexOf(data.copiedMaterials, material) < 0) ? 1 : 0) == 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((data.copiedMaterials != null) ? 2 : 1);
			}
		}

		private void EnsureShadowMaterialInstances(CharMaterialController.CharacterRendererData data)
		{
			int num = 4;
			Material material = default;
			int num2 = default;
			Material current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (shadowMaterialInstances != null)
					{
						num = 2;
						break;
					}
					goto IL_00a4;
				case 0:
					if (!CharMatIDParamsMono.IsCopiedMaterial((CharMaterialController.CharacterRendererData)(data), (Material)(material)))
					{
						num = 3;
						break;
					}
					goto IL_027d;
				case 2:
					if (!shadowMaterialInstances.Contains(material))
					{
						goto IL_00a4;
					}
					goto IL_027d;
				case 1:
					material = s_Materials[num2];
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_027d;
				default:
					num2 = 0;
					goto IL_0286;
				case 5:
					{
						s_BeforeInstancing.AddRange(s_Materials);
						try
						{
							switch (0)
							{
							default:
							{
								((Renderer)(data.renderer)).GetMaterials((List<Material>)(s_Materials));
								List<Material>.Enumerator enumerator = s_Materials.GetEnumerator();
								try
								{
									while (true)
									{
										num = 4;
										while (true)
										{
											switch (num)
											{
											case 4:
												if (enumerator.MoveNext())
												{
													num = 2;
													continue;
												}
												return;
											case 3:
												if (shadowMaterialInstances == null)
												{
													num = 1;
													continue;
												}
												goto IL_0202;
											case 5:
												if (!s_BeforeInstancing.Contains(current))
												{
													num = 3;
													continue;
												}
												break;
											case 1:
												shadowMaterialInstances = new List<Material>(s_Materials.Count);
												goto IL_0202;
											case 0:
												if (!shadowMaterialInstances.Contains(current))
												{
													num = 6;
													continue;
												}
												break;
											case 6:
												shadowMaterialInstances.Add(current);
												break;
											default:
												{
													current = enumerator.Current;
													if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
													{
														num = 5;
														continue;
													}
													break;
												}
												IL_0202:
												num = 0;
												continue;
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
						finally
						{
							switch (0)
							{
							default:
								s_BeforeInstancing.Clear();
								break;
							}
						}
					}
					IL_00a4:
					num = 5;
					break;
					IL_027d:
					num = 1;
					goto IL_026c;
					IL_026c:
					switch (num)
					{
					case 0:
						break;
					default:
						goto IL_02a2;
					}
					if (num2 < s_Materials.Count)
					{
						num = 1;
						break;
					}
					return;
					IL_02a2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0286;
					IL_0286:
					num = 0;
					goto IL_026c;
				}
			}
		}

		internal void ReleaseShadowMaterialInstances(CharMaterialController.CharacterRendererData data, CharMateialTransfer transfer, bool releaseAll)
		{
			int num = 11;
			Material material = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (CharMatIDParamsMono.IsCopiedMaterial((CharMaterialController.CharacterRendererData)(data), (Material)(material)))
					{
						goto IL_014b;
					}
					if (!releaseAll)
					{
						num = 0;
						break;
					}
					goto IL_01de;
				case 10:
					shadowMaterialInstances.RemoveAt(num2);
					goto IL_020f;
				case 0:
					if (!s_Materials.Contains(material))
					{
						num = 14;
						break;
					}
					goto IL_020f;
				case 8:
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 12 : 9);
					break;
				case 13:
					if ((UnityEngine.Object)(data.renderer) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00c5;
				case 14:
					if ((UnityEngine.Object)(transfer) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_01de;
				case 12:
					material = shadowMaterialInstances[num2];
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_014b;
				case 4:
					((Renderer)(data.renderer)).GetSharedMaterials((List<Material>)(s_Materials));
					goto IL_00c5;
				case 5:
					if (shadowMaterialInstances.Count == 0)
					{
						return;
					}
					if (!releaseAll)
					{
						num = 13;
						break;
					}
					goto IL_00c5;
				case 3:
					num2 = ExprUtility.Subtract((shadowMaterialInstances.Count), (1));
					goto IL_0135;
				case 2:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0135;
				case 6:
					((HashSet<int>)(MatIDParamsMonoManager.matFlagHashSet)).Remove((((UnityEngine.Object)(material)).GetInstanceID()));
					UnityEngine.Object.Destroy((UnityEngine.Object)(material));
					goto IL_014b;
				default:
					if (shadowMaterialInstances == null)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					if (!((CharMateialTransfer)(transfer)).IsMaterialRetained((Material)(material)))
					{
						goto IL_01de;
					}
					goto IL_020f;
				case 9:
					{
						s_Materials.Clear();
						return;
					}
					IL_0135:
					num = 8;
					break;
					IL_01de:
					num = 6;
					break;
					IL_014b:
					num = 10;
					break;
					IL_020f:
					num = 2;
					break;
					IL_00c5:
					num = 3;
					break;
				}
			}
		}

		public void ApplyParamsToPropertyBlock(CharMaterialController.CharacterRendererData rendererData)
		{
			int num = 11;
			Material material = default;
			Vector4[] array = default;
			int num3 = default;
			MatIDParamsData matIDParamsData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CharMatIDParamsMono)(this)).CheckMaterialValid((Material)(material)))
					{
						num = 9;
						break;
					}
					goto IL_031b;
				case 13:
					((CharMatIDParamsMono)(this)).ApplyShadowColorOverride((array));
					goto IL_03a8;
				case 15:
					if (shaderDatas.Count != 0)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(rendererData.renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 24;
					break;
				case 18:
					array[num3] = matIDParamsData.array[num3].data;
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0176;
				case 29:
					num2 = 0;
					goto IL_039c;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 23;
					break;
				case 17:
					vectorBuffer = new Vector4[matIDParamsData.array.Length];
					goto IL_03c5;
				case 14:
					num = ((num3 >= matIDParamsData.array.Length) ? 31 : 18);
					break;
				case 6:
					((Material)(material)).SetVectorArray((string)(MatIDDefine.SHADER_MATID_PARAMS_CHARACTER), (array));
					goto IL_04dc;
				case 31:
					if (outlineColorOverrideMask != 0)
					{
						num = 8;
						break;
					}
					goto IL_0256;
				case 4:
					if (matIDParamsData.array.Length != 0)
					{
						num = 5;
						break;
					}
					goto IL_04dc;
				case 20:
					array = vectorBuffer;
					num3 = 0;
					goto IL_0176;
				case 10:
					num2 += 1;
					goto IL_039c;
				case 7:
					((CharMatIDParamsMono)(this)).EnsureShadowMaterialInstances((CharMaterialController.CharacterRendererData)(rendererData));
					goto IL_015e;
				case 24:
					((Renderer)(rendererData.renderer)).GetSharedMaterials((List<Material>)(s_Materials));
					if (s_Materials.Count == 0)
					{
						return;
					}
					num = 21;
					break;
				case 8:
					if ((UnityEngine.Object)(((Material)(material)).shader) != (UnityEngine.Object)(s_BaseTransparentShader))
					{
						num = 25;
						break;
					}
					goto IL_0256;
				case 5:
					if (vectorBuffer != null)
					{
						num = 26;
						break;
					}
					goto IL_0282;
				case 28:
					if (((HashSet<int>)(MatIDParamsMonoManager.matFlagHashSet)).Contains((((UnityEngine.Object)(material)).GetInstanceID())))
					{
						num = 30;
						break;
					}
					goto IL_04dc;
				case 19:
					if (!((HashSet<int>)(MatIDParamsMonoManager.matFlagHashSet)).Contains((((UnityEngine.Object)(material)).GetInstanceID())))
					{
						num = 0;
						break;
					}
					goto IL_031b;
				case 25:
					((CharMatIDParamsMono)(this)).ApplyOutlineColorOverride((array));
					goto IL_0256;
				case 30:
					if (num2 < shaderDatas.Count)
					{
						num = 12;
						break;
					}
					goto IL_04dc;
				case 27:
					if (shadowColorOverrideMask != 0)
					{
						num = 13;
						break;
					}
					goto IL_03a8;
				case 3:
					material = s_Materials[num2];
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_04dc;
				case 12:
					matIDParamsData = shaderDatas[num2];
					if (matIDParamsData != null)
					{
						num = 16;
						break;
					}
					goto IL_04dc;
				case 16:
					if (matIDParamsData.array != null)
					{
						num = 4;
						break;
					}
					goto IL_04dc;
				case 23:
					if (!MatIDParamsMonoManager.isActive)
					{
						return;
					}
					num = 15;
					break;
				case 26:
					if (vectorBuffer.Length != matIDParamsData.array.Length)
					{
						goto IL_0282;
					}
					goto IL_03c5;
				case 22:
					num = ((num2 < s_Materials.Count) ? 3 : 2);
					break;
				case 21:
					if (shadowColorOverrideMask != 0)
					{
						num = 7;
						break;
					}
					goto IL_015e;
				case 9:
					((HashSet<int>)(MatIDParamsMonoManager.matFlagHashSet)).Add((((UnityEngine.Object)(material)).GetInstanceID()));
					goto IL_031b;
				case 2:
					{
						s_Materials.Clear();
						curRendererData = rendererData;
						return;
					}
					IL_04dc:
					num = 10;
					break;
					IL_031b:
					num = 28;
					break;
					IL_03c5:
					num = 20;
					break;
					IL_03a8:
					num = 6;
					break;
					IL_039c:
					num = 22;
					break;
					IL_0282:
					num = 17;
					break;
					IL_0176:
					num = 14;
					break;
					IL_015e:
					num = 29;
					break;
					IL_0256:
					num = 27;
					break;
				}
			}
		}

		internal unsafe void RefreshShadowColorsFromMaterial(int slot, Material mat)
		{
			int num = 3;
			MatIDParamsDataSub[] array = default;
			int num2 = default;
			object obj2 = default;
			int num3 = default;
			MatIDParamsData matIDParamsData2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
				{
					MatIDParamsDataSub matIDParamsDataSub = array[num2];
					Vector4 vector = (Vector4)(((Material)(mat)).GetColor((string)(matIDParamsDataSub.uniformName)));
					matIDParamsDataSub.data = CharMatIDParamsMono.SRGB2Linear(in *(Vector4*)((UIntPtr)(&vector)), (((byte)(0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00dd;
				}
				case 0:
					array = (MatIDParamsDataSub[])obj2;
					if (array == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					if (!((CharMatIDParamsMono)(this)).CheckMaterialValid((Material)(mat)))
					{
						return;
					}
					num = 5;
					continue;
				case 2:
				{
					int oNEELEMENT_MAXCOUNT = MatIDDefine.ONEELEMENT_MAXCOUNT;
					num3 = Mathf.Min((ExprUtility.Multiply((3), (oNEELEMENT_MAXCOUNT))), (array.Length));
					num2 = oNEELEMENT_MAXCOUNT;
					goto IL_00dd;
				}
				case 1:
					obj = matIDParamsData2.array;
					break;
				case 5:
				{
					MatIDParamsData matIDParamsData = shaderDatas[slot];
					if (matIDParamsData == null)
					{
						matIDParamsData2 = matIDParamsData;
						num = 6;
					}
					else
					{
						matIDParamsData2 = matIDParamsData;
						num = 1;
					}
					continue;
				}
				case 6:
					obj = null;
					break;
				default:
					if (slot >= shaderDatas.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 8:
					{
						if (num2 < num3)
						{
							num = 7;
							continue;
						}
						return;
					}
					IL_00dd:
					num = 8;
					continue;
				}
				obj2 = obj;
				num = 0;
			}
		}

		private bool CheckMaterialValid(Material mat)
		{
			int num = 5;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!(UnityEngine.Object)(((Material)(mat)).shader) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00c5;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!text.Equals("VGame/Character/BaseTranparent")) ? 4 : 2);
					break;
				case 2:
					s_BaseTransparentShader = ((Material)(mat)).shader;
					return (byte)(1) != 0;
				case 3:
					if (((Shader)(((Material)(mat)).shader)).isSupported)
					{
						num = 8;
						break;
					}
					goto IL_00c5;
				case 8:
					text = ((UnityEngine.Object)(((Material)(mat)).shader)).name;
					num = ((!text.Equals("VGame/Character/Base")) ? 6 : 0);
					break;
				default:
					if (!(UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00c5;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00c5:
					num = 1;
					break;
				}
			}
		}

		internal unsafe void SetShadowColorOverride(CharMaterialController.CharacterRendererData rendererData, int mask, Color[] colors)
		{
			int num = 10;
			int num2 = default;
			bool flag2 = default;
			Vector4 vector = default;
			Color color2 = default;
			bool flag = default;
			while (true)
			{
				Color color;
				switch (num)
				{
				case 9:
					color = colors[num2];
					goto IL_0228;
				case 1:
					shadowColorOverrideMask = mask;
					if (flag2)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					vector = (Vector4)(color2);
					if (!(shadowColorOverrideValues[num2]) == (vector))
					{
						num = 8;
						break;
					}
					goto IL_01dc;
				case 12:
					color = ((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref colors[num2])))->linear;
					goto IL_0228;
				case 4:
					num2 += 1;
					goto IL_0128;
				case 5:
					shadowColorOverrideValues = new Vector4[10];
					goto IL_0165;
				default:
					flag2 = ((mask == shadowColorOverrideMask) ? 1 : 0) == 0;
					if (mask != 0)
					{
						num = 0;
						break;
					}
					goto IL_021c;
				case 0:
					if (shadowColorOverrideValues == null)
					{
						num = 5;
						break;
					}
					goto IL_0165;
				case 8:
					shadowColorOverrideValues[num2] = vector;
					flag2 = (byte)(1) != 0;
					goto IL_01dc;
				case 2:
					((CharMatIDParamsMono)(this)).ApplyParamsToPropertyBlock((CharMaterialController.CharacterRendererData)(rendererData));
					return;
				case 6:
					flag = QualitySettings.activeColorSpace == (ColorSpace)(1);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0128;
				case 3:
					if (num2 < shadowColorOverrideValues.Length)
					{
						num = 11;
						break;
					}
					goto IL_021c;
				case 11:
					{
						if (ExprUtility.And((mask), (ExprUtility.Xor((-2097817526), (-2097817525)) << (num2 & (31)))) != 0)
						{
							num = ((!flag) ? 9 : 12);
							break;
						}
						goto IL_01dc;
					}
					IL_01dc:
					num = 4;
					break;
					IL_0228:
					color2 = color;
					num = 7;
					break;
					IL_021c:
					num = 1;
					break;
					IL_0165:
					num = 6;
					break;
					IL_0128:
					num = 3;
					break;
				}
			}
		}

		private void ApplyShadowColorOverride(Vector4[] values)
		{
			int num = 4;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num3 = 1;
					break;
				case 0:
					values[num4] = shadowColorOverrideValues[num2];
					goto IL_003e;
				case 5:
					num2 += 1;
					goto IL_0073;
				case 1:
					num4 = num5 * MatIDDefine.ONEELEMENT_MAXCOUNT + num2 % 5;
					if (num4 < values.Length)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0073;
				case 6:
					if ((shadowColorOverrideMask & ExprUtility.ShiftLeft((ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.And((num2), (31))))) != 0)
					{
						num = 7;
						continue;
					}
					goto IL_003e;
				case 7:
					if (num2 < 5)
					{
						num3 = 2;
						break;
					}
					num = 2;
					continue;
				case 3:
					{
						if (num2 < shadowColorOverrideValues.Length)
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_0073:
					num = 3;
					continue;
					IL_003e:
					num = 5;
					continue;
				}
				num5 = num3;
				num = 1;
			}
		}

		public unsafe void SetOutlineColorOverride(CharMaterialController.CharacterRendererData rendererData, int mask, Color[] colors)
		{
			int num = 1;
			int oNEELEMENT_MAXCOUNT = default;
			int num2 = default;
			Vector4 vector2 = default;
			bool flag = default;
			Vector4 vector3 = default;
			bool flag2 = default;
			while (true)
			{
				Vector4 vector;
				switch (num)
				{
				case 4:
					oNEELEMENT_MAXCOUNT = MatIDDefine.ONEELEMENT_MAXCOUNT;
					if (outlineColorOverrideValues != null)
					{
						num = 11;
						break;
					}
					goto IL_0110;
				case 3:
					((CharMatIDParamsMono)(this)).ApplyParamsToPropertyBlock((CharMaterialController.CharacterRendererData)(rendererData));
					return;
				case 6:
					num2 += 1;
					goto IL_0104;
				case 11:
					if (outlineColorOverrideValues.Length != oNEELEMENT_MAXCOUNT)
					{
						goto IL_0110;
					}
					goto IL_01f6;
				case 10:
					if (num2 < oNEELEMENT_MAXCOUNT)
					{
						num = 9;
						break;
					}
					goto IL_00d6;
				case 5:
					outlineColorOverrideValues = new Vector4[oNEELEMENT_MAXCOUNT];
					goto IL_01f6;
				case 9:
					if (num2 >= colors.Length)
					{
						goto IL_00d6;
					}
					num = 0;
					break;
				case 12:
					vector = (Vector4)(colors[num2]);
					goto IL_026c;
				case 8:
					outlineColorOverrideValues[num2] = vector2;
					flag = (byte)(1) != 0;
					goto IL_00f8;
				default:
					flag = ((mask == outlineColorOverrideMask) ? 1 : 0) == 0;
					if (mask != 0 && colors != null)
					{
						num = 4;
						break;
					}
					goto IL_00d6;
				case 2:
					vector2 = vector3;
					if ((vector2) != (outlineColorOverrideValues[num2]))
					{
						num = 8;
						break;
					}
					goto IL_00f8;
				case 0:
					if ((mask & ((1) << (num2 & (31)))) != 0)
					{
						num = ((!flag2) ? 12 : 14);
						break;
					}
					goto IL_00f8;
				case 13:
					flag2 = QualitySettings.activeColorSpace == (ColorSpace)ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = 0;
					goto IL_0104;
				case 14:
					vector = (Vector4)(((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref colors[num2])))->linear);
					goto IL_026c;
				case 7:
					{
						outlineColorOverrideMask = mask;
						if (flag && rendererData != null)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_0110:
					num = 5;
					break;
					IL_00d6:
					num = 7;
					break;
					IL_01f6:
					num = 13;
					break;
					IL_0104:
					num = 10;
					break;
					IL_00f8:
					num = 6;
					break;
					IL_026c:
					vector3 = vector;
					num = 2;
					break;
				}
			}
		}

		private void ApplyOutlineColorOverride(Vector4[] values)
		{
			int num3 = default;
			int num2 = default;
			int num4 = default;
						goto __obf_state_294_default;
			__obf_state_294_7:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_009b;
			__obf_state_294_4:
				num2 = num4 + num3;
				if ((outlineColorOverrideMask & ExprUtility.ShiftLeft((1), (num3 & ExprUtility.Add((-883016648), (883016679))))) != 0)
				{
					goto __obf_state_294_0;
				}
				goto IL_00a6;
			__obf_state_294_0:
				if (num2 < values.Length)
				{
					goto __obf_state_294_6;
				}
				goto IL_00a6;
			__obf_state_294_default:
				if (outlineColorOverrideMask != 0)
				{
					goto __obf_state_294_5;
				}
				return;
			__obf_state_294_2:
				if (num3 >= outlineColorOverrideValues.Length)
				{
					return;
				}
				goto __obf_state_294_4;
			__obf_state_294_1:
				num4 = (12) * MatIDDefine.ONEELEMENT_MAXCOUNT;
				num3 = 0;
				goto IL_009b;
			__obf_state_294_5:
				if (outlineColorOverrideValues == null)
				{
					return;
				}
				goto __obf_state_294_1;
			__obf_state_294_6:
				{
					values[num2] = outlineColorOverrideValues[num3];
					goto IL_00a6;
				}
			IL_009b:
				goto __obf_state_294_2;
			IL_00a6:
				goto __obf_state_294_7;


		}

		public void SetColor(string propertyName, Color value)
		{
			int num = 1;
			int num2 = default;
			MatIDParamsDataSub matIDParamsDataSub = default;
			MatIDParamsDataSub[] array = default;
			MatIDParamsData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(curRendererData.matIDParamsMono) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				default:
					if (curRendererData == null)
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					List<MatIDParamsData> list = curRendererData.matIDParamsMono.shaderDatas;
					List<MatIDParamsData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0108:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 4:
									num2 = ExprUtility.Add((num2), (1));
									goto IL_0175;
								case 6:
									matIDParamsDataSub = array[num2];
									if (matIDParamsDataSub.uniformName == propertyName)
									{
										num = 2;
										continue;
									}
									goto IL_00f3;
								case 0:
									array = current.array;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0175;
								case 7:
									if (current.array != null)
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									matIDParamsDataSub.data = (Vector4)(value);
									goto IL_00f3;
								case 1:
									if (num2 < array.Length)
									{
										num = 6;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 7;
										continue;
									}
									break;
								case 5:
									{
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0080;
									}
									IL_0175:
									num = 1;
									continue;
									IL_00f3:
									num = 4;
									continue;
								}
								goto IL_0108;
								continue;
								end_IL_0080:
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
					curRendererData.matIDParamsMono.shaderDatas = list;
					((CharMatIDParamsMono)(this)).ApplyParamsToPropertyBlock((CharMaterialController.CharacterRendererData)(curRendererData));
					return;
				}
				}
			}
		}

		public void SetFloat(string propertyName, float value)
		{
			int num = 0;
			MatIDParamsDataSub[] array = default;
			MatIDParamsData current = default;
			int num2 = default;
			MatIDParamsDataSub matIDParamsDataSub = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(curRendererData.matIDParamsMono) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					List<MatIDParamsData> list = curRendererData.matIDParamsMono.shaderDatas;
					List<MatIDParamsData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0137:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 2:
									array = current.array;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_00f3;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_0069;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 1;
										continue;
									}
									break;
								case 5:
									matIDParamsDataSub = array[num2];
									if (matIDParamsDataSub.uniformName == propertyName)
									{
										num = 7;
										continue;
									}
									goto IL_00e7;
								case 3:
									num2 += 1;
									goto IL_00f3;
								case 1:
									if (current.array != null)
									{
										num = 2;
										continue;
									}
									break;
								case 7:
									matIDParamsDataSub.data.x = value;
									goto IL_00e7;
								case 0:
									{
										if (num2 >= array.Length)
										{
											break;
										}
										num = 5;
										continue;
									}
									IL_00f3:
									num = 0;
									continue;
									IL_00e7:
									num = 3;
									continue;
								}
								goto IL_0137;
								continue;
								end_IL_0069:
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
					curRendererData.matIDParamsMono.shaderDatas = list;
					((CharMatIDParamsMono)(this)).ApplyParamsToPropertyBlock((CharMaterialController.CharacterRendererData)(curRendererData));
					return;
				}
				}
				num = 1;
			}
		}

		public void TestSetColor()
		{
			((CharMatIDParamsMono)(this)).SetColor((string)("_ShallowColor"), (Color.red));
			((CharMatIDParamsMono)(this)).SetColor((string)("_ShallowColor2"), (Color.red));
			((CharMatIDParamsMono)(this)).SetColor((string)("_ShallowColor3"), (Color.red));
			((CharMatIDParamsMono)(this)).SetColor((string)("_ShallowColor4"), (Color.red));
			((CharMatIDParamsMono)(this)).SetColor((string)("_ShallowColor5"), (Color.red));
		}

		public static Vector4 SRGB2Linear(in Vector4 color, bool isHDRColor = false)
		{
			switch ((!isHDRColor) ? 0 : 1)
			{
			default:
				return color;
			case 0:
			{
				Vector4 result = color;
				result.x = Mathf.GammaToLinearSpace((color.x));
				result.y = Mathf.GammaToLinearSpace((color.y));
				result.z = Mathf.GammaToLinearSpace((color.z));
				return result;
			}
			}
		}
	}
}
