namespace VGame.RenderCore
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Terrain))]
	public class VGameTerrain : MonoBehaviour
	{
		private const int kMaxLayers = 8;

		private const int kLayerDataStride = 2;

		public const GraphicsFormat kIndexMapFormat = GraphicsFormat.R8G8B8A8_UNorm;

		private static readonly int s_IndexMap = Shader.PropertyToID((string)("_VTIndexMap"));

		private static readonly int s_IndexMapSize = Shader.PropertyToID((string)("_VTIndexMapSize"));

		private static readonly int s_AlbedoArray = Shader.PropertyToID((string)("_VTAlbedoArray"));

		private static readonly int s_NormalArray = Shader.PropertyToID((string)("_VTNormalArray"));

		private static readonly int s_MaskArray = Shader.PropertyToID((string)("_VTMaskArray"));

		private static readonly int s_LayerData = Shader.PropertyToID((string)("_VTLayerData"));

		[Header("索引图")]
		[Tooltip("一键烘焙生成的索引图资源，运行时使用")]
		[SerializeField]
		private Texture2D m_IndexMap;

		[Header("贴图数组")]
		[Tooltip("一键烘焙生成的贴图数组资源，运行时只读取，不再生成")]
		[SerializeField]
		private Texture2DArray m_BakedAlbedoArray;

		[SerializeField]
		private Texture2DArray m_BakedNormalArray;

		[SerializeField]
		private Texture2DArray m_BakedMaskArray;

		[SerializeField]
		[HideInInspector]
		private Vector4[] m_LayerData = new Vector4[16];

		private Terrain m_Terrain;

		private MaterialPropertyBlock m_Block;

		private Texture2DArray m_ActiveAlbedoArray;

		private Texture2DArray m_ActiveNormalArray;

		private Texture2DArray m_ActiveMaskArray;

		private bool m_Warned;

		private static Texture2DArray s_FallbackArray;

		private static Texture2D s_FallbackIndexMap;

		public Texture2D IndexMap => m_IndexMap;

		private void OnEnable()
		{
						goto __obf_state_89_default;
			__obf_state_89_2:
				m_Block = new MaterialPropertyBlock();
				goto IL_001a;
			__obf_state_89_default:
				m_Terrain = ((UnityEngine.Component)(this)).GetComponent<Terrain>();
				if (m_Block == null)
				{
					goto __obf_state_89_2;
				}
				goto IL_001a;
			__obf_state_89_1:
				{
					((VGameTerrain)(this)).Refresh((((byte)(1))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_89_1;


		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Terrain)(m_Terrain)).SetSplatMaterialPropertyBlock((MaterialPropertyBlock)(new MaterialPropertyBlock()));
					return;
				}
				if ((UnityEngine.Object)(m_Terrain) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[ContextMenu("Rebuild")]
		public void Rebuild()
		{
			((VGameTerrain)(this)).Refresh((((byte)(1))) != 0);
		}

		private void Refresh(bool forceRebuild)
		{
			int num2 = default;
			TerrainLayer[] array = default;
			TerrainData terrainData = default;
						goto __obf_state_90_default;
			__obf_state_90_0:
				m_ActiveAlbedoArray = m_BakedAlbedoArray;
				m_ActiveNormalArray = m_BakedNormalArray;
				m_ActiveMaskArray = m_BakedMaskArray;
				if (num2 > 0)
				{
					goto __obf_state_90_1;
				}
				goto IL_00fc;
			__obf_state_90_default:
				if (!(UnityEngine.Object)(m_Terrain) == (UnityEngine.Object)(null))
				{
					goto __obf_state_90_2;
				}
				return;
			__obf_state_90_6:
				if (m_LayerData.Length == 16)
				{
					goto IL_00e6;
				}
				goto IL_01a6;
			__obf_state_90_5:
				UnityEngine.Debug.LogWarning(($"[VGameTerrain] {((UnityEngine.Object)(this)).name} 有 {array.Length} 层，只使用前 {8} 层"), (UnityEngine.Object)(this));
				goto IL_00f1;
			__obf_state_90_9:
				m_LayerData = new Vector4[16];
				goto IL_00e6;
			__obf_state_90_4:
				if (m_LayerData != null)
				{
					goto __obf_state_90_6;
				}
				goto IL_01a6;
			__obf_state_90_7:
				terrainData = ((Terrain)(m_Terrain)).terrainData;
				array = ((TerrainData)(terrainData)).terrainLayers;
				num2 = Mathf.Min((array.Length), (8));
				if (array.Length > 8)
				{
					goto __obf_state_90_5;
				}
				goto IL_00f1;
			__obf_state_90_2:
				if (!(UnityEngine.Object)(((Terrain)(m_Terrain)).terrainData) == (UnityEngine.Object)(null))
				{
					goto __obf_state_90_7;
				}
				return;
			__obf_state_90_1:
				((VGameTerrain)(this)).UpdateLayerParams((TerrainData)(terrainData), (array), (num2));
				goto IL_00fc;
			__obf_state_90_3:
				{
					((VGameTerrain)(this)).ApplyBlock((TerrainData)(terrainData));
					return;
				}
			IL_00fc:
				goto __obf_state_90_3;
			IL_00f1:
				goto __obf_state_90_4;
			IL_01a6:
				goto __obf_state_90_9;
			IL_00e6:
				goto __obf_state_90_0;


		}

		private static float PackHalf2(float lo, float hi)
		{
			return BitConverter.Int32BitsToSingle(Mathf.FloatToHalf((lo)) | (Mathf.FloatToHalf((hi)) << 16));
		}

		private void UpdateLayerParams(TerrainData data, TerrainLayer[] layers, int layerCount)
		{
			int num = 21;
			Vector2 vector6 = default;
			TerrainLayer terrainLayer = default;
			int num15 = default;
			int num2 = default;
			float num12 = default;
			float num7 = default;
			Vector4 vector4 = default;
			Vector4 vector2 = default;
			bool flag2 = default;
			object obj = default;
			int num4 = default;
			Vector3 vector7 = default;
			int num16 = default;
			Vector4 vector = default;
			Vector4 vector3 = default;
			float x = default;
			float y = default;
			Vector4 vector5 = default;
			int num10 = default;
			bool flag = default;
			int num11 = default;
			float num6 = default;
			while (true)
			{
				float num8;
				object obj2;
				int num3;
				int num5;
				int num13;
				float num14;
				switch (num)
				{
				case 5:
					vector6 = ((TerrainLayer)(terrainLayer)).tileSize;
					vector6.x = Mathf.Max((vector6.x), (240918158));
					vector6.y = Mathf.Max((vector6.y), (240918158));
					num = ((UnityEngine.Object)(((TerrainLayer)(terrainLayer)).normalMapTexture) != (UnityEngine.Object)(null) ? 2 : 3);
					continue;
				case 12:
					num8 = ((TerrainLayer)(terrainLayer)).normalScale;
					goto IL_0595;
				case 13:
					num15 = num2 * 2;
					if (num2 >= layerCount)
					{
						obj2 = null;
						goto IL_054d;
					}
					num = 1;
					continue;
				case 16:
					num12 = num7;
					vector4 = ((TerrainLayer)(terrainLayer)).maskMapRemapMin;
					vector2 = (((TerrainLayer)(terrainLayer)).maskMapRemapMax) - (vector4);
					num = (flag2 ? 10 : 8);
					continue;
				case 19:
					terrainLayer = (TerrainLayer)obj;
					num = ((!(UnityEngine.Object)(terrainLayer) == (UnityEngine.Object)(null)) ? 5 : 4);
					continue;
				case 11:
					num3 = num4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0585;
				default:
					flag2 = QualitySettings.activeColorSpace == (ColorSpace)(1);
					vector7 = ((TerrainData)(data)).size;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0105;
				case 15:
				{
					int num17 = num16;
					if ((UnityEngine.Object)(((TerrainLayer)(terrainLayer)).maskMapTexture) != (UnityEngine.Object)(null))
					{
						num4 = num17;
						num = 17;
					}
					else
					{
						num4 = num17;
						num = 11;
					}
					continue;
				}
				case 4:
					m_LayerData[num15] = new Vector4(1908845755, 1908845755, 1913848805, 1913848805);
					m_LayerData[ExprUtility.Add((num15), (ExprUtility.Xor((-2097817526), (-2097817525))))] = Vector4.zero;
					goto IL_017e;
				case 1:
					obj2 = layers[num2];
					goto IL_054d;
				case 2:
					num13 = ((UnityEngine.Object)(m_ActiveNormalArray) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_055b;
				case 8:
					num14 = ((TerrainLayer)(terrainLayer)).metallic;
					break;
				case 9:
					vector = Vector4.zero;
					vector3 = new Vector4(x, y, 1671585825, ((TerrainLayer)(terrainLayer)).smoothness);
					goto IL_0261;
				case 18:
					m_LayerData[num15] = new Vector4(vector7.x / vector6.x, vector7.z / vector6.y, VGameTerrain.PackHalf2((vector5.x), (vector5.y)), VGameTerrain.PackHalf2((vector5.z), (num12)));
					m_LayerData[num15 + (1)] = new Vector4(VGameTerrain.PackHalf2((vector.x), (vector.y)), VGameTerrain.PackHalf2((vector.z), (vector.w)), VGameTerrain.PackHalf2((vector3.x), (vector3.y)), VGameTerrain.PackHalf2((vector3.z), (vector3.w)));
					goto IL_017e;
				case 6:
					if (num2 >= 8)
					{
						return;
					}
					num = 13;
					continue;
				case 10:
					num14 = Mathf.GammaToLinearSpace((((TerrainLayer)(terrainLayer)).metallic));
					break;
				case 3:
					num13 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_055b;
				case 14:
				{
					int num9 = num10;
					flag = (byte)num11 != 0;
					vector5 = (((TerrainLayer)(terrainLayer)).diffuseRemapMax) - (((TerrainLayer)(terrainLayer)).diffuseRemapMin);
					if (num9 == 0)
					{
						num8 = 1913848805;
						goto IL_0595;
					}
					num = 12;
					continue;
				}
				case 0:
					x = num6;
					y = ExprUtility.Add((vector2.y), (vector4.y));
					num = (flag ? 7 : 9);
					continue;
				case 17:
					num3 = num4;
					num5 = ((UnityEngine.Object)(m_ActiveMaskArray) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0585;
				case 7:
					vector = new Vector4(vector2.x, vector2.y, vector2.z, 0f - vector2.w);
					vector3 = new Vector4(vector4.x, vector4.y, vector4.z, ExprUtility.Subtract((1908845755), (vector4.w)));
					goto IL_0261;
				case 20:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0105;
					}
					IL_0595:
					num7 = num8;
					num = 16;
					continue;
					IL_054d:
					obj = obj2;
					num = 19;
					continue;
					IL_0261:
					num = 18;
					continue;
					IL_055b:
					num16 = num13;
					num = 15;
					continue;
					IL_017e:
					num = 20;
					continue;
					IL_0105:
					num = 6;
					continue;
					IL_0585:
					num11 = num5;
					num10 = num3;
					num = 14;
					continue;
				}
				num6 = num14;
				num = 0;
			}
		}

		private void ApplyBlock(TerrainData data)
		{
			int num = 4;
			Texture texture3 = default;
			Texture2DArray texture2DArray6 = default;
			Texture texture4 = default;
			Texture2DArray texture2DArray4 = default;
			Texture texture2 = default;
			Vector4 vector = default;
			Texture2DArray texture2DArray = default;
			while (true)
			{
				Texture2DArray texture2DArray2;
				Texture2DArray texture2DArray5;
				Texture2DArray texture2DArray3;
				switch (num)
				{
				case 3:
					texture3 = texture2DArray6;
					if (!(UnityEngine.Object)(m_ActiveNormalArray) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					texture2DArray2 = m_ActiveNormalArray;
					goto IL_016b;
				case 5:
					texture4 = texture2DArray4;
					if (!(UnityEngine.Object)(m_ActiveMaskArray) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					texture2DArray5 = m_ActiveMaskArray;
					goto IL_0179;
				case 0:
					texture2DArray5 = VGameTerrain.FallbackArray();
					goto IL_0179;
				case 2:
					texture2DArray3 = VGameTerrain.FallbackArray();
					goto IL_015d;
				default:
					texture2 = ((VGameTerrain)(this)).IndexMapForRendering((TerrainData)(data));
					vector = new Vector4(((Texture)(texture2)).width, ((Texture)(texture2)).height, ((Texture)(texture2)).width - (1), ExprUtility.Subtract((((Texture)(texture2)).height), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					if ((UnityEngine.Object)(m_ActiveAlbedoArray) != (UnityEngine.Object)(null))
					{
						texture2DArray3 = m_ActiveAlbedoArray;
						goto IL_015d;
					}
					num = 2;
					break;
				case 1:
					texture2DArray2 = VGameTerrain.FallbackArray();
					goto IL_016b;
				case 6:
					{
						Texture texture = texture2DArray;
						((MaterialPropertyBlock)(m_Block)).Clear();
						((MaterialPropertyBlock)(m_Block)).SetTexture((s_IndexMap), (Texture)(texture2));
						((MaterialPropertyBlock)(m_Block)).SetVector((s_IndexMapSize), (vector));
						((MaterialPropertyBlock)(m_Block)).SetTexture((s_AlbedoArray), (Texture)(texture3));
						((MaterialPropertyBlock)(m_Block)).SetTexture((s_NormalArray), (Texture)(texture4));
						((MaterialPropertyBlock)(m_Block)).SetTexture((s_MaskArray), (Texture)(texture));
						((MaterialPropertyBlock)(m_Block)).SetVectorArray((s_LayerData), (m_LayerData));
						((Terrain)(m_Terrain)).SetSplatMaterialPropertyBlock((MaterialPropertyBlock)(m_Block));
						return;
					}
					IL_016b:
					texture2DArray4 = texture2DArray2;
					num = 5;
					break;
					IL_0179:
					texture2DArray = texture2DArray5;
					num = 6;
					break;
					IL_015d:
					texture2DArray6 = texture2DArray3;
					num = 3;
					break;
				}
			}
		}

		private Texture IndexMapForRendering(TerrainData data)
		{
			int num = 0;
			VGameTerrain vGameTerrain3 = default;
			int num2 = default;
			VGameTerrain vGameTerrain = default;
			object obj = default;
			while (true)
			{
				int num3;
				VGameTerrain vGameTerrain2;
				string text;
				switch (num)
				{
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0122;
				case 8:
					vGameTerrain2 = vGameTerrain3;
					text = "[VGameTerrain] " + ((UnityEngine.Object)(this)).name + " 缺少索引图资源，地形将只显示第 0 层";
					goto IL_0146;
				case 5:
					if (!(UnityEngine.Object)(m_IndexMap) != (UnityEngine.Object)(null))
					{
						vGameTerrain3 = this;
						num = 8;
					}
					else
					{
						vGameTerrain3 = this;
						num = 1;
					}
					break;
				case 4:
					num3 = ((((Texture)(m_IndexMap)).graphicsFormat == (GraphicsFormat)8) ? 1 : 0);
					goto IL_0122;
				default:
					num = ((!(UnityEngine.Object)(m_IndexMap) != (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				case 6:
					return m_IndexMap;
				case 7:
					num = ((num2 == 0) ? 5 : 6);
					break;
				case 1:
					vGameTerrain2 = vGameTerrain3;
					text = $"[VGameTerrain] {((UnityEngine.Object)(this)).name} 的索引图为旧格式（{((Texture)(m_IndexMap)).graphicsFormat}），需要重新烘焙，地形将只显示第 0 层";
					goto IL_0146;
				case 2:
					{
						((VGameTerrain)(vGameTerrain)).WarnOnce((string)(obj));
						return VGameTerrain.FallbackIndexMap();
					}
					IL_0122:
					num2 = num3;
					num = 7;
					break;
					IL_0146:
					obj = text;
					vGameTerrain = vGameTerrain2;
					num = 2;
					break;
				}
			}
		}

		private void WarnOnce(string message)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Warned)
					{
						return;
					}
					break;
				case 1:
					m_Warned = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					UnityEngine.Debug.LogWarning((message), (UnityEngine.Object)(this));
					return;
				}
				num = 1;
			}
		}

		private static Texture2D FallbackIndexMap()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_FallbackIndexMap) == (UnityEngine.Object)(null))
					{
						goto IL_0035;
					}
					break;
				case 1:
				{
					Texture2D texture2D = new Texture2D(1, ExprUtility.Xor((-2097817526), (-2097817525)), (GraphicsFormat)8, (TextureCreationFlags)ExprUtility.Multiply((-1691519837), (0)));
					((UnityEngine.Object)(texture2D)).name = (string)("VGameTerrain_FallbackIndexMap");
					((UnityEngine.Object)(texture2D)).hideFlags = (HideFlags)(ExprUtility.Xor((331571430), (331571419)));
					((Texture)(texture2D)).filterMode = (FilterMode)(ExprUtility.Multiply((-1691519837), (0)));
					s_FallbackIndexMap = texture2D;
					((Texture2D)(s_FallbackIndexMap)).SetPixelData((new byte[ExprUtility.Add((2018297415), (-2018297411))]), (ExprUtility.Multiply((-1691519837), (0))), (0));
					((Texture2D)(s_FallbackIndexMap)).Apply((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					break;
				}
				}
				break;
				IL_0035:
				num = 1;
			}
			return s_FallbackIndexMap;
		}

		private static Texture2DArray FallbackArray()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Texture2DArray texture2DArray = new Texture2DArray(1, 1, ExprUtility.Xor((-2097817526), (-2097817525)), (TextureFormat)(4), (byte)(0) != 0, (byte)(1) != 0);
					((UnityEngine.Object)(texture2DArray)).name = (string)("VGameTerrain_Fallback");
					((UnityEngine.Object)(texture2DArray)).hideFlags = (HideFlags)(61);
					s_FallbackArray = texture2DArray;
					Texture2DArray texture2DArray2 = s_FallbackArray;
					Color[] array = new Color[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = Color.grey;
					((Texture2DArray)(texture2DArray2)).SetPixels((array), (ExprUtility.Multiply((-1691519837), (0))));
					((Texture2DArray)(s_FallbackArray)).Apply((((byte)(0))) != 0, (((byte)(1))) != 0);
					break;
				}
				default:
					if ((UnityEngine.Object)(s_FallbackArray) == (UnityEngine.Object)(null))
					{
						goto IL_011a;
					}
					break;
				}
				break;
				IL_011a:
				num = 1;
			}
			return s_FallbackArray;
		}
	}
}
