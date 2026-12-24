namespace VGame
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100)]
	public class ScenePropBrightness : MonoBehaviour
	{
		private struct CreatedEntry
		{
			public Material source;

			public Material instance;

			public float baseValue;

			public bool restored;
		}

		private class Slot
		{
			public Material applied;

			public Material foreign;

			public float foreignBase;

			public bool hasWritten;

			public float lastWritten;

			public float lastBase;
		}

		public static readonly int TextureIntensityId = Shader.PropertyToID((string)("_TextureIntensity"));

		private const string InstanceSuffix = " (PropBrightness)";

		private const string PrefabSuffix = ".prefab";

		private static readonly Regex PropCodeRegex = new Regex("_(\\d{4,5})$");

		private static readonly List<Material> s_MaterialBuffer = new List<Material>();

		[SerializeField]
		[Tooltip("“单独道具设置”按此编码匹配；为空时从节点名解析（Book01_1008 → 1008），填整个道具名也会自动取出编码")]
		private string propCode;

		private Renderer[] _renderers;

		private Slot[][] _slots;

		private readonly List<CreatedEntry> _created = new List<CreatedEntry>();

		private bool _started;

		private bool _hasActiveRule;

		private bool _appliedIsOverride;

		private float _appliedValue = 1908845755;

		public string PropCode => propCode;

		public string PropName { get; private set; } = string.Empty;

		private bool IsCodeMismatch
		{
			get
			{
				string text = default;
								goto __obf_state_41_default;
				__obf_state_41_0:
					return ScenePropBrightness.NormalizeCode((string)(propCode)) != text;
				__obf_state_41_3:
					if (!string.IsNullOrEmpty(text))
					{
						goto __obf_state_41_0;
					}
					goto IL_007e;
				__obf_state_41_default:
					text = ScenePropBrightness.ParsePropCode((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name));
					if (!string.IsNullOrEmpty(propCode))
					{
						goto __obf_state_41_3;
					}
					goto IL_007e;
				__obf_state_41_2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_007e:
					goto __obf_state_41_2;


			}
		}

		private static string ParsePropCode(string objectName)
		{
			Match match = default;
						goto __obf_state_42_default;
			__obf_state_42_default:
				if (!string.IsNullOrEmpty(objectName))
				{
					goto __obf_state_42_1;
				}
				return string.Empty;
			__obf_state_42_1:
				match = ((Regex)(PropCodeRegex)).Match((string)(ScenePropBrightness.CleanObjectName((string)(objectName))));
				if (((Group)(match)).Success)
				{
					goto __obf_state_42_0;
				}
				return string.Empty;
			__obf_state_42_0:
				return ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value;


		}

		internal static string NormalizeCode(string code)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrWhiteSpace(code))
					{
						return string.Empty;
					}
					break;
				case 0:
				{
					code = code.Trim();
					string text = ScenePropBrightness.ParsePropCode((string)(code));
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
					return code;
				}
				}
				num = 0;
			}
		}

		private static string CleanObjectName(string objectName)
		{
			int num = 2;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text = text.Substring(0, ExprUtility.Subtract((text.Length), (".prefab".Length))).TrimEnd();
					break;
				case 1:
					text = text.Substring(num2 + (1));
					goto IL_005c;
				default:
					text = objectName.Replace("(Clone)", string.Empty).Trim();
					num2 = text.LastIndexOf((char)47);
					if (num2 >= 0)
					{
						num = 1;
						continue;
					}
					goto IL_005c;
				case 0:
					{
						if (text.EndsWith(".prefab", (StringComparison)5))
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_005c:
					num = 0;
					continue;
				}
				break;
			}
			return text;
		}

		private void Awake()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					propCode = ScenePropBrightness.ParsePropCode((string)(((ScenePropBrightness)(this)).PropName));
					return;
				}
				((ScenePropBrightness)(this)).PropName = (string)(ScenePropBrightness.CleanObjectName((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name)));
				propCode = ScenePropBrightness.NormalizeCode((string)(propCode));
				if (string.IsNullOrEmpty(propCode))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEnable()
		{
			ScenePropBrightnessManager.RegisterProp((ScenePropBrightness)(this));
		}

		private void Start()
		{
			_started = (byte)(1) != 0;
			((ScenePropBrightness)(this)).Refresh((ScenePropBrightnessManager)(ScenePropBrightnessManager.Active));
		}

		private void OnDisable()
		{
			ScenePropBrightnessManager.UnregisterProp((ScenePropBrightness)(this));
		}

		private void OnDestroy()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= _created.Count) ? 0 : 1);
					break;
				case 1:
					ScenePropBrightness.DestroyMaterial((Material)(_created[num2].instance));
					num2 += 1;
					goto IL_0046;
				default:
					((ScenePropBrightness)(this)).Apply((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1908845755));
					num2 = 0;
					goto IL_0046;
				case 0:
					{
						_created.Clear();
						return;
					}
					IL_0046:
					num = 3;
					break;
				}
			}
		}

		public void RebuildCache()
		{
			((ScenePropBrightness)(this)).Apply((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1908845755));
			_renderers = null;
			_slots = null;
			((ScenePropBrightness)(this)).Refresh((ScenePropBrightnessManager)(ScenePropBrightnessManager.Active));
		}

		internal unsafe void Refresh(ScenePropBrightnessManager manager)
		{
			bool flag = default;
			float num2 = default;
						goto __obf_state_43_default;
			__obf_state_43_0:
				((ScenePropBrightnessManager)(manager)).Resolve((ScenePropBrightness)(this), out *(bool*)((UIntPtr)(&flag)), out *(float*)((UIntPtr)(&num2)));
				goto IL_0075;
			__obf_state_43_default:
				if (_started)
				{
					goto __obf_state_43_2;
				}
				return;
			__obf_state_43_2:
				flag = (byte)(0) != 0;
				num2 = 1908845755;
				if ((UnityEngine.Object)(manager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_0;
				}
				goto IL_0075;
			__obf_state_43_1:
				{
					((ScenePropBrightness)(this)).Apply(((flag ? ((byte)1) : ((byte)0))) != 0, (num2));
					return;
				}
			IL_0075:
				goto __obf_state_43_1;


		}

		internal void CheckMaterialChanged()
		{
			int num = 1;
			int num2 = default;
			Slot[] array = default;
			int num3 = default;
			bool flag = default;
			int num5 = default;
			Renderer renderer = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
					if ((object)s_MaterialBuffer[num2] != array[num2].applied)
					{
						num = 0;
						continue;
					}
					goto IL_0200;
				case 7:
					num3 = 0;
					goto IL_021c;
				case 2:
					num4 = 1;
					break;
				case 11:
					num4 = ((((array.Length == s_MaterialBuffer.Count) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 3:
					if (num3 < _renderers.Length)
					{
						num = 13;
						continue;
					}
					return;
				case 10:
					s_MaterialBuffer.Clear();
					if (flag)
					{
						num = 9;
						continue;
					}
					goto IL_00cc;
				case 5:
					flag = (byte)num5 != 0;
					num2 = 0;
					goto IL_01d7;
				case 0:
					flag = (byte)(1) != 0;
					goto IL_0200;
				case 12:
					num3 += 1;
					goto IL_021c;
				case 8:
					((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_MaterialBuffer));
					array = _slots[num3];
					num = ((array != null) ? 11 : 2);
					continue;
				case 9:
					((ScenePropBrightness)(this)).Apply(((_appliedIsOverride ? ((byte)1) : ((byte)0))) != 0, (_appliedValue));
					return;
				case 14:
					if (num2 >= s_MaterialBuffer.Count)
					{
						goto IL_01dc;
					}
					num = 6;
					continue;
				case 15:
					if (_renderers != null)
					{
						num = 7;
						continue;
					}
					return;
				case 13:
					renderer = _renderers[num3];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_00cc;
				default:
					if (_hasActiveRule)
					{
						num = 15;
						continue;
					}
					return;
				case 4:
					{
						num2 += 1;
						goto IL_01d7;
					}
					IL_00cc:
					num = 12;
					continue;
					IL_0200:
					num = 4;
					continue;
					IL_01d7:
					if (!flag)
					{
						num = 14;
						continue;
					}
					goto IL_01dc;
					IL_021c:
					num = 3;
					continue;
					IL_01dc:
					num = 10;
					continue;
				}
				num5 = num4;
				num = 5;
			}
		}

		private unsafe void Apply(bool isOverride, float value)
		{
			int num = (isOverride ? 18 : 12);
			CreatedEntry createdEntry = default;
			int num5 = default;
			Renderer renderer = default;
			Material material = default;
			int num2 = default;
			int num4 = default;
			bool flag = default;
			bool flag2 = default;
			Material value2 = default;
			Slot[] array = default;
			int num3 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(createdEntry.instance) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0126;
				case 8:
					num5 = _created.Count - (1);
					goto IL_0411;
				case 11:
					if (_created.Count > 0)
					{
						num = 8;
						break;
					}
					return;
				case 26:
					((Renderer)(renderer)).sharedMaterials = (s_MaterialBuffer.ToArray());
					goto IL_014a;
				case 4:
					ScenePropBrightness.DestroyMaterial((Material)(createdEntry.instance));
					_created.RemoveAt(num5);
					goto IL_0126;
				case 6:
					material = s_MaterialBuffer[num2];
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_045d;
				case 23:
					if (num4 < _renderers.Length)
					{
						num = 19;
						break;
					}
					if (flag)
					{
						num = 11;
						break;
					}
					return;
				case 15:
					if (!((Material)(material)).HasProperty((TextureIntensityId)))
					{
						goto IL_045d;
					}
					num = 14;
					break;
				case 21:
					if (num2 >= s_MaterialBuffer.Count)
					{
						if (flag2)
						{
							num = 26;
							break;
						}
						goto IL_014a;
					}
					num = 6;
					break;
				case 19:
					renderer = _renderers[num4];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_01ec;
				case 16:
					if (_renderers == null)
					{
						return;
					}
					goto IL_02fc;
				case 22:
					num5 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0411;
				case 13:
					s_MaterialBuffer[num2] = value2;
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_03e5;
				case 25:
					num4 += 1;
					goto IL_036c;
				case 18:
					num6 = 0;
					goto IL_0509;
				case 1:
					array = (_slots[num4] = ScenePropBrightness.ResizeSlots((array), (s_MaterialBuffer.Count)));
					goto IL_0475;
				case 2:
					array[num2].applied = material;
					goto IL_03e5;
				case 3:
					flag2 = (byte)(0) != 0;
					num2 = 0;
					goto IL_00e3;
				default:
					num6 = (Mathf.Approximately((value), (1908845755)) ? 1 : 0);
					goto IL_0509;
				case 27:
					if (array.Length != s_MaterialBuffer.Count)
					{
						goto IL_02f0;
					}
					goto IL_0475;
				case 0:
					createdEntry = _created[num5];
					num = ((!createdEntry.restored) ? 7 : 4);
					break;
				case 5:
					if (num5 >= 0)
					{
						num = 0;
						break;
					}
					return;
				case 14:
					if (((ScenePropBrightness)(this)).ApplySlot((ScenePropBrightness.Slot)(array[num2]), (Material)(material), ((flag ? ((byte)1) : ((byte)0))) != 0, ((isOverride ? ((byte)1) : ((byte)0))) != 0, (value), out *(Material*)((UIntPtr)(&value2))))
					{
						num = 13;
						break;
					}
					goto IL_03e5;
				case 17:
					((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_MaterialBuffer));
					array = _slots[num4];
					if (array != null)
					{
						num = 27;
						break;
					}
					goto IL_02f0;
				case 20:
					((ScenePropBrightness)(this)).EnsureCache();
					num4 = 0;
					goto IL_036c;
				case 24:
					flag = (byte)num3 != 0;
					_hasActiveRule = (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					_appliedIsOverride = isOverride;
					_appliedValue = value;
					if (flag)
					{
						num = 16;
						break;
					}
					goto IL_02fc;
				case 9:
					num2 += 1;
					goto IL_00e3;
				case 10:
					{
						((Material)(createdEntry.instance)).SetFloat((TextureIntensityId), (createdEntry.baseValue));
						goto IL_0126;
					}
					IL_0126:
					num = 22;
					break;
					IL_0411:
					num = 5;
					break;
					IL_045d:
					num = 2;
					break;
					IL_02f0:
					num = 1;
					break;
					IL_00e3:
					num = 21;
					break;
					IL_0475:
					num = 3;
					break;
					IL_0509:
					num3 = num6;
					num = 24;
					break;
					IL_036c:
					num = 23;
					break;
					IL_03e5:
					num = 9;
					break;
					IL_02fc:
					num = 20;
					break;
					IL_01ec:
					num = 25;
					break;
					IL_014a:
					s_MaterialBuffer.Clear();
					goto IL_01ec;
				}
			}
		}

		private bool ApplySlot(Slot slot, Material current, bool identity, bool isOverride, float value, out Material replacement)
		{
			int num = 15;
			Material material = default;
			float num6 = default;
			float num3 = default;
			Slot slot6 = default;
			int num5 = default;
			CreatedEntry value2 = default;
			Slot slot4 = default;
			float num7 = default;
			Slot slot5 = default;
			float foreignBase = default;
			int num2 = default;
			Slot slot2 = default;
			Material applied = default;
			while (true)
			{
				Slot slot7;
				object obj;
				float num8;
				Slot slot3;
				float num4;
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(current) != (UnityEngine.Object)(slot.foreign))
					{
						num = 2;
						break;
					}
					goto IL_0301;
				case 17:
					((Material)(material)).SetFloat((TextureIntensityId), (num6));
					goto IL_037d;
				case 21:
					slot.hasWritten = (byte)(1) != 0;
					slot.lastWritten = num6;
					slot.lastBase = num3;
					if (!(UnityEngine.Object)(replacement) != (UnityEngine.Object)(null))
					{
						slot6 = slot;
						num = 11;
					}
					else
					{
						slot6 = slot;
						num = 9;
					}
					break;
				case 9:
					slot7 = slot6;
					obj = replacement;
					goto IL_03ee;
				case 13:
				{
					num3 = ((Material)(current)).GetFloat((TextureIntensityId));
					Material material2 = new Material(current);
					((UnityEngine.Object)(material2)).name = (string)(((UnityEngine.Object)(current)).name + " (PropBrightness)");
					material = material2;
					_created.Add(new CreatedEntry
					{
						source = current,
						instance = material,
						baseValue = num3
					});
					goto IL_028f;
				}
				default:
					replacement = null;
					material = current;
					num5 = ((ScenePropBrightness)(this)).FindCreatedByInstance((Material)(current));
					num = ((num5 >= 0) ? 16 : 10);
					break;
				case 4:
					replacement = value2.source;
					value2.restored = (byte)(1) != 0;
					_created[num5] = value2;
					material = null;
					goto IL_017a;
				case 3:
					replacement = material;
					goto IL_017a;
				case 11:
					slot7 = slot6;
					obj = current;
					goto IL_03ee;
				case 6:
					slot.applied = current;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num8 = ExprUtility.Multiply((num3), (value));
					goto IL_03c4;
				case 12:
					slot3 = slot4;
					num4 = slot.lastBase;
					goto IL_03b4;
				case 10:
					if (ScenePropBrightness.IsRuntimeInstance((Material)(current)))
					{
						num = 5;
					}
					else
					{
						num = (identity ? 6 : 20);
					}
					break;
				case 2:
					slot.foreign = current;
					if (!ScenePropBrightness.IsCopyOfWritten((ScenePropBrightness.Slot)(slot), (Material)(current)))
					{
						slot4 = slot;
						num = 19;
					}
					else
					{
						slot4 = slot;
						num = 12;
					}
					break;
				case 1:
					num6 = num7;
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_037d;
				case 14:
					num3 = slot.foreignBase;
					goto IL_017a;
				case 16:
					value2 = _created[num5];
					num3 = value2.baseValue;
					if (identity)
					{
						num = 4;
						break;
					}
					goto IL_017a;
				case 7:
					slot5.foreignBase = foreignBase;
					goto IL_0301;
				case 19:
					slot3 = slot4;
					num4 = ((Material)(current)).GetFloat((TextureIntensityId));
					goto IL_03b4;
				case 20:
					num2 = ((ScenePropBrightness)(this)).FindCreatedBySource((Material)(current));
					num = ((num2 < 0) ? 13 : 0);
					break;
				case 0:
				{
					CreatedEntry createdEntry = _created[num2];
					material = createdEntry.instance;
					num3 = createdEntry.baseValue;
					goto IL_028f;
				}
				case 8:
					{
						slot2.applied = applied;
						return (UnityEngine.Object)(replacement) != (UnityEngine.Object)(null);
					}
					IL_0301:
					num = 14;
					break;
					IL_03c4:
					num7 = num8;
					num = 1;
					break;
					IL_037d:
					num = 21;
					break;
					IL_028f:
					num = 3;
					break;
					IL_03b4:
					foreignBase = num4;
					slot5 = slot3;
					num = 7;
					break;
					IL_017a:
					if (!identity)
					{
						if (!isOverride)
						{
							num = 18;
							break;
						}
						num8 = value;
					}
					else
					{
						num8 = num3;
					}
					goto IL_03c4;
					IL_03ee:
					applied = (Material)obj;
					slot2 = slot7;
					num = 8;
					break;
				}
			}
		}

		private int FindCreatedByInstance(Material instance)
		{
			int num2 = default;
						goto __obf_state_44_default;
			__obf_state_44_0:
				if ((object)_created[num2].instance != instance)
				{
					goto __obf_state_44_2;
				}
				return num2;
			__obf_state_44_default:
				num2 = 0;
				goto IL_0075;
			__obf_state_44_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0075;
			__obf_state_44_3:
				{
					if (num2 < _created.Count)
					{
						goto __obf_state_44_0;
					}
					return -1;
				}
			IL_0075:
				goto __obf_state_44_3;


		}

		private int FindCreatedBySource(Material source)
		{
			int num2 = default;
						goto __obf_state_45_default;
			__obf_state_45_default:
				num2 = 0;
				goto IL_0030;
			__obf_state_45_3:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0030;
			__obf_state_45_0:
				if ((UnityEngine.Object)(_created[num2].instance) != (UnityEngine.Object)(null))
				{
					return num2;
				}
				goto IL_003a;
			__obf_state_45_2:
				if ((object)_created[num2].source == source)
				{
					goto __obf_state_45_0;
				}
				goto IL_003a;
			__obf_state_45_4:
				{
					if (num2 < _created.Count)
					{
						goto __obf_state_45_2;
					}
					return -1;
				}
			IL_003a:
				goto __obf_state_45_3;
			IL_0030:
				goto __obf_state_45_4;


		}

		private static bool IsRuntimeInstance(Material material)
		{
			return ((UnityEngine.Object)(material)).GetInstanceID() < 0;
		}

		private static bool IsCopyOfWritten(Slot slot, Material material)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((UnityEngine.Object)(material)).name.Contains(" (PropBrightness)");
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((!Mathf.Approximately((((Material)(material)).GetFloat((TextureIntensityId))), (slot.lastWritten))) ? 4 : 3);
					break;
				default:
					num = ((!slot.hasWritten) ? 0 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private void EnsureCache()
		{
			int num = 1;
			Renderer renderer = default;
			Renderer[] array = default;
			int num2 = default;
			List<Renderer> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					renderer = array[num2];
					if (!(renderer is MeshRenderer))
					{
						num = 2;
						break;
					}
					goto IL_0037;
				case 5:
					list.Add(renderer);
					goto IL_00e7;
				case 6:
				{
					Renderer[] array2 = ((UnityEngine.Component)(this)).GetComponentsInChildren<Renderer>((((byte)(1))) != 0);
					list = new List<Renderer>(array2.Length);
					array = array2;
					num2 = 0;
					goto IL_0061;
				}
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0061;
				case 2:
					if (renderer is SkinnedMeshRenderer)
					{
						goto IL_0037;
					}
					goto IL_00e7;
				case 7:
					if ((UnityEngine.Object)(((UnityEngine.Component)(renderer)).GetComponentInParent<ScenePropBrightness>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) == (UnityEngine.Object)(this))
					{
						num = 5;
						break;
					}
					goto IL_00e7;
				default:
					if (_renderers != null)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					num = ((num2 < array.Length) ? 3 : 8);
					break;
				case 8:
					{
						_renderers = list.ToArray();
						_slots = new Slot[_renderers.Length][];
						return;
					}
					IL_00e7:
					num = 4;
					break;
					IL_0037:
					num = 7;
					break;
					IL_0061:
					num = 0;
					break;
				}
			}
		}

		private static Slot[] ResizeSlots(Slot[] slots, int count)
		{
			int num = 3;
			Slot[] array = default;
			int num4 = default;
			int num2 = default;
			int num8 = default;
			Slot[] array5 = default;
			Slot[] array2 = default;
			int num5 = default;
			Slot slot = default;
			int num3 = default;
			while (true)
			{
				int num9;
				Slot[] array3;
				int num6;
				object obj;
				switch (num)
				{
				case 4:
					num9 = Mathf.Min((slots.Length), (count));
					goto IL_0103;
				case 0:
				{
					Slot[] array4 = array;
					int num7 = num4;
					if (num4 >= num2)
					{
						num8 = num7;
						array5 = array4;
						num = 8;
					}
					else
					{
						num8 = num7;
						array5 = array4;
						num = 5;
					}
					break;
				}
				case 8:
					array3 = array5;
					num6 = num8;
					obj = new Slot();
					goto IL_012e;
				case 7:
					num9 = 0;
					goto IL_0103;
				case 6:
					array2[num5] = slot;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b3;
				case 1:
					if (num4 < count)
					{
						num = 0;
						break;
					}
					return array;
				case 5:
					array3 = array5;
					num6 = num8;
					obj = slots[num4];
					goto IL_012e;
				default:
					array = new Slot[count];
					num = ((slots == null) ? 7 : 4);
					break;
				case 2:
					{
						num2 = num3;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00b3;
					}
					IL_012e:
					slot = (Slot)obj;
					num5 = num6;
					array2 = array3;
					num = 6;
					break;
					IL_0103:
					num3 = num9;
					num = 2;
					break;
					IL_00b3:
					num = 1;
					break;
				}
			}
		}

		private static void DestroyMaterial(Material material)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (Application.isPlaying ? 3 : 0);
					continue;
				case 3:
					UnityEngine.Object.Destroy((UnityEngine.Object)(material));
					return;
				case 0:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(material));
					return;
				}
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}
	}
}
