namespace VGame.YIUI
{
	[RequireComponent(typeof(RectTransform))]
	[DisallowMultipleComponent]
	public class VGameToggleGroup : UIBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public VGameToggleGroup <>4__this;

			public VGameToggle button;

			internal void <RegisterButton>b__0()
			{
				((VGameToggleGroup)(<>4__this)).OnButtonClicked((VGameToggle)(button), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		[SerializeField]
		private bool m_AllowSwitchOff;

		[SerializeField]
		private bool m_AllowMutilOn;

		private List<VGameToggle> m_Buttons = new List<VGameToggle>();

		private int m_SelectedIndex;

		private List<VGameToggle> m_VGameToggles = new List<VGameToggle>();

		private Action<int> _onSelectedChanged;

		private Func<int, bool> _beforeSelectChanged;

		public bool allowSwitchOff
		{
			get
			{
				return m_AllowSwitchOff;
			}
			set
			{
				m_AllowSwitchOff = value;
			}
		}

		public bool AllowMutilOn
		{
			get
			{
				return m_AllowMutilOn;
			}
			set
			{
				m_AllowMutilOn = value;
			}
		}

		public int SelectedIndex => m_SelectedIndex;

		public List<VGameToggle> VGameToggles => m_VGameToggles;

		protected override void Awake()
		{
			((VGameToggleGroup)(this)).RefreshButtons();
		}

		protected override void OnDestroy()
		{
			switch (0)
			{
			default:
			{
				List<VGameToggle>.Enumerator enumerator = m_Buttons.GetEnumerator();
				try
				{
					VGameToggle current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((UnityEventBase)(((Button)(current)).onClick)).RemoveAllListeners();
								break;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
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
								return;
							}
							break;
						}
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
			}
			}
		}

		public void OnSelectionChanged(Action<int> onSelectedChanged)
		{
			_onSelectedChanged = onSelectedChanged;
		}

		public void SetBeforeSelectChanged(Func<int, bool> beforeSelectChanged)
		{
			_beforeSelectChanged = beforeSelectChanged;
		}

		private void RegisterButton(VGameToggle button)
		{
			int num = 2;
			<>c__DisplayClass21_0 obj = default;
			VGameToggle vGameToggle = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					m_Buttons.Add(obj.button);
					if ((object)obj.button != null)
					{
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 1:
					if (m_Buttons.Contains(obj.button))
					{
						return;
					}
					num = 4;
					continue;
				case 5:
					vGameToggle.btnAudioId = 30014;
					goto IL_00ab;
				case 3:
					vGameToggle = obj.button;
					m_VGameToggles.Add(vGameToggle);
					if (vGameToggle.btnAudioId == 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ab;
				case 0:
					{
						((UnityEngine.Events.UnityEvent)(((Button)(obj.button)).onClick)).AddListener((UnityAction)(new UnityAction(obj.<RegisterButton>b__0)));
						return;
					}
					IL_00ab:
					num = 0;
					continue;
				}
				obj = new <>c__DisplayClass21_0();
				obj.<>4__this = this;
				obj.button = button;
				if ((UnityEngine.Object)(obj.button) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 1;
			}
		}

		private void OnButtonClicked(VGameToggle button, bool force = false)
		{
			int num = 10;
			int num2 = default;
			int num3 = default;
			Action<int> action2 = default;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 6:
					num = ((!((VGameToggleGroup)(this)).AllowMutilOn) ? 11 : 16);
					break;
				case 19:
					num = ((num2 >= m_Buttons.Count) ? 7 : 15);
					break;
				case 17:
					num3 = m_Buttons.IndexOf(button);
					if (!force)
					{
						num = 9;
						break;
					}
					goto IL_0216;
				case 1:
					if (!((VGameToggleGroup)(this)).allowSwitchOff)
					{
						return;
					}
					num = 14;
					break;
				case 15:
					((VGameToggleGroup)(this)).SetButtonSelected((Button)(m_Buttons[num2]), (((num2 == m_SelectedIndex) ? ((byte)1) : ((byte)0))) != 0);
					num2 += 1;
					goto IL_00b2;
				case 7:
				{
					Action<int> onSelectedChanged = _onSelectedChanged;
					if (onSelectedChanged == null)
					{
						action2 = onSelectedChanged;
						num = 12;
					}
					else
					{
						action2 = onSelectedChanged;
						num = 5;
					}
					break;
				}
				case 18:
					if (!_beforeSelectChanged(num3))
					{
						return;
					}
					goto IL_0216;
				case 0:
					m_SelectedIndex = num3;
					goto IL_0281;
				case 9:
					if (_beforeSelectChanged != null)
					{
						num = 18;
						break;
					}
					goto IL_0216;
				case 5:
					action2(m_SelectedIndex);
					return;
				case 16:
				{
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525)) << (num3 & ExprUtility.Add((-883016648), (883016679)));
					bool flag = (num4 & m_SelectedIndex) == num4;
					((VGameToggleGroup)(this)).SetButtonSelected((Button)(m_Buttons[num3]), ((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					m_SelectedIndex ^= num4;
					Action<int> onSelectedChanged2 = _onSelectedChanged;
					if (onSelectedChanged2 == null)
					{
						action = onSelectedChanged2;
						num = 4;
					}
					else
					{
						action = onSelectedChanged2;
						num = 13;
					}
					break;
				}
				case 8:
					m_SelectedIndex = num3;
					goto IL_0281;
				case 12:
					return;
				case 2:
					if (!m_Buttons.Contains(button))
					{
						return;
					}
					num = 17;
					break;
				case 14:
					m_SelectedIndex = -1;
					goto IL_0281;
				default:
					if ((UnityEngine.Object)(button) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 11:
					if (m_SelectedIndex != num3)
					{
						num = 8;
					}
					else
					{
						num = (force ? 0 : 1);
					}
					break;
				case 3:
					num2 = 0;
					goto IL_00b2;
				case 13:
					{
						action(m_SelectedIndex);
						return;
					}
					IL_0216:
					num = 6;
					break;
					IL_00b2:
					num = 19;
					break;
					IL_0281:
					num = 3;
					break;
				}
			}
		}

		private void SetButtonSelected(Button button, bool selected)
		{
			int num = 1;
			VGameToggle vGameToggle = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((VGameToggle)(vGameToggle)).isOn = ((selected ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 0:
					vGameToggle = button as VGameToggle;
					num = (((object)vGameToggle != null) ? 3 : 2);
					continue;
				case 2:
					((Selectable)(button)).interactable = ((((selected ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				if ((UnityEngine.Object)(button) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		public void RefreshButtons()
		{
			switch (0)
			{
			default:
			{
				List<VGameToggle>.Enumerator enumerator = m_Buttons.GetEnumerator();
				int num;
				try
				{
					VGameToggle current = default;
					while (true)
					{
						IL_008a:
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0032;
								}
								num = 1;
								continue;
							case 0:
								((UnityEventBase)(((Button)(current)).onClick)).RemoveAllListeners();
								break;
							}
							goto IL_008a;
							continue;
							end_IL_0032:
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
				num = 1;
				int num2 = default;
				VGameToggle[] array = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 >= array.Length)
						{
							return;
						}
						num = 0;
						continue;
					case 0:
					{
						VGameToggle vGameToggle = array[num2];
						((VGameToggleGroup)(this)).RegisterButton((VGameToggle)(vGameToggle));
						num2 += 1;
						break;
					}
					default:
						m_Buttons.Clear();
						m_VGameToggles.Clear();
						m_SelectedIndex = -1;
						array = ((UnityEngine.Component)(this)).GetComponentsInChildren<VGameToggle>((((byte)(1))) != 0);
						num2 = 0;
						break;
					}
					num = 2;
				}
			}
			}
		}

		public void SetSelectedIndex(int index)
		{
			int num = 7;
			int num4 = default;
			int num2 = default;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (index < 0)
					{
						goto IL_0163;
					}
					goto IL_01ec;
				case 0:
					((VGameToggleGroup)(this)).OnButtonClicked((VGameToggle)(m_Buttons[index]), (((byte)(1))) != 0);
					return;
				case 8:
					if (!((VGameToggleGroup)(this)).allowSwitchOff)
					{
						num = 5;
						break;
					}
					goto IL_01ec;
				case 3:
					((VGameToggleGroup)(this)).SetButtonSelected((Button)(m_Buttons[num4]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0222;
				case 15:
					num = ((num2 >= m_Buttons.Count) ? 9 : 14);
					break;
				case 1:
					UnityEngine.Debug.LogWarning(($"Invalid index: {index}, button count: {m_Buttons.Count}"));
					return;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0222;
				case 10:
					return;
				case 6:
					if (num4 >= m_Buttons.Count)
					{
						return;
					}
					num = 3;
					break;
				case 13:
					index = Math.Max(index, 0);
					num2 = 0;
					goto IL_0197;
				case 16:
				{
					m_SelectedIndex = index;
					Action<int> onSelectedChanged = _onSelectedChanged;
					if (onSelectedChanged == null)
					{
						action = onSelectedChanged;
						num = 10;
					}
					else
					{
						action = onSelectedChanged;
						num = 11;
					}
					break;
				}
				case 9:
					if (m_SelectedIndex != index)
					{
						num = 16;
						break;
					}
					return;
				default:
					num = ((!((VGameToggleGroup)(this)).AllowMutilOn) ? 8 : 13);
					break;
				case 2:
					if (index < m_Buttons.Count)
					{
						num = 12;
						break;
					}
					goto IL_0163;
				case 14:
				{
					int num3 = ExprUtility.ShiftLeft((1), (ExprUtility.And((num2), (31))));
					((VGameToggleGroup)(this)).SetButtonSelected((Button)(m_Buttons[num2]), (((ExprUtility.And((num3), (index)) == num3) ? ((byte)1) : ((byte)0))) != 0);
					num2 += 1;
					goto IL_0197;
				}
				case 12:
					num = ((index >= 0) ? 0 : 4);
					break;
				case 11:
					{
						action(m_SelectedIndex);
						return;
					}
					IL_01ec:
					num = 2;
					break;
					IL_0222:
					num = 6;
					break;
					IL_0163:
					num = 1;
					break;
					IL_0197:
					num = 15;
					break;
				}
			}
		}
	}
}
