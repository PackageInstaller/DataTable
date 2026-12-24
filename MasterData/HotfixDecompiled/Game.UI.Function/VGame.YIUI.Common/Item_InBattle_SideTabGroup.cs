namespace VGame.YIUI.Common
{
	public sealed class Item_InBattle_SideTabGroup : Item_InBattle_SideTabGroupBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public int idx;

			public Item_InBattle_SideTabGroup <>4__this;

			internal void <HookGuideClickNotify>b__0()
			{
				((Item_InBattle_SideTabGroup)(<>4__this)).NotifyGuideTabClicked((idx));
			}
		}

		private readonly List<Item_Inbattle_SideTab> _tabItems = new List<Item_Inbattle_SideTab>();

		private readonly List<Item_InBattle_SideTabData> _tabDatas = new List<Item_InBattle_SideTabData>();

		private int _selectedIndex = -1;

		private bool _isRight;

		private Action<int> _onSelectionChanged;

		private string _hostPanelName;

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
			_onSelectionChanged = null;
		}

		public void Init(bool isRight, IList<Item_InBattle_SideTabData> tabDatas, int initialIndex, Action<int> onSelectionChanged)
		{
			int num = 8;
			Item_InBattle_SideTabGroup item_InBattle_SideTabGroup3 = default;
			int num5 = default;
			Item_InBattle_SideTabGroup item_InBattle_SideTabGroup = default;
			int num3 = default;
			while (true)
			{
				Item_InBattle_SideTabGroup item_InBattle_SideTabGroup2;
				int num4;
				switch (num)
				{
				default:
					_isRight = isRight;
					_onSelectionChanged = onSelectionChanged;
					_selectedIndex = -1;
					if (!isRight)
					{
						item_InBattle_SideTabGroup3 = this;
						num = 2;
					}
					else
					{
						item_InBattle_SideTabGroup3 = this;
						num = 10;
					}
					break;
				case 3:
					((UIBase)(((Item_InBattle_SideTabGroupBase)(this)).u_UIItem_Inbattle_SideTab)).SetActive((((byte)(0))) != 0);
					((Transform)(((Item_InBattle_SideTabGroupBase)(this)).u_UIItem_Inbattle_SideTab.OwnerRectTransform)).SetParent((Transform)(OwnerRectTransform), (((byte)(0))) != 0);
					goto IL_01bc;
				case 9:
					_tabDatas.Add(tabDatas[num5]);
					num5 += 1;
					goto IL_01c7;
				case 7:
				{
					RectTransform rectTransform = ((Item_InBattle_SideTabGroupBase)(this)).u_ComListRectTransform;
					YIUIMatchUIElementHelper.MatchUIElement((List<Item_InBattle_SideTabData>)(_tabDatas), (List<Item_Inbattle_SideTab>)(_tabItems), (Func<int, Item_Inbattle_SideTab>)(new Func<int, Item_Inbattle_SideTab>(CreateTab)), (Action<Item_InBattle_SideTabData, Item_Inbattle_SideTab, int>)(new Action<Item_InBattle_SideTabData, Item_Inbattle_SideTab, int>(SetTabData)), (RectTransform)(rectTransform));
					((VGameToggleGroup)(((Item_InBattle_SideTabGroupBase)(this)).u_ComItem_InBattle_SideTabGroupVGameToggleGroup)).RefreshButtons();
					((VGameToggleGroup)(((Item_InBattle_SideTabGroupBase)(this)).u_ComItem_InBattle_SideTabGroupVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnGroupSelectionChanged)));
					((Item_InBattle_SideTabGroup)(this)).HookGuideClickNotify();
					if (_tabItems.Count == 0)
					{
						return;
					}
					num = 5;
					break;
				}
				case 1:
					if (((Item_InBattle_SideTabGroupBase)(this)).u_UIItem_Inbattle_SideTab != null)
					{
						num = 3;
						break;
					}
					goto IL_01bc;
				case 10:
					item_InBattle_SideTabGroup2 = item_InBattle_SideTabGroup3;
					num4 = 1;
					goto IL_0243;
				case 4:
					if (num5 < tabDatas.Count)
					{
						num = 9;
						break;
					}
					goto IL_0189;
				case 0:
					num5 = 0;
					goto IL_01c7;
				case 2:
					item_InBattle_SideTabGroup2 = item_InBattle_SideTabGroup3;
					num4 = 0;
					goto IL_0243;
				case 6:
					((Item_InBattle_SideTabGroupBase)(item_InBattle_SideTabGroup)).ApplyStateLeft((Item_InBattle_SideTabGroupBase.ELeft)(num3));
					_tabDatas.Clear();
					if (tabDatas != null)
					{
						num = 0;
						break;
					}
					goto IL_0189;
				case 5:
					{
						int num2 = Mathf.Clamp((initialIndex), (0), (ExprUtility.Subtract((_tabItems.Count), (1))));
						((VGameToggleGroup)(((Item_InBattle_SideTabGroupBase)(this)).u_ComItem_InBattle_SideTabGroupVGameToggleGroup)).SetSelectedIndex((num2));
						return;
					}
					IL_01c7:
					num = 4;
					break;
					IL_0189:
					num = 1;
					break;
					IL_0243:
					num3 = num4;
					item_InBattle_SideTabGroup = item_InBattle_SideTabGroup2;
					num = 6;
					break;
					IL_01bc:
					num = 7;
					break;
				}
			}
		}

		private void HookGuideClickNotify()
		{
			int num = 1;
			int num2 = default;
			<>c__DisplayClass10_0 obj2 = default;
			VGameToggle vGameToggle = default;
			object obj3 = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (num2 >= _tabItems.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 7:
					obj2.idx = num2;
					((UnityEngine.Events.UnityEvent)(((Button)(vGameToggle)).onClick)).AddListener((UnityAction)(new UnityAction(obj2.<HookGuideClickNotify>b__0)));
					goto IL_008d;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006e;
				case 0:
					vGameToggle = (VGameToggle)obj3;
					if (!(UnityEngine.Object)(vGameToggle) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_008d;
				case 5:
				{
					obj2 = new <>c__DisplayClass10_0();
					obj2.<>4__this = this;
					Item_Inbattle_SideTab item_Inbattle_SideTab2 = _tabItems[num2];
					if (item_Inbattle_SideTab2 == null)
					{
						item_Inbattle_SideTab = item_Inbattle_SideTab2;
						num = 4;
					}
					else
					{
						item_Inbattle_SideTab = item_Inbattle_SideTab2;
						num = 6;
					}
					continue;
				}
				case 4:
					obj = null;
					break;
				case 2:
					num2 += 1;
					goto IL_006e;
				case 6:
					{
						obj = ((Item_Inbattle_SideTabBase)(item_Inbattle_SideTab)).u_ComItem_Inbattle_SideTabVGameToggle;
						break;
					}
					IL_008d:
					num = 2;
					continue;
					IL_006e:
					num = 3;
					continue;
				}
				obj3 = obj;
				num = 0;
			}
		}

		private unsafe void NotifyGuideTabClicked(int idx)
		{
			int num = 3;
			string name = default;
			string text3 = default;
			string text2 = default;
			object obj = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					name = _tabDatas[idx].Name;
					text3 = (idx + ExprUtility.Xor((-2097817526), (-2097817525))).ToString();
					text2 = ((Item_InBattle_SideTabGroup)(this)).GetHostPanelName();
					obj = (_isRight ? "@right" : "@left");
					num = 0;
					break;
				case 1:
					if (idx < _tabDatas.Count)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (idx < 0)
					{
						return;
					}
					num = 1;
					break;
				case 0:
				{
					string text = (string)obj;
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
					try
					{
						switch (0)
						{
						}
						Item_InBattle_SideTabGroup.AppendGuideKeyCandidates((List<string>)(list), (string)(name), (string)(text2), (string)(text));
						Item_InBattle_SideTabGroup.AppendGuideKeyCandidates((List<string>)(list), (string)(text3), (string)(text2), (string)(text));
						GuideSpecialTargetUtil.TryNotifyWaitEvent((EGuideSpecialTargetType)(ExprUtility.Multiply((-818345809), (899085515))), (List<string>)(list));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private static void AppendGuideKeyCandidates(List<string> candidates, string tabParam, string host, string side)
		{
						goto __obf_state_1261_default;
			__obf_state_1261_default:
				if (string.IsNullOrEmpty(tabParam))
				{
					return;
				}
				goto __obf_state_1261_1;
			__obf_state_1261_0:
				candidates.Add(ZString.Concat((string)(host), (string)(":"), (string)(tabParam), (string)(side)));
				candidates.Add(ZString.Concat((string)(host), (string)(":"), (string)(tabParam)));
				goto IL_0030;
			__obf_state_1261_1:
				if (!string.IsNullOrEmpty(host))
				{
					goto __obf_state_1261_0;
				}
				goto IL_0030;
			__obf_state_1261_3:
				{
					candidates.Add(ZString.Concat((string)(tabParam), (string)(side)));
					candidates.Add(tabParam);
					return;
				}
			IL_0030:
				goto __obf_state_1261_3;


		}

		private Item_Inbattle_SideTab CreateTab(int idx)
		{
			return YIUIFactory.Instantiate<Item_Inbattle_SideTab>((RectTransform)(((Item_InBattle_SideTabGroupBase)(this)).u_ComListRectTransform));
		}

		private void SetTabData(Item_InBattle_SideTabData data, Item_Inbattle_SideTab item, int idx)
		{
			((Item_Inbattle_SideTab)(item)).SetData((string)(data.Name), (string)(data.Icon), (((idx == _selectedIndex) ? ((byte)1) : ((byte)0))) != 0, ((_isRight ? ((byte)1) : ((byte)0))) != 0);
		}

		private unsafe void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			string text = default;
						goto __obf_state_1262_default;
			__obf_state_1262_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1262_1;
			__obf_state_1262_1:
				if (evt.Type != (EGuideSpecialTargetType)(700101))
				{
					return;
				}
				goto __obf_state_1262_3;
			__obf_state_1262_3:
				if (!((Item_InBattle_SideTabGroup)(this)).TryTakeGuideTabParam((string)(evt.Param), out text))
				{
					return;
				}
				goto __obf_state_1262_0;
			__obf_state_1262_0:
				evt.Result = ((Item_InBattle_SideTabGroup)(this)).GetTabRectForGuide((string)(text));
				return;


		}

		private bool TryTakeGuideTabParam(string param, out string tabParam)
		{
			int num = 10;
			bool flag = default;
			string text = default;
			int num3 = default;
			string a = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					flag = (byte)(1) != 0;
					goto IL_01c2;
				case 13:
					num = ((text.Length == 0) ? 15 : 11);
					break;
				case 6:
					return (byte)(0) != 0;
				case 12:
				{
					string a2 = text.Substring(0, num3).Trim();
					text = text.Substring(num3 + ExprUtility.Xor((-2097817526), (-2097817525))).Trim();
					if (!string.Equals(a2, ((Item_InBattle_SideTabGroup)(this)).GetHostPanelName(), (StringComparison)(4)))
					{
						num = 5;
						break;
					}
					goto IL_0280;
				}
				case 0:
					a = text.Substring(num2 + (1)).Trim();
					text = text.Substring(0, num2).Trim();
					num = ((!string.Equals(a, "right", (StringComparison)5)) ? 1 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					text = param.Trim();
					num3 = text.IndexOf((char)(58));
					if (num3 >= 0)
					{
						num = 12;
						break;
					}
					goto IL_0280;
				case 8:
					if (flag != _isRight)
					{
						num = 7;
						break;
					}
					goto IL_0232;
				case 9:
					return (byte)(0) != 0;
				case 14:
					num2 = text.IndexOf((char)64);
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_0232;
				case 15:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					flag = (byte)(0) != 0;
					goto IL_01c2;
				default:
					tabParam = null;
					num = (string.IsNullOrEmpty(param) ? 9 : 3);
					break;
				case 1:
					num = ((!string.Equals(a, "left", (StringComparison)5)) ? 6 : 2);
					break;
				case 11:
					{
						tabParam = text;
						return (byte)(1) != 0;
					}
					IL_01c2:
					num = 8;
					break;
					IL_0280:
					num = 14;
					break;
					IL_0232:
					num = 13;
					break;
				}
			}
		}

		private string GetHostPanelName()
		{
			int num = 3;
			Transform transform = default;
			UIBindCDETable uIBindCDETable = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					uIBindCDETable = ((UnityEngine.Component)(transform)).GetComponent<UIBindCDETable>();
					if ((UnityEngine.Object)(uIBindCDETable) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0048;
				case 8:
					transform = ((Transform)(OwnerRectTransform)).parent;
					goto IL_011f;
				case 0:
					return _hostPanelName;
				case 5:
					_hostPanelName = uIBindCDETable.ResName;
					return _hostPanelName;
				default:
					num = (string.IsNullOrEmpty(_hostPanelName) ? 1 : 0);
					break;
				case 7:
					if (uIBindCDETable.UIBase is BasePanel)
					{
						num = 5;
						break;
					}
					goto IL_0048;
				case 1:
					if (!(UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return null;
				case 2:
					{
						transform = ((Transform)(transform)).parent;
						goto IL_011f;
					}
					IL_011f:
					num = 6;
					break;
					IL_0048:
					num = 2;
					break;
				}
			}
		}

		private RectTransform GetTabRectForGuide(string param)
		{
			int num = 10;
			int num2 = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = (string.Equals(_tabDatas[num2].Name, param, (StringComparison)(4)) ? 6 : 2);
					break;
				case 5:
					if (num2 < _tabDatas.Count)
					{
						num = 9;
						break;
					}
					goto IL_011b;
				case 8:
					if (int.TryParse(param, out result))
					{
						num = 4;
						break;
					}
					goto IL_0157;
				case 4:
					if (result >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0157;
				case 3:
					if (result > _tabItems.Count)
					{
						goto IL_0157;
					}
					num = 1;
					break;
				case 9:
					if (num2 >= _tabItems.Count)
					{
						goto IL_011b;
					}
					num = 7;
					break;
				default:
					if (string.IsNullOrEmpty(param))
					{
						return null;
					}
					num = 0;
					break;
				case 0:
					num2 = 0;
					goto IL_013e;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_013e;
				case 6:
					return ((Item_InBattle_SideTabGroup)(this)).GetActiveTabRect((num2));
				case 1:
					{
						return ((Item_InBattle_SideTabGroup)(this)).GetActiveTabRect((result - (1)));
					}
					IL_013e:
					num = 5;
					break;
					IL_011b:
					num = 8;
					break;
					IL_0157:
					return null;
				}
			}
		}

		private RectTransform GetActiveTabRect(int idx)
		{
			int num = 3;
			Item_Inbattle_SideTab item_Inbattle_SideTab = default;
			RectTransform rectTransform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = null;
					goto IL_0092;
				case 1:
					obj = item_Inbattle_SideTab.OwnerRectTransform;
					goto IL_0092;
				case 0:
					rectTransform = (RectTransform)obj2;
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0062;
				case 4:
					{
						if (!((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
						{
							goto IL_0062;
						}
						return rectTransform;
					}
					IL_0092:
					obj2 = obj;
					num = 0;
					continue;
					IL_0062:
					return null;
				}
				Item_Inbattle_SideTab item_Inbattle_SideTab2 = _tabItems[idx];
				if (item_Inbattle_SideTab2 == null)
				{
					item_Inbattle_SideTab = item_Inbattle_SideTab2;
					num = 2;
				}
				else
				{
					item_Inbattle_SideTab = item_Inbattle_SideTab2;
					num = 1;
				}
			}
		}

		public void OnGroupSelectionChanged(int idx)
		{
			int num = 3;
			int num2 = default;
			Action<int> action = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= _tabItems.Count) ? 0 : 7);
					break;
				case 5:
					_selectedIndex = idx;
					num2 = 0;
					goto IL_00d1;
				case 2:
					return;
				default:
					if (idx != _selectedIndex)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					num2 += 1;
					goto IL_00d1;
				case 0:
				{
					Action<int> onSelectionChanged = _onSelectionChanged;
					if (onSelectionChanged == null)
					{
						action = onSelectionChanged;
						num = 2;
					}
					else
					{
						action = onSelectionChanged;
						num = 1;
					}
					break;
				}
				case 6:
					((Item_Inbattle_SideTab)(item_Inbattle_SideTab)).SetSelected((((num2 == idx) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00dd;
				case 7:
					item_Inbattle_SideTab = _tabItems[num2];
					if (item_Inbattle_SideTab != null)
					{
						num = 6;
						break;
					}
					goto IL_00dd;
				case 1:
					{
						action(idx);
						return;
					}
					IL_00dd:
					num = 8;
					break;
					IL_00d1:
					num = 4;
					break;
				}
			}
		}
	}
}
