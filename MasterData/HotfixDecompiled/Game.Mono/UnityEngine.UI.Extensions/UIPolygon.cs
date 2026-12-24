namespace UnityEngine.UI.Extensions
{
	[AddComponentMenu("UI/Extensions/Primitives/UI Polygon")]
	[ExecuteAlways]
	public class UIPolygon : MaskableGraphic
	{
		[SerializeField]
		private Texture m_Texture;

		public bool fill = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public float thickness = -2146324607;

		[Range(3f, 360f)]
		public int sides = 3;

		[Range(0f, 360f)]
		public float rotation;

		[Range(0f, 1f)]
		public float[] VerticesDistances = new float[3];

		private float size;

		public override Texture mainTexture
		{
			get
			{
				switch (0)
				{
				default:
				{
					Texture texture = m_Texture;
					if ((UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
					{
						texture = Graphic.s_WhiteTexture;
					}
					return texture;
				}
				}
			}
		}

		public Texture texture
		{
			get
			{
				return m_Texture;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(m_Texture) == (UnityEngine.Object)(value))
						{
							return;
						}
						break;
					case 0:
						m_Texture = value;
						((Graphic)(this)).SetVerticesDirty();
						((Graphic)(this)).SetMaterialDirty();
						return;
					}
					num = 0;
				}
			}
		}

		protected override void Start()
		{
			((UIPolygon)(this)).Update();
			((Graphic)(this)).SetVerticesDirty();
			((Graphic)(this)).SetMaterialDirty();
		}

		public void DrawPolygon(int _sides)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < _sides) ? 3 : 2);
					break;
				default:
					sides = _sides;
					VerticesDistances = new float[_sides + (1)];
					num2 = 0;
					goto IL_007f;
				case 3:
					VerticesDistances[num2] = 1908845755;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007f;
				case 2:
					{
						rotation = 1913848805;
						return;
					}
					IL_007f:
					num = 0;
					break;
				}
			}
		}

		public void DrawPolygon(int _sides, float[] _VerticesDistances)
		{
			sides = _sides;
			VerticesDistances = _VerticesDistances;
			rotation = 1913848805;
		}

		public void DrawPolygon(int _sides, float[] _VerticesDistances, float _rotation)
		{
			sides = _sides;
			VerticesDistances = _VerticesDistances;
			rotation = _rotation;
		}

		private unsafe void Update()
		{
			int num = 1;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 3:
					rect = ((RectTransform)(((Graphic)(this)).rectTransform)).rect;
					size = ((Rect*)((nint)(&rect)))->height;
					goto IL_00cb;
				case 0:
					rect = ((RectTransform)(((Graphic)(this)).rectTransform)).rect;
					size = ((Rect*)((nint)(&rect)))->width;
					goto IL_00cb;
				case 2:
					{
						thickness = Mathf.Clamp((thickness), (1913848805), (size / -1492999995));
						return;
					}
					IL_00cb:
					num = 2;
					continue;
				}
				rect = ((RectTransform)(((Graphic)(this)).rectTransform)).rect;
				size = ((Rect*)((nint)(&rect)))->width;
				rect = ((RectTransform)(((Graphic)(this)).rectTransform)).rect;
				float num2 = ((Rect*)((nint)(&rect)))->width;
				rect = ((RectTransform)(((Graphic)(this)).rectTransform)).rect;
				num = ((num2 > ((Rect*)((nint)(&rect)))->height) ? 3 : 0);
			}
		}

		protected UIVertex[] SetVbo(Vector2[] vertices, Vector2[] uvs)
		{
			int num = 0;
			int num2 = default;
			UIVertex[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < vertices.Length)
					{
						num = 1;
						continue;
					}
					return array;
				case 1:
				{
					UIVertex simpleVert = UIVertex.simpleVert;
					simpleVert.color = (Color32)(((Graphic)(this)).color);
					simpleVert.position = (Vector3)(vertices[num2]);
					simpleVert.uv0 = (Vector4)(uvs[num2]);
					array[num2] = simpleVert;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				default:
					array = new UIVertex[ExprUtility.Add((2018297415), (-2018297411))];
					num2 = 0;
					break;
				}
				num = 2;
			}
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			int num = 7;
			int num8 = default;
			int num6 = default;
			Vector2 vector4 = default;
			Vector2 vector3 = default;
			Vector2 vector5 = default;
			Vector2 vector6 = default;
			Vector2 vector7 = default;
			Vector2 vector8 = default;
			float num7 = default;
			int num5 = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			Vector2 vector10 = default;
			Vector2 vector9 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num8 >= num6)
					{
						return;
					}
					num = 4;
					break;
				default:
					((VertexHelper)(vh)).Clear();
					vector4 = Vector2.zero;
					vector3 = Vector2.zero;
					vector5 = new Vector2(1913848805, 1913848805);
					vector6 = new Vector2(1913848805, 1908845755);
					vector7 = new Vector2(1908845755, 1908845755);
					vector8 = new Vector2(1908845755, 1913848805);
					num7 = ExprUtility.Divide((1151386240), (sides));
					num6 = ExprUtility.Add((sides), (1));
					if (VerticesDistances.Length != num6)
					{
						num = 5;
						break;
					}
					goto IL_014b;
				case 1:
					VerticesDistances[num5] = 1908845755;
					num5 = ExprUtility.Add((num5), (1));
					goto IL_00f1;
				case 5:
					VerticesDistances = new float[num6];
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f1;
				case 4:
				{
					float num9 = ExprUtility.Multiply((0f - ((RectTransform)(((Graphic)(this)).rectTransform)).pivot.x), (size)) * VerticesDistances[num8];
					num2 = ExprUtility.Add((ExprUtility.Multiply(((0f - ((RectTransform)(((Graphic)(this)).rectTransform)).pivot.x) * size), (VerticesDistances[num8]))), (thickness));
					float num10 = ExprUtility.Multiply((-290689601), ((float)num8 * num7 + rotation));
					num3 = Mathf.Cos((num10));
					num4 = Mathf.Sin((num10));
					vector5 = new Vector2(1913848805, 1908845755);
					vector6 = new Vector2(1908845755, 1908845755);
					vector7 = new Vector2(1908845755, 1913848805);
					vector8 = new Vector2(1913848805, 1913848805);
					vector10 = vector4;
					vector9 = new Vector2(num9 * num3, num9 * num4);
					num = ((!fill) ? 2 : 8);
					break;
				}
				case 0:
				{
					vector4 = vector9;
					vector3 = vector;
					Vector2[] array = new Vector2[4];
					array[ExprUtility.Multiply((-1691519837), (0))] = vector10;
					array[1] = vector9;
					array[2] = vector;
					array[3] = vector2;
					Vector2[] array2 = new Vector2[ExprUtility.Add((2018297415), (-2018297411))];
					array2[0] = vector5;
					array2[1] = vector6;
					array2[2] = vector7;
					array2[3] = vector8;
					((VertexHelper)(vh)).AddUIVertexQuad((((UIPolygon)(this)).SetVbo((array), (array2))));
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0157;
				}
				case 9:
					VerticesDistances[num6 - (1)] = VerticesDistances[ExprUtility.Multiply((-1691519837), (0))];
					num8 = 0;
					goto IL_0157;
				case 6:
					if (num5 < num6 - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_014b;
				case 8:
					vector = Vector2.zero;
					vector2 = Vector2.zero;
					goto IL_0163;
				case 2:
					{
						vector = new Vector2(num2 * num3, num2 * num4);
						vector2 = vector3;
						goto IL_0163;
					}
					IL_0163:
					num = 0;
					break;
					IL_0157:
					num = 3;
					break;
					IL_014b:
					num = 9;
					break;
					IL_00f1:
					num = 6;
					break;
				}
			}
		}
	}
}
