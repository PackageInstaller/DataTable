namespace VGame.YIUI
{
	public static class NewbieGuidePickService
	{
		private static NewbieGuidePicker _picker;

		private static Action<NewbieGuidePickResult> _onPick;

		private static Action<NewbieGuidePickResult> _onHover;

		public static bool Picking { get; private set; }

		public static void Begin(Action<NewbieGuidePickResult> onPick, Action<NewbieGuidePickResult> onHover = null)
		{
						goto __obf_state_107_default;
			__obf_state_107_2:
				{
					GameObject gameObject = new GameObject("__NewbieGuidePicker__");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
					_picker = ((GameObject)(gameObject)).AddComponent<NewbieGuidePicker>();
					goto IL_001a;
				}
			__obf_state_107_default:
				_onPick = onPick;
				_onHover = onHover;
				NewbieGuidePickService.Picking = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				if ((UnityEngine.Object)(_picker) == (UnityEngine.Object)(null))
				{
					goto __obf_state_107_2;
				}
				goto IL_001a;
			__obf_state_107_1:
				{
					((Behaviour)(_picker)).enabled = (((byte)(1))) != 0;
					return;
				}
			IL_001a:
				goto __obf_state_107_1;


		}

		public static void End()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Behaviour)(_picker)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
				NewbieGuidePickService.Picking = (((byte)(0))) != 0;
				_onPick = null;
				_onHover = null;
				if ((UnityEngine.Object)(_picker) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal static void ReportHit(GameObject hit)
		{
			int num = 3;
			Action<NewbieGuidePickResult> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Action<NewbieGuidePickResult> onPick = _onPick;
					if (onPick == null)
					{
						action = onPick;
						num = 2;
					}
					else
					{
						action = onPick;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				default:
					if (!(UnityEngine.Object)(hit) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					action(NewbieGuidePickService.Resolve((GameObject)(hit)));
					return;
				}
			}
		}

		internal static void ReportHover(GameObject hovered)
		{
			if (_onHover == null)
			{
				return;
			}
			int num = 0;
			Action<NewbieGuidePickResult> action3 = default;
			Action<NewbieGuidePickResult> action = default;
			NewbieGuidePickResult obj = default;
			while (true)
			{
				Action<NewbieGuidePickResult> action2;
				NewbieGuidePickResult newbieGuidePickResult;
				switch (num)
				{
				case 1:
					action2 = action3;
					newbieGuidePickResult = default;
					goto IL_0073;
				case 2:
					action2 = action3;
					newbieGuidePickResult = NewbieGuidePickService.Resolve((GameObject)(hovered));
					goto IL_0073;
				case 3:
					{
						action(obj);
						return;
					}
					IL_0073:
					obj = newbieGuidePickResult;
					action = action2;
					num = 3;
					continue;
				}
				Action<NewbieGuidePickResult> onHover = _onHover;
				if (!(UnityEngine.Object)(hovered) != (UnityEngine.Object)(null))
				{
					action3 = onHover;
					num = 1;
				}
				else
				{
					action3 = onHover;
					num = 2;
				}
			}
		}

		private unsafe static NewbieGuidePickResult Resolve(GameObject hit)
		{
			int num = 0;
			NewbieGuidePickResult result = default;
			string panelName = default;
			string relativePath = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result.PanelName = panelName;
					result.RelativePath = relativePath;
					break;
				default:
					result = new NewbieGuidePickResult
					{
						Target = hit
					};
					if (NewbieGuidePickService.TryResolvePanelPath((Transform)(((GameObject)(hit)).transform), out panelName, out relativePath))
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return result;
		}

		public static bool TryResolvePanelPath(Transform t, out string panelName, out string relativePath)
		{
			int num = 10;
			Transform transform = default;
			UIBase uIBase = default;
			object obj = default;
			ref string reference = default;
			UIBindCDETable uIBindCDETable2 = default;
			UIBindCDETable uIBindCDETable = default;
			object obj2 = default;
			while (true)
			{
				ref string reference2;
				string text;
				switch (num)
				{
				case 3:
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto IL_004b;
					}
					num = 2;
					break;
				case 12:
					panelName = uIBase.GetType().Name;
					reference2 = ref relativePath;
					text = NewbieGuidePickService.BuildRelativePath((Transform)(uIBase.OwnerRectTransform), (Transform)(t));
					if (text == null)
					{
						obj = text;
						reference = ref reference2;
						num = 0;
						break;
					}
					goto IL_01e9;
				case 6:
					transform = ((Transform)(transform)).parent;
					goto IL_016e;
				case 2:
					uIBindCDETable2 = ((UnityEngine.Component)(transform)).GetComponent<UIBindCDETable>();
					if (!(UnityEngine.Object)(uIBindCDETable2) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_01a7;
				case 4:
					uIBindCDETable = uIBindCDETable2;
					goto IL_004b;
				case 9:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					uIBase = (UIBase)obj2;
					if (uIBase != null)
					{
						num = 11;
						break;
					}
					goto IL_013a;
				case 11:
					if (!(UnityEngine.Object)(uIBase.OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_013a;
				case 13:
					if (uIBindCDETable2.UIBase is BasePanel)
					{
						num = 4;
						break;
					}
					goto IL_01a7;
				default:
					panelName = null;
					relativePath = null;
					num = ((!(UnityEngine.Object)(t) == (UnityEngine.Object)(null)) ? 7 : 9);
					break;
				case 7:
					uIBindCDETable = null;
					transform = t;
					goto IL_016e;
				case 0:
					reference2 = ref reference;
					text = string.Empty;
					goto IL_01e9;
				case 1:
					{
						reference = (string)obj;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_016e:
					num = 3;
					break;
					IL_004b:
					obj2 = uIBindCDETable?.UIBase;
					num = 8;
					break;
					IL_01e9:
					obj = text;
					reference = ref reference2;
					num = 1;
					break;
					IL_013a:
					num = 5;
					break;
					IL_01a7:
					num = 6;
					break;
				}
			}
		}

		private static string BuildRelativePath(Transform root, Transform t)
		{
			Transform transform = default;
			List<string> list = default;
						goto __obf_state_108_default;
			__obf_state_108_2:
				if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					goto IL_0064;
				}
				goto __obf_state_108_6;
			__obf_state_108_1:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					return null;
				}
				goto __obf_state_108_0;
			__obf_state_108_3:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_108_2;
				}
				goto IL_0064;
			__obf_state_108_4:
				list = new List<string>();
				transform = t;
				goto IL_009c;
			__obf_state_108_default:
				if ((UnityEngine.Object)(t) == (UnityEngine.Object)(root))
				{
					return string.Empty;
				}
				goto __obf_state_108_4;
			__obf_state_108_6:
				list.Add(((UnityEngine.Object)(transform)).name);
				transform = ((Transform)(transform)).parent;
				goto IL_009c;
			__obf_state_108_0:
				{
					list.Reverse();
					return string.Join("/", list);
				}
			IL_009c:
				goto __obf_state_108_3;
			IL_0064:
				goto __obf_state_108_1;


		}
	}
}
