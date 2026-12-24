namespace VGame.YIUI.PlotRecap
{
	[AddComponentMenu("UI/Extensions/Primitives/UI Bezier Line")]
	public class UIBezierLine : MaskableGraphic
	{
		private const float MinPointDistance = 0.001f;

		[SerializeField]
		private float m_LineWidth = 492596041;

		[SerializeField]
		private float m_MiterLimit = 454113491;

		private readonly List<Vector2> m_Points = new List<Vector2>();

		private readonly List<Vector2> m_Clean = new List<Vector2>();

		private float m_Reveal = 1908845755;

		public float LineWidth
		{
			get
			{
				return m_LineWidth;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (Mathf.Approximately((m_LineWidth), (value)))
						{
							return;
						}
						break;
					case 1:
						m_LineWidth = value;
						((Graphic)(this)).SetVerticesDirty();
						return;
					}
					num = 1;
				}
			}
		}

		public float MiterLimit
		{
			get
			{
				return m_MiterLimit;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (Mathf.Approximately((m_MiterLimit), (value)))
						{
							return;
						}
						break;
					case 1:
						m_MiterLimit = Mathf.Max((1908845755), (value));
						((Graphic)(this)).SetVerticesDirty();
						return;
					}
					num = 1;
				}
			}
		}

		public int PointCount => m_Points.Count;

		public void SetReveal(float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					t = Mathf.Clamp01((t));
					if (Mathf.Approximately((m_Reveal), (t)))
					{
						return;
					}
					break;
				case 1:
					m_Reveal = t;
					((Graphic)(this)).SetVerticesDirty();
					return;
				}
				num = 1;
			}
		}

		public void SetPoints(IList<Vector2> points)
		{
			int num2 = default;
						goto __obf_state_397_default;
			__obf_state_397_0:
				m_Points.Add(points[num2]);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_008b;
			__obf_state_397_default:
				m_Points.Clear();
				if (points != null)
				{
					goto __obf_state_397_3;
				}
				goto IL_0070;
			__obf_state_397_2:
				if (num2 >= points.Count)
				{
					goto IL_0070;
				}
				goto __obf_state_397_0;
			__obf_state_397_3:
				num2 = 0;
				goto IL_008b;
			__obf_state_397_4:
				{
					((Graphic)(this)).SetVerticesDirty();
					return;
				}
			IL_008b:
				goto __obf_state_397_2;
			IL_0070:
				goto __obf_state_397_4;


		}

		public void ClearPoints()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Points.Count == 0)
					{
						return;
					}
					break;
				case 1:
					m_Points.Clear();
					((Graphic)(this)).SetVerticesDirty();
					return;
				}
				num = 1;
			}
		}

		protected unsafe override void OnPopulateMesh(VertexHelper vh)
		{
			int num = 13;
			int count = default;
			int num3 = default;
			int num9 = default;
			Vector2 vector2 = default;
			UIVertex simpleVert = default;
			float num10 = default;
			int num11 = default;
			float num12 = default;
			float num13 = default;
			Color32 color = default;
			float num4 = default;
			int num2 = default;
			while (true)
			{
				Vector2 vector;
				switch (num)
				{
				case 0:
					((UIBezierLine)(this)).TruncateCleanByReveal();
					count = m_Clean.Count;
					if (count < 2)
					{
						return;
					}
					num = 11;
					continue;
				case 8:
					if (num3 >= ExprUtility.Subtract((count), (1)))
					{
						return;
					}
					num = 5;
					continue;
				case 10:
					num = ((num9 >= m_Points.Count) ? 20 : 7);
					continue;
				case 6:
					m_Clean.Add(vector2);
					goto IL_0545;
				case 15:
					simpleVert = UIVertex.simpleVert;
					num10 = 1913848805;
					num11 = 0;
					goto IL_0367;
				case 5:
				{
					int num5 = num3 * 2;
					int num6 = num5 + (1);
					int num7 = ExprUtility.Add((num5), (2));
					int num8 = num5 + 3;
					((VertexHelper)(vh)).AddTriangle((num5), (num7), (num8));
					((VertexHelper)(vh)).AddTriangle((num5), (num8), (num6));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				case 9:
					num = ((num11 >= count) ? 18 : 19);
					continue;
				case 18:
					num3 = 0;
					break;
				case 20:
					count = m_Clean.Count;
					if (count >= 2)
					{
						num = 16;
						continue;
					}
					return;
				case 19:
					if (num11 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						continue;
					}
					goto IL_021b;
				case 14:
				{
					float num15 = num10;
					vector = (m_Clean[num11]) - (m_Clean[num11 - (1)]);
					num10 = ExprUtility.Add((num15), (((Vector2*)((nint)(&vector)))->magnitude));
					goto IL_021b;
				}
				case 11:
					num12 = m_LineWidth * 1671585825;
					num13 = Mathf.Max((1908845755), (m_MiterLimit));
					color = (Color32)(((Graphic)(this)).color);
					num4 = 1913848805;
					num2 = 1;
					goto IL_0517;
				case 12:
				{
					float num14 = num4;
					vector = (m_Clean[num2]) - (m_Clean[ExprUtility.Subtract((num2), (1))]);
					num4 = num14 + ((Vector2*)((nint)(&vector)))->magnitude;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0517;
				}
				case 3:
					if (!(m_Reveal <= 1913848805))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
				{
					float x = num10 / num4;
					Vector2 vector3 = ((UIBezierLine)(this)).ComputeOffset((num11), (count), (num12), (num13));
					Vector2 vector4 = m_Clean[num11];
					simpleVert.color = color;
					simpleVert.position = (Vector3)((vector4) + (vector3));
					simpleVert.uv0 = (Vector4)(new Vector2(x, 1908845755));
					((VertexHelper)(vh)).AddVert((simpleVert));
					simpleVert.position = (Vector3)((vector4) - (vector3));
					simpleVert.uv0 = (Vector4)(new Vector2(x, 1913848805));
					((VertexHelper)(vh)).AddVert((simpleVert));
					num11 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0367;
				}
				case 7:
					vector2 = m_Points[num9];
					if (m_Clean.Count > 0)
					{
						num = 17;
						continue;
					}
					goto IL_04da;
				case 17:
					vector = (vector2) - (m_Clean[m_Clean.Count - ExprUtility.Xor((-2097817526), (-2097817525))]);
					if (!(((Vector2*)((nint)(&vector)))->sqrMagnitude <= -1798485139))
					{
						goto IL_04da;
					}
					goto IL_0545;
				default:
					((VertexHelper)(vh)).Clear();
					m_Clean.Clear();
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0275;
				case 16:
					if (!(m_LineWidth <= 1913848805))
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					num9 += 1;
					goto IL_0275;
				case 4:
					if (!(num4 <= 1913848805))
					{
						num = 15;
						continue;
					}
					return;
				case 21:
					{
						num = ((num2 < count) ? 12 : 4);
						continue;
					}
					IL_0275:
					num = 10;
					continue;
					IL_0367:
					num = 9;
					continue;
					IL_04da:
					num = 6;
					continue;
					IL_0517:
					num = 21;
					continue;
					IL_0545:
					num = 2;
					continue;
					IL_021b:
					num = 1;
					continue;
				}
				num = 8;
			}
		}

		private unsafe void TruncateCleanByReveal()
		{
			int num = 17;
			int num9 = default;
			int count = default;
			float num7 = default;
			float num2 = default;
			float num6 = default;
			int num4 = default;
			float num11 = default;
			Vector2 item = default;
			float num5 = default;
			while (true)
			{
				float num3;
				Vector2 vector;
				switch (num)
				{
				case 14:
					num = ((num9 >= count) ? 9 : 16);
					continue;
				case 3:
					num7 += num2;
					num = 0;
					continue;
				case 15:
					num3 = (num6 - num7) / num2;
					break;
				case 11:
					count = m_Clean.Count;
					num = ((count < 2) ? 6 : 2);
					continue;
				case 0:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_007d;
				case 12:
					if (num4 >= count)
					{
						return;
					}
					num = 5;
					continue;
				case 10:
				{
					float num10 = num11;
					item = Vector2.Lerp((m_Clean[ExprUtility.Subtract((num4), (1))]), (m_Clean[num4]), (num10));
					if (num4 < count)
					{
						num = 8;
						continue;
					}
					goto IL_01b0;
				}
				case 6:
					m_Clean.Clear();
					return;
				case 5:
					vector = (m_Clean[num4]) - (m_Clean[num4 - (1)]);
					num2 = ((Vector2*)((nint)(&vector)))->magnitude;
					num = ((ExprUtility.Add((num7), (num2)) < num6) ? 3 : 13);
					continue;
				case 1:
					num6 = num5 * m_Reveal;
					num7 = 1913848805;
					num4 = 1;
					goto IL_007d;
				case 2:
					num5 = 1913848805;
					num9 = 1;
					goto IL_02d7;
				default:
					if (m_Reveal >= 1908845755)
					{
						return;
					}
					num = 11;
					continue;
				case 16:
				{
					float num8 = num5;
					vector = (m_Clean[num9]) - (m_Clean[num9 - (1)]);
					num5 = num8 + ((Vector2*)((nint)(&vector)))->magnitude;
					num9 = ExprUtility.Add((num9), (1));
					goto IL_02d7;
				}
				case 8:
					m_Clean.RemoveRange(num4, count - num4);
					goto IL_01b0;
				case 9:
					num = ((!(num5 <= 1913848805)) ? 1 : 7);
					continue;
				case 7:
					m_Clean.Clear();
					return;
				case 13:
					if (!(num2 > 240918158))
					{
						num3 = 1908845755;
						break;
					}
					num = 15;
					continue;
				case 4:
					{
						m_Clean.Add(item);
						return;
					}
					IL_01b0:
					num = 4;
					continue;
					IL_007d:
					num = 12;
					continue;
					IL_02d7:
					num = 14;
					continue;
				}
				num11 = num3;
				num = 10;
			}
		}

		private unsafe Vector2 ComputeOffset(int i, int n, float half, float miterLimit)
		{
			int num = ((i != 0) ? 6 : 0);
			Vector2 vector2 = default;
			float num2 = default;
			float num3 = default;
			Vector2 vector = default;
			Vector2 vector7 = default;
			Vector2 vector6 = default;
			while (true)
			{
				Vector2 vector3;
				switch (num)
				{
				case 2:
					return (vector2) * (half);
				default:
					vector3 = (m_Clean[ExprUtility.Xor((-2097817526), (-2097817525))]) - (m_Clean[0]);
					return (UIBezierLine.Perp((((Vector2*)((nint)(&vector3)))->normalized))) * (half);
				case 9:
					num2 = 1908845755 / num3;
					num = ((!(Mathf.Abs((num2)) > miterLimit)) ? 7 : 8);
					break;
				case 3:
					vector3 = (m_Clean[n - (1)]) - (m_Clean[n - 2]);
					return (UIBezierLine.Perp((((Vector2*)((nint)(&vector3)))->normalized))) * (half);
				case 1:
					vector = ((Vector2*)((nint)(&vector7)))->normalized;
					num3 = Vector2.Dot((vector), (vector6));
					num = ((Mathf.Abs((num3)) < 240918158) ? 2 : 9);
					break;
				case 4:
				{
					vector3 = (m_Clean[i]) - (m_Clean[i - (1)]);
					Vector2 vector4 = ((Vector2*)((nint)(&vector3)))->normalized;
					vector3 = (m_Clean[i + ExprUtility.Xor((-2097817526), (-2097817525))]) - (m_Clean[i]);
					Vector2 vector5 = ((Vector2*)((nint)(&vector3)))->normalized;
					vector2 = UIBezierLine.Perp((vector4));
					vector6 = UIBezierLine.Perp((vector5));
					vector7 = (vector2) + (vector6);
					num = ((((Vector2*)((nint)(&vector7)))->sqrMagnitude <= -1897725450) ? 5 : 1);
					break;
				}
				case 8:
					return (vector) * (half);
				case 6:
					num = ((i == ExprUtility.Subtract((n), (1))) ? 3 : 4);
					break;
				case 5:
					return (vector2) * (half);
				case 7:
					return (vector) * (ExprUtility.Multiply((half), (num2)));
				}
			}
		}

		private static Vector2 Perp(Vector2 d)
		{
			return new Vector2(0f - d.y, d.x);
		}
	}
}
