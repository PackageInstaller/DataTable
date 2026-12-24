namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TextMaterialAssistant : MonoBehaviour
	{
		public Material material;

		public bool isMask = (byte)(1) != 0;

		public bool isDissolve = (byte)(1) != 0;

		private new bool enabled;

		private TextMeshProUGUI tmpText;

		private Material textMat;

		private readonly List<Material> targetMaterials = new List<Material>(4);

		private readonly Dictionary<int, Material> subMeshMaterialInstances = new Dictionary<int, Material>();

		private readonly List<int> staleSubMeshKeys = new List<int>(8);

		private readonly HashSet<int> liveSubMeshKeys = new HashSet<int>();

		private int subMeshHash;

		private readonly List<TMP_SubMeshUI> subMeshBuffer = new List<TMP_SubMeshUI>(8);

		private bool subMeshDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private bool eventsRegistered;

		private Vector4 subWrapModeOld;

		private float dissolveGroupOld;

		private Texture dissolveTexOld;

		private float dissolveValueOld;

		private float dissolveRangeSizeOld;

		private Vector4 dissolveRangeColOld;

		private float useDissolveTexRGBChannelOld;

		private float dissolveTexRGBChannelOld;

		private Vector4 dissolveTexSTOld;

		private Vector4 dissolveTexTransformOld;

		private Vector4 mainWrapModeOld;

		private float maskGroupOld;

		private Texture maskTexOld;

		private float useMaskTexRGBChannelOld;

		private float maskTexRGBChannelOld;

		private Vector4 textMaskTexSTOld;

		private Vector4 maskTexTransformOld;

		private float programMaskOld;

		private Vector4 programMaskTransformOld;

		private float reverseMaskOld;

		private float maskScopeOld;

		private float softMaskOld;

		private float hardMaskOld;

		private float gradationPowOld;

		private float scaleOnCenterOld;

		public const string k_dissolveON = "_DISSOLVE_ON";

		public const string k_dissolveDiscON = "_DISSOLVEDISC_ON";

		public const string f_calculationDisc = "_CalculationDisc";

		public const string f_dissolveGroup = "_DissolveGroup";

		public const string v_subWrapMode = "_SubWrapMode";

		public const string t_dissolveTex = "_DissolveTex";

		public const string f_dissolveValue = "_DissolveValue";

		public const string f_dissolveRangeSize = "_DissolveRangeSize";

		public const string v_dissolveRangeCol = "_DissolveRangeCol";

		public const string f_useDissolveTexRGBChannel = "_UseDissolveTexRGBChannel";

		public const string f_dissolveTexRGBChannel = "_DissolveTexRGBChannel";

		public const string v_dissolveTexST = "_DissolveTex_ST";

		public const string v_dissolveTexTransform = "_DissolveTexTransform";

		public const string k_maskON = "_MASK_ON";

		public const string k_programMaskON = "_PROGRAMMASK_ON";

		public const string f_maskGroup = "_MaskGroup";

		public const string v_mainWrapMode = "_MainWrapMode";

		public const string t_maskTex = "_MaskTex";

		public const string t_textMaskTex = "_TextMaskTex";

		public const string f_useMaskTexRGBChannel = "_UseMaskTexRGBChannel";

		public const string f_maskTexRGBChannel = "_MaskTexRGBChannel";

		public const string v_maskTexST = "_MaskTex_ST";

		public const string v_textMaskTexST = "_TextMaskTex_ST";

		public const string v_maskTexTransform = "_MaskTexTransform";

		public const string f_programMask = "_ProgramMask";

		public const string v_programMaskTransform = "_ProgramMaskTransform";

		public const string f_reverseMask = "_ReverseMask";

		public const string f_maskScope = "_MaskScope";

		public const string f_softMask = "_SoftMask";

		public const string f_hardMask = "_HardMask";

		public const string f_gradationPow = "_GradationPow";

		public const string f_scaleOnCenter = "_ScaleOnCenter";

		private static bool ShouldUseMaterialInstances()
		{
			return Application.isPlaying;
		}

		private void InitializeComponents()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(textMat) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00d7;
				default:
					if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0164;
				case 6:
					if ((UnityEngine.Object)(((TMP_Text)(tmpText)).fontSharedMaterial) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00d7;
				case 8:
					tmpText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0164;
				case 0:
					num = ((!TextMaterialAssistant.ShouldUseMaterialInstances()) ? 10 : 1);
					break;
				case 7:
					((TextMaterialAssistant)(this)).RebuildTargetMaterials();
					if ((UnityEngine.Object)(textMat) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					textMat = UnityEngine.Object.Instantiate((Material)(((TMP_Text)(tmpText)).fontSharedMaterial));
					((TMP_Text)(tmpText)).fontSharedMaterial = (Material)(textMat);
					goto IL_01bc;
				case 2:
					UnityEngine.Debug.LogError(("TMP未指定材质，请赋值「TMP_VerticalMoveWithFade」材质"), (UnityEngine.Object)(this));
					return;
				case 9:
					if ((UnityEngine.Object)(textMat) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01bc;
				case 11:
					UnityEngine.Debug.LogError(("未找到TextMeshProUGUI组件"), (UnityEngine.Object)(this));
					return;
				case 10:
					textMat = ((TMP_Text)(tmpText)).fontSharedMaterial;
					goto IL_01bc;
				case 4:
					{
						subWrapModeOld = ((Material)(textMat)).GetVector((string)("_SubWrapMode"));
						dissolveGroupOld = 1913848805;
						dissolveTexOld = ((Material)(textMat)).GetTexture((string)("_DissolveTex"));
						dissolveValueOld = ((Material)(textMat)).GetFloat((string)("_DissolveValue"));
						dissolveRangeSizeOld = ((Material)(textMat)).GetFloat((string)("_DissolveRangeSize"));
						dissolveRangeColOld = ((Material)(textMat)).GetVector((string)("_DissolveRangeCol"));
						useDissolveTexRGBChannelOld = ((Material)(textMat)).GetFloat((string)("_UseDissolveTexRGBChannel"));
						dissolveTexRGBChannelOld = ((Material)(textMat)).GetFloat((string)("_DissolveTexRGBChannel"));
						dissolveTexSTOld = ((Material)(textMat)).GetVector((string)("_DissolveTex_ST"));
						dissolveTexTransformOld = ((Material)(textMat)).GetVector((string)("_DissolveTexTransform"));
						mainWrapModeOld = ((Material)(textMat)).GetVector((string)("_MainWrapMode"));
						maskGroupOld = 1913848805;
						maskTexOld = ((Material)(textMat)).GetTexture((string)("_TextMaskTex"));
						useMaskTexRGBChannelOld = ((Material)(textMat)).GetFloat((string)("_UseMaskTexRGBChannel"));
						maskTexRGBChannelOld = ((Material)(textMat)).GetFloat((string)("_MaskTexRGBChannel"));
						textMaskTexSTOld = ((Material)(textMat)).GetVector((string)("_TextMaskTex_ST"));
						maskTexTransformOld = ((Material)(textMat)).GetVector((string)("_MaskTexTransform"));
						programMaskOld = ((Material)(textMat)).GetFloat((string)("_ProgramMask"));
						programMaskTransformOld = ((Material)(textMat)).GetVector((string)("_ProgramMaskTransform"));
						reverseMaskOld = ((Material)(textMat)).GetFloat((string)("_ReverseMask"));
						maskScopeOld = ((Material)(textMat)).GetFloat((string)("_MaskScope"));
						softMaskOld = ((Material)(textMat)).GetFloat((string)("_SoftMask"));
						hardMaskOld = ((Material)(textMat)).GetFloat((string)("_HardMask"));
						gradationPowOld = ((Material)(textMat)).GetFloat((string)("_GradationPow"));
						scaleOnCenterOld = ((Material)(textMat)).GetFloat((string)("_ScaleOnCenter"));
						((TextMaterialAssistant)(this)).SyncDissolveKeywords();
						return;
					}
					IL_01bc:
					num = 7;
					break;
					IL_00d7:
					num = 9;
					break;
					IL_0164:
					num = 5;
					break;
				}
			}
		}

		private void OnEnable()
		{
			enabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((TextMaterialAssistant)(this)).InitializeComponents();
			((TextMaterialAssistant)(this)).RegisterEvents();
		}

		private void OnDisable()
		{
			enabled = (byte)(0) != 0;
			((TextMaterialAssistant)(this)).UnregisterEvents();
		}

		private void OnDestroy()
		{
			enabled = (byte)(0) != 0;
			((TextMaterialAssistant)(this)).UnregisterEvents();
			((TextMaterialAssistant)(this)).ReleaseAllMaterialInstances();
		}

		private void Update()
		{
						goto __obf_state_305_default;
			__obf_state_305_2:
				if (!(UnityEngine.Object)(textMat) == (UnityEngine.Object)(null))
				{
					goto __obf_state_305_0;
				}
				return;
			__obf_state_305_3:
				((TextMaterialAssistant)(this)).RefreshSubMeshMaterialsIfNeeded();
				((TextMaterialAssistant)(this)).SyncCommonAttributes();
				((TextMaterialAssistant)(this)).DissolveAttribute();
				((TextMaterialAssistant)(this)).MaskAttribute();
				((TextMaterialAssistant)(this)).ProgramMaskAttribute();
				return;
			__obf_state_305_0:
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_305_3;
			__obf_state_305_default:
				if (enabled)
				{
					goto __obf_state_305_2;
				}
				return;


		}

		private void OnTransformChildrenChanged()
		{
			subMeshDirty = (byte)(1) != 0;
		}

		private void RegisterEvents()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (eventsRegistered)
					{
						return;
					}
					break;
				case 0:
					((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Add((Action<UnityEngine.Object>)(new Action<UnityEngine.Object>(HandleTextChanged)));
					eventsRegistered = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		private void UnregisterEvents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!eventsRegistered)
					{
						return;
					}
					break;
				case 1:
					((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Remove((Action<UnityEngine.Object>)(new Action<UnityEngine.Object>(HandleTextChanged)));
					eventsRegistered = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		private void HandleTextChanged(UnityEngine.Object changedObject)
		{
						goto __obf_state_306_default;
			__obf_state_306_1:
				if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_306_3;
			__obf_state_306_default:
				if (enabled)
				{
					goto __obf_state_306_1;
				}
				return;
			__obf_state_306_0:
				subMeshDirty = (byte)(1) != 0;
				return;
			__obf_state_306_3:
				if ((UnityEngine.Object)(changedObject) == (UnityEngine.Object)(tmpText))
				{
					goto __obf_state_306_0;
				}
				return;


		}

		private static void SetKeyword(Material m, string keyword, bool state)
		{
			switch ((!state) ? 1 : 0)
			{
			default:
				((Material)(m)).EnableKeyword((string)(keyword));
				break;
			case 1:
				((Material)(m)).DisableKeyword((string)(keyword));
				break;
			}
		}

		private void SetKeywordAll(string keyword, bool state)
		{
			int num2 = default;
			Material material = default;
						goto __obf_state_307_default;
			__obf_state_307_1:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0022;
			__obf_state_307_3:
				material = targetMaterials[num2];
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_307_2;
				}
				goto IL_008e;
			__obf_state_307_2:
				TextMaterialAssistant.SetKeyword((Material)(material), (string)(keyword), ((state ? ((byte)1) : ((byte)0))) != 0);
				goto IL_008e;
			__obf_state_307_default:
				num2 = 0;
				goto IL_0022;
			__obf_state_307_0:
				{
					if (num2 >= targetMaterials.Count)
					{
						return;
					}
					goto __obf_state_307_3;
				}
			IL_0022:
				goto __obf_state_307_0;
			IL_008e:
				goto __obf_state_307_1;


		}

		private void SyncDissolveKeywords()
		{
			int num = 9;
			float num5 = default;
			TextMaterialAssistant textMaterialAssistant3 = default;
			object obj3 = default;
			bool flag = default;
			float num10 = default;
			float num12 = default;
			float num9 = default;
			bool flag2 = default;
			int num14 = default;
			float num4 = default;
			TextMaterialAssistant textMaterialAssistant = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				float num7;
				float num8;
				TextMaterialAssistant textMaterialAssistant2;
				object obj2;
				int num13;
				int num11;
				float num3;
				float num6;
				switch (num)
				{
				case 5:
					num7 = num5;
					num8 = ((Material)(material)).GetFloat((string)("_CalculationDisc"));
					goto IL_01ce;
				case 10:
					textMaterialAssistant2 = textMaterialAssistant3;
					obj2 = obj3;
					num13 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0208;
				case 2:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01dd;
				case 1:
					if (!((Material)(material)).HasProperty((string)("_DissolveGroup")))
					{
						goto IL_006a;
					}
					num = 0;
					break;
				default:
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_006a;
				case 6:
				{
					float num15 = num10;
					num12 = num9;
					flag2 = num15 > 1913848805;
					num = ((!flag2) ? 2 : 8);
					break;
				}
				case 13:
					flag = (byte)num14 != 0;
					if (flag2)
					{
						obj3 = "_DISSOLVE_ON";
						textMaterialAssistant3 = this;
						num = 10;
					}
					else
					{
						obj3 = "_DISSOLVE_ON";
						textMaterialAssistant3 = this;
						num = 4;
					}
					break;
				case 4:
					textMaterialAssistant2 = textMaterialAssistant3;
					obj2 = obj3;
					num13 = 0;
					goto IL_0208;
				case 8:
					num11 = ((num12 > 1913848805) ? 1 : 0);
					goto IL_01dd;
				case 7:
					num3 = num5;
					if (!((Material)(material)).HasProperty((string)("_CalculationDisc")))
					{
						goto IL_01b4;
					}
					num5 = num3;
					num = 5;
					break;
				case 12:
					num7 = num5;
					num8 = 1913848805;
					goto IL_01ce;
				case 0:
					num6 = ((Material)(material)).GetFloat((string)("_DissolveGroup"));
					goto IL_019a;
				case 11:
					num3 = num4;
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num5 = num3;
						num = 7;
						break;
					}
					goto IL_01b4;
				case 3:
					{
						((TextMaterialAssistant)(textMaterialAssistant)).SetKeywordAll((string)(obj), (((byte)num2)) != 0);
						((TextMaterialAssistant)(this)).SetKeywordAll((string)("_DISSOLVEDISC_ON"), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_019a:
					num4 = num6;
					num = 11;
					break;
					IL_01b4:
					num5 = num3;
					num = 12;
					break;
					IL_01ce:
					num9 = num8;
					num10 = num7;
					num = 6;
					break;
					IL_01dd:
					num14 = num11;
					num = 13;
					break;
					IL_0208:
					num2 = num13;
					obj = obj2;
					textMaterialAssistant = textMaterialAssistant2;
					num = 3;
					break;
					IL_006a:
					num6 = 1913848805;
					goto IL_019a;
				}
			}
		}

		private void SyncMaskKeywords()
		{
			int num = 1;
			bool flag2 = default;
			TextMaterialAssistant textMaterialAssistant3 = default;
			object obj3 = default;
			bool flag = default;
			int num5 = default;
			TextMaterialAssistant textMaterialAssistant = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				int num4;
				TextMaterialAssistant textMaterialAssistant2;
				object obj2;
				int num3;
				switch (num)
				{
				case 0:
					num4 = ((programMaskOld > 1913848805) ? 1 : 0);
					goto IL_00b2;
				default:
					flag2 = maskGroupOld > 1913848805;
					num = (flag2 ? 0 : 5);
					break;
				case 6:
					textMaterialAssistant2 = textMaterialAssistant3;
					obj2 = obj3;
					num3 = 0;
					goto IL_00dc;
				case 3:
					flag = (byte)num5 != 0;
					if (flag2)
					{
						obj3 = "_MASK_ON";
						textMaterialAssistant3 = this;
						num = 4;
					}
					else
					{
						obj3 = "_MASK_ON";
						textMaterialAssistant3 = this;
						num = 6;
					}
					break;
				case 5:
					num4 = 0;
					goto IL_00b2;
				case 4:
					textMaterialAssistant2 = textMaterialAssistant3;
					obj2 = obj3;
					num3 = (((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00dc;
				case 2:
					{
						((TextMaterialAssistant)(textMaterialAssistant)).SetKeywordAll((string)(obj), (((byte)num2)) != 0);
						((TextMaterialAssistant)(this)).SetKeywordAll((string)("_PROGRAMMASK_ON"), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00b2:
					num5 = num4;
					num = 3;
					break;
					IL_00dc:
					num2 = num3;
					obj = obj2;
					textMaterialAssistant = textMaterialAssistant2;
					num = 2;
					break;
				}
			}
		}

		private static int CalcSubMeshHash(TMP_SubMeshUI[] subs)
		{
			int num;
			if (subs != null)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0069;
			IL_0069:
			num = 5;
			goto IL_000c;
			IL_000c:
			int num4 = default;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			int num7 = default;
			int num2 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 0:
					num4 = ((UnityEngine.Object)(((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial)).GetInstanceID();
					goto IL_0181;
				case 2:
					num7 = num7 * (31) + num2;
					num7 = num7 * ExprUtility.Add((-883016648), (883016679)) + num4;
					num6 = ExprUtility.Add((num6), (1));
					goto IL_00f4;
				case 10:
					if (num6 < subs.Length)
					{
						num = 9;
						continue;
					}
					return num7;
				case 7:
					num5 = ((UnityEngine.Object)(tMP_SubMeshUI)).GetInstanceID();
					goto IL_01e3;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					num7 = 17;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f4;
				case 9:
					tMP_SubMeshUI = subs[num6];
					num = ((!(UnityEngine.Object)(tMP_SubMeshUI) != (UnityEngine.Object)(null)) ? 6 : 7);
					continue;
				case 4:
					if ((UnityEngine.Object)(((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0181;
				case 6:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e3;
				case 8:
					{
						num2 = num3;
						num4 = 0;
						if ((UnityEngine.Object)(tMP_SubMeshUI) != (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						goto IL_0181;
					}
					IL_0181:
					num = 2;
					continue;
					IL_00f4:
					num = 10;
					continue;
					IL_01e3:
					num3 = num5;
					num = 8;
					continue;
				}
				if (subs.Length != 0)
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0069;
		}

		private static int CalcSubMeshHash(List<TMP_SubMeshUI> subs)
		{
			int num;
			if (subs != null)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_00bc;
			IL_00bc:
			num = 8;
			goto IL_000c;
			IL_000c:
			int num7 = default;
			int num3 = default;
			int num2 = default;
			int num6 = default;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 0:
					num5 = 0;
					goto IL_01c4;
				case 6:
					num7 = num7 * (31) + num3;
					num7 = num7 * (31) + num2;
					num6 += 1;
					goto IL_00d4;
				case 1:
					if (num6 < subs.Count)
					{
						num = 2;
						continue;
					}
					return num7;
				case 5:
					num7 = 17;
					num6 = 0;
					goto IL_00d4;
				case 3:
					if ((UnityEngine.Object)(((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_0044;
				case 8:
					return 0;
				case 2:
					tMP_SubMeshUI = subs[num6];
					num = ((!(UnityEngine.Object)(tMP_SubMeshUI) != (UnityEngine.Object)(null)) ? 0 : 10);
					continue;
				case 10:
					num5 = ((UnityEngine.Object)(tMP_SubMeshUI)).GetInstanceID();
					goto IL_01c4;
				case 7:
					num3 = num4;
					num2 = 0;
					if ((UnityEngine.Object)(tMP_SubMeshUI) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0044;
				case 9:
					{
						num2 = ((UnityEngine.Object)(((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial)).GetInstanceID();
						goto IL_0044;
					}
					IL_01c4:
					num4 = num5;
					num = 7;
					continue;
					IL_00d4:
					num = 1;
					continue;
					IL_0044:
					num = 6;
					continue;
				}
				if (subs.Count != 0)
				{
					num = 5;
					continue;
				}
				break;
			}
			goto IL_00bc;
		}

		private void RebuildTargetMaterials()
		{
			int num = 12;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			Material value = default;
			Material material = default;
			bool flag = default;
			int num3 = default;
			int num4 = default;
			KeyValuePair<int, Material> current = default;
			int key = default;
			int num5 = default;
			Material value2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial = (Material)(value);
					goto IL_014b;
				case 10:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_0185;
				case 14:
					subMeshHash = 0;
					subMeshDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 19:
					if (!targetMaterials.Contains(value))
					{
						num = 1;
						break;
					}
					goto IL_0185;
				case 15:
					targetMaterials.Add(material);
					goto IL_0185;
				case 7:
					if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
					{
						goto IL_00fb;
					}
					goto IL_0116;
				case 5:
					if (!targetMaterials.Contains(material))
					{
						num = 15;
						break;
					}
					goto IL_0185;
				case 4:
				{
					flag = TextMaterialAssistant.ShouldUseMaterialInstances();
					subMeshBuffer.Clear();
					((UnityEngine.Component)(tmpText)).GetComponentsInChildren((((byte)(1))) != 0, (List<TMP_SubMeshUI>)(subMeshBuffer));
					int num2 = TextMaterialAssistant.CalcSubMeshHash((List<TMP_SubMeshUI>)(subMeshBuffer));
					subMeshHash = num2;
					((HashSet<int>)(liveSubMeshKeys)).Clear();
					num3 = 0;
					goto IL_0133;
				}
				case 1:
					targetMaterials.Add(value);
					goto IL_0185;
				case 3:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0133;
				case 11:
					if (num3 >= subMeshBuffer.Count)
					{
						if (flag)
						{
							num = 6;
							break;
						}
						goto IL_051d;
					}
					num = 8;
					break;
				case 13:
					value = UnityEngine.Object.Instantiate((Material)(material));
					subMeshMaterialInstances[num4] = value;
					goto IL_0116;
				case 16:
					if ((UnityEngine.Object)(((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial) != (UnityEngine.Object)(value))
					{
						num = 17;
						break;
					}
					goto IL_014b;
				case 18:
					material = ((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial;
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = ((!flag) ? 5 : 9);
						break;
					}
					goto IL_0185;
				case 2:
					num = ((!(UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null)) ? 4 : 14);
					break;
				case 0:
					targetMaterials.Add(textMat);
					goto IL_02e5;
				case 8:
					tMP_SubMeshUI = subMeshBuffer[num3];
					if (!(UnityEngine.Object)(tMP_SubMeshUI) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_0185;
				default:
					targetMaterials.Clear();
					if ((UnityEngine.Object)(textMat) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_02e5;
				case 9:
					num4 = ((UnityEngine.Object)(tMP_SubMeshUI)).GetInstanceID();
					((HashSet<int>)(liveSubMeshKeys)).Add((num4));
					if (subMeshMaterialInstances.TryGetValue(num4, out value))
					{
						num = 7;
						break;
					}
					goto IL_00fb;
				case 6:
					{
						staleSubMeshKeys.Clear();
						Dictionary<int, Material>.Enumerator enumerator = subMeshMaterialInstances.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03f5:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										staleSubMeshKeys.Add(current.Key);
										break;
									default:
										current = enumerator.Current;
										if (!((HashSet<int>)(liveSubMeshKeys)).Contains((current.Key)))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_03e0;
									}
									goto IL_03f5;
									continue;
									end_IL_03e0:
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
						num = 4;
						goto IL_048c;
					}
					IL_0133:
					num = 11;
					break;
					IL_0185:
					num = 3;
					break;
					IL_02e5:
					num = 2;
					break;
					IL_00fb:
					num = 13;
					break;
					IL_0116:
					num = 16;
					break;
					IL_014b:
					num = 10;
					break;
					IL_051d:
					num = 2;
					goto IL_048c;
					IL_048c:
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						case 0:
							key = staleSubMeshKeys[num5];
							if (subMeshMaterialInstances.TryGetValue(key, out value2))
							{
								num = 5;
								continue;
							}
							goto IL_0535;
						default:
							num5 = 0;
							goto IL_04ad;
						case 5:
							TextMaterialAssistant.SafeDestroyMaterial((Material)(value2));
							subMeshMaterialInstances.Remove(key);
							goto IL_0535;
						case 1:
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_04ad;
						case 2:
							{
								subMeshDirty = (byte)(0) != 0;
								return;
							}
							IL_04ad:
							num = 3;
							continue;
							IL_0535:
							num = 1;
							continue;
						}
						if (num5 < staleSubMeshKeys.Count)
						{
							num = 0;
							continue;
						}
						break;
					}
					goto IL_051d;
				}
			}
		}

		private void RefreshSubMeshMaterialsIfNeeded()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				default:
					if (subMeshDirty)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					subMeshBuffer.Clear();
					((UnityEngine.Component)(tmpText)).GetComponentsInChildren((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (List<TMP_SubMeshUI>)(subMeshBuffer));
					num = ((TextMaterialAssistant.CalcSubMeshHash((List<TMP_SubMeshUI>)(subMeshBuffer)) == subMeshHash) ? 3 : 0);
					break;
				case 0:
					((TextMaterialAssistant)(this)).RebuildTargetMaterials();
					return;
				case 3:
					subMeshDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			}
		}

		private static void SafeDestroyMaterial(Material mat)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(mat));
					return;
				case 1:
					num = ((!Application.isPlaying) ? 3 : 0);
					continue;
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(mat));
					return;
				}
				if ((UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 1;
			}
		}

		private void ReleaseAllMaterialInstances()
		{
			int num = 1;
			Material value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (TextMaterialAssistant.ShouldUseMaterialInstances())
					{
						num = 2;
						break;
					}
					goto IL_001a;
				case 2:
					TextMaterialAssistant.SafeDestroyMaterial((Material)(textMat));
					goto IL_001a;
				case 0:
					{
						textMat = null;
						Dictionary<int, Material>.Enumerator enumerator = subMeshMaterialInstances.GetEnumerator();
						try
						{
							while (true)
							{
								IL_009e:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										TextMaterialAssistant.SafeDestroyMaterial((Material)(value));
										break;
									default:
										value = enumerator.Current.Value;
										if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_006d;
									}
									goto IL_009e;
									continue;
									end_IL_006d:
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
						subMeshMaterialInstances.Clear();
						targetMaterials.Clear();
						staleSubMeshKeys.Clear();
						((HashSet<int>)(liveSubMeshKeys)).Clear();
						subMeshHash = 0;
						subMeshDirty = (byte)(1) != 0;
						return;
					}
					IL_001a:
					num = 0;
					break;
				}
			}
		}

		private void SyncCommonAttributes()
		{
			Material material = default;
			int num2 = default;
			float num3 = default;
						goto __obf_state_308_default;
			__obf_state_308_1:
				material = targetMaterials[num2];
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_308_5;
				}
				goto IL_0026;
			__obf_state_308_5:
				((Material)(material)).SetFloat((string)("_ScaleOnCenter"), (scaleOnCenterOld));
				goto IL_0026;
			__obf_state_308_default:
				num3 = ((Material)(this.material)).GetFloat((string)("_ScaleOnCenter"));
				if (num3 != scaleOnCenterOld)
				{
					goto __obf_state_308_0;
				}
				return;
			__obf_state_308_0:
				scaleOnCenterOld = num3;
				num2 = 0;
				goto IL_003e;
			__obf_state_308_2:
				if (num2 < targetMaterials.Count)
				{
					goto __obf_state_308_1;
				}
				return;
			__obf_state_308_3:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003e;
				}
			IL_003e:
				goto __obf_state_308_2;
			IL_0026:
				goto __obf_state_308_3;


		}

		private void DissolveAttribute()
		{
			Material material4 = default;
			int num13 = default;
			int num14 = default;
			Vector4 vector4 = default;
			int num2 = default;
			Material material7 = default;
			int num8 = default;
			Material material6 = default;
			int num7 = default;
			Material material = default;
			float num15 = default;
			Vector4 vector = default;
			float num10 = default;
			int num6 = default;
			int num5 = default;
			Material material8 = default;
			Material material3 = default;
			Vector4 vector3 = default;
			Material material9 = default;
			int num12 = default;
			Material material5 = default;
			int num3 = default;
			float num11 = default;
			Material material2 = default;
			float num9 = default;
			Vector4 vector2 = default;
			float num4 = default;
			Texture texture = default;
						goto __obf_state_309_default;
			__obf_state_309_0:
				material4 = targetMaterials[num13];
				if (!(UnityEngine.Object)(material4) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_46;
				}
				goto IL_0662;
			__obf_state_309_36:
				if (num14 >= targetMaterials.Count)
				{
					goto IL_0953;
				}
				goto __obf_state_309_10;
			__obf_state_309_51:
				dissolveRangeColOld = vector4;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_058f;
			__obf_state_309_49:
				material7 = targetMaterials[num8];
				if (!(UnityEngine.Object)(material7) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_30;
				}
				goto IL_019f;
			__obf_state_309_23:
				material6 = targetMaterials[num7];
				if (!(UnityEngine.Object)(material6) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_13;
				}
				goto IL_0236;
			__obf_state_309_9:
				if (num13 >= targetMaterials.Count)
				{
					goto IL_031c;
				}
				goto __obf_state_309_0;
			__obf_state_309_18:
				((Material)(material)).SetVector((string)("_DissolveTex_ST"), (dissolveTexSTOld));
				goto IL_088d;
			__obf_state_309_28:
				num15 = ((Material)(this.material)).GetFloat((string)("_DissolveRangeSize"));
				if (num15 != dissolveRangeSizeOld)
				{
					goto __obf_state_309_7;
				}
				goto IL_010f;
			__obf_state_309_14:
				subWrapModeOld = vector;
				num13 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_01e3;
			__obf_state_309_55:
				useDissolveTexRGBChannelOld = num10;
				num8 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0a17;
			__obf_state_309_20:
				num8 += 1;
				goto IL_0a17;
			__obf_state_309_26:
				vector4 = ((Material)(this.material)).GetVector((string)("_DissolveRangeCol"));
				if ((vector4) != (dissolveRangeColOld))
				{
					goto __obf_state_309_51;
				}
				goto IL_01ab;
			__obf_state_309_7:
				dissolveRangeSizeOld = num15;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0618;
			__obf_state_309_27:
				num5 += 1;
				goto IL_06c1;
			__obf_state_309_48:
				material8 = targetMaterials[num6];
				if (!(UnityEngine.Object)(material8) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_54;
				}
				goto IL_06d9;
			__obf_state_309_34:
				material3 = targetMaterials[num5];
				if (!(UnityEngine.Object)(material3) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_17;
				}
				goto IL_0484;
			__obf_state_309_35:
				num10 = ((Material)(this.material)).GetFloat((string)("_UseDissolveTexRGBChannel"));
				if (num10 != useDissolveTexRGBChannelOld)
				{
					goto __obf_state_309_55;
				}
				goto IL_03c5;
			__obf_state_309_11:
				vector3 = ((Material)(this.material)).GetVector((string)("_DissolveTexTransform"));
				if ((vector3) != (dissolveTexTransformOld))
				{
					goto __obf_state_309_2;
				}
				return;
			__obf_state_309_24:
				((Material)(material9)).SetFloat((string)("_DissolveTexRGBChannel"), (dissolveTexRGBChannelOld));
				goto IL_0505;
			__obf_state_309_8:
				material9 = targetMaterials[num12];
				if (!(UnityEngine.Object)(material9) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_24;
				}
				goto IL_0505;
			__obf_state_309_43:
				num13 += 1;
				goto IL_01e3;
			__obf_state_309_50:
				if (num5 >= targetMaterials.Count)
				{
					goto IL_0170;
				}
				goto __obf_state_309_34;
			__obf_state_309_45:
				material5 = targetMaterials[num2];
				if (!(UnityEngine.Object)(material5) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_16;
				}
				goto IL_0328;
			__obf_state_309_3:
				if (num3 >= targetMaterials.Count)
				{
					goto IL_0164;
				}
				goto __obf_state_309_15;
			__obf_state_309_21:
				num12 += 1;
				goto IL_09e6;
			__obf_state_309_31:
				num3 += 1;
				goto IL_051d;
			__obf_state_309_54:
				((Material)(material8)).SetFloat((string)("_DissolveRangeSize"), (dissolveRangeSizeOld));
				goto IL_06d9;
			__obf_state_309_default:
				if (isDissolve)
				{
					goto __obf_state_309_33;
				}
				return;
			__obf_state_309_30:
				((Material)(material7)).SetFloat((string)("_UseDissolveTexRGBChannel"), (useDissolveTexRGBChannelOld));
				goto IL_019f;
			__obf_state_309_1:
				num14 += 1;
				goto IL_02b6;
			__obf_state_309_40:
				num11 = ((Material)(this.material)).GetFloat((string)("_DissolveTexRGBChannel"));
				if (num11 != dissolveTexRGBChannelOld)
				{
					goto __obf_state_309_22;
				}
				goto IL_0242;
			__obf_state_309_25:
				if (num12 >= targetMaterials.Count)
				{
					goto IL_0242;
				}
				goto __obf_state_309_8;
			__obf_state_309_5:
				num7 = ExprUtility.Add((num7), (1));
				goto IL_0540;
			__obf_state_309_19:
				num6 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0618;
			__obf_state_309_10:
				material2 = targetMaterials[num14];
				if (!(UnityEngine.Object)(material2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_42;
				}
				goto IL_096b;
			__obf_state_309_39:
				dissolveGroupOld = num9;
				((TextMaterialAssistant)(this)).SyncDissolveKeywords();
				goto IL_024e;
			__obf_state_309_38:
				vector2 = ((Material)(this.material)).GetVector((string)("_DissolveTex_ST"));
				if ((vector2) != (dissolveTexSTOld))
				{
					goto __obf_state_309_6;
				}
				goto IL_0164;
			__obf_state_309_4:
				if (num2 >= targetMaterials.Count)
				{
					goto IL_01ab;
				}
				goto __obf_state_309_45;
			__obf_state_309_2:
				dissolveTexTransformOld = vector3;
				num7 = 0;
				goto IL_0540;
			__obf_state_309_47:
				num4 = ((Material)(this.material)).GetFloat((string)("_DissolveValue"));
				if (num4 != dissolveValueOld)
				{
					goto __obf_state_309_52;
				}
				goto IL_0170;
			__obf_state_309_56:
				if (num8 >= targetMaterials.Count)
				{
					goto IL_03c5;
				}
				goto __obf_state_309_49;
			__obf_state_309_6:
				dissolveTexSTOld = vector2;
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_051d;
			__obf_state_309_13:
				((Material)(material6)).SetVector((string)("_DissolveTexTransform"), (dissolveTexTransformOld));
				goto IL_0236;
			__obf_state_309_53:
				dissolveTexOld = texture;
				num14 = 0;
				goto IL_02b6;
			__obf_state_309_37:
				texture = ((Material)(this.material)).GetTexture((string)("_DissolveTex"));
				if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(dissolveTexOld))
				{
					goto __obf_state_309_53;
				}
				goto IL_0953;
			__obf_state_309_16:
				((Material)(material5)).SetVector((string)("_DissolveRangeCol"), (dissolveRangeColOld));
				goto IL_0328;
			__obf_state_309_41:
				vector = ((Material)(this.material)).GetVector((string)("_SubWrapMode"));
				if ((vector) != (subWrapModeOld))
				{
					goto __obf_state_309_14;
				}
				goto IL_031c;
			__obf_state_309_22:
				dissolveTexRGBChannelOld = num11;
				num12 = 0;
				goto IL_09e6;
			__obf_state_309_46:
				((Material)(material4)).SetVector((string)("_SubWrapMode"), (subWrapModeOld));
				goto IL_0662;
			__obf_state_309_33:
				num9 = ((Material)(this.material)).GetFloat((string)("_DissolveGroup"));
				if (num9 != dissolveGroupOld)
				{
					goto __obf_state_309_39;
				}
				goto IL_024e;
			__obf_state_309_44:
				if (num7 >= targetMaterials.Count)
				{
					return;
				}
				goto __obf_state_309_23;
			__obf_state_309_29:
				if (num6 < targetMaterials.Count)
				{
					goto __obf_state_309_48;
				}
				goto IL_010f;
			__obf_state_309_17:
				((Material)(material3)).SetFloat((string)("_DissolveValue"), (dissolveValueOld));
				goto IL_0484;
			__obf_state_309_52:
				dissolveValueOld = num4;
				num5 = 0;
				goto IL_06c1;
			__obf_state_309_42:
				((Material)(material2)).SetTexture((string)("_DissolveTex"), (Texture)(dissolveTexOld));
				goto IL_096b;
			__obf_state_309_15:
				material = targetMaterials[num3];
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_309_18;
				}
				goto IL_088d;
			__obf_state_309_12:
				{
					num2 += 1;
					goto IL_058f;
				}
			IL_058f:
				goto __obf_state_309_4;
			IL_01ab:
				goto __obf_state_309_35;
			IL_0a17:
				goto __obf_state_309_56;
			IL_01e3:
				goto __obf_state_309_9;
			IL_010f:
				goto __obf_state_309_26;
			IL_024e:
				goto __obf_state_309_41;
			IL_096b:
				goto __obf_state_309_1;
			IL_0540:
				goto __obf_state_309_44;
			IL_088d:
				goto __obf_state_309_31;
			IL_0242:
				goto __obf_state_309_38;
			IL_02b6:
				goto __obf_state_309_36;
			IL_031c:
				goto __obf_state_309_37;
			IL_051d:
				goto __obf_state_309_3;
			IL_09e6:
				goto __obf_state_309_25;
			IL_0164:
				goto __obf_state_309_11;
			IL_0953:
				goto __obf_state_309_47;
			IL_0328:
				goto __obf_state_309_12;
			IL_0170:
				goto __obf_state_309_28;
			IL_0662:
				goto __obf_state_309_43;
			IL_0236:
				goto __obf_state_309_5;
			IL_0505:
				goto __obf_state_309_21;
			IL_03c5:
				goto __obf_state_309_40;
			IL_019f:
				goto __obf_state_309_20;
			IL_0484:
				goto __obf_state_309_27;
			IL_06d9:
				goto __obf_state_309_19;
			IL_06c1:
				goto __obf_state_309_50;
			IL_0618:
				goto __obf_state_309_29;


		}

		private void MaskAttribute()
		{
			Texture texture = default;
			Material material6 = default;
			Vector4 vector3 = default;
			int num7 = default;
			Material material = default;
			float num2 = default;
			int num6 = default;
			int num8 = default;
			int num5 = default;
			Material material4 = default;
			Material material3 = default;
			int num9 = default;
			Material material2 = default;
			float num3 = default;
			Material material5 = default;
			int num10 = default;
			Vector4 vector = default;
			Vector4 vector2 = default;
			float num4 = default;
						goto __obf_state_310_default;
			__obf_state_310_15:
				texture = ((Material)(this.material)).GetTexture((string)("_MaskTex"));
				if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(maskTexOld))
				{
					goto __obf_state_310_29;
				}
				goto IL_00dd;
			__obf_state_310_21:
				((Material)(material6)).SetVector((string)("_MainWrapMode"), (mainWrapModeOld));
				goto IL_03a1;
			__obf_state_310_12:
				vector3 = ((Material)(this.material)).GetVector((string)("_MaskTexTransform"));
				if ((vector3) != (maskTexTransformOld))
				{
					goto __obf_state_310_23;
				}
				return;
			__obf_state_310_8:
				material6 = targetMaterials[num7];
				if (!(UnityEngine.Object)(material6) == (UnityEngine.Object)(null))
				{
					goto __obf_state_310_21;
				}
				goto IL_03a1;
			__obf_state_310_18:
				((Material)(material)).SetVector((string)("_TextMaskTex_ST"), (textMaskTexSTOld));
				goto IL_02cd;
			__obf_state_310_10:
				useMaskTexRGBChannelOld = num2;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0558;
			__obf_state_310_13:
				num8 = ExprUtility.Add((num8), (1));
				goto IL_046a;
			__obf_state_310_7:
				num5 += 1;
				goto IL_03d3;
			__obf_state_310_1:
				num2 = ((Material)(this.material)).GetFloat((string)("_UseMaskTexRGBChannel"));
				if (num2 != useMaskTexRGBChannelOld)
				{
					goto __obf_state_310_10;
				}
				goto IL_068d;
			__obf_state_310_9:
				if (num8 >= targetMaterials.Count)
				{
					goto IL_05fa;
				}
				goto __obf_state_310_25;
			__obf_state_310_26:
				material4 = targetMaterials[num5];
				if (!(UnityEngine.Object)(material4) == (UnityEngine.Object)(null))
				{
					goto __obf_state_310_28;
				}
				goto IL_015b;
			__obf_state_310_24:
				((Material)(material3)).SetTexture((string)("_TextMaskTex"), (Texture)(maskTexOld));
				goto IL_045e;
			__obf_state_310_19:
				num9 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0300;
			__obf_state_310_22:
				((Material)(material2)).SetVector((string)("_MaskTexTransform"), (maskTexTransformOld));
				goto IL_04f4;
			__obf_state_310_38:
				if (num9 < targetMaterials.Count)
				{
					goto __obf_state_310_16;
				}
				goto IL_00dd;
			__obf_state_310_default:
				if (isMask)
				{
					goto __obf_state_310_35;
				}
				return;
			__obf_state_310_20:
				maskTexRGBChannelOld = num3;
				num5 = 0;
				goto IL_03d3;
			__obf_state_310_3:
				if (num7 >= targetMaterials.Count)
				{
					goto IL_04e8;
				}
				goto __obf_state_310_8;
			__obf_state_310_31:
				material5 = targetMaterials[num6];
				if (!(UnityEngine.Object)(material5) == (UnityEngine.Object)(null))
				{
					goto __obf_state_310_34;
				}
				goto IL_0328;
			__obf_state_310_23:
				maskTexTransformOld = vector3;
				num10 = 0;
				goto IL_054c;
			__obf_state_310_34:
				((Material)(material5)).SetFloat((string)("_UseMaskTexRGBChannel"), (useMaskTexRGBChannelOld));
				goto IL_0328;
			__obf_state_310_28:
				((Material)(material4)).SetFloat((string)("_MaskTexRGBChannel"), (maskTexRGBChannelOld));
				goto IL_015b;
			__obf_state_310_5:
				num7 += 1;
				goto IL_0564;
			__obf_state_310_16:
				material3 = targetMaterials[num9];
				if (!(UnityEngine.Object)(material3) == (UnityEngine.Object)(null))
				{
					goto __obf_state_310_24;
				}
				goto IL_045e;
			__obf_state_310_17:
				if (num5 < targetMaterials.Count)
				{
					goto __obf_state_310_26;
				}
				goto IL_0570;
			__obf_state_310_4:
				num10 += 1;
				goto IL_054c;
			__obf_state_310_0:
				textMaskTexSTOld = vector;
				num8 = 0;
				goto IL_046a;
			__obf_state_310_14:
				material2 = targetMaterials[num10];
				if (!(UnityEngine.Object)(material2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_310_22;
				}
				goto IL_04f4;
			__obf_state_310_2:
				if (num10 >= targetMaterials.Count)
				{
					return;
				}
				goto __obf_state_310_14;
			__obf_state_310_37:
				num6 += 1;
				goto IL_0558;
			__obf_state_310_29:
				maskTexOld = texture;
				num9 = 0;
				goto IL_0300;
			__obf_state_310_25:
				material = targetMaterials[num8];
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_310_18;
				}
				goto IL_02cd;
			__obf_state_310_30:
				mainWrapModeOld = vector2;
				num7 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0564;
			__obf_state_310_27:
				if (num6 < targetMaterials.Count)
				{
					goto __obf_state_310_31;
				}
				goto IL_068d;
			__obf_state_310_35:
				num4 = ((Material)(this.material)).GetFloat((string)("_MaskGroup"));
				if (num4 != maskGroupOld)
				{
					goto __obf_state_310_11;
				}
				goto IL_070d;
			__obf_state_310_11:
				maskGroupOld = num4;
				((TextMaterialAssistant)(this)).SyncMaskKeywords();
				goto IL_070d;
			__obf_state_310_6:
				vector2 = ((Material)(this.material)).GetVector((string)("_MainWrapMode"));
				if ((vector2) != (mainWrapModeOld))
				{
					goto __obf_state_310_30;
				}
				goto IL_04e8;
			__obf_state_310_36:
				num3 = ((Material)(this.material)).GetFloat((string)("_MaskTexRGBChannel"));
				if (num3 != maskTexRGBChannelOld)
				{
					goto __obf_state_310_20;
				}
				goto IL_0570;
			__obf_state_310_32:
				{
					vector = ((Material)(this.material)).GetVector((string)("_MaskTex_ST"));
					if ((vector) != (textMaskTexSTOld))
					{
						goto __obf_state_310_0;
					}
					goto IL_05fa;
				}
			IL_03a1:
				goto __obf_state_310_5;
			IL_068d:
				goto __obf_state_310_36;
			IL_070d:
				goto __obf_state_310_6;
			IL_03d3:
				goto __obf_state_310_17;
			IL_046a:
				goto __obf_state_310_9;
			IL_0570:
				goto __obf_state_310_32;
			IL_0558:
				goto __obf_state_310_27;
			IL_0564:
				goto __obf_state_310_3;
			IL_054c:
				goto __obf_state_310_2;
			IL_02cd:
				goto __obf_state_310_13;
			IL_0328:
				goto __obf_state_310_37;
			IL_04e8:
				goto __obf_state_310_15;
			IL_04f4:
				goto __obf_state_310_4;
			IL_0300:
				goto __obf_state_310_38;
			IL_045e:
				goto __obf_state_310_19;
			IL_00dd:
				goto __obf_state_310_1;
			IL_015b:
				goto __obf_state_310_7;
			IL_05fa:
				goto __obf_state_310_12;


		}

		private void ProgramMaskAttribute()
		{
			int num = 39;
			Vector4 vector2 = default;
			int num13 = default;
			Vector4 vector3 = default;
			int num16 = default;
			int num25 = default;
			float num24 = default;
			int num21 = default;
			Material material2 = default;
			Material material7 = default;
			Material material4 = default;
			int num9 = default;
			int num15 = default;
			Material material5 = default;
			float num3 = default;
			int num4 = default;
			float num14 = default;
			float num26 = default;
			Material material = default;
			float num5 = default;
			Material material6 = default;
			Material material3 = default;
			float num8 = default;
			float num17 = default;
			float num18 = default;
			float num11 = default;
			float num23 = default;
			float num19 = default;
			float num6 = default;
			while (true)
			{
				float num20;
				float num7;
				float num12;
				float num22;
				float num10;
				Vector4 vector;
				float num2;
				switch (num)
				{
				case 15:
					programMaskTransformOld = vector2;
					num13 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0388;
				case 30:
					num13 += 1;
					goto IL_0388;
				case 41:
					vector2 = vector3;
					if ((vector2) != (programMaskTransformOld))
					{
						num = 15;
						break;
					}
					goto IL_081e;
				case 1:
					if (num16 >= targetMaterials.Count)
					{
						goto IL_02af;
					}
					num = 37;
					break;
				case 36:
					num = ((!((Material)(this.material)).HasProperty((string)("_ProgramMaskTransform"))) ? 0 : 45);
					break;
				case 32:
					if (num25 >= targetMaterials.Count)
					{
						goto IL_0351;
					}
					num = 64;
					break;
				case 17:
					softMaskOld = num24;
					num21 = 0;
					goto IL_09e1;
				case 51:
					num20 = ((Material)(this.material)).GetFloat((string)("_HardMask"));
					goto IL_0b51;
				case 18:
					((Material)(material2)).SetFloat((string)("_SoftMask"), (softMaskOld));
					goto IL_053d;
				case 26:
					material7 = targetMaterials[num13];
					if (!(UnityEngine.Object)(material7) == (UnityEngine.Object)(null))
					{
						num = 27;
						break;
					}
					goto IL_0a6b;
				case 59:
					material4 = targetMaterials[num9];
					if (!(UnityEngine.Object)(material4) == (UnityEngine.Object)(null))
					{
						num = 52;
						break;
					}
					goto IL_0650;
				case 16:
					num15 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0a11;
				case 35:
					if (!((Material)(this.material)).HasProperty((string)("_HardMask")))
					{
						num20 = 1913848805;
						goto IL_0b51;
					}
					num = 51;
					break;
				case 20:
					if (((Material)(material5)).HasProperty((string)("_ProgramMask")))
					{
						num = 14;
						break;
					}
					goto IL_05c1;
				case 40:
					if (!((Material)(this.material)).HasProperty((string)("_SoftMask")))
					{
						num7 = 1913848805;
						goto IL_0b43;
					}
					num = 24;
					break;
				case 61:
					hardMaskOld = num3;
					num4 = 0;
					goto IL_0870;
				case 33:
					num14 = num26;
					if (num14 != programMaskOld)
					{
						num = 57;
						break;
					}
					goto IL_06d0;
				case 47:
					num21 += 1;
					goto IL_09e1;
				case 55:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0870;
				case 38:
					if (num9 >= targetMaterials.Count)
					{
						return;
					}
					num = 59;
					break;
				case 4:
					material5 = targetMaterials[num15];
					if (!(UnityEngine.Object)(material5) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_05c1;
				case 21:
					num12 = ((Material)(this.material)).GetFloat((string)("_ReverseMask"));
					goto IL_0b27;
				case 2:
					material2 = targetMaterials[num21];
					if (!(UnityEngine.Object)(material2) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_053d;
				case 62:
					if (((Material)(this.material)).HasProperty((string)("_ProgramMask")))
					{
						num = 34;
						break;
					}
					num22 = 1913848805;
					goto IL_0b0b;
				case 22:
					((Material)(material7)).SetVector((string)("_ProgramMaskTransform"), (programMaskTransformOld));
					goto IL_0a6b;
				case 56:
					((Material)(material)).SetFloat((string)("_ReverseMask"), (reverseMaskOld));
					goto IL_0261;
				case 7:
					if (num4 < targetMaterials.Count)
					{
						num = 50;
						break;
					}
					goto IL_0908;
				case 9:
					reverseMaskOld = num5;
					num25 = 0;
					goto IL_0864;
				case 6:
					num9 = ExprUtility.Add((num9), (1));
					goto IL_0145;
				case 53:
					((Material)(material6)).SetFloat((string)("_MaskScope"), (maskScopeOld));
					goto IL_09d5;
				case 48:
					if (num13 >= targetMaterials.Count)
					{
						goto IL_081e;
					}
					num = 26;
					break;
				case 46:
					if (num15 < targetMaterials.Count)
					{
						num = 4;
						break;
					}
					goto IL_06d0;
				case 5:
					if (((Material)(material3)).HasProperty((string)("_HardMask")))
					{
						num = 63;
						break;
					}
					goto IL_04a2;
				case 54:
					num10 = ((Material)(this.material)).GetFloat((string)("_MaskScope"));
					goto IL_0b35;
				case 14:
					((Material)(material5)).SetFloat((string)("_ProgramMask"), (programMaskOld));
					goto IL_05c1;
				case 31:
					num8 = num17;
					if (num8 != gradationPowOld)
					{
						num = 10;
						break;
					}
					return;
				default:
					if (isMask)
					{
						num = 62;
						break;
					}
					return;
				case 49:
					if (((Material)(material6)).HasProperty((string)("_MaskScope")))
					{
						num = 53;
						break;
					}
					goto IL_09d5;
				case 11:
					num16 = ExprUtility.Add((num16), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_09f9;
				case 29:
					((Material)(material4)).SetFloat((string)("_GradationPow"), (gradationPowOld));
					goto IL_0650;
				case 44:
					num25 += 1;
					goto IL_0864;
				case 45:
					vector = ((Material)(this.material)).GetVector((string)("_ProgramMaskTransform"));
					goto IL_0b19;
				case 64:
					material = targetMaterials[num25];
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0261;
				case 28:
					maskScopeOld = num18;
					num16 = 0;
					goto IL_09f9;
				case 42:
					num24 = num11;
					if (num24 != softMaskOld)
					{
						num = 17;
						break;
					}
					goto IL_0221;
				case 19:
					num3 = num23;
					if (num3 != hardMaskOld)
					{
						num = 61;
						break;
					}
					goto IL_0908;
				case 34:
					num22 = ((Material)(this.material)).GetFloat((string)("_ProgramMask"));
					goto IL_0b0b;
				case 27:
					if (((Material)(material7)).HasProperty((string)("_ProgramMaskTransform")))
					{
						num = 22;
						break;
					}
					goto IL_0a6b;
				case 24:
					num7 = ((Material)(this.material)).GetFloat((string)("_SoftMask"));
					goto IL_0b43;
				case 50:
					material3 = targetMaterials[num4];
					if (!(UnityEngine.Object)(material3) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_04a2;
				case 60:
					if (num21 >= targetMaterials.Count)
					{
						goto IL_0221;
					}
					num = 2;
					break;
				case 12:
					num18 = num19;
					if (num18 != maskScopeOld)
					{
						num = 28;
						break;
					}
					goto IL_02af;
				case 43:
					num2 = ((Material)(this.material)).GetFloat((string)("_GradationPow"));
					goto IL_0b5f;
				case 0:
					vector = new Vector4(1908845755, 1908845755, 1913848805, 1913848805);
					goto IL_0b19;
				case 37:
					material6 = targetMaterials[num16];
					if (!(UnityEngine.Object)(material6) == (UnityEngine.Object)(null))
					{
						num = 49;
						break;
					}
					goto IL_09d5;
				case 57:
					programMaskOld = num14;
					((TextMaterialAssistant)(this)).SyncMaskKeywords();
					num15 = 0;
					goto IL_0a11;
				case 25:
					if (((Material)(this.material)).HasProperty((string)("_ReverseMask")))
					{
						num = 21;
						break;
					}
					num12 = 1913848805;
					goto IL_0b27;
				case 58:
					if (!((Material)(this.material)).HasProperty((string)("_MaskScope")))
					{
						num10 = 1671585825;
						goto IL_0b35;
					}
					num = 54;
					break;
				case 52:
					if (((Material)(material4)).HasProperty((string)("_GradationPow")))
					{
						num = 29;
						break;
					}
					goto IL_0650;
				case 63:
					((Material)(material3)).SetFloat((string)("_HardMask"), (hardMaskOld));
					goto IL_04a2;
				case 10:
					gradationPowOld = num8;
					num9 = 0;
					goto IL_0145;
				case 23:
					num5 = num6;
					if (num5 != reverseMaskOld)
					{
						num = 9;
						break;
					}
					goto IL_0351;
				case 13:
					if (((Material)(material2)).HasProperty((string)("_SoftMask")))
					{
						num = 18;
						break;
					}
					goto IL_053d;
				case 3:
					if (((Material)(material)).HasProperty((string)("_ReverseMask")))
					{
						num = 56;
						break;
					}
					goto IL_0261;
				case 8:
					{
						if (!((Material)(this.material)).HasProperty((string)("_GradationPow")))
						{
							num2 = 1908845755;
							goto IL_0b5f;
						}
						num = 43;
						break;
					}
					IL_0388:
					num = 48;
					break;
					IL_06d0:
					num = 36;
					break;
					IL_0870:
					num = 7;
					break;
					IL_0b43:
					num11 = num7;
					num = 42;
					break;
					IL_081e:
					num = 25;
					break;
					IL_05c1:
					num = 16;
					break;
					IL_0b5f:
					num17 = num2;
					num = 31;
					break;
					IL_02af:
					num = 40;
					break;
					IL_0a11:
					num = 46;
					break;
					IL_0221:
					num = 35;
					break;
					IL_0b19:
					vector3 = vector;
					num = 41;
					break;
					IL_09f9:
					num = 1;
					break;
					IL_0650:
					num = 6;
					break;
					IL_0b35:
					num19 = num10;
					num = 12;
					break;
					IL_0a6b:
					num = 30;
					break;
					IL_04a2:
					num = 55;
					break;
					IL_053d:
					num = 47;
					break;
					IL_09d5:
					num = 11;
					break;
					IL_0145:
					num = 38;
					break;
					IL_0864:
					num = 32;
					break;
					IL_0908:
					num = 8;
					break;
					IL_0261:
					num = 44;
					break;
					IL_0b51:
					num23 = num20;
					num = 19;
					break;
					IL_0b0b:
					num26 = num22;
					num = 33;
					break;
					IL_09e1:
					num = 60;
					break;
					IL_0b27:
					num6 = num12;
					num = 23;
					break;
					IL_0351:
					num = 58;
					break;
				}
			}
		}
	}
}
