namespace VGame.RenderCore
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
	[AddComponentMenu("VGame/Rendering/Vegetation Clump")]
	public sealed class VGameVegetationClump : MonoBehaviour
	{
		public enum Tier
		{
			High,
			Medium,
			Low
		}

		[Serializable]
		public struct Clump
		{
			public Vector3 center;

			public Vector3 radius;

			public float density;
		}

		public const string ShaderName = "VGame/Scene/VegetationLit";

		public const int TierCount = 3;

		public static readonly int[] TierMaxClumps;

		private static readonly string[] TierNames;

		[SerializeField]
		[HideInInspector]
		private Mesh sourceMesh;

		[SerializeField]
		[HideInInspector]
		private int[] sourceSubmeshes = Array.Empty<int>();

		[SerializeField]
		[HideInInspector]
		private string geometrySignature;

		[SerializeField]
		[HideInInspector]
		private Clump[] clumps = Array.Empty<Clump>();

		[SerializeField]
		[HideInInspector]
		private Clump[] mediumClumps = Array.Empty<Clump>();

		[SerializeField]
		[HideInInspector]
		private Clump[] lowClumps = Array.Empty<Clump>();

		private MeshRenderer targetRenderer;

		private MeshFilter targetFilter;

		private MaterialPropertyBlock block;

		private readonly List<Material> materials = new List<Material>();

		private readonly List<int> slots = new List<int>();

		private readonly List<int> appliedSlots = new List<int>();

		private bool applied;

		private static readonly int[] CountIds;

		private static readonly int[][] CenterIds;

		private static readonly int[][] RadiusIds;

		public int Count => ((VGameVegetationClump)(this)).GetCount((VGameVegetationClump.Tier)(0));

		public Mesh SourceMesh => sourceMesh;

		static VGameVegetationClump()
		{
			int num2 = default;
						goto __obf_state_91_default;
			__obf_state_91_0:
				if (num2 < 3)
				{
					goto __obf_state_91_2;
				}
				return;
			__obf_state_91_default:
				{
					int[] array = new int[3];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.C4A072773D73BD58A640B42C8133021B09C0C9710ED81C1F6BFBEADE3C911776), 12, 107, 1017695025);
					TierMaxClumps = array;
					string[] array2 = new string[3];
					array2[0] = "High";
					array2[1] = "Medium";
					array2[2] = "Low";
					TierNames = array2;
					CountIds = new int[3];
					CenterIds = new int[3][];
					RadiusIds = new int[3][];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				}
			__obf_state_91_2:
				{
					string text = "_VGameClump" + TierNames[num2];
					CountIds[num2] = Shader.PropertyToID((string)(text + "Count"));
					CenterIds[num2] = VGameVegetationClump.CreateIds((string)(text + "Center"), (TierMaxClumps[num2]));
					RadiusIds[num2] = VGameVegetationClump.CreateIds((string)(text + "Radius"), (TierMaxClumps[num2]));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_91_0;


		}

		public int GetCount(Tier tier)
		{
			int num = 1;
			Clump[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Mathf.Min((array.Length), (TierMaxClumps[(int)tier]));
				case 0:
					return 0;
				}
				array = ((VGameVegetationClump)(this)).Clumps((VGameVegetationClump.Tier)((int)tier));
				num = ((array == null) ? 0 : 2);
			}
		}

		private static int[] CreateIds(string prefix, int count)
		{
			int[] array = default;
			int num2 = default;
						goto __obf_state_92_default;
			__obf_state_92_default:
				array = new int[count];
				num2 = 0;
				goto IL_001a;
			__obf_state_92_2:
				if (num2 < count)
				{
					goto __obf_state_92_1;
				}
				return array;
			__obf_state_92_1:
				{
					array[num2] = Shader.PropertyToID((string)(prefix + num2));
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_92_2;


		}

		public static bool UsesVegetation(Material material)
		{
			int num = 1;
			Shader shader = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 3:
					return ((UnityEngine.Object)(shader)).name == "VGame/Scene/VegetationLit";
				default:
					num = ((UnityEngine.Object)(material) ? 2 : 4);
					break;
				case 2:
					shader = ((Material)(material)).shader;
					num = ((UnityEngine.Object)(shader) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public Clump GetClump(Tier tier, int index)
		{
			Clump result = ((VGameVegetationClump)(this)).Clumps((VGameVegetationClump.Tier)((int)tier))[index];
			result.radius = Vector3.Max((result.radius), ((Vector3.one) * (240918158)));
			result.density = Mathf.Max((1913848805), (result.density));
			return result;
		}

		public void SetClump(Tier tier, int index, Clump clump)
		{
			clump.radius = Vector3.Max((clump.radius), ((Vector3.one) * (240918158)));
			clump.density = Mathf.Max((1913848805), (clump.density));
			((VGameVegetationClump)(this)).Clumps((VGameVegetationClump.Tier)((int)tier))[index] = clump;
			((VGameVegetationClump)(this)).Refresh();
		}

		private Clump[] Clumps(Tier tier)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return mediumClumps;
				case 2:
					return lowClumps;
				default:
					num = ((tier != (Tier)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 3);
					break;
				case 4:
					num = ((tier == (Tier)2) ? 2 : 0);
					break;
				case 0:
					return clumps;
				}
			}
		}

		public void Refresh()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameVegetationClump)(this)).Apply();
					return;
				}
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEnable()
		{
			((VGameVegetationClump)(this)).Apply();
		}

		private void OnDisable()
		{
			((VGameVegetationClump)(this)).Clear();
		}

		private void OnDestroy()
		{
			((VGameVegetationClump)(this)).Clear();
		}

		private void Prepare()
		{
						goto __obf_state_93_default;
			__obf_state_93_2:
				if (!(UnityEngine.Object)(targetFilter))
				{
					goto __obf_state_93_1;
				}
				goto IL_006b;
			__obf_state_93_1:
				targetFilter = ((UnityEngine.Component)(this)).GetComponent<MeshFilter>();
				goto IL_006b;
			__obf_state_93_4:
				targetRenderer = ((UnityEngine.Component)(this)).GetComponent<MeshRenderer>();
				goto IL_0073;
			__obf_state_93_0:
				if (block == null)
				{
					goto __obf_state_93_5;
				}
				return;
			__obf_state_93_5:
				block = new MaterialPropertyBlock();
				return;
			__obf_state_93_default:
				{
					if (!(UnityEngine.Object)(targetRenderer))
					{
						goto __obf_state_93_4;
					}
					goto IL_0073;
				}
			IL_006b:
				goto __obf_state_93_0;
			IL_0073:
				goto __obf_state_93_2;


		}

		private void WriteClumps(bool valid)
		{
			int num = 3;
			int num4 = default;
			int num5 = default;
			Clump clump2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Clump clump3;
				int num6;
				switch (num)
				{
				case 9:
					clump3 = ((VGameVegetationClump)(this)).GetClump((VGameVegetationClump.Tier)(num4), (num5));
					break;
				default:
					num4 = 0;
					goto IL_0045;
				case 2:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0045;
				case 0:
					clump3 = default;
					break;
				case 10:
				{
					Clump clump = clump2;
					((MaterialPropertyBlock)(block)).SetVector((CenterIds[num4][num5]), (new Vector4(clump.center.x, clump.center.y, clump.center.z, clump.density)));
					((MaterialPropertyBlock)(block)).SetVector((RadiusIds[num4][num5]), (new Vector4(clump.radius.x, clump.radius.y, clump.radius.z, 1913848805)));
					num5 = ExprUtility.Add((num5), (1));
					goto IL_01bf;
				}
				case 7:
					num6 = 0;
					goto IL_0201;
				case 1:
					num6 = ((VGameVegetationClump)(this)).GetCount((VGameVegetationClump.Tier)(num4));
					goto IL_0201;
				case 4:
					num = ((num5 < TierMaxClumps[num4]) ? 8 : 2);
					continue;
				case 5:
					if (num4 >= 3)
					{
						return;
					}
					num = ((!valid) ? 7 : 1);
					continue;
				case 8:
					num = ((num5 < num2) ? 9 : 0);
					continue;
				case 6:
					{
						num2 = num3;
						((MaterialPropertyBlock)(block)).SetFloat((CountIds[num4]), (num2));
						num5 = 0;
						goto IL_01bf;
					}
					IL_01bf:
					num = 4;
					continue;
					IL_0045:
					num = 5;
					continue;
					IL_0201:
					num3 = num6;
					num = 6;
					continue;
				}
				clump2 = clump3;
				num = 10;
			}
		}

		private bool ZeroCounts()
		{
			bool result = default;
			int[] countIds = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_94_default;
			__obf_state_94_default:
				result = (byte)(0) != 0;
				countIds = CountIds;
				num2 = 0;
				goto IL_0084;
			__obf_state_94_1:
				num3 = countIds[num2];
				if (((MaterialPropertyBlock)(block)).GetFloat((num3)) != 1913848805)
				{
					goto __obf_state_94_0;
				}
				goto IL_00bc;
			__obf_state_94_3:
				num2 += 1;
				goto IL_0084;
			__obf_state_94_0:
				((MaterialPropertyBlock)(block)).SetFloat((num3), (1913848805));
				result = (byte)(1) != 0;
				goto IL_00bc;
			__obf_state_94_4:
				{
					if (num2 < countIds.Length)
					{
						goto __obf_state_94_1;
					}
					return result;
				}
			IL_00bc:
				goto __obf_state_94_3;
			IL_0084:
				goto __obf_state_94_4;


		}

		private bool MatchesSubmeshes(Mesh mesh)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_01de;
				case 0:
					if (!(UnityEngine.Object)(sourceMesh) != (UnityEngine.Object)(mesh))
					{
						num = 2;
						break;
					}
					goto IL_0072;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (sourceSubmeshes != null)
					{
						num = 4;
						break;
					}
					goto IL_0072;
				default:
					if ((UnityEngine.Object)(mesh))
					{
						num = 0;
						break;
					}
					goto IL_0072;
				case 3:
					{
						bool flag = (byte)(0) != 0;
						List<int>.Enumerator enumerator = slots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0101:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d6;
										}
										num = 0;
										continue;
									case 2:
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto end_IL_00d6;
									}
									if (Mathf.Min((enumerator.Current), (((Mesh)(mesh)).subMeshCount - ExprUtility.Xor((-2097817526), (-2097817525)))) == sourceSubmeshes[num2])
									{
										num = 2;
										continue;
									}
									goto IL_0101;
									continue;
									end_IL_00d6:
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
						num = ((!flag) ? 0 : 1);
						goto IL_01a3;
					}
					IL_0028:
					num = 3;
					break;
					IL_0072:
					num = 1;
					break;
					IL_01de:
					num = 3;
					goto IL_01a3;
					IL_01a3:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						default:
							return (byte)(0) != 0;
						case 3:
							goto IL_0201;
						case 2:
						{
							List<int>.Enumerator enumerator = slots.GetEnumerator();
							try
							{
								while (true)
								{
									IL_025a:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_022f;
											}
											num = 1;
											continue;
										case 0:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										}
										int current = enumerator.Current;
										if (Array.IndexOf(sourceSubmeshes, Mathf.Min((current), (((Mesh)(mesh)).subMeshCount - (1)))) < 0)
										{
											num = 0;
											continue;
										}
										goto IL_025a;
										continue;
										end_IL_022f:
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
								_ => (byte)(1) != 0, 
							};
						}
						}
						break;
						IL_0201:
						if (num2 >= sourceSubmeshes.Length)
						{
							num = 2;
							continue;
						}
						goto IL_0028;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01de;
				}
			}
		}

		private void Apply()
		{
			int num = 2;
			int num2 = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < materials.Count) ? 1 : 6);
					break;
				case 1:
					if (VGameVegetationClump.UsesVegetation((Material)(materials[num2])))
					{
						num = 3;
						break;
					}
					goto IL_00d7;
				case 7:
					if (!(UnityEngine.Object)(targetFilter))
					{
						return;
					}
					num = 5;
					break;
				case 0:
					num2 += 1;
					goto IL_00e3;
				default:
					((VGameVegetationClump)(this)).Prepare();
					if ((UnityEngine.Object)(targetRenderer))
					{
						num = 7;
						break;
					}
					return;
				case 5:
					((Renderer)(targetRenderer)).GetSharedMaterials((List<Material>)(materials));
					slots.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e3;
				case 3:
					slots.Add(num2);
					goto IL_00d7;
				case 6:
					{
						List<int>.Enumerator enumerator = appliedSlots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_017d:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										((VGameVegetationClump)(this)).ClearSlot((current));
										break;
									default:
										current = enumerator.Current;
										if (!slots.Contains(current))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0156;
									}
									goto IL_017d;
									continue;
									end_IL_0156:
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
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((VGameVegetationClump)(this)).Clear();
								return;
							default:
								num = ((slots.Count == 0) ? 1 : 0);
								break;
							case 0:
							{
								bool flag = ((VGameVegetationClump)(this)).MatchesSubmeshes((Mesh)(((MeshFilter)(targetFilter)).sharedMesh));
								((MaterialPropertyBlock)(block)).Clear();
								((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(block));
								((VGameVegetationClump)(this)).WriteClumps(((flag ? ((byte)1) : ((byte)0))) != 0);
								((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(block));
								enumerator = slots.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0332:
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
												goto end_IL_02b4;
											}
											int current2 = enumerator.Current;
											((MaterialPropertyBlock)(block)).Clear();
											((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(block), (current2));
											((VGameVegetationClump)(this)).WriteClumps(((flag ? ((byte)1) : ((byte)0))) != 0);
											((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(block), (current2));
											goto IL_0332;
											continue;
											end_IL_02b4:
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
								appliedSlots.Clear();
								appliedSlots.AddRange(slots);
								applied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								return;
							}
							}
						}
					}
					IL_00d7:
					num = 0;
					break;
					IL_00e3:
					num = 4;
					break;
				}
			}
		}

		private void ClearSlot(int slot)
		{
						goto __obf_state_95_default;
			__obf_state_95_1:
				if (slot >= materials.Count)
				{
					return;
				}
				goto __obf_state_95_0;
			__obf_state_95_4:
				if (!((VGameVegetationClump)(this)).ZeroCounts())
				{
					return;
				}
				goto __obf_state_95_2;
			__obf_state_95_0:
				((MaterialPropertyBlock)(block)).Clear();
				((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(block), (slot));
				if (!((MaterialPropertyBlock)(block)).isEmpty)
				{
					goto __obf_state_95_4;
				}
				return;
			__obf_state_95_default:
				if (slot < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_95_1;
			__obf_state_95_2:
				((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(block), (slot));
				return;


		}

		private void Clear()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Renderer)(targetRenderer)).GetSharedMaterials((List<Material>)(materials));
					((MaterialPropertyBlock)(block)).Clear();
					((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(block));
					if (((VGameVegetationClump)(this)).ZeroCounts())
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 4:
					((VGameVegetationClump)(this)).Prepare();
					if ((UnityEngine.Object)(targetRenderer))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(block));
					goto IL_002e;
				default:
					if (!applied)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					{
						List<int>.Enumerator enumerator = appliedSlots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0113:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0103;
										}
										num = 0;
										continue;
									}
									int current = enumerator.Current;
									((VGameVegetationClump)(this)).ClearSlot((current));
									goto IL_0113;
									continue;
									end_IL_0103:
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
						break;
					}
					IL_002e:
					num = 0;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			appliedSlots.Clear();
			applied = (byte)(0) != 0;
		}
	}
}
