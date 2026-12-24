namespace VGame
{
	[DefaultExecutionOrder(10100)]
	public class ScenePropBrightnessManager : VGameSceneComponentBase
	{
		public enum EBrightnessMode
		{
			[InspectorName("倍率(材质原值×数值)")]
			Multiply,
			[InspectorName("覆盖(直接设为数值)")]
			Override
		}

		[Serializable]
		public class PropRule
		{
			[Tooltip("四位编码（如 1025）或道具名（如 Book01_1008）")]
			public string key;

			public EBrightnessMode mode;

			[Range(0f, 10f)]
			public float value = 1908845755;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public string key;

			internal bool <SetRule>b__0(PropRule r)
			{
				int num = ((r != null) ? 0 : 1);
				object obj2 = default;
				object a = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 2:
						obj = null;
						goto IL_0075;
					case 4:
						obj = ((string)obj2).Trim();
						goto IL_0075;
					case 3:
						return string.Equals((string)a, key, (StringComparison)5);
					case 1:
						{
							return (byte)(0) != 0;
						}
						IL_0075:
						a = obj;
						num = 3;
						continue;
					}
					string text = r.key;
					if (text == null)
					{
						obj2 = text;
						num = 2;
					}
					else
					{
						obj2 = text;
						num = 4;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public string key;

			internal bool <RemoveRule>b__0(PropRule r)
			{
				int num = ((r != null) ? 4 : 3);
				object a = default;
				object obj2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 1:
						return string.Equals((string)a, key, (StringComparison)5);
					case 2:
						obj = ((string)obj2).Trim();
						goto IL_0075;
					case 0:
						obj = null;
						goto IL_0075;
					case 3:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0075:
						a = obj;
						num = 1;
						continue;
					}
					string text = r.key;
					if (text == null)
					{
						obj2 = text;
						num = 0;
					}
					else
					{
						obj2 = text;
						num = 2;
					}
				}
			}
		}

		[SerializeField]
		private int _priority;

		[Tooltip("按道具编码或道具名匹配；未设置的道具保持材质原样")]
		public List<PropRule> rules = new List<PropRule>();

		private static readonly List<ScenePropBrightnessManager> s_Managers = new List<ScenePropBrightnessManager>();

		private static readonly List<ScenePropBrightness> s_Props = new List<ScenePropBrightness>();

		private readonly Dictionary<string, PropRule> _ruleMap = new Dictionary<string, PropRule>(StringComparer.OrdinalIgnoreCase);

		private int _appliedHash;

		public override EVGameSceneComponentType ComponentType { get; } = (EVGameSceneComponentType)6;

		private string StatusDisplay
		{
			get
			{
				switch (0)
				{
				default:
					if ((object)ScenePropBrightnessManager.Active != this)
					{
						return "未生效";
					}
					return "生效中";
				}
			}
		}

		private int RegisteredPropCount => s_Props.Count;

		private bool NoPropRegistered
		{
			get
			{
								goto __obf_state_46_default;
				__obf_state_46_3:
					if ((object)ScenePropBrightnessManager.Active == this)
					{
						goto __obf_state_46_1;
					}
					goto IL_0043;
				__obf_state_46_default:
					if (Application.isPlaying)
					{
						goto __obf_state_46_3;
					}
					goto IL_0043;
				__obf_state_46_1:
					return s_Props.Count == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_46_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0043:
					goto __obf_state_46_0;


			}
		}

		public static ScenePropBrightnessManager Active { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			s_Managers.Clear();
			s_Props.Clear();
			Active = null;
		}

		protected override void EnableAction()
		{
						goto __obf_state_47_default;
			__obf_state_47_default:
				if (!s_Managers.Contains(this))
				{
					goto __obf_state_47_2;
				}
				goto IL_003e;
			__obf_state_47_2:
				s_Managers.Add(this);
				goto IL_003e;
			__obf_state_47_1:
				{
					ScenePropBrightnessManager.RefreshActive();
					return;
				}
			IL_003e:
				goto __obf_state_47_1;


		}

		protected override void DisableAction()
		{
			s_Managers.Remove(this);
			ScenePropBrightnessManager.RefreshActive();
		}

		protected override void OnUpdate()
		{
						goto __obf_state_48_default;
			__obf_state_48_0:
				if (((ScenePropBrightnessManager)(this)).ComputeHash() != _appliedHash)
				{
					goto __obf_state_48_2;
				}
				return;
			__obf_state_48_default:
				if ((object)ScenePropBrightnessManager.Active == this)
				{
					goto __obf_state_48_0;
				}
				return;
			__obf_state_48_2:
				((ScenePropBrightnessManager)(this)).ApplyAll();
				return;


		}

		private void LateUpdate()
		{
			int num2 = default;
			ScenePropBrightness scenePropBrightness = default;
						goto __obf_state_49_default;
			__obf_state_49_4:
				num2 = ExprUtility.Subtract((s_Props.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0068;
			__obf_state_49_5:
				if (_ruleMap.Count == 0)
				{
					return;
				}
				goto __obf_state_49_4;
			__obf_state_49_2:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0068;
			__obf_state_49_default:
				if ((object)ScenePropBrightnessManager.Active != this)
				{
					return;
				}
				goto __obf_state_49_5;
			__obf_state_49_1:
				((ScenePropBrightness)(scenePropBrightness)).CheckMaterialChanged();
				goto IL_0070;
			__obf_state_49_3:
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_49_0;
				}
				return;
			__obf_state_49_0:
				{
					scenePropBrightness = s_Props[num2];
					if ((UnityEngine.Object)(scenePropBrightness) != (UnityEngine.Object)(null))
					{
						goto __obf_state_49_1;
					}
					goto IL_0070;
				}
			IL_0068:
				goto __obf_state_49_3;
			IL_0070:
				goto __obf_state_49_2;


		}

		public override void Apply()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((object)ScenePropBrightnessManager.Active == this)
					{
						break;
					}
					return;
				case 1:
					((ScenePropBrightnessManager)(this)).ApplyAll();
					return;
				}
				num = 1;
			}
		}

		public void SetRule(string key, float value, EBrightnessMode mode = EBrightnessMode.Multiply)
		{
			<>c__DisplayClass27_0 obj = default;
			PropRule propRule = default;
						goto __obf_state_50_default;
			__obf_state_50_2:
				obj.key = obj.key.Trim();
				propRule = rules.Find(obj.<SetRule>b__0);
				if (propRule == null)
				{
					goto __obf_state_50_0;
				}
				goto IL_00a1;
			__obf_state_50_0:
				propRule = new PropRule
				{
					key = obj.key
				};
				rules.Add(propRule);
				goto IL_00a1;
			__obf_state_50_default:
				obj = new <>c__DisplayClass27_0();
				obj.key = key;
				if (!string.IsNullOrWhiteSpace(obj.key))
				{
					goto __obf_state_50_2;
				}
				return;
			__obf_state_50_1:
				{
					propRule.mode = mode;
					propRule.value = value;
					((VGameSceneComponentBase)(this)).Apply();
					return;
				}
			IL_00a1:
				goto __obf_state_50_1;


		}

		public bool RemoveRule(string key)
		{
			int num = 2;
			int num2 = default;
			<>c__DisplayClass28_0 obj = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = num2;
					((VGameSceneComponentBase)(this)).Apply();
					goto IL_00c3;
				case 0:
					return (byte)(0) != 0;
				case 3:
					obj.key = obj.key.Trim();
					num3 = rules.RemoveAll(obj.<RemoveRule>b__0);
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num2 = num3;
						num = 4;
						break;
					}
					goto IL_00c3;
				default:
					obj = new <>c__DisplayClass28_0();
					obj.key = key;
					num = (string.IsNullOrWhiteSpace(obj.key) ? 0 : 3);
					break;
				case 1:
					{
						return num2 > ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00c3:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public static void RefreshAll()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ScenePropBrightnessManager)(ScenePropBrightnessManager.Active)).ApplyAll();
					return;
				default:
					num = ((UnityEngine.Object)(ScenePropBrightnessManager.Active) != (UnityEngine.Object)(null) ? 0 : 2);
					break;
				case 2:
					ScenePropBrightnessManager.RefreshProps((ScenePropBrightnessManager)(null));
					return;
				}
			}
		}

		internal static void RegisterProp(ScenePropBrightness prop)
		{
						goto __obf_state_51_default;
			__obf_state_51_default:
				if (!s_Props.Contains(prop))
				{
					goto __obf_state_51_1;
				}
				goto IL_0029;
			__obf_state_51_1:
				s_Props.Add(prop);
				goto IL_0029;
			__obf_state_51_2:
				{
					((ScenePropBrightness)(prop)).Refresh((ScenePropBrightnessManager)(ScenePropBrightnessManager.Active));
					return;
				}
			IL_0029:
				goto __obf_state_51_2;


		}

		internal static void UnregisterProp(ScenePropBrightness prop)
		{
			s_Props.Remove(prop);
		}

		internal unsafe void Resolve(ScenePropBrightness prop, out bool isOverride, out float value)
		{
			int num = 2;
			PropRule propRule = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					isOverride = propRule.mode == (EBrightnessMode)ExprUtility.Xor((-2097817526), (-2097817525));
					value = propRule.value;
					return;
				default:
					num = (((ScenePropBrightnessManager)(this)).TryGetRule((ScenePropBrightness)(prop), out *(ScenePropBrightnessManager.PropRule*)((UIntPtr)(&propRule))) ? 0 : 1);
					break;
				case 1:
					isOverride = (byte)(0) != 0;
					value = 1908845755;
					return;
				}
			}
		}

		private static void RefreshActive()
		{
			int num = 3;
			int num2 = default;
			ScenePropBrightnessManager scenePropBrightnessManager2 = default;
			ScenePropBrightnessManager scenePropBrightnessManager = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 10 : 9);
					break;
				case 2:
					if (((Behaviour)(scenePropBrightnessManager2)).isActiveAndEnabled)
					{
						num = 11;
						break;
					}
					goto IL_007c;
				case 8:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00e5;
				case 10:
					scenePropBrightnessManager2 = s_Managers[num2];
					num = ((UnityEngine.Object)(scenePropBrightnessManager2) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 9:
					if ((object)scenePropBrightnessManager == ScenePropBrightnessManager.Active)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					ScenePropBrightnessManager.Active = (ScenePropBrightnessManager)(scenePropBrightnessManager);
					num = ((!(UnityEngine.Object)(scenePropBrightnessManager) != (UnityEngine.Object)(null)) ? 4 : 0);
					break;
				case 1:
					s_Managers.RemoveAt(num2);
					goto IL_007c;
				case 11:
					if (!(UnityEngine.Object)(scenePropBrightnessManager) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0084;
				default:
					scenePropBrightnessManager = null;
					num2 = s_Managers.Count - (1);
					goto IL_00e5;
				case 5:
					if (scenePropBrightnessManager2._priority <= scenePropBrightnessManager._priority)
					{
						goto IL_007c;
					}
					goto IL_0084;
				case 0:
					((ScenePropBrightnessManager)(scenePropBrightnessManager)).ApplyAll();
					return;
				case 4:
					{
						ScenePropBrightnessManager.RefreshProps((ScenePropBrightnessManager)(null));
						return;
					}
					IL_007c:
					num = 8;
					break;
					IL_0084:
					scenePropBrightnessManager = scenePropBrightnessManager2;
					goto IL_007c;
					IL_00e5:
					num = 7;
					break;
				}
			}
		}

		private void ApplyAll()
		{
			((ScenePropBrightnessManager)(this)).RebuildRuleMap();
			_appliedHash = ((ScenePropBrightnessManager)(this)).ComputeHash();
			ScenePropBrightnessManager.RefreshProps((ScenePropBrightnessManager)(this));
		}

		private static void RefreshProps(ScenePropBrightnessManager manager)
		{
			int num = 5;
			int num2 = default;
			ScenePropBrightness scenePropBrightness = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					break;
				case 0:
					s_Props.RemoveAt(num2);
					goto IL_0048;
				case 3:
					num2 -= 1;
					goto IL_00aa;
				case 4:
					scenePropBrightness = s_Props[num2];
					num = ((UnityEngine.Object)(scenePropBrightness) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 1:
					((ScenePropBrightness)(scenePropBrightness)).Refresh((ScenePropBrightnessManager)(manager));
					goto IL_0048;
				default:
					{
						num2 = ExprUtility.Subtract((s_Props.Count), (1));
						goto IL_00aa;
					}
					IL_0048:
					num = 3;
					break;
					IL_00aa:
					num = 2;
					break;
				}
			}
		}

		private bool TryGetRule(ScenePropBrightness prop, out PropRule rule)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					rule = null;
					num = ((_ruleMap.Count == 0) ? 4 : 6);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					if (_ruleMap.TryGetValue(((ScenePropBrightness)(prop)).PropCode, out rule))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				case 0:
					num = (string.IsNullOrEmpty(((ScenePropBrightness)(prop)).PropName) ? 1 : 7);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					if (!string.IsNullOrEmpty(((ScenePropBrightness)(prop)).PropCode))
					{
						num = 3;
						break;
					}
					goto IL_002e;
				case 7:
					return _ruleMap.TryGetValue(((ScenePropBrightness)(prop)).PropName, out rule);
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_002e:
					num = 0;
					break;
				}
			}
		}

		private void RebuildRuleMap()
		{
			int num2 = default;
			string text2 = default;
			PropRule propRule = default;
						goto __obf_state_52_default;
			__obf_state_52_1:
				if (num2 >= rules.Count)
				{
					return;
				}
				goto __obf_state_52_6;
			__obf_state_52_3:
				_ruleMap[text2] = propRule;
				goto IL_00e6;
			__obf_state_52_0:
				{
					string text = propRule.key.Trim();
					_ruleMap[text] = propRule;
					text2 = ScenePropBrightness.NormalizeCode((string)(text));
					if (text2 != text)
					{
						goto __obf_state_52_2;
					}
					goto IL_00e6;
				}
			__obf_state_52_7:
				if (!string.IsNullOrWhiteSpace(propRule.key))
				{
					goto __obf_state_52_0;
				}
				goto IL_00e6;
			__obf_state_52_4:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00fe;
			__obf_state_52_default:
				_ruleMap.Clear();
				if (rules == null)
				{
					return;
				}
				goto __obf_state_52_4;
			__obf_state_52_2:
				if (!_ruleMap.ContainsKey(text2))
				{
					goto __obf_state_52_3;
				}
				goto IL_00e6;
			__obf_state_52_6:
				propRule = rules[num2];
				if (propRule != null)
				{
					goto __obf_state_52_7;
				}
				goto IL_00e6;
			__obf_state_52_5:
				{
					num2 += 1;
					goto IL_00fe;
				}
			IL_00fe:
				goto __obf_state_52_1;
			IL_00e6:
				goto __obf_state_52_5;


		}

		private int ComputeHash()
		{
			int num = 2;
			int num2 = default;
			int num5 = default;
			PropRule propRule = default;
			int num6 = default;
			int num7 = default;
			int num4 = default;
			while (true)
			{
				int num8;
				int num9;
				switch (num)
				{
				case 8:
					num2 += 1;
					goto IL_0032;
				case 7:
					num8 = num5;
					num9 = propRule.key.GetHashCode();
					goto IL_0164;
				case 0:
					num4 = ExprUtility.Add((num6), (num7));
					num4 = (int)(num4 * (31) + propRule.mode);
					num4 = num4 * ExprUtility.Add((-883016648), (883016679)) + propRule.value.GetHashCode();
					goto IL_00c8;
				default:
					num4 = 17;
					if (rules != null)
					{
						num = 6;
						break;
					}
					return num4;
				case 1:
					if (num2 < rules.Count)
					{
						num = 5;
						break;
					}
					return num4;
				case 4:
					num8 = num5;
					num9 = 0;
					goto IL_0164;
				case 6:
					num2 = 0;
					goto IL_0032;
				case 3:
				{
					int num3 = num4 * (31);
					if (propRule.key == null)
					{
						num5 = num3;
						num = 4;
					}
					else
					{
						num5 = num3;
						num = 7;
					}
					break;
				}
				case 5:
					{
						propRule = rules[num2];
						if (propRule != null)
						{
							num = 3;
							break;
						}
						goto IL_00c8;
					}
					IL_0032:
					num = 1;
					break;
					IL_00c8:
					num = 8;
					break;
					IL_0164:
					num7 = num9;
					num6 = num8;
					num = 0;
					break;
				}
			}
		}
	}
}
