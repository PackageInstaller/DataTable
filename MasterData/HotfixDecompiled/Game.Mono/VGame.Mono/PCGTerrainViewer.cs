namespace VGame.Mono
{
	public class PCGTerrainViewer : MonoBehaviour
	{
		public int m_width = 64;

		public float m_scale = 1908845755;

		private Material m_materialInstance;

		private List<float> m_heights = new List<float>();

		public bool m_dirty;

		[NonSerialized]
		public Mesh m_collisionMesh;

		[NonSerialized]
		public MeshCollider m_collider;

		[NonSerialized]
		public Mesh m_renderMesh;

		private Bounds m_bounds;

		private static List<Color32> m_tempColors = new List<Color32>();

		private static List<Vector3> m_tempVertises = new List<Vector3>();

		private static List<Vector2> m_tempUVs = new List<Vector2>();

		private static List<int> m_tempIndices = new List<int>();

		public Func<Vector2, float> GetHeight;

		public Func<Vector2, Color> GetColor;

		private void Awake()
		{
			m_collider = ((UnityEngine.Component)(this)).GetComponent<MeshCollider>();
		}

		public void Initialize()
		{
			int num2 = default;
			int num4 = default;
						goto __obf_state_132_default;
			__obf_state_132_3:
				if (num2 >= num4)
				{
					goto IL_00f7;
				}
				goto __obf_state_132_1;
			__obf_state_132_5:
				if ((UnityEngine.Object)(m_materialInstance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_132_0;
				}
				return;
			__obf_state_132_default:
				{
					int num3 = m_width + ExprUtility.Xor((-2097817526), (-2097817525));
					num4 = num3 * num3;
					if (m_heights.Count != num4)
					{
						goto __obf_state_132_2;
					}
					goto IL_00f7;
				}
			__obf_state_132_2:
				m_heights.Clear();
				num2 = 0;
				goto IL_0026;
			__obf_state_132_1:
				m_heights.Add(1913848805);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0026;
			__obf_state_132_0:
				{
					m_materialInstance = new Material(Shader.Find((string)("VGame/Scene/Lit")));
					return;
				}
			IL_0026:
				goto __obf_state_132_3;
			IL_00f7:
				goto __obf_state_132_5;


		}

		public void CaptureHeights()
		{
			int num = 0;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num4 = 0;
					goto IL_011e;
				case 2:
					num2 += 1;
					goto IL_012a;
				case 3:
					num = ((num4 < num3) ? 5 : 2);
					break;
				case 5:
				{
					float value = GetHeight(new Vector2(ExprUtility.Divide((num4), (m_width)), ExprUtility.Divide((num2), (m_width))));
					m_heights[ExprUtility.Add((num4), (ExprUtility.Multiply((num2), (num3))))] = value;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011e;
				}
				default:
					((PCGTerrainViewer)(this)).Initialize();
					num3 = m_width + (1);
					num2 = 0;
					goto IL_012a;
				case 1:
					{
						if (num2 < num3)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_012a:
					num = 1;
					break;
					IL_011e:
					num = 3;
					break;
				}
			}
		}

		private void Update()
		{
						goto __obf_state_133_default;
			__obf_state_133_default:
				if (m_dirty)
				{
					goto __obf_state_133_2;
				}
				goto IL_001a;
			__obf_state_133_2:
				m_dirty = (byte)(0) != 0;
				((PCGTerrainViewer)(this)).RebuildRenderMesh();
				goto IL_001a;
			__obf_state_133_0:
				{
					((PCGTerrainViewer)(this)).Render();
					return;
				}
			IL_001a:
				goto __obf_state_133_0;


		}

		public void Render()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(m_renderMesh))
					{
						break;
					}
					return;
				case 0:
				{
					ShadowCastingMode shadowCastingMode = (ShadowCastingMode)ExprUtility.Xor((-2097817526), (-2097817525));
					bool flag = (byte)(1) != 0;
					Matrix4x4 matrix4x = Matrix4x4.TRS((((Transform)(((UnityEngine.Component)(this)).transform)).position), (Quaternion.identity), (Vector3.one));
					Graphics.DrawMesh((Mesh)(m_renderMesh), (matrix4x), (Material)(m_materialInstance), (((GameObject)(((UnityEngine.Component)(this)).gameObject)).layer), (Camera)(Camera.current), (ExprUtility.Multiply((-1691519837), (0))), (MaterialPropertyBlock)(new MaterialPropertyBlock()), (ShadowCastingMode)((int)shadowCastingMode), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				num = 0;
			}
		}

		private Vector3 CalcVertex(int x, int z)
		{
			return (new Vector3(ExprUtility.Multiply(((float)m_width * m_scale), (-343768348)), 1913848805, ExprUtility.Multiply((m_width), (m_scale)) * -343768348)) + (new Vector3((float)x * m_scale, m_heights[z * (m_width + (1)) + x], (float)z * m_scale));
		}

		public unsafe void RebuildCollisionMesh()
		{
			int num = 18;
			Vector3 item = default;
			int num9 = default;
			int num7 = default;
			float num4 = default;
			int num8 = default;
			int num6 = default;
			float num3 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					item = ((PCGTerrainViewer)(this)).CalcVertex((num9), (num7));
					m_tempVertises.Add(item);
					if (item.y > num4)
					{
						num = 7;
						break;
					}
					goto IL_03d4;
				case 4:
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_048c;
				case 3:
					m_tempIndices.Clear();
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0480;
				case 7:
					num4 = item.y;
					goto IL_03d4;
				case 1:
					num8 = ExprUtility.Add((num8), (1));
					goto IL_0480;
				case 21:
					num6 = m_width + (1);
					num4 = -1069793968;
					num3 = 198212703;
					m_tempVertises.Clear();
					num7 = 0;
					goto IL_0124;
				case 17:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b0;
				case 11:
					num3 = item.y;
					goto IL_04b4;
				default:
					if ((UnityEngine.Object)(m_collisionMesh) == (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_02f5;
				case 8:
					if (item.y < num3)
					{
						num = 11;
						break;
					}
					goto IL_04b4;
				case 9:
				{
					int item2 = num8 * num6 + num5;
					int item3 = ExprUtility.Add((num8 * num6 + num5), (1));
					int item4 = ExprUtility.Add((ExprUtility.Multiply((num8 + (1)), (num6))), (num5)) + (1);
					int item5 = (num8 + (1)) * num6 + num5;
					m_tempIndices.Add(item2);
					m_tempIndices.Add(item5);
					m_tempIndices.Add(item3);
					m_tempIndices.Add(item3);
					m_tempIndices.Add(item5);
					m_tempIndices.Add(item4);
					num5 += 1;
					goto IL_01b0;
				}
				case 5:
					((MeshCollider)(m_collider)).sharedMesh = (Mesh)(m_collisionMesh);
					goto IL_0436;
				case 12:
				{
					((Mesh)(m_collisionMesh)).SetVertices((List<Vector3>)(m_tempVertises));
					int num10 = m_width * m_width * 6;
					if (((Mesh)(m_collisionMesh)).GetIndexCount((0)) != num10)
					{
						num = 3;
						break;
					}
					goto IL_03aa;
				}
				case 0:
					num = ((num9 < num6) ? 13 : 20);
					break;
				case 16:
					num = ((num7 >= num6) ? 12 : 15);
					break;
				case 6:
					if ((UnityEngine.Object)(m_collider))
					{
						num = 5;
						break;
					}
					goto IL_0436;
				case 15:
					num9 = 0;
					goto IL_048c;
				case 14:
					num = ((num8 < ExprUtility.Subtract((num6), (1))) ? 17 : 22);
					break;
				case 20:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0124;
				case 2:
					num = ((num5 >= num6 - (1)) ? 1 : 9);
					break;
				case 22:
					((Mesh)(m_collisionMesh)).SetIndices((m_tempIndices.ToArray()), (MeshTopology)(ExprUtility.Multiply((-1691519837), (0))), (0));
					goto IL_03aa;
				case 19:
					m_collisionMesh = new Mesh();
					goto IL_02f5;
				case 10:
					{
						float num2 = ExprUtility.Multiply((ExprUtility.Multiply((m_width), (m_scale))), (1671585825));
						((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_bounds)))->SetMinMax(((((Transform)(((UnityEngine.Component)(this)).transform)).position) + (new Vector3(ExprUtility.Subtract((1913848805), (num2)), num3, ExprUtility.Subtract((1913848805), (num2))))), ((((Transform)(((UnityEngine.Component)(this)).transform)).position) + (new Vector3(num2, num4, num2))));
						return;
					}
					IL_01b0:
					num = 2;
					break;
					IL_0124:
					num = 16;
					break;
					IL_0480:
					num = 14;
					break;
					IL_048c:
					num = 0;
					break;
					IL_03aa:
					num = 6;
					break;
					IL_0436:
					num = 10;
					break;
					IL_03d4:
					num = 8;
					break;
					IL_02f5:
					num = 21;
					break;
					IL_04b4:
					num = 4;
					break;
				}
			}
		}

		public void RebuildRenderMesh()
		{
			int num = 1;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			float y = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num3 < num4) ? 2 : 8);
					break;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006f;
				case 3:
					m_renderMesh = new Mesh();
					goto IL_0037;
				case 7:
					num4 = m_width + ExprUtility.Xor((-2097817526), (-2097817525));
					(((Transform)(((UnityEngine.Component)(this)).transform)).position) + (new Vector3(ExprUtility.Multiply(((float)m_width * m_scale), (-343768348)), 1913848805, ExprUtility.Multiply(((float)m_width * m_scale), (-343768348))));
					m_tempVertises.Clear();
					m_tempUVs.Clear();
					m_tempIndices.Clear();
					m_tempColors.Clear();
					num2 = 0;
					goto IL_006f;
				case 2:
				{
					float x = Mathf.SmoothStep((1913848805), (1908845755), (ExprUtility.Divide((num3), (m_width))));
					m_tempUVs.Add(new Vector2(ExprUtility.Divide((num3), (m_width)), (float)num2 / (float)m_width));
					Color32 item = (Color32)(GetColor(new Vector2(x, y)));
					m_tempColors.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0152;
				}
				default:
					if ((UnityEngine.Object)(m_renderMesh) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0037;
				case 0:
					num = ((num2 >= num4) ? 4 : 6);
					break;
				case 6:
					y = Mathf.SmoothStep((1913848805), (1908845755), ((float)num2 / (float)m_width));
					num3 = 0;
					goto IL_0152;
				case 4:
					{
						((Mesh)(m_collisionMesh)).GetVertices((List<Vector3>)(m_tempVertises));
						((Mesh)(m_collisionMesh)).GetIndices((List<int>)(m_tempIndices), (0));
						((Mesh)(m_renderMesh)).Clear();
						((Mesh)(m_renderMesh)).SetVertices((List<Vector3>)(m_tempVertises));
						((Mesh)(m_renderMesh)).SetColors((List<Color32>)(m_tempColors));
						((Mesh)(m_renderMesh)).SetUVs((0), (List<Vector2>)(m_tempUVs));
						((Mesh)(m_renderMesh)).SetIndices((List<int>)(m_tempIndices), (MeshTopology)(0), (0), (((byte)(1))) != 0, (0));
						((Mesh)(m_renderMesh)).RecalculateNormals();
						((Mesh)(m_renderMesh)).RecalculateTangents();
						((Mesh)(m_renderMesh)).RecalculateBounds();
						return;
					}
					IL_006f:
					num = 0;
					break;
					IL_0152:
					num = 5;
					break;
					IL_0037:
					num = 7;
					break;
				}
			}
		}
	}
}
