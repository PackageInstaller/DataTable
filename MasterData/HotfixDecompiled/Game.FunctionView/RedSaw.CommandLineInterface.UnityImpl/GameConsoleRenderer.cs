namespace RedSaw.CommandLineInterface.UnityImpl
{
	public class GameConsoleRenderer : MonoBehaviour, IConsoleRenderer
	{
		[CompilerGenerated]
		private sealed class <DisableHighlight>d__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public GameConsoleRenderer <>4__this;

			private Color <originalTextColor>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DisableHighlight>d__26(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				int num2 = default;
				GameConsoleRenderer gameConsoleRenderer = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						gameConsoleRenderer = <>4__this;
						num = ((num2 == 0) ? 0 : 3);
						break;
					case 3:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
						break;
					case 0:
						<>1__state = -1;
						<originalTextColor>5__2 = ((TMP_InputField)(gameConsoleRenderer.inputField)).selectionColor;
						<originalTextColor>5__2.a = 1913848805;
						((TMP_InputField)(gameConsoleRenderer.inputField)).selectionColor = (<originalTextColor>5__2);
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 2:
						<>1__state = -1;
						((TMP_InputField)(gameConsoleRenderer.inputField)).caretPosition = (((TMP_InputField)(gameConsoleRenderer.inputField)).text.Length);
						<originalTextColor>5__2.a = 1908845755;
						((TMP_InputField)(gameConsoleRenderer.inputField)).selectionColor = (<originalTextColor>5__2);
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <MoveToLast>d__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public GameConsoleRenderer <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <MoveToLast>d__29(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				int num2 = default;
				GameConsoleRenderer gameConsoleRenderer = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						gameConsoleRenderer = <>4__this;
						num = ((num2 == 0) ? 2 : 1);
						break;
					case 2:
						<>1__state = -1;
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 0:
						return (byte)(0) != 0;
					case 1:
						num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 4);
						break;
					case 4:
						<>1__state = -1;
						((ScrollRect)(((UnityEngine.Component)(gameConsoleRenderer)).GetComponentInChildren<ScrollRect>((((byte)(1))) != 0))).verticalNormalizedPosition = (1913848805);
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[SerializeField]
		private TextMeshProUGUI outputPanel;

		[SerializeField]
		private TMP_InputField inputField;

		[SerializeField]
		private GameConsoleAlternativeOptionsPanel optionsPanel;

		private int outputPanelCapacity = ExprUtility.Multiply((1394453715), (-196493776));

		private int lineCount;

		public bool IsVisible
		{
			get
			{
				return ((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf;
			}
			set
			{
				((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((value ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public bool IsInputFieldFocus => ((TMP_InputField)(inputField)).isFocused;

		public int OutputPanelCapacity => outputPanelCapacity;

		public string InputText
		{
			get
			{
				return ((TMP_InputField)(inputField)).text;
			}
			set
			{
				((TMP_InputField)(inputField)).text = (string)(value);
			}
		}

		public string InputTextToCursor
		{
			get
			{
				return ((TMP_InputField)(inputField)).text.Substring(0, ((TMP_InputField)(inputField)).caretPosition);
			}
			set
			{
				TMP_InputField tMP_InputField = inputField;
				string text = ((TMP_InputField)(inputField)).text;
				int num = ((TMP_InputField)(inputField)).caretPosition;
				((TMP_InputField)(tMP_InputField)).text = (string)(ZString.Concat((string)(value), (string)(text.Substring(num, text.Length - num))));
			}
		}

		public bool IsAlternativeOptionsActive
		{
			get
			{
				return ((GameObject)(((UnityEngine.Component)(optionsPanel)).gameObject)).activeSelf;
			}
			set
			{
				((GameObject)(((UnityEngine.Component)(optionsPanel)).gameObject)).SetActive(((value ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public List<string> AlternativeOptions
		{
			set
			{
				((GameConsoleAlternativeOptionsPanel)(optionsPanel)).SetOptions((List<string>)(value));
			}
		}

		public int AlternativeOptionsIndex
		{
			set
			{
				((GameConsoleAlternativeOptionsPanel)(optionsPanel)).SelectionIndex = (value);
			}
		}

		public void ActivateInput()
		{
			((Selectable)(inputField)).Select();
			((TMP_InputField)(inputField)).ActivateInputField();
			((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((GameConsoleRenderer)(this)).DisableHighlight()));
		}

		[IteratorStateMachine(typeof(<DisableHighlight>d__26))]
		private IEnumerator DisableHighlight()
		{
			return new <DisableHighlight>d__26(0)
			{
				<>4__this = this
			};
		}

		public void SetInputCursorPosition(int value)
		{
			((TMP_InputField)(inputField)).caretPosition = (Mathf.Clamp((value), (0), (((TMP_InputField)(inputField)).text.Length)));
		}

		public void MoveScrollBarToEnd()
		{
			((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((GameConsoleRenderer)(this)).MoveToLast()));
		}

		[IteratorStateMachine(typeof(<MoveToLast>d__29))]
		private IEnumerator MoveToLast()
		{
			return new <MoveToLast>d__29(0)
			{
				<>4__this = this
			};
		}

		public void BindOnSubmit(Action<string> callback)
		{
			((UnityEvent<string>)(((TMP_InputField)(inputField)).onSubmit)).AddListener((UnityAction<string>)((UnityAction<string>)((string input) =>
			{
				int num = 0;
				Action<string> action = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Action<string> action2 = callback;
						if (action2 == null)
						{
							action = action2;
							num = 1;
						}
						else
						{
							action = action2;
							num = 2;
						}
						break;
					}
					case 1:
						return;
					case 2:
						action(input);
						return;
					}
				}
			})));
		}

		public void BindOnTextChanged(Action<string> callback)
		{
			((UnityEvent<string>)(((TMP_InputField)(inputField)).onValueChanged)).AddListener((UnityAction<string>)((UnityAction<string>)((string input) =>
			{
				int num = 0;
				Action<string> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						Action<string> action2 = callback;
						if (action2 == null)
						{
							action = action2;
							num = 1;
						}
						else
						{
							action = action2;
							num = 2;
						}
						break;
					}
					case 2:
						action(input);
						return;
					}
				}
			})));
		}

		public void Focus()
		{
			((Selectable)(inputField)).Select();
			((UnityEngine.EventSystems.EventSystem)(UnityEngine.EventSystems.EventSystem.current)).SetSelectedGameObject((GameObject)(((UnityEngine.Component)(inputField)).gameObject));
		}

		public void QuitFocus()
		{
			((UnityEngine.EventSystems.EventSystem)(UnityEngine.EventSystems.EventSystem.current)).SetSelectedGameObject((GameObject)(null));
		}

		public void Clear()
		{
			lineCount = 0;
			((TMP_Text)(outputPanel)).text = (string)(string.Empty);
		}

		public void Output(string msg)
		{
			try
			{
				ScrollRect scrollRect = default;
								goto __obf_state_16_default;
				__obf_state_16_3:
					((ScrollRect)(scrollRect)).verticalNormalizedPosition = (1913848805);
					return;
				__obf_state_16_default:
					{
						TextMeshProUGUI textMeshProUGUI2 = outputPanel;
						((TMP_Text)(textMeshProUGUI2)).text = (string)(((TMP_Text)(textMeshProUGUI2)).text + ZString.Concat((string)(msg), (string)("\n")));
						if ((lineCount += 1) > outputPanelCapacity)
						{
							goto __obf_state_16_1;
						}
						goto IL_0117;
					}
				__obf_state_16_0:
					{
						Vector2 vector = ((TMP_Text)(outputPanel)).GetPreferredValues();
						((RectTransform)(((TMP_Text)(outputPanel)).rectTransform)).sizeDelta = (new Vector2(((RectTransform)(((TMP_Text)(outputPanel)).rectTransform)).sizeDelta.x, vector.y));
						scrollRect = ((UnityEngine.Component)(this)).GetComponentInChildren<ScrollRect>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						if ((UnityEngine.Object)(scrollRect))
						{
							goto __obf_state_16_3;
						}
						return;
					}
				__obf_state_16_1:
					{
						TextMeshProUGUI textMeshProUGUI = outputPanel;
						string text = ((TMP_Text)(outputPanel)).text;
						int num2 = ((TMP_Text)(outputPanel)).text.IndexOf((char)(10)) + ExprUtility.Xor((-2097817526), (-2097817525));
						((TMP_Text)(textMeshProUGUI)).text = (string)(text.Substring(num2, text.Length - num2));
						lineCount -= 1;
						goto IL_0117;
					}
				IL_0117:
					goto __obf_state_16_0;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				UnityEngine.Debug.LogException((Exception)(ex));
				((GameConsoleRenderer)(this)).Clear();
			}
		}

		public void Output(string[] msgs)
		{
			((GameConsoleRenderer)(this)).Output((string)(ZString.Concat((msgs), (char)(((ushort)(10))))));
		}

		public void Output(string msg, string color = "#ffffff")
		{
			((GameConsoleRenderer)(this)).Output((string)(ZString.Format((string)("<color={0}>{1}</color>"), (string)(color), (string)(msg))));
		}

		public void Output(string[] msgs, string color = "#ffffff")
		{
			int num = 3;
			int num2 = default;
			string[] array = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= array.Length) ? 0 : 1);
					break;
				default:
					text = string.Empty;
					array = msgs;
					num2 = 0;
					goto IL_002b;
				case 1:
				{
					string text2 = array[num2];
					string[] array2 = new string[6];
					array2[0] = text;
					array2[1] = "<color=\"";
					array2[2] = color;
					array2[3] = "\">";
					array2[ExprUtility.Add((2018297415), (-2018297411))] = text2;
					array2[5] = "</color>\n";
					text = string.Concat(array2);
					num2 += 1;
					goto IL_002b;
				}
				case 0:
					{
						((GameConsoleRenderer)(this)).Output((string)(text));
						return;
					}
					IL_002b:
					num = 2;
					break;
				}
			}
		}
	}
}
