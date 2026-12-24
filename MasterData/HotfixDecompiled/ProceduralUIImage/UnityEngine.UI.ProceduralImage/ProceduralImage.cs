namespace UnityEngine.UI.ProceduralImage
{
	[ExecuteInEditMode]
	[AddComponentMenu("UI/Procedural Image")]
	public class ProceduralImage : Image
	{
		[SerializeField]
		private float borderWidth;

		[SerializeField]
		private Vector2 vertexScale = Vector2.one;

		private ProceduralImageModifier modifier;

		private static Material materialInstance;

		private Material satMaterial;

		private bool isPolygonMode;

		private static Vector2[] s_basePos = new Vector2[8];

		private static Vector2[] s_basePosUV = new Vector2[8];

		private static Vector2[] s_edgeNormal = new Vector2[8];

		private static Vector2[] s_outerOffset = new Vector2[8];

		private static Vector2[] s_outerPos = new Vector2[8];

		private static Vector2[] s_outerPosUV = new Vector2[8];

		private static Vector2[] s_innerPos = new Vector2[8];

		private static Vector2[] s_innerPosUV = new Vector2[8];

		private static Vector2[] s_innerFeather = new Vector2[8];

		private static Vector2[] s_innerFeatherUV = new Vector2[8];

		[SerializeField]
		private float falloffDistance = 1f;

		private static Material DefaultProceduralImageMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(24))
				{
					return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_15();
				}
				if (materialInstance == null)
				{
					materialInstance = new Material(Shader.Find("UI/Procedural UI Image"));
				}
				return materialInstance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(25))
				{
					WrappersManagerImpl.GetPatch(25).__Gen_Wrap_6(value);
				}
				else
				{
					materialInstance = value;
				}
			}
		}

		public float BorderWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(26))
				{
					return WrappersManagerImpl.GetPatch(26).__Gen_Wrap_7(this);
				}
				return borderWidth;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(27))
				{
					WrappersManagerImpl.GetPatch(27).__Gen_Wrap_8(this, value);
					return;
				}
				borderWidth = value;
				SetVerticesDirty();
			}
		}

		public float FalloffDistance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(28))
				{
					return WrappersManagerImpl.GetPatch(28).__Gen_Wrap_7(this);
				}
				return falloffDistance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(29))
				{
					WrappersManagerImpl.GetPatch(29).__Gen_Wrap_8(this, value);
					return;
				}
				falloffDistance = value;
				SetVerticesDirty();
			}
		}

		public Vector2 VertexScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(30))
				{
					return WrappersManagerImpl.GetPatch(30).__Gen_Wrap_16(this);
				}
				return vertexScale;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(31))
				{
					WrappersManagerImpl.GetPatch(31).__Gen_Wrap_17(this, value);
					return;
				}
				vertexScale = value;
				SetVerticesDirty();
			}
		}

		protected ProceduralImageModifier Modifier
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(32))
				{
					return WrappersManagerImpl.GetPatch(32).__Gen_Wrap_18(this);
				}
				if (modifier == null)
				{
					modifier = GetComponent<ProceduralImageModifier>();
					if (modifier == null)
					{
						ModifierType = typeof(FreeModifier);
					}
					isPolygonMode = modifier is PolygonModifier;
				}
				return modifier;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(34))
				{
					WrappersManagerImpl.GetPatch(34).__Gen_Wrap_12(this, value);
					return;
				}
				modifier = value;
				isPolygonMode = modifier is PolygonModifier;
			}
		}

		public System.Type ModifierType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(35))
				{
					return WrappersManagerImpl.GetPatch(35).__Gen_Wrap_19(this);
				}
				return Modifier.GetType();
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(33))
				{
					WrappersManagerImpl.GetPatch(33).__Gen_Wrap_12(this, value);
				}
				else if (modifier != null && modifier.GetType() != value)
				{
					if (GetComponent<ProceduralImageModifier>() != null)
					{
						Object.DestroyImmediate(GetComponent<ProceduralImageModifier>());
					}
					gameObject.AddComponent(value);
					Modifier = GetComponent<ProceduralImageModifier>();
					SetAllDirty();
				}
				else if (modifier == null)
				{
					gameObject.AddComponent(value);
					Modifier = GetComponent<ProceduralImageModifier>();
					SetAllDirty();
				}
			}
		}

		public override Material material
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(51))
				{
					return WrappersManagerImpl.GetPatch(51).__Gen_Wrap_26(this);
				}
				if (m_Material == null)
				{
					if (isPolygonMode)
					{
						return defaultMaterial;
					}
					return DefaultProceduralImageMaterial;
				}
				return base.material;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(52))
				{
					WrappersManagerImpl.GetPatch(52).__Gen_Wrap_12(this, value);
				}
				else
				{
					base.material = value;
				}
			}
		}

		private static void EnsurePolyBufferCapacity(int n)
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				WrappersManagerImpl.GetPatch(22).__Gen_Wrap_14(n);
			}
			else if (s_basePos.Length < n)
			{
				int num;
				for (num = s_basePos.Length; num < n; num *= 2)
				{
				}
				s_basePos = new Vector2[num];
				s_basePosUV = new Vector2[num];
				s_edgeNormal = new Vector2[num];
				s_outerOffset = new Vector2[num];
				s_outerPos = new Vector2[num];
				s_outerPosUV = new Vector2[num];
				s_innerPos = new Vector2[num];
				s_innerPosUV = new Vector2[num];
				s_innerFeather = new Vector2[num];
				s_innerFeatherUV = new Vector2[num];
			}
		}

		public void SetSaturation(float value)
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				WrappersManagerImpl.GetPatch(23).__Gen_Wrap_8(this, value);
				return;
			}
			if (satMaterial == null)
			{
				satMaterial = new Material(Shader.Find("UI/Procedural UI Image"));
				material = satMaterial;
			}
			satMaterial.SetFloat("_Saturation", value);
		}

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(36))
			{
				WrappersManagerImpl.GetPatch(36).__Gen_Wrap_6(this);
				return;
			}
			base.OnEnable();
			Init();
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(41))
			{
				WrappersManagerImpl.GetPatch(41).__Gen_Wrap_6(this);
				return;
			}
			base.OnDisable();
			m_OnDirtyVertsCallback = (UnityAction)Delegate.Remove(m_OnDirtyVertsCallback, new UnityAction(OnVerticesDirty));
		}

		protected override void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(42))
			{
				WrappersManagerImpl.GetPatch(42).__Gen_Wrap_6(this);
				return;
			}
			base.OnDestroy();
			if (satMaterial != null)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(satMaterial);
				}
				else
				{
					Object.DestroyImmediate(satMaterial);
				}
				satMaterial = null;
			}
		}

		private void Init()
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				WrappersManagerImpl.GetPatch(37).__Gen_Wrap_6(this);
				return;
			}
			FixTexCoordsInCanvas();
			m_OnDirtyVertsCallback = (UnityAction)Delegate.Combine(m_OnDirtyVertsCallback, new UnityAction(OnVerticesDirty));
			preserveAspect = false;
			material = satMaterial;
			if (sprite == null)
			{
				sprite = EmptySprite.Get();
			}
		}

		protected void OnVerticesDirty()
		{
			if (WrappersManagerImpl.IsPatched(40))
			{
				WrappersManagerImpl.GetPatch(40).__Gen_Wrap_6(this);
			}
			else if (sprite == null)
			{
				sprite = EmptySprite.Get();
			}
		}

		[IDTag(1)]
		protected void FixTexCoordsInCanvas()
		{
			if (WrappersManagerImpl.IsPatched(38))
			{
				WrappersManagerImpl.GetPatch(38).__Gen_Wrap_6(this);
				return;
			}
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				FixTexCoordsInCanvas(componentInParent);
			}
		}

		[IDTag(0)]
		protected void FixTexCoordsInCanvas(Canvas c)
		{
			if (WrappersManagerImpl.IsPatched(39))
			{
				WrappersManagerImpl.GetPatch(39).__Gen_Wrap_12(this, c);
			}
			else
			{
				c.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3;
			}
		}

		private Vector4 FixRadius(Vector4 vec)
		{
			if (WrappersManagerImpl.IsPatched(43))
			{
				return WrappersManagerImpl.GetPatch(43).__Gen_Wrap_20(this, vec);
			}
			Rect rect = rectTransform.rect;
			vec = new Vector4(Mathf.Max(vec.x, 0f), Mathf.Max(vec.y, 0f), Mathf.Max(vec.z, 0f), Mathf.Max(vec.w, 0f));
			float num = Mathf.Min(Mathf.Min(Mathf.Min(Mathf.Min(rect.width / (vec.x + vec.y), rect.width / (vec.z + vec.w)), rect.height / (vec.x + vec.w)), rect.height / (vec.z + vec.y)), 1f);
			return vec * num;
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			if (WrappersManagerImpl.IsPatched(44))
			{
				WrappersManagerImpl.GetPatch(44).__Gen_Wrap_12(this, toFill);
				return;
			}
			PolygonModifier polygonModifier = Modifier as PolygonModifier;
			if (polygonModifier != null)
			{
				PopulatePolygonMesh(toFill, polygonModifier);
				return;
			}
			base.OnPopulateMesh(toFill);
			EncodeAllInfoIntoVertices(toFill, CalculateInfo());
		}

		private void PopulatePolygonMesh(VertexHelper vh, PolygonModifier poly)
		{
			if (WrappersManagerImpl.IsPatched(45))
			{
				WrappersManagerImpl.GetPatch(45).__Gen_Wrap_22(this, vh, poly);
				return;
			}
			vh.Clear();
			List<Vector2> points = poly.Points;
			if (points == null || points.Count < 3)
			{
				return;
			}
			Rect pixelAdjustedRect = GetPixelAdjustedRect();
			Color32 col = color;
			Vector2 center = pixelAdjustedRect.center;
			float x = vertexScale.x;
			float y = vertexScale.y;
			bool flag = !Mathf.Approximately(x, 1f) || !Mathf.Approximately(y, 1f);
			float num = Mathf.Max(0f, falloffDistance);
			float num2 = Mathf.Max(0f, borderWidth);
			int count = points.Count;
			EnsurePolyBufferCapacity(count);
			Vector2[] array = s_basePos;
			Vector2[] array2 = s_basePosUV;
			Vector2[] array3 = s_edgeNormal;
			Vector2[] array4 = s_outerOffset;
			Vector2[] array5 = s_outerPos;
			Vector2[] array6 = s_outerPosUV;
			Vector2[] array7 = s_innerPos;
			Vector2[] array8 = s_innerPosUV;
			Vector2[] array9 = s_innerFeather;
			Vector2[] array10 = s_innerFeatherUV;
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < count; i++)
			{
				Vector2 vector = points[i];
				float num3 = Mathf.Clamp01(vector.x);
				float num4 = Mathf.Clamp01(vector.y);
				array[i] = new Vector2(pixelAdjustedRect.xMin + num3 * pixelAdjustedRect.width, pixelAdjustedRect.yMin + num4 * pixelAdjustedRect.height);
			}
			if (flag)
			{
				for (int j = 0; j < count; j++)
				{
					array2[j] = array[j];
					Vector2 vector2 = array[j];
					array[j] = new Vector2((vector2.x - center.x) * x + center.x, (vector2.y - center.y) * y + center.y);
				}
			}
			else
			{
				for (int k = 0; k < count; k++)
				{
					array2[k] = array[k];
				}
			}
			for (int l = 0; l < count; l++)
			{
				zero += array[l];
			}
			zero /= (float)count;
			float num5 = 0f;
			for (int m = 0; m < count; m++)
			{
				Vector2 vector3 = array[m];
				Vector2 vector4 = array[(m + 1) % count];
				num5 += vector3.x * vector4.y - vector4.x * vector3.y;
			}
			bool flag2 = num5 > 0f;
			for (int n = 0; n < count; n++)
			{
				Vector2 vector5 = array[n];
				Vector2 vector6 = array[(n + 1) % count] - vector5;
				float magnitude = vector6.magnitude;
				if (magnitude < 1E-05f)
				{
					array3[n] = Vector2.zero;
				}
				else
				{
					array3[n] = (flag2 ? (new Vector2(vector6.y, 0f - vector6.x) / magnitude) : (new Vector2(0f - vector6.y, vector6.x) / magnitude));
				}
			}
			for (int num6 = 0; num6 < count; num6++)
			{
				Vector2 vector7 = array3[(num6 - 1 + count) % count];
				Vector2 vector8 = array3[num6];
				Vector2 vector9 = vector7 + vector8;
				float magnitude2 = vector9.magnitude;
				if (magnitude2 < 1E-05f)
				{
					array4[num6] = vector8;
					continue;
				}
				vector9 /= magnitude2;
				float num7 = Vector2.Dot(vector9, vector7);
				if (num7 < 0.1f)
				{
					num7 = 0.1f;
				}
				array4[num6] = vector9 / num7;
			}
			float num8 = float.MaxValue;
			for (int num9 = 0; num9 < count; num9++)
			{
				Vector2 vector10 = array[num9];
				Vector2 vector11 = array3[num9];
				float num10 = Vector2.Dot(zero - vector10, -vector11);
				if (num10 < num8)
				{
					num8 = num10;
				}
			}
			if (num8 < 0f)
			{
				num8 = 0f;
			}
			bool flag3 = num > 0f;
			bool flag4 = num2 > 0f;
			bool flag5 = flag4 && num > 0f;
			float num11 = Mathf.Min(num2, num8 * (flag5 ? 0.5f : 0.98f));
			float num12 = num11 + num;
			bool flag6 = num12 >= num8 * 0.98f;
			float num13 = ((flag && !Mathf.Approximately(x, 0f)) ? (1f / x) : 1f);
			float num14 = ((flag && !Mathf.Approximately(y, 0f)) ? (1f / y) : 1f);
			for (int num15 = 0; num15 < count; num15++)
			{
				if (flag3)
				{
					array5[num15] = array[num15] + array4[num15] * num;
					array6[num15] = new Vector2((array5[num15].x - center.x) * num13 + center.x, (array5[num15].y - center.y) * num14 + center.y);
				}
				if (flag4)
				{
					array7[num15] = array[num15] - array4[num15] * num11;
					array8[num15] = new Vector2((array7[num15].x - center.x) * num13 + center.x, (array7[num15].y - center.y) * num14 + center.y);
				}
				if (flag5)
				{
					if (flag6)
					{
						array9[num15] = zero;
					}
					else
					{
						array9[num15] = array[num15] - array4[num15] * num12;
					}
					array10[num15] = new Vector2((array9[num15].x - center.x) * num13 + center.x, (array9[num15].y - center.y) * num14 + center.y);
				}
			}
			UIVertex vert = UIVertex.simpleVert;
			float width = pixelAdjustedRect.width;
			float height = pixelAdjustedRect.height;
			float xMin = pixelAdjustedRect.xMin;
			float yMin = pixelAdjustedRect.yMin;
			float invW = ((width > 0f) ? (1f / width) : 0f);
			float invH = ((height > 0f) ? (1f / height) : 0f);
			for (int num16 = 0; num16 < count; num16++)
			{
				Vector2 p = (flag3 ? array5[num16] : array[num16]);
				Vector2 pUV = (flag3 ? array6[num16] : array2[num16]);
				byte a = (byte)((!flag3) ? byte.MaxValue : 0);
				AddPolyVert(vh, ref vert, p, pUV, a, col, xMin, yMin, invW, invH);
			}
			for (int num17 = 0; num17 < count; num17++)
			{
				AddPolyVert(vh, ref vert, array[num17], array2[num17], byte.MaxValue, col, xMin, yMin, invW, invH);
			}
			if (flag4)
			{
				for (int num18 = 0; num18 < count; num18++)
				{
					AddPolyVert(vh, ref vert, array7[num18], array8[num18], byte.MaxValue, col, xMin, yMin, invW, invH);
				}
			}
			if (flag5)
			{
				for (int num19 = 0; num19 < count; num19++)
				{
					AddPolyVert(vh, ref vert, array9[num19], array10[num19], 0, col, xMin, yMin, invW, invH);
				}
			}
			int num20 = 0;
			int num21 = count;
			int num22 = 2 * count;
			int num23 = 3 * count;
			for (int num24 = 0; num24 < count; num24++)
			{
				int num25 = (num24 + 1) % count;
				vh.AddTriangle(num20 + num24, num21 + num24, num21 + num25);
				vh.AddTriangle(num20 + num24, num21 + num25, num20 + num25);
			}
			if (flag4)
			{
				for (int num26 = 0; num26 < count; num26++)
				{
					int num27 = (num26 + 1) % count;
					vh.AddTriangle(num21 + num26, num22 + num26, num22 + num27);
					vh.AddTriangle(num21 + num26, num22 + num27, num21 + num27);
				}
				if (flag5)
				{
					for (int num28 = 0; num28 < count; num28++)
					{
						int num29 = (num28 + 1) % count;
						vh.AddTriangle(num22 + num28, num23 + num28, num23 + num29);
						vh.AddTriangle(num22 + num28, num23 + num29, num22 + num29);
					}
				}
			}
			else
			{
				for (int num30 = 1; num30 < count - 1; num30++)
				{
					vh.AddTriangle(num21, num21 + num30 + 1, num21 + num30);
				}
			}
		}

		private static void AddPolyVert(VertexHelper vh, ref UIVertex vert, Vector2 p, Vector2 pUV, byte a, Color32 col, float rxMin, float ryMin, float invW, float invH)
		{
			if (WrappersManagerImpl.IsPatched(46))
			{
				WrappersManagerImpl.GetPatch(46).__Gen_Wrap_21(vh, ref vert, p, pUV, a, col, rxMin, ryMin, invW, invH);
				return;
			}
			vert.position = new Vector3(p.x, p.y, 0f);
			float x = (pUV.x - rxMin) * invW;
			float y = (pUV.y - ryMin) * invH;
			vert.uv0 = new Vector2(x, y);
			Color32 color = col;
			color.a = (byte)(col.a * a / 255);
			vert.color = color;
			vh.AddVert(vert);
		}

		protected override void OnTransformParentChanged()
		{
			if (WrappersManagerImpl.IsPatched(50))
			{
				WrappersManagerImpl.GetPatch(50).__Gen_Wrap_6(this);
				return;
			}
			base.OnTransformParentChanged();
			FixTexCoordsInCanvas();
		}

		private ProceduralImageInfo CalculateInfo()
		{
			if (WrappersManagerImpl.IsPatched(47))
			{
				return WrappersManagerImpl.GetPatch(47).__Gen_Wrap_23(this);
			}
			Rect pixelAdjustedRect = GetPixelAdjustedRect();
			bool flag = falloffDistance <= 0f;
			float num = (flag ? 0f : falloffDistance);
			float pixelSize = (flag ? 0f : (1f / num));
			Vector4 vector = FixRadius(Modifier.CalculateRadius(pixelAdjustedRect));
			float num2 = Mathf.Min(pixelAdjustedRect.width, pixelAdjustedRect.height);
			return new ProceduralImageInfo(pixelAdjustedRect.width + num, pixelAdjustedRect.height + num, num, pixelSize, vector / num2, borderWidth / num2 * 2f);
		}

		private void EncodeAllInfoIntoVertices(VertexHelper vh, ProceduralImageInfo info)
		{
			if (WrappersManagerImpl.IsPatched(48))
			{
				WrappersManagerImpl.GetPatch(48).__Gen_Wrap_25(this, vh, info);
				return;
			}
			UIVertex vertex = default;
			float a = Mathf.Clamp01(info.radius.x);
			float b = Mathf.Clamp01(info.radius.y);
			float a2 = Mathf.Clamp01(info.radius.z);
			float b2 = Mathf.Clamp01(info.radius.w);
			Vector2 vector = new Vector2(info.width, info.height);
			Vector2 vector2 = new Vector2(EncodeFloats_0_1_16_16(a, b), EncodeFloats_0_1_16_16(a2, b2));
			bool flag = modifier is RoundModifier;
			float num = (flag ? vertexScale.x : 1f);
			float num2 = (flag ? vertexScale.y : 1f);
			Vector4 uv = new Vector4((info.borderWidth == 0f) ? 1f : Mathf.Clamp01(info.borderWidth), info.pixelSize, Mathf.Approximately(num, 0f) ? 1f : num, Mathf.Approximately(num2, 0f) ? 1f : num2);
			for (int i = 0; i < vh.currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref vertex, i);
				vertex.position += ((Vector3)vertex.uv0 - new Vector3(0.5f, 0.5f)) * info.fallOffDistance;
				vertex.uv1 = vector;
				vertex.uv2 = vector2;
				vertex.uv3 = uv;
				vh.SetUIVertex(vertex, i);
			}
		}

		private float EncodeFloats_0_1_16_16(float a, float b)
		{
			if (WrappersManagerImpl.IsPatched(49))
			{
				return WrappersManagerImpl.GetPatch(49).__Gen_Wrap_24(this, a, b);
			}
			int num = (int)(Mathf.Clamp01(a) * 255f + 0.5f);
			int num2 = (int)(Mathf.Clamp01(b) * 255f + 0.5f);
			return (float)(num * 256 + num2) / 65536f;
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}

		public void <>iFixBaseProxy_OnDisable()
		{
			base.OnDisable();
		}

		public void <>iFixBaseProxy_OnDestroy()
		{
			base.OnDestroy();
		}

		public void <>iFixBaseProxy_OnPopulateMesh(VertexHelper P0)
		{
			base.OnPopulateMesh(P0);
		}

		public void <>iFixBaseProxy_OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
		}

		public Material <>iFixBaseProxy_get_material()
		{
			return base.material;
		}

		public void <>iFixBaseProxy_set_material(Material P0)
		{
			base.material = P0;
		}
	}
}
