namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Graphic))]
	public class UIMaskSynchronization : MonoBehaviour, IMaterialModifier
	{
		[SerializeField]
		private Material sourceMaterial;

		private const string NewUIShaderName = "VGame/Effect/NewUI";

		private const string MaskKeyword = "_MASK_ON";

		private const string ProgramMaskKeyword = "_PROGRAMMASK_ON";

		private const string FlowLightKeyword = "_FLOWLIGHT_ON";

		private const string DissolveKeyword = "_DISSOLVE_ON";

		private const string DissolveDiscKeyword = "_DISSOLVEDISC_ON";

		private const string MaskTexPropertyName = "_MaskTex";

		private const string FlowLightTexPropertyName = "_FlowLightTex";

		private const string DissolveTexPropertyName = "_DissolveTex";

		private static readonly int MaskGroupId = Shader.PropertyToID((string)("_MaskGroup"));

		private static readonly int ProgramMaskId = Shader.PropertyToID((string)("_ProgramMask"));

		private static readonly int ProgramMaskTransformId = Shader.PropertyToID((string)("_ProgramMaskTransform"));

		private static readonly int MaskTexId = Shader.PropertyToID((string)("_MaskTex"));

		private static readonly int MaskTexSTId = Shader.PropertyToID((string)("_MaskTex_ST"));

		private static readonly int MaskTexTransformId = Shader.PropertyToID((string)("_MaskTexTransform"));

		private static readonly int UseMaskTexRGBChannelId = Shader.PropertyToID((string)("_UseMaskTexRGBChannel"));

		private static readonly int MaskTexRGBChannelId = Shader.PropertyToID((string)("_MaskTexRGBChannel"));

		private static readonly int ReverseMaskId = Shader.PropertyToID((string)("_ReverseMask"));

		private static readonly int MaskScopeId = Shader.PropertyToID((string)("_MaskScope"));

		private static readonly int SoftMaskId = Shader.PropertyToID((string)("_SoftMask"));

		private static readonly int HardMaskId = Shader.PropertyToID((string)("_HardMask"));

		private static readonly int GradationPowId = Shader.PropertyToID((string)("_GradationPow"));

		private static readonly int FlowLightId = Shader.PropertyToID((string)("_FlowLight"));

		private static readonly int FlowLightTexId = Shader.PropertyToID((string)("_FlowLightTex"));

		private static readonly int FlowLightTexSTId = Shader.PropertyToID((string)("_FlowLightTex_ST"));

		private static readonly int FlowLightTransformId = Shader.PropertyToID((string)("_FlowLightTransform"));

		private static readonly int DissolveGroupId = Shader.PropertyToID((string)("_DissolveGroup"));

		private static readonly int CalculationDiscId = Shader.PropertyToID((string)("_CalculationDisc"));

		private static readonly int DissolveTexId = Shader.PropertyToID((string)("_DissolveTex"));

		private static readonly int DissolveTexSTId = Shader.PropertyToID((string)("_DissolveTex_ST"));

		private static readonly int DissolveTexTransformId = Shader.PropertyToID((string)("_DissolveTexTransform"));

		private static readonly int DissolveValueId = Shader.PropertyToID((string)("_DissolveValue"));

		private static readonly int DissolveRangeSizeId = Shader.PropertyToID((string)("_DissolveRangeSize"));

		private Graphic targetGraphic;

		private Material cachedSourceMaterial;

		private bool cachedMaskKeywordEnabled;

		private bool cachedProgramMaskKeywordEnabled;

		private bool cachedFlowLightKeywordEnabled;

		private bool cachedDissolveKeywordEnabled;

		private bool cachedDissolveDiscKeywordEnabled;

		private float cachedMaskGroup;

		private float cachedProgramMask;

		private Vector4 cachedProgramMaskTransform;

		private Texture cachedMaskTex;

		private Vector4 cachedMaskTexST;

		private Vector4 cachedMaskTexTransform;

		private float cachedUseMaskTexRGBChannel;

		private float cachedMaskTexRGBChannel;

		private float cachedReverseMask;

		private float cachedMaskScope;

		private float cachedSoftMask;

		private float cachedHardMask;

		private float cachedGradationPow;

		private float cachedFlowLight;

		private Texture cachedFlowLightTex;

		private Vector4 cachedFlowLightTexST;

		private Vector4 cachedFlowLightTransform;

		private float cachedDissolveGroup;

		private float cachedCalculationDisc;

		private Texture cachedDissolveTex;

		private Vector4 cachedDissolveTexST;

		private Vector4 cachedDissolveTexTransform;

		private float cachedDissolveValue;

		private float cachedDissolveRangeSize;

		private bool sourceStateDirty = (byte)(1) != 0;

		private void Awake()
		{
			((UIMaskSynchronization)(this)).CacheGraphic();
		}

		private void OnEnable()
		{
			((UIMaskSynchronization)(this)).CacheGraphic();
			((UIMaskSynchronization)(this)).InvalidateSourceCache();
			((UIMaskSynchronization)(this)).MarkMaterialDirty();
			((UIMaskSynchronization)(this)).SyncTrackedProperties();
		}

		private void OnDisable()
		{
			((UIMaskSynchronization)(this)).MarkMaterialDirty();
		}

		private void OnValidate()
		{
			((UIMaskSynchronization)(this)).CacheGraphic();
			((UIMaskSynchronization)(this)).InvalidateSourceCache();
			((UIMaskSynchronization)(this)).MarkMaterialDirty();
			((UIMaskSynchronization)(this)).SyncTrackedProperties();
		}

		private void OnDidApplyAnimationProperties()
		{
			((UIMaskSynchronization)(this)).InvalidateSourceCache();
			((UIMaskSynchronization)(this)).MarkMaterialDirty();
			((UIMaskSynchronization)(this)).SyncTrackedProperties();
		}

		private void LateUpdate()
		{
			((UIMaskSynchronization)(this)).SyncTrackedProperties();
		}

		public Material GetModifiedMaterial(Material baseMaterial)
		{
						goto __obf_state_376_default;
			__obf_state_376_1:
				if (!((UIMaskSynchronization)(this)).UpdateSourceCache())
				{
					return baseMaterial;
				}
				goto __obf_state_376_0;
			__obf_state_376_3:
				if ((UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(null))
				{
					goto IL_002f;
				}
				goto __obf_state_376_1;
			__obf_state_376_default:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_376_3;
				}
				goto IL_002f;
			__obf_state_376_0:
				{
					((UIMaskSynchronization)(this)).SyncMaterialProperties((Material)(baseMaterial));
					return baseMaterial;
				}
			IL_002f:
				return baseMaterial;


		}

		private void SyncTrackedProperties()
		{
			int num = 6;
			Material material = default;
			Material material2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UIMaskSynchronization)(this)).CacheGraphic();
					goto IL_0142;
				case 3:
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(material2))
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					if ((UnityEngine.Object)(targetGraphic) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0142;
				case 8:
					flag = (byte)ExprUtility.Or((flag ? 1 : 0), (((UIMaskSynchronization)(this)).SyncMaterialProperties((Material)(material)) ? 1 : 0)) != 0;
					break;
				case 1:
					((Graphic)(targetGraphic)).SetMaterialDirty();
					return;
				case 2:
					flag = (byte)(0) != 0;
					material2 = ((Graphic)(targetGraphic)).material;
					flag |= ((UIMaskSynchronization)(this)).SyncMaterialProperties((Material)(material2));
					material = ((Graphic)(targetGraphic)).materialForRendering;
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					continue;
				case 0:
					if (!((UIMaskSynchronization)(this)).UpdateSourceCache())
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					{
						if (!(UnityEngine.Object)(targetGraphic) == (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0142:
					num = 4;
					continue;
				}
				if (flag)
				{
					num = 1;
					continue;
				}
				break;
			}
		}

		private void CacheGraphic()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(targetGraphic) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					targetGraphic = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
					return;
				}
				num = 0;
			}
		}

		private void MarkMaterialDirty()
		{
						goto __obf_state_377_default;
			__obf_state_377_3:
				((Graphic)(targetGraphic)).SetMaterialDirty();
				return;
			__obf_state_377_default:
				if ((UnityEngine.Object)(targetGraphic) == (UnityEngine.Object)(null))
				{
					goto __obf_state_377_1;
				}
				goto IL_0068;
			__obf_state_377_1:
				targetGraphic = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
				goto IL_0068;
			__obf_state_377_2:
				{
					if ((UnityEngine.Object)(targetGraphic) != (UnityEngine.Object)(null))
					{
						goto __obf_state_377_3;
					}
					return;
				}
			IL_0068:
				goto __obf_state_377_2;


		}

		private void InvalidateSourceCache()
		{
			sourceStateDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			cachedSourceMaterial = null;
		}

		private unsafe bool UpdateSourceCache()
		{
			int num = 0;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num4 = 1;
					goto IL_00a7;
				default:
					num = ((!(UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((!sourceStateDirty) ? 2 : 3);
					break;
				case 2:
					num4 = ((UnityEngine.Object)(cachedSourceMaterial) != (UnityEngine.Object)(sourceMaterial) ? 1 : 0);
					goto IL_00a7;
				case 5:
					{
						int num2 = num3;
						cachedSourceMaterial = sourceMaterial;
						sourceStateDirty = (byte)(0) != 0;
						return (byte)((uint)ExprUtility.Or((ExprUtility.Or(((int)((uint)ExprUtility.Or(((int)((uint)ExprUtility.Or(((int)((uint)num2 | (((UIMaskSynchronization)(this)).UpdateKeywordCache(ref cachedMaskKeywordEnabled, (string)("_MASK_ON")) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateKeywordCache(ref cachedProgramMaskKeywordEnabled, (string)("_PROGRAMMASK_ON")) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateKeywordCache(ref cachedFlowLightKeywordEnabled, (string)("_FLOWLIGHT_ON")) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateKeywordCache(ref cachedDissolveKeywordEnabled, (string)("_DISSOLVE_ON")) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateKeywordCache(ref cachedDissolveDiscKeywordEnabled, (string)("_DISSOLVEDISC_ON")) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedMaskGroup, (MaskGroupId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedProgramMask, (ProgramMaskId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateVectorCache(ref cachedProgramMaskTransform, (ProgramMaskTransformId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateTextureCache(ref cachedMaskTex, (MaskTexId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateTextureSTCache(ref cachedMaskTexST, (string)("_MaskTex")) ? 1u : 0u)) | (((UIMaskSynchronization)(this)).UpdateVectorCache(ref cachedMaskTexTransform, (MaskTexTransformId)) ? 1 : 0)), (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedUseMaskTexRGBChannel, (UseMaskTexRGBChannelId)) ? 1 : 0)) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedMaskTexRGBChannel, (MaskTexRGBChannelId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedReverseMask, (ReverseMaskId)) ? 1u : 0u)) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedMaskScope, (MaskScopeId)) ? 1 : 0)), (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedSoftMask, (SoftMaskId)) ? 1 : 0)) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedHardMask, (HardMaskId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedGradationPow, (GradationPowId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedFlowLight, (FlowLightId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateTextureCache(ref cachedFlowLightTex, (FlowLightTexId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateTextureSTCache(ref cachedFlowLightTexST, (string)("_FlowLightTex")) ? 1u : 0u)) | (((UIMaskSynchronization)(this)).UpdateVectorCache(ref cachedFlowLightTransform, (FlowLightTransformId)) ? 1 : 0)), (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedDissolveGroup, (DissolveGroupId)) ? 1 : 0))), (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedCalculationDisc, (CalculationDiscId)) ? 1 : 0)) | (((UIMaskSynchronization)(this)).UpdateTextureCache(ref cachedDissolveTex, (DissolveTexId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateTextureSTCache(ref cachedDissolveTexST, (string)("_DissolveTex")) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateVectorCache(ref cachedDissolveTexTransform, (DissolveTexTransformId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedDissolveValue, (DissolveValueId)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).UpdateFloatCache(ref cachedDissolveRangeSize, (DissolveRangeSizeId)) ? 1u : 0u)) != 0;
					}
					IL_00a7:
					num3 = num4;
					num = 5;
					break;
				}
			}
		}

		private bool SyncMaterialProperties(Material targetMaterial)
		{
			int num = 3;
			Shader shader = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (((UnityEngine.Object)(shader)).name != "VGame/Effect/NewUI")
					{
						goto IL_006f;
					}
					num = 2;
					break;
				case 0:
					shader = ((Material)(targetMaterial)).shader;
					if (!(UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_006f;
				case 4:
					return (byte)(0) != 0;
				default:
					num = ((!(UnityEngine.Object)(targetMaterial) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 2:
					{
						return (byte)((uint)ExprUtility.Or((ExprUtility.Or((ExprUtility.Or((ExprUtility.Or((ExprUtility.Or((ExprUtility.Or(((int)((uint)ExprUtility.Or(((int)((uint)ExprUtility.Or(((int)((uint)ExprUtility.Multiply((-1691519837), (0)) | (((UIMaskSynchronization)(this)).SyncKeywordFromCache((Material)(targetMaterial), (string)("_MASK_ON"), ((cachedMaskKeywordEnabled ? ((byte)1) : ((byte)0))) != 0) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncKeywordFromCache((Material)(targetMaterial), (string)("_PROGRAMMASK_ON"), ((cachedProgramMaskKeywordEnabled ? ((byte)1) : ((byte)0))) != 0) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncKeywordFromCache((Material)(targetMaterial), (string)("_FLOWLIGHT_ON"), ((cachedFlowLightKeywordEnabled ? ((byte)1) : ((byte)0))) != 0) ? 1u : 0u)) | (((UIMaskSynchronization)(this)).SyncKeywordFromCache((Material)(targetMaterial), (string)("_DISSOLVE_ON"), ((cachedDissolveKeywordEnabled ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0)), (((UIMaskSynchronization)(this)).SyncKeywordFromCache((Material)(targetMaterial), (string)("_DISSOLVEDISC_ON"), ((cachedDissolveDiscKeywordEnabled ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0)) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (MaskGroupId), (cachedMaskGroup)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (ProgramMaskId), (cachedProgramMask)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncVectorPropertyFromCache((Material)(targetMaterial), (ProgramMaskTransformId), (cachedProgramMaskTransform)) ? 1u : 0u)) | (((UIMaskSynchronization)(this)).SyncTextureWithScaleOffsetFromCache((Material)(targetMaterial), (MaskTexId), (string)("_MaskTex"), (MaskTexSTId), (Texture)(cachedMaskTex), (cachedMaskTexST)) ? 1 : 0)), (((UIMaskSynchronization)(this)).SyncVectorPropertyFromCache((Material)(targetMaterial), (MaskTexTransformId), (cachedMaskTexTransform)) ? 1 : 0)) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (UseMaskTexRGBChannelId), (cachedUseMaskTexRGBChannel)) ? 1u : 0u)) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (MaskTexRGBChannelId), (cachedMaskTexRGBChannel)) ? 1 : 0)), (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (ReverseMaskId), (cachedReverseMask)) ? 1 : 0))), (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (MaskScopeId), (cachedMaskScope)) ? 1 : 0))), (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (SoftMaskId), (cachedSoftMask)) ? 1 : 0))), (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (HardMaskId), (cachedHardMask)) ? 1 : 0))), (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (GradationPowId), (cachedGradationPow)) ? 1 : 0))), (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (FlowLightId), (cachedFlowLight)) ? 1 : 0)) | (((UIMaskSynchronization)(this)).SyncTextureWithScaleOffsetFromCache((Material)(targetMaterial), (FlowLightTexId), (string)("_FlowLightTex"), (FlowLightTexSTId), (Texture)(cachedFlowLightTex), (cachedFlowLightTexST)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncVectorPropertyFromCache((Material)(targetMaterial), (FlowLightTransformId), (cachedFlowLightTransform)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (DissolveGroupId), (cachedDissolveGroup)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (CalculationDiscId), (cachedCalculationDisc)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncTextureWithScaleOffsetFromCache((Material)(targetMaterial), (DissolveTexId), (string)("_DissolveTex"), (DissolveTexSTId), (Texture)(cachedDissolveTex), (cachedDissolveTexST)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncVectorPropertyFromCache((Material)(targetMaterial), (DissolveTexTransformId), (cachedDissolveTexTransform)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (DissolveValueId), (cachedDissolveValue)) ? 1u : 0u) | (((UIMaskSynchronization)(this)).SyncFloatPropertyFromCache((Material)(targetMaterial), (DissolveRangeSizeId), (cachedDissolveRangeSize)) ? 1u : 0u)) != 0;
					}
					IL_006f:
					num = 5;
					break;
				}
			}
		}

		private bool UpdateKeywordCache(ref bool cachedValue, string keyword)
		{
			int num = 0;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					flag = ((Material)(sourceMaterial)).IsKeywordEnabled((string)(keyword));
					num = ((cachedValue == flag) ? 1 : 2);
					break;
				case 2:
					cachedValue = flag;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private bool UpdateFloatCache(ref float cachedValue, int propertyId)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((Material)(sourceMaterial)).GetFloat((propertyId));
					num = ((!Mathf.Approximately((cachedValue), (num2))) ? 2 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					num = (((Material)(sourceMaterial)).HasProperty((propertyId)) ? 3 : 1);
					break;
				case 2:
					cachedValue = num2;
					return (byte)(1) != 0;
				}
			}
		}

		private bool UpdateVectorCache(ref Vector4 cachedValue, int propertyId)
		{
			int num = 0;
			Vector4 vector = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (((Material)(sourceMaterial)).HasProperty((propertyId)) ? 3 : 4);
					break;
				case 3:
					vector = ((Material)(sourceMaterial)).GetVector((propertyId));
					num = ((cachedValue) == (vector) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					cachedValue = vector;
					return (byte)(1) != 0;
				}
			}
		}

		private bool UpdateTextureCache(ref Texture cachedValue, int propertyId)
		{
			int num = 3;
			Texture texture = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((Material)(sourceMaterial)).HasProperty((propertyId))) ? 1 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					texture = ((Material)(sourceMaterial)).GetTexture((propertyId));
					num = ((UnityEngine.Object)(cachedValue) == (UnityEngine.Object)(texture) ? 4 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					cachedValue = texture;
					return (byte)(1) != 0;
				}
			}
		}

		private bool UpdateTextureSTCache(ref Vector4 cachedValue, string texturePropertyName)
		{
			int num = 1;
			Vector4 vector = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					cachedValue = vector;
					return (byte)(1) != 0;
				}
				Vector2 vector2 = ((Material)(sourceMaterial)).GetTextureScale((string)(texturePropertyName));
				Vector2 vector3 = ((Material)(sourceMaterial)).GetTextureOffset((string)(texturePropertyName));
				vector = new Vector4(vector2.x, vector2.y, vector3.x, vector3.y);
				num = ((cachedValue) == (vector) ? 0 : 2);
			}
		}

		private bool SyncKeywordFromCache(Material targetMaterial, string keyword, bool enabled)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					((Material)(targetMaterial)).EnableKeyword((string)(keyword));
					goto IL_006d;
				case 2:
					((Material)(targetMaterial)).DisableKeyword((string)(keyword));
					goto IL_006d;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_006d:
					num = 3;
					continue;
				}
				if (((Material)(targetMaterial)).IsKeywordEnabled((string)(keyword)) != enabled)
				{
					num = (enabled ? 1 : 2);
				}
				else
				{
					num = 4;
				}
			}
		}

		private bool SyncFloatPropertyFromCache(Material targetMaterial, int propertyId, float cachedValue)
		{
						goto __obf_state_378_default;
			__obf_state_378_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_378_default:
				if (((Material)(targetMaterial)).HasProperty((propertyId)))
				{
					goto __obf_state_378_2;
				}
				goto IL_0053;
			__obf_state_378_2:
				if (!Mathf.Approximately((((Material)(targetMaterial)).GetFloat((propertyId))), (cachedValue)))
				{
					goto __obf_state_378_0;
				}
				goto IL_0053;
			__obf_state_378_0:
				{
					((Material)(targetMaterial)).SetFloat((propertyId), (cachedValue));
					return (byte)(1) != 0;
				}
			IL_0053:
				goto __obf_state_378_1;


		}

		private bool SyncVectorPropertyFromCache(Material targetMaterial, int propertyId, Vector4 cachedValue)
		{
						goto __obf_state_379_default;
			__obf_state_379_2:
				if ((((Material)(targetMaterial)).GetVector((propertyId))) == (cachedValue))
				{
					goto IL_0026;
				}
				goto __obf_state_379_0;
			__obf_state_379_1:
				return (byte)(0) != 0;
			__obf_state_379_default:
				if (((Material)(targetMaterial)).HasProperty((propertyId)))
				{
					goto __obf_state_379_2;
				}
				goto IL_0026;
			__obf_state_379_0:
				{
					((Material)(targetMaterial)).SetVector((propertyId), (cachedValue));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0026:
				goto __obf_state_379_1;


		}

		private bool SyncTextureWithScaleOffsetFromCache(Material targetMaterial, int texturePropertyId, string texturePropertyName, int stPropertyId, Texture cachedTexture, Vector4 cachedST)
		{
			int num = 10;
			bool result = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((Material)(targetMaterial)).HasProperty((texturePropertyId))) ? 7 : 3);
					continue;
				case 5:
					((Material)(targetMaterial)).SetTexture((texturePropertyId), (Texture)(cachedTexture));
					result = (byte)(1) != 0;
					goto IL_016d;
				case 9:
					if ((((Material)(targetMaterial)).GetVector((stPropertyId))) != (cachedST))
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					return (byte)(0) != 0;
				case 3:
					result = (byte)(0) != 0;
					if ((UnityEngine.Object)(((Material)(targetMaterial)).GetTexture((texturePropertyId))) != (UnityEngine.Object)(cachedTexture))
					{
						num = 5;
						continue;
					}
					goto IL_016d;
				case 2:
					if (((Material)(targetMaterial)).HasProperty((stPropertyId)))
					{
						num = 9;
						continue;
					}
					break;
				case 0:
					if ((((Material)(targetMaterial)).GetTextureOffset((string)(texturePropertyName))) != (vector))
					{
						num = 6;
						continue;
					}
					goto IL_004a;
				case 1:
					((Material)(targetMaterial)).SetVector((stPropertyId), (cachedST));
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				case 4:
					((Material)(targetMaterial)).SetTextureScale((string)(texturePropertyName), (vector2));
					result = (byte)(1) != 0;
					goto IL_0183;
				case 8:
					vector2 = new Vector2(cachedST.x, cachedST.y);
					vector = new Vector2(cachedST.z, cachedST.w);
					if ((((Material)(targetMaterial)).GetTextureScale((string)(texturePropertyName))) != (vector2))
					{
						num = 4;
						continue;
					}
					goto IL_0183;
				case 6:
					{
						((Material)(targetMaterial)).SetTextureOffset((string)(texturePropertyName), (vector));
						result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_004a;
					}
					IL_0183:
					num = 0;
					continue;
					IL_004a:
					num = 2;
					continue;
					IL_016d:
					num = 8;
					continue;
				}
				break;
			}
			return result;
		}
	}
}
