namespace VGame.RenderCore.DynamicSmear
{
	public sealed class DynamicSmearBinding : ScriptableObject
	{
		[Serializable]
		public sealed class Region
		{
			public string name;

			public string bonePath;

			public bool includeChildren = (byte)(1) != 0;
		}

		[Serializable]
		public sealed class MeshBinding
		{
			public string rendererPath;

			public Mesh mesh;

			public int vertexCount;

			public int subMeshCount;

			public string meshHash;

			public int[] bones;

			public DynamicSmearSurfaceRole[] slotRoles;

			public Texture2D data;

			public int[] regionVertexCounts;

			public int PlaneRows => (vertexCount + ExprUtility.Multiply((-1546547293), (589040384)) - ExprUtility.Xor((-2097817526), (-2097817525))) / (256);
		}

		[Serializable]
		public sealed class SurfaceRule
		{
			public string rendererPath;

			[Tooltip("-1 表示全部材质槽")]
			public int materialSlot = -1;

			public DynamicSmearSurfaceRole role;
		}

		public const int RegionLimit = 16;

		public const int DataWidth = 256;

		private const uint FormatVersion = 4u;

		public SurfaceRule[] surfaceRules = Array.Empty<SurfaceRule>();

		public Region[] regions = Array.Empty<Region>();

		public string[] bonePaths = Array.Empty<string>();

		public MeshBinding[] meshes = Array.Empty<MeshBinding>();

		[HideInInspector]
		public uint bakedSignature;

		[NonSerialized]
		public int editRevision;

		public bool IsBakeCurrent => bakedSignature == ((DynamicSmearBinding)(this)).LayoutSignature();

		private void OnValidate()
		{
			editRevision += 1;
		}

		public static bool UsesSmearData(Material material)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 4:
					return text != "VGame/Character/Matcap";
				case 0:
					return (byte)(0) != 0;
				case 1:
					text = ((UnityEngine.Object)(((Material)(material)).shader)).name;
					num = ((!(text != "VGame/Character/Eye")) ? 3 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool UsesSmearData(IList<Material> materials)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_002e;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((num2 < materials.Count) ? 5 : 2);
					break;
				case 5:
					num = ((!DynamicSmearBinding.UsesSmearData((Material)(materials[num2]))) ? 4 : 1);
					break;
				case 4:
					num2 += 1;
					goto IL_002e;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		public unsafe uint LayoutSignature()
		{
			int num = 9;
			int num2 = default;
			Region[] array2 = default;
			SurfaceRule[] array = default;
			<>c__DisplayClass17_0 obj = default;
			ref <>c__DisplayClass17_0 reference3 = default;
			int num7 = default;
			int num6 = default;
			int num4 = default;
			ref <>c__DisplayClass17_0 reference2 = default;
			while (true)
			{
				ref <>c__DisplayClass17_0 reference;
				int num3;
				int num5;
				switch (num)
				{
				case 2:
					num = ((num2 >= array2.Length) ? 8 : 7);
					break;
				case 8:
					array = surfaceRules;
					num2 = 0;
					goto IL_020b;
				default:
					obj.hash = (uint)17585875;
					array2 = regions;
					num2 = 0;
					goto IL_004f;
				case 5:
					reference3.hash = (uint)((num7 ^ num6) * ExprUtility.Multiply((-1569236307), (-897411777)));
					num2 += 1;
					goto IL_004f;
				case 7:
				{
					Region region = array2[num2];
					Add((string)(region.name), ref *(DynamicSmearBinding.<>c__DisplayClass17_0*)((UIntPtr)(&obj)));
					Add((string)(region.bonePath), ref *(DynamicSmearBinding.<>c__DisplayClass17_0*)((UIntPtr)(&obj)));
					uint num8 = obj.hash;
					if (!region.includeChildren)
					{
						num4 = (int)num8;
						reference2 = ref obj;
						num = 6;
					}
					else
					{
						num4 = (int)num8;
						reference2 = ref obj;
						num = 4;
					}
					break;
				}
				case 4:
					reference = ref reference2;
					num3 = num4;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0237;
				case 6:
					reference = ref reference2;
					num3 = num4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0237;
				case 1:
				{
					SurfaceRule surfaceRule = array[num2];
					Add((string)(surfaceRule.rendererPath), ref *(DynamicSmearBinding.<>c__DisplayClass17_0*)((UIntPtr)(&obj)));
					obj.hash = (uint)ExprUtility.Multiply(((int)obj.hash ^ surfaceRule.materialSlot), (ExprUtility.Multiply((-1569236307), (-897411777))));
					obj.hash = (uint)(ExprUtility.Xor(((int)obj.hash), ((int)surfaceRule.role)) * ExprUtility.Multiply((-1569236307), (-897411777)));
					num2 += 1;
					goto IL_020b;
				}
				case 3:
					num = ((num2 < array.Length) ? 1 : 0);
					break;
				case 0:
					{
						return obj.hash;
					}
					IL_004f:
					num = 2;
					break;
					IL_0237:
					num6 = num5;
					num7 = num3;
					reference3 = ref reference;
					num = 5;
					break;
					IL_020b:
					num = 3;
					break;
				}
			}
		}

		public unsafe static Mesh SharedMesh(Renderer renderer)
		{
			int num = 2;
			MeshFilter meshFilter = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((UnityEngine.Component)(renderer)).TryGetComponent(out *(MeshFilter*)((UIntPtr)(&meshFilter))))
					{
						num = 0;
						break;
					}
					return null;
				case 0:
					return ((MeshFilter)(meshFilter)).sharedMesh;
				default:
					skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
					num = (((object)skinnedMeshRenderer != null) ? 1 : 3);
					break;
				case 1:
					return ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
				}
			}
		}

		public static string RelativePath(Transform value, Transform root)
		{
			string text = default;
			Transform transform = default;
						goto __obf_state_96_default;
			__obf_state_96_5:
				text = ((UnityEngine.Object)(transform)).name + "/" + text;
				transform = ((Transform)(transform)).parent;
				goto IL_0031;
			__obf_state_96_1:
				if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					goto __obf_state_96_3;
				}
				goto IL_00d7;
			__obf_state_96_4:
				text = ((UnityEngine.Object)(value)).name;
				transform = ((Transform)(value)).parent;
				goto IL_0031;
			__obf_state_96_0:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					goto __obf_state_96_5;
				}
				return text;
			__obf_state_96_default:
				if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(root))
				{
					goto __obf_state_96_1;
				}
				return "";
			__obf_state_96_3:
				{
					if (((Transform)(value)).IsChildOf((Transform)(root)))
					{
						goto __obf_state_96_4;
					}
					goto IL_00d7;
				}
			IL_0031:
				goto __obf_state_96_0;
			IL_00d7:
				return null;


		}

		public MeshBinding Find(Renderer renderer, Transform root)
		{
			int num2 = default;
			MeshBinding[] array = default;
			string text = default;
			MeshBinding meshBinding = default;
			Mesh mesh = default;
						goto __obf_state_97_default;
			__obf_state_97_7:
				if (num2 < array.Length)
				{
					goto __obf_state_97_5;
				}
				return null;
			__obf_state_97_1:
				text = DynamicSmearBinding.RelativePath((Transform)(((UnityEngine.Component)(renderer)).transform), (Transform)(root));
				array = meshes;
				num2 = 0;
				goto IL_007c;
			__obf_state_97_5:
				meshBinding = array[num2];
				if (meshBinding.rendererPath == text)
				{
					goto __obf_state_97_6;
				}
				goto IL_0085;
			__obf_state_97_default:
				mesh = DynamicSmearBinding.SharedMesh((Renderer)(renderer));
				if (!(UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
				{
					goto __obf_state_97_1;
				}
				return null;
			__obf_state_97_2:
				if (meshBinding.vertexCount == ((Mesh)(mesh)).vertexCount)
				{
					goto __obf_state_97_4;
				}
				goto IL_0085;
			__obf_state_97_6:
				if ((UnityEngine.Object)(meshBinding.mesh) == (UnityEngine.Object)(mesh))
				{
					goto __obf_state_97_2;
				}
				goto IL_0085;
			__obf_state_97_4:
				if (meshBinding.subMeshCount == ((Mesh)(mesh)).subMeshCount)
				{
					return meshBinding;
				}
				goto IL_0085;
			__obf_state_97_0:
				{
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_007c;
				}
			IL_0085:
				goto __obf_state_97_0;
			IL_007c:
				goto __obf_state_97_7;


		}
	}
}
