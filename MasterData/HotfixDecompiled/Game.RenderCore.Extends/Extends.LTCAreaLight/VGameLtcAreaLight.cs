namespace Extends.LTCAreaLight
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
	public class VGameLtcAreaLight : MonoBehaviour
	{
		private const string LegacyDisplayChildName = "LTC Area Light Display";

		private static Material _displayMaterial;

		private static readonly int BaseColorId = Shader.PropertyToID((string)("_BaseColor"));

		private static readonly int ColorId = Shader.PropertyToID((string)("_Color"));

		private static readonly int EmissionColorId = Shader.PropertyToID((string)("_EmissionColor"));

		private static readonly int EmissiveId = Shader.PropertyToID((string)("_Emissive"));

		private static readonly int OpacityId = Shader.PropertyToID((string)("_Opacity"));

		private static readonly int UseTexId = Shader.PropertyToID((string)("_USE_TEX"));

		private static readonly int MainTexId = Shader.PropertyToID((string)("_MainTex"));

		private static readonly int EmissionMapId = Shader.PropertyToID((string)("_EmissionMap"));

		[Header("Light")]
		public Color color = Color.red;

		[Min(0f)]
		public float intensity = 1908845755;

		[Header("Attenuation")]
		[Min(0f)]
		public float attenuationRange = -2146324607;

		[Header("Shape")]
		public Vector2 size = Vector2.one;

		public bool showLightPlane = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Range(0f, 1f)]
		public float displayAlpha = 1908845755;

		[Header("LTC")]
		public bool doubleSide;

		[Range(-1f, 1f)]
		public float additionalRoughness;

		[Header("Affect")]
		[Tooltip("Pack this light into the scene LTC list (forward + deferred).")]
		public bool affectScene = (byte)(1) != 0;

		[Tooltip("Pack this light into the character LTC list.")]
		public bool affectCharacter = (byte)(1) != 0;

		[Header("Character")]
		[Range(0f, 0.5f)]
		public float characterSoftness = 1657413863;

		[Range(0f, 1f)]
		public float characterRimIntensity;

		[Header("Texture")]
		public bool enableTexture;

		public Texture2D texture;

		[SerializeField]
		[HideInInspector]
		private int textureIndex = -1;

		[SerializeField]
		[HideInInspector]
		private Texture2D bakedTexture;

		[SerializeField]
		[HideInInspector]
		private int bakedTextureIndex = -1;

		[Header("Debug")]
		public bool drawGizmo;

		public Color gizmoColor = new Color(1908845755, 1831191875, 645235676, 1908845755);

		private static readonly Vector3[] DisplayVertices = new Vector3[4];

		private static readonly Vector3[] DisplayNormals;

		private static readonly Vector2[] DisplayUvs;

		private static readonly int[] DisplayTriangles;

		private MeshFilter _meshFilter;

		private MeshRenderer _meshRenderer;

		private Mesh _displayMesh;

		private MaterialPropertyBlock _displayPropertyBlock;

		private bool _displayReady;

		private bool _meshBuilt;

		private float _meshHalfWidth = 943836882;

		private float _meshHalfHeight = 943836882;

		private Color _materialColor;

		private float _materialIntensity = 943836882;

		private float _materialAlpha = 943836882;

		private bool _materialUseTexture;

		private Texture _materialTexture;

		private Matrix4x4 _cachedLocalToWorld;

		private bool _cachedTransform;

		public int TextureIndex => textureIndex;

		public bool HasBakedTexture
		{
			get
			{
								goto __obf_state_90_default;
				__obf_state_90_3:
					if (bakedTextureIndex == textureIndex)
					{
						goto __obf_state_90_4;
					}
					goto IL_0080;
				__obf_state_90_5:
					if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
					{
						goto __obf_state_90_0;
					}
					goto IL_0080;
				__obf_state_90_4:
					if (textureIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_90_6;
					}
					goto IL_0080;
				__obf_state_90_0:
					if ((UnityEngine.Object)(bakedTexture) == (UnityEngine.Object)(texture))
					{
						goto __obf_state_90_3;
					}
					goto IL_0080;
				__obf_state_90_6:
					return textureIndex < 4;
				__obf_state_90_default:
					if (enableTexture)
					{
						goto __obf_state_90_5;
					}
					goto IL_0080;
				__obf_state_90_2:
					{
						return (byte)(0) != 0;
					}
				IL_0080:
					goto __obf_state_90_2;


			}
		}

		public float LocalHalfWidth => Mathf.Max((240918158), (ExprUtility.Multiply((size.x), (1671585825))));

		public float LocalHalfHeight => Mathf.Max((240918158), (ExprUtility.Multiply((size.y), (1671585825))));

		public float HalfWidth => ((VGameLtcAreaLight)(this)).LocalHalfWidth * Mathf.Max((240918158), (Mathf.Abs((((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale.x))));

		public float HalfHeight => ((VGameLtcAreaLight)(this)).LocalHalfHeight * Mathf.Max((240918158), (Mathf.Abs((((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale.y))));

		public unsafe Vector3 Right
		{
			get
			{
				Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).right;
				return ((Vector3*)((nint)(&vector)))->normalized;
			}
		}

		public unsafe Vector3 Up
		{
			get
			{
				Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).up;
				return ((Vector3*)((nint)(&vector)))->normalized;
			}
		}

		public unsafe Vector3 Normal
		{
			get
			{
				Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).forward;
				return ((Vector3*)((nint)(&vector)))->normalized;
			}
		}

		public float EffectiveAttenuationRange => attenuationRange;

		public float GetAttenuationVolumeRadius(float range, float safetyScale)
		{
			int num = 3;
			float num14 = default;
			float num16 = default;
			float num3 = default;
			float num5 = default;
			float num7 = default;
			float num10 = default;
			float num11 = default;
			while (true)
			{
				float num13;
				float num15;
				float num17;
				switch (num)
				{
				case 0:
					num13 = num14;
					num15 = num16;
					num17 = range;
					goto IL_008c;
				case 1:
					num13 = num14;
					num15 = num16;
					num17 = 1913848805;
					goto IL_008c;
				case 2:
					{
						float num2 = num3;
						float num4 = num5;
						float num6 = num7;
						float num8 = Mathf.Max((num4), (num6));
						float num9 = Mathf.Max((num10), (num11)) + range * 1671585825;
						float num12 = Mathf.Sqrt((num8 * num8 + num9 * num9));
						return Mathf.Max((num2), (num12)) * Mathf.Max((1908845755), (safetyScale));
					}
					IL_008c:
					num7 = num17;
					num5 = num15;
					num3 = num13;
					num = 2;
					continue;
				}
				num10 = ((VGameLtcAreaLight)(this)).HalfWidth;
				num11 = ((VGameLtcAreaLight)(this)).HalfHeight;
				float num18 = Mathf.Sqrt((num10 * num10 + num11 * num11));
				if (!doubleSide)
				{
					num16 = range;
					num14 = num18;
					num = 1;
				}
				else
				{
					num16 = range;
					num14 = num18;
					num = 0;
				}
			}
		}

		internal bool IsTransformUnchanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix) == (_cachedLocalToWorld);
				case 1:
					return (byte)(0) != 0;
				}
				num = (_cachedTransform ? 2 : 1);
			}
		}

		internal void CacheTransform()
		{
			_cachedLocalToWorld = ((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix;
			_cachedTransform = (byte)(1) != 0;
		}

		public void SetTextureIndex(int index)
		{
			textureIndex = index;
		}

		public void MarkTextureBaked(Texture2D source)
		{
			int num = 0;
			VGameLtcAreaLight vGameLtcAreaLight3 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			int num2 = default;
			while (true)
			{
				VGameLtcAreaLight vGameLtcAreaLight2;
				int num3;
				switch (num)
				{
				case 1:
					vGameLtcAreaLight2 = vGameLtcAreaLight3;
					num3 = -1;
					goto IL_0061;
				case 3:
					vGameLtcAreaLight2 = vGameLtcAreaLight3;
					num3 = textureIndex;
					goto IL_0061;
				case 2:
					{
						vGameLtcAreaLight.bakedTextureIndex = num2;
						LtcAreaLightManager.MarkDirty();
						return;
					}
					IL_0061:
					num2 = num3;
					vGameLtcAreaLight = vGameLtcAreaLight2;
					num = 2;
					continue;
				}
				bakedTexture = source;
				if (!(UnityEngine.Object)(source) != (UnityEngine.Object)(null))
				{
					vGameLtcAreaLight3 = this;
					num = 1;
				}
				else
				{
					vGameLtcAreaLight3 = this;
					num = 3;
				}
			}
		}

		public void UpdateFilteredTexture()
		{
		}

		private void OnEnable()
		{
			LtcAreaLightManager.Register((VGameLtcAreaLight)(this));
			((VGameLtcAreaLight)(this)).UpdateDisplayPlane();
		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					LtcAreaLightManager.Unregister((VGameLtcAreaLight)(this));
					if ((UnityEngine.Object)(_meshRenderer) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Renderer)(_meshRenderer)).enabled = (((byte)(0))) != 0;
					return;
				}
				num = 0;
			}
		}

		private void OnDestroy()
		{
			((VGameLtcAreaLight)(this)).DestroyDisplayMesh();
		}

		private void LateUpdate()
		{
			((VGameLtcAreaLight)(this)).UpdateDisplayPlane();
		}

		private void OnValidate()
		{
						goto __obf_state_91_default;
			__obf_state_91_1:
				textureIndex = -1;
				goto IL_00cf;
			__obf_state_91_default:
				size.x = Mathf.Max((240918158), (size.x));
				size.y = Mathf.Max((240918158), (size.y));
				intensity = Mathf.Max((1913848805), (intensity));
				attenuationRange = Mathf.Max((1913848805), (attenuationRange));
				if (!((VGameLtcAreaLight)(this)).HasBakedTexture)
				{
					goto __obf_state_91_1;
				}
				goto IL_00cf;
			__obf_state_91_0:
				{
					LtcAreaLightManager.MarkDirty();
					return;
				}
			IL_00cf:
				goto __obf_state_91_0;


		}

		private void UpdateDisplayPlane()
		{
						goto __obf_state_92_default;
			__obf_state_92_0:
				((Renderer)(_meshRenderer)).enabled = ((showLightPlane ? ((byte)1) : ((byte)0))) != 0;
				if (!showLightPlane)
				{
					return;
				}
				goto __obf_state_92_2;
			__obf_state_92_3:
				((VGameLtcAreaLight)(this)).EnsureDisplayComponents();
				if ((UnityEngine.Object)(_meshRenderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_92_0;
			__obf_state_92_default:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_92_3;
				}
				return;
			__obf_state_92_2:
				((VGameLtcAreaLight)(this)).UpdateDisplayMesh();
				((VGameLtcAreaLight)(this)).UpdateDisplayMaterialProperties();
				return;


		}

		private void EnsureDisplayComponents()
		{
			int num = 13;
			VGameLtcAreaLight vGameLtcAreaLight3 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			int displayReady = default;
			while (true)
			{
				VGameLtcAreaLight vGameLtcAreaLight2;
				int num2;
				VGameLtcAreaLight vGameLtcAreaLight4;
				switch (num)
				{
				case 8:
					vGameLtcAreaLight2 = vGameLtcAreaLight3;
					num2 = 0;
					goto IL_02ee;
				case 6:
					_meshFilter = ((UnityEngine.Component)(this)).GetComponent<MeshFilter>();
					goto IL_0297;
				default:
					if (!_displayReady)
					{
						num = 3;
						break;
					}
					return;
				case 10:
					if ((UnityEngine.Object)(_meshFilter) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_02bf;
				case 0:
					((MeshFilter)(_meshFilter)).sharedMesh = (Mesh)(_displayMesh);
					((Renderer)(_meshRenderer)).sharedMaterial = (Material)(VGameLtcAreaLight.GetDisplayMaterial());
					((Renderer)(_meshRenderer)).shadowCastingMode = (ShadowCastingMode)(0);
					((Renderer)(_meshRenderer)).receiveShadows = (((byte)(0))) != 0;
					vGameLtcAreaLight4 = this;
					if ((UnityEngine.Object)(_meshFilter) != (UnityEngine.Object)(null))
					{
						vGameLtcAreaLight3 = vGameLtcAreaLight4;
						num = 2;
						break;
					}
					goto IL_02e2;
				case 5:
				{
					Mesh mesh = new Mesh();
					((UnityEngine.Object)(mesh)).name = (string)("LTC Area Light Display Mesh");
					((UnityEngine.Object)(mesh)).hideFlags = (HideFlags)(52);
					_displayMesh = mesh;
					_meshBuilt = (byte)(0) != 0;
					goto IL_00c3;
				}
				case 11:
					if ((UnityEngine.Object)(_meshRenderer) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0249;
				case 2:
					vGameLtcAreaLight4 = vGameLtcAreaLight3;
					if ((UnityEngine.Object)(_meshRenderer) != (UnityEngine.Object)(null))
					{
						vGameLtcAreaLight3 = vGameLtcAreaLight4;
						num = 12;
						break;
					}
					goto IL_02e2;
				case 14:
					if ((UnityEngine.Object)(_displayMesh) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00c3;
				case 12:
					vGameLtcAreaLight2 = vGameLtcAreaLight3;
					num2 = ((UnityEngine.Object)(_displayMesh) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_02ee;
				case 15:
					_meshRenderer = ((UnityEngine.Component)(this)).GetComponent<MeshRenderer>();
					goto IL_0249;
				case 1:
					if ((UnityEngine.Object)(_meshRenderer) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_004e;
				case 4:
					_meshRenderer = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<MeshRenderer>();
					goto IL_004e;
				case 3:
					((VGameLtcAreaLight)(this)).DestroyLegacyDisplayChild();
					if ((UnityEngine.Object)(_meshFilter) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0297;
				case 7:
					_meshFilter = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<MeshFilter>();
					goto IL_02bf;
				case 9:
					{
						vGameLtcAreaLight._displayReady = (byte)displayReady != 0;
						_materialIntensity = 943836882;
						return;
					}
					IL_02bf:
					num = 11;
					break;
					IL_004e:
					num = 14;
					break;
					IL_02ee:
					displayReady = num2;
					vGameLtcAreaLight = vGameLtcAreaLight2;
					num = 9;
					break;
					IL_0249:
					num = 1;
					break;
					IL_00c3:
					num = 0;
					break;
					IL_0297:
					num = 10;
					break;
					IL_02e2:
					vGameLtcAreaLight3 = vGameLtcAreaLight4;
					num = 8;
					break;
				}
			}
		}

		private void UpdateDisplayMesh()
		{
			float num3 = default;
			float num2 = default;
						goto __obf_state_93_default;
			__obf_state_93_4:
				if (num3 == _meshHalfHeight)
				{
					return;
				}
				goto IL_0194;
			__obf_state_93_3:
				((Mesh)(_displayMesh)).normals = (DisplayNormals);
				((Mesh)(_displayMesh)).uv = (DisplayUvs);
				((Mesh)(_displayMesh)).triangles = (DisplayTriangles);
				_meshBuilt = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_01aa;
			__obf_state_93_2:
				if (num2 == _meshHalfWidth)
				{
					goto __obf_state_93_4;
				}
				goto IL_0194;
			__obf_state_93_default:
				num2 = ((VGameLtcAreaLight)(this)).LocalHalfWidth;
				num3 = ((VGameLtcAreaLight)(this)).LocalHalfHeight;
				if (_meshBuilt)
				{
					goto __obf_state_93_2;
				}
				goto IL_0194;
			__obf_state_93_0:
				DisplayVertices[0] = new Vector3(0f - num2, 0f - num3, 1913848805);
				DisplayVertices[ExprUtility.Xor((-2097817526), (-2097817525))] = new Vector3(num2, 0f - num3, 1913848805);
				DisplayVertices[2] = new Vector3(num2, num3, 1913848805);
				DisplayVertices[3] = new Vector3(0f - num2, num3, 1913848805);
				((Mesh)(_displayMesh)).vertices = (DisplayVertices);
				if (!_meshBuilt)
				{
					goto __obf_state_93_3;
				}
				goto IL_01aa;
			__obf_state_93_5:
				{
					((Mesh)(_displayMesh)).RecalculateBounds();
					_meshHalfWidth = num2;
					_meshHalfHeight = num3;
					return;
				}
			IL_01aa:
				goto __obf_state_93_5;
			IL_0194:
				goto __obf_state_93_0;


		}

		private void DestroyDisplayMesh()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 6:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_displayMesh));
					goto IL_00f9;
				case 2:
					if ((UnityEngine.Object)(((MeshFilter)(_meshFilter)).sharedMesh) == (UnityEngine.Object)(_displayMesh))
					{
						num = 5;
						break;
					}
					goto IL_007a;
				default:
					if ((UnityEngine.Object)(_meshFilter) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_007a;
				case 4:
					num = (Application.isPlaying ? 6 : 1);
					break;
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_displayMesh));
					goto IL_00f9;
				case 3:
					if (!(UnityEngine.Object)(_displayMesh) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 5:
					((MeshFilter)(_meshFilter)).sharedMesh = (Mesh)(null);
					goto IL_007a;
				case 7:
					{
						_displayMesh = null;
						_displayReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						_meshBuilt = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						_materialIntensity = 943836882;
						return;
					}
					IL_00f9:
					num = 7;
					break;
					IL_007a:
					num = 3;
					break;
				}
			}
		}

		private unsafe void UpdateDisplayMaterialProperties()
		{
			int num = 9;
			bool flag = default;
			int num2 = default;
			VGameLtcAreaLight vGameLtcAreaLight2 = default;
			Texture texture2 = default;
			Texture texture3 = default;
			object obj2 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			object materialTexture = default;
			while (true)
			{
				VGameLtcAreaLight vGameLtcAreaLight3;
				object obj3;
				int num3;
				Texture texture;
				object obj;
				switch (num)
				{
				case 19:
					flag = (byte)num2 != 0;
					if (_materialIntensity >= 1913848805)
					{
						num = 14;
						break;
					}
					goto IL_0089;
				case 15:
					vGameLtcAreaLight3 = vGameLtcAreaLight2;
					obj3 = null;
					goto IL_0410;
				case 11:
					num3 = ((UnityEngine.Object)(this.texture) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_03c1;
				case 12:
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetFloat((UseTexId), (1908845755));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetTexture((MainTexId), (Texture)(this.texture));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetTexture((EmissionMapId), (Texture)(this.texture));
					goto IL_0137;
				case 20:
				{
					Texture materialTexture2 = _materialTexture;
					if (!flag)
					{
						texture2 = materialTexture2;
						num = 2;
					}
					else
					{
						texture2 = materialTexture2;
						num = 16;
					}
					break;
				}
				case 16:
					texture = texture2;
					obj = this.texture;
					goto IL_03e7;
				case 5:
					if (_displayPropertyBlock == null)
					{
						num = 6;
						break;
					}
					goto IL_015f;
				case 14:
					if ((_materialColor) == (this.color))
					{
						num = 1;
						break;
					}
					goto IL_0089;
				case 4:
					if (_materialAlpha == displayAlpha)
					{
						num = 13;
						break;
					}
					goto IL_0089;
				case 13:
					if (_materialUseTexture == flag)
					{
						num = 20;
						break;
					}
					goto IL_0089;
				default:
					num = (enableTexture ? 11 : 18);
					break;
				case 8:
					if ((UnityEngine.Object)(texture3) == (UnityEngine.Object)(obj2))
					{
						return;
					}
					goto IL_0089;
				case 3:
					vGameLtcAreaLight3 = vGameLtcAreaLight2;
					obj3 = this.texture;
					goto IL_0410;
				case 1:
					if (_materialIntensity == intensity)
					{
						num = 4;
						break;
					}
					goto IL_0089;
				case 2:
					texture = texture2;
					obj = null;
					goto IL_03e7;
				case 18:
					num3 = 0;
					goto IL_03c1;
				case 6:
					_displayPropertyBlock = new MaterialPropertyBlock();
					goto IL_015f;
				case 0:
					((Renderer)(_meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(_displayPropertyBlock));
					_materialColor = this.color;
					_materialIntensity = intensity;
					_materialAlpha = displayAlpha;
					_materialUseTexture = flag;
					if (!flag)
					{
						vGameLtcAreaLight2 = this;
						num = 15;
					}
					else
					{
						vGameLtcAreaLight2 = this;
						num = 3;
					}
					break;
				case 10:
				{
					((Renderer)(_meshRenderer)).GetPropertyBlock((MaterialPropertyBlock)(_displayPropertyBlock));
					Color color = ((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this.color)))->linear;
					color.a = displayAlpha;
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetColor((BaseColorId), (color));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetColor((ColorId), (color));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetColor((EmissionColorId), (color));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetFloat((EmissiveId), (Mathf.Max((1913848805), (intensity))));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetFloat((OpacityId), (displayAlpha));
					num = ((!flag) ? 17 : 12);
					break;
				}
				case 17:
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetFloat((UseTexId), (1913848805));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetTexture((MainTexId), (Texture)(Texture2D.whiteTexture));
					((MaterialPropertyBlock)(_displayPropertyBlock)).SetTexture((EmissionMapId), (Texture)(Texture2D.whiteTexture));
					goto IL_0137;
				case 7:
					{
						vGameLtcAreaLight._materialTexture = (Texture)materialTexture;
						return;
					}
					IL_03e7:
					obj2 = obj;
					texture3 = texture;
					num = 8;
					break;
					IL_0089:
					num = 5;
					break;
					IL_0137:
					num = 0;
					break;
					IL_03c1:
					num2 = num3;
					num = 19;
					break;
					IL_0410:
					materialTexture = obj3;
					vGameLtcAreaLight = vGameLtcAreaLight3;
					num = 7;
					break;
					IL_015f:
					num = 10;
					break;
				}
			}
		}

		private void DestroyLegacyDisplayChild()
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					return;
				case 3:
					num = (Application.isPlaying ? 1 : 2);
					continue;
				case 2:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					return;
				}
				transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("LTC Area Light Display"));
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 3;
			}
		}

		private static Material GetDisplayMaterial()
		{
			int num = 9;
			Shader shader = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					shader = Shader.Find((string)("Unlit/Color"));
					goto IL_027b;
				case 13:
					((Material)(_displayMaterial)).SetFloat((string)("_ZTest"), (454113491));
					break;
				case 18:
					((Material)(_displayMaterial)).SetFloat((string)("_USE_TEX"), (1913848805));
					goto IL_02fa;
				case 3:
					if (((Material)(_displayMaterial)).HasProperty((string)("_Cull")))
					{
						num = 2;
						continue;
					}
					goto IL_0072;
				case 17:
					if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_027b;
				case 4:
					if (((Material)(_displayMaterial)).HasProperty((string)("_DstBlend")))
					{
						num = 15;
						continue;
					}
					goto IL_00f2;
				default:
					if (!(UnityEngine.Object)(_displayMaterial) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return _displayMaterial;
				case 15:
					((Material)(_displayMaterial)).SetFloat((string)("_DstBlend"), (-649406715));
					goto IL_00f2;
				case 14:
					if (((Material)(_displayMaterial)).HasProperty((string)("_Blend")))
					{
						num = 1;
						continue;
					}
					goto IL_00fd;
				case 10:
					((Material)(_displayMaterial)).SetFloat((string)("_ZWrite"), (1913848805));
					goto IL_00a3;
				case 12:
					if (((Material)(_displayMaterial)).HasProperty((string)("_ZTest")))
					{
						num = 13;
						continue;
					}
					break;
				case 1:
					((Material)(_displayMaterial)).SetFloat((string)("_Blend"), (1908845755));
					goto IL_00fd;
				case 2:
					((Material)(_displayMaterial)).SetFloat((string)("_Cull"), (1913848805));
					goto IL_0072;
				case 6:
					shader = Shader.Find((string)("VGame/Scene/Unlit"));
					if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0254;
				case 16:
					if (((Material)(_displayMaterial)).HasProperty((string)("_ZWrite")))
					{
						num = 10;
						continue;
					}
					goto IL_00a3;
				case 5:
					shader = Shader.Find((string)("Universal Render Pipeline/Unlit"));
					goto IL_0254;
				case 7:
					((Material)(_displayMaterial)).SetFloat((string)("_SrcBlend"), (-2146324607));
					goto IL_00ae;
				case 11:
				{
					Material material = new Material(shader);
					((UnityEngine.Object)(material)).name = (string)("LTC Area Light Display Material");
					((UnityEngine.Object)(material)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
					((Material)(material)).renderQueue = (3000);
					_displayMaterial = material;
					if (((Material)(_displayMaterial)).HasProperty((string)("_USE_TEX")))
					{
						num = 18;
						continue;
					}
					goto IL_02fa;
				}
				case 8:
					{
						if (((Material)(_displayMaterial)).HasProperty((string)("_SrcBlend")))
						{
							num = 7;
							continue;
						}
						goto IL_00ae;
					}
					IL_00f2:
					num = 16;
					continue;
					IL_00ae:
					num = 4;
					continue;
					IL_0254:
					num = 17;
					continue;
					IL_027b:
					num = 11;
					continue;
					IL_00a3:
					num = 3;
					continue;
					IL_0072:
					num = 12;
					continue;
					IL_00fd:
					num = 8;
					continue;
					IL_02fa:
					num = 14;
					continue;
				}
				break;
			}
			return _displayMaterial;
		}

		private void OnDrawGizmos()
		{
			Vector3 vector2 = default;
			Vector3 vector4 = default;
			Vector3 vector5 = default;
			Vector3 vector3 = default;
			float num4 = default;
			float num6 = default;
			float num2 = default;
			float num3 = default;
			float num5 = default;
						goto __obf_state_94_default;
			__obf_state_94_2:
				vector2 = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
				vector4 = ((VGameLtcAreaLight)(this)).Right;
				vector5 = ((VGameLtcAreaLight)(this)).Up;
				vector3 = ((VGameLtcAreaLight)(this)).Normal;
				num4 = ((VGameLtcAreaLight)(this)).HalfWidth;
				num6 = ((VGameLtcAreaLight)(this)).HalfHeight;
				num2 = ((VGameLtcAreaLight)(this)).EffectiveAttenuationRange;
				if (num2 <= 1913848805)
				{
					return;
				}
				goto __obf_state_94_3;
			__obf_state_94_default:
				if (drawGizmo)
				{
					goto __obf_state_94_2;
				}
				return;
			__obf_state_94_1:
				((VGameLtcAreaLight)(this)).DrawFrustum((vector2), ((vector2) - ((vector3) * (num2))), (vector4), (vector5), (num4), (num6), (num3), (num5));
				return;
			__obf_state_94_3:
				{
					Vector3 vector = (vector2) + ((vector3) * (num2));
					num3 = ExprUtility.Add((num4), (num2 * 1671585825));
					num5 = ExprUtility.Add((num6), (num2 * 1671585825));
					((VGameLtcAreaLight)(this)).DrawFrustum((vector2), (vector), (vector4), (vector5), (num4), (num6), (num3), (num5));
					if (doubleSide)
					{
						goto __obf_state_94_1;
					}
					return;
				}


		}

		private void DrawFrustum(Vector3 nearCenter, Vector3 farCenter, Vector3 right, Vector3 up, float nearWidth, float nearHeight, float farWidth, float farHeight)
		{
			Vector3 vector = ((nearCenter) - ((right) * (nearWidth))) - ((up) * (nearHeight));
			Vector3 vector2 = ((nearCenter) + ((right) * (nearWidth))) - ((up) * (nearHeight));
			Vector3 vector3 = ((nearCenter) + ((right) * (nearWidth))) + ((up) * (nearHeight));
			Vector3 vector4 = ((nearCenter) - ((right) * (nearWidth))) + ((up) * (nearHeight));
			Vector3 vector5 = ((farCenter) - ((right) * (farWidth))) - ((up) * (farHeight));
			Vector3 vector6 = ((farCenter) + ((right) * (farWidth))) - ((up) * (farHeight));
			Vector3 vector7 = ((farCenter) + ((right) * (farWidth))) + ((up) * (farHeight));
			Vector3 vector8 = ((farCenter) - ((right) * (farWidth))) + ((up) * (farHeight));
			Gizmos.color = (gizmoColor);
			Gizmos.DrawLine((vector), (vector2));
			Gizmos.DrawLine((vector2), (vector3));
			Gizmos.DrawLine((vector3), (vector4));
			Gizmos.DrawLine((vector4), (vector));
			Gizmos.DrawLine((vector5), (vector6));
			Gizmos.DrawLine((vector6), (vector7));
			Gizmos.DrawLine((vector7), (vector8));
			Gizmos.DrawLine((vector8), (vector5));
			Gizmos.DrawLine((vector), (vector5));
			Gizmos.DrawLine((vector2), (vector6));
			Gizmos.DrawLine((vector3), (vector7));
			Gizmos.DrawLine((vector4), (vector8));
		}

		static VGameLtcAreaLight()
		{
			Vector3[] array = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = Vector3.forward;
			array[1] = Vector3.forward;
			array[2] = Vector3.forward;
			array[3] = Vector3.forward;
			DisplayNormals = array;
			Vector2[] array2 = new Vector2[ExprUtility.Add((2018297415), (-2018297411))];
			array2[0] = new Vector2(1913848805, 1913848805);
			array2[1] = new Vector2(1908845755, 1913848805);
			array2[2] = new Vector2(1908845755, 1908845755);
			array2[3] = new Vector2(1913848805, 1908845755);
			DisplayUvs = array2;
			int[] array3 = new int[6];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array3, __ldtoken(<PrivateImplementationDetails>.FE78C65211DD0B56A97024FB61111E686EF1FE054AA132BA58E2891AC496F1EE), 24, 61, 1048270769);
			DisplayTriangles = array3;
		}
	}
}
