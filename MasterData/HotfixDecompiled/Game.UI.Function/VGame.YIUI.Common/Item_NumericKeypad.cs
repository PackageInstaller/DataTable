namespace VGame.YIUI.Common
{
	public sealed class Item_NumericKeypad : Item_NumericKeypadBase
	{
		public Action<string> OnConfirm;

		public System.Action OnClose;

		private const int IndexBackspace = 9;

		private const int IndexZero = 10;

		private const int Confirm = 11;

		private const int IndexPaste = -1;

		private int m_MaxLength = 6;

		private readonly List<char> m_Input = new List<char>();

		private readonly List<UIEventP0> m_KeyEvents = new List<UIEventP0>();

		private readonly List<UIEventHandleP0> m_KeyHandles = new List<UIEventHandleP0>();

		protected override void Initialize()
		{
			m_MaxLength = ((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList.Count;
			((Item_NumericKeypad)(this)).SetupKeys();
			((TMP_Text)(((Item_NumericKeypadBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((302137), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((Item_NumericKeypadBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI)).SetText((string)(Lang.GetText((302140), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SetupKeys()
		{
			int num = 7;
			Btn_Keypad btn_Keypad = default;
			int num2 = default;
			GameObject gameObject = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					Item_NumericKeypad.SetNumberKey((Btn_Keypad)(btn_Keypad), (string)((num2 + ExprUtility.Xor((-2097817526), (-2097817525))).ToString()));
					goto IL_02af;
				case 11:
					btn_Keypad = ((Item_NumericKeypadBase)(this)).Btn_KeypadList[num2];
					if (btn_Keypad != null)
					{
						num = 1;
						break;
					}
					goto case 12;
				default:
					if (((Item_NumericKeypadBase)(this)).Btn_KeypadList == null)
					{
						return;
					}
					num = 13;
					break;
				case 13:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c7;
				case 18:
					num = ((num2 == 11) ? 10 : 0);
					break;
				case 8:
					Item_NumericKeypad.SetNumberKey((Btn_Keypad)(btn_Keypad), (string)("0"));
					goto IL_02af;
				case 1:
					num = ((btn_Keypad != ((Item_NumericKeypadBase)(this)).u_UIBtn_Copy) ? 2 : 15);
					break;
				case 5:
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 12;
				case 4:
					num = ((num2 == 9) ? 9 : 17);
					break;
				case 2:
					num3 = num2;
					if (num2 >= 0)
					{
						num = 14;
						break;
					}
					goto IL_02bb;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_02c7;
				case 9:
					Item_NumericKeypad.SetBackspaceKey((Btn_Keypad)(btn_Keypad));
					goto IL_02af;
				case 0:
				{
					GameObject ownerGameObject = btn_Keypad.OwnerGameObject;
					if ((object)ownerGameObject == null)
					{
						gameObject = ownerGameObject;
						num = 12;
					}
					else
					{
						gameObject = ownerGameObject;
						num = 5;
					}
					break;
				}
				case 17:
					num = ((num2 == 10) ? 8 : 18);
					break;
				case 19:
					((Item_NumericKeypad)(this)).BindKeyClick((Btn_Keypad)(btn_Keypad), (num3));
					goto case 12;
				case 12:
					num = 3;
					break;
				case 10:
					Item_NumericKeypad.SetComfirm((Btn_Keypad)(btn_Keypad), (string)("加入"));
					goto IL_02af;
				case 15:
					Item_NumericKeypad.SetPasteKey((Btn_Keypad)(btn_Keypad));
					((Item_NumericKeypad)(this)).BindKeyClick((Btn_Keypad)(btn_Keypad), (-1));
					goto case 12;
				case 14:
					if (num2 < 9)
					{
						num = 16;
						break;
					}
					goto IL_02bb;
				case 6:
					{
						if (num2 < ((Item_NumericKeypadBase)(this)).Btn_KeypadList.Count)
						{
							num = 11;
							break;
						}
						return;
					}
					IL_02af:
					num = 19;
					break;
					IL_02bb:
					num = 4;
					break;
					IL_02c7:
					num = 6;
					break;
				}
			}
		}

		private void BindKeyClick(Btn_Keypad btn, int idx)
		{
			UIEventP0 uIEventP = ((Btn_KeypadBase)(btn)).u_EventClick;
			UIEventHandleP0 item = ((UIEventP0)(uIEventP)).Add((UIEventDelegate)((UIEventDelegate)(() =>
			{
				((Item_NumericKeypad)(this)).OnKeyClick((idx));
			})));
			m_KeyEvents.Add(uIEventP);
			m_KeyHandles.Add(item);
		}

		private void OnKeyClick(int idx)
		{
			int num = 6;
			Action<string> action = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					((Item_NumericKeypad)(this)).PasteFromClipboard();
					return;
				case 4:
				{
					Action<string> onConfirm = OnConfirm;
					if (onConfirm == null)
					{
						action = onConfirm;
						num = 9;
					}
					else
					{
						action = onConfirm;
						num = 8;
					}
					break;
				}
				case 5:
					((Item_NumericKeypad)(this)).AppendDigit((char)(((ushort)(49 + idx))));
					return;
				case 11:
					if (idx == 11)
					{
						num = 4;
						break;
					}
					return;
				default:
					num = ((idx == -1) ? 10 : 7);
					break;
				case 0:
					((Item_NumericKeypad)(this)).AppendDigit((char)(((ushort)ExprUtility.Xor((2107430259), (2107430211)))));
					return;
				case 9:
					return;
				case 2:
					((Item_NumericKeypad)(this)).RemoveLastDigit();
					return;
				case 7:
					if (idx >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0142;
				case 12:
					num = ((idx == 9) ? 2 : 11);
					break;
				case 1:
					if (idx < 9)
					{
						num = 5;
						break;
					}
					goto IL_0142;
				case 8:
					action(((Item_NumericKeypad)(this)).GetInputCode());
					return;
				case 3:
					{
						num = ((idx == 10) ? 0 : 12);
						break;
					}
					IL_0142:
					num = 3;
					break;
				}
			}
		}

		private string GetInputCode()
		{
			return new string(m_Input.ToArray());
		}

		private static void SetNumberKey(Btn_Keypad btn, string num)
		{
			((UIDataValueBase<string>)(((Btn_KeypadBase)(btn)).u_DataNum)).SetValue((string)(num), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
			((UIStateBinder)(((Btn_KeypadBase)(btn)).u_ComBtn_KeypadUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
			((UIStateBinder)(((Btn_KeypadBase)(btn)).u_ComBtn_KeypadUIStateBinder_1)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
		}

		private static void SetBackspaceKey(Btn_Keypad btn)
		{
			((UIStateBinder)(((Btn_KeypadBase)(btn)).u_ComBtn_KeypadUIStateBinder)).ApplyState((0));
			((UIStateBinder)(((Btn_KeypadBase)(btn)).u_ComBtn_KeypadUIStateBinder_1)).ApplyState((2));
		}

		private static void SetComfirm(Btn_Keypad btn, string num)
		{
			((UIDataValueBase<string>)(((Btn_KeypadBase)(btn)).u_DataNum)).SetValue((string)(num), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((Btn_KeypadBase)(btn)).ApplyStateBtnType((Btn_KeypadBase.EBtnType)(1));
			((Btn_KeypadBase)(btn)).ApplyStateBtnColor((Btn_KeypadBase.EBtnColor)(ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		private static void SetPasteKey(Btn_Keypad btn)
		{
			((UIDataValueBase<string>)(((Btn_KeypadBase)(btn)).u_DataNum)).SetValue((string)("粘贴"), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((Btn_KeypadBase)(btn)).ApplyStateBtnType((Btn_KeypadBase.EBtnType)(1));
			((Btn_KeypadBase)(btn)).ApplyStateBtnColor((Btn_KeypadBase.EBtnColor)(0));
		}

		private void PasteFromClipboard()
		{
			int num3 = default;
			int num4 = default;
			string text = default;
			char c = default;
			int num2 = default;
						goto __obf_state_1267_default;
			__obf_state_1267_11:
				if (num3 >= m_MaxLength)
				{
					goto IL_0079;
				}
				goto __obf_state_1267_0;
			__obf_state_1267_1:
				if (num4 < text.Length)
				{
					goto __obf_state_1267_9;
				}
				goto IL_00a8;
			__obf_state_1267_3:
				num3 += 1;
				goto IL_00cc;
			__obf_state_1267_5:
				m_Input.Add(c);
				goto IL_00d8;
			__obf_state_1267_9:
				if (m_Input.Count >= m_MaxLength)
				{
					goto IL_00a8;
				}
				goto __obf_state_1267_8;
			__obf_state_1267_14:
				num2 += 1;
				goto IL_024f;
			__obf_state_1267_4:
				num3 = 0;
				num2 = 0;
				goto IL_024f;
			__obf_state_1267_default:
				text = GUIUtility.systemCopyBuffer;
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_1267_4;
				}
				return;
			__obf_state_1267_15:
				num4 = ExprUtility.Add((num4), (1));
				goto IL_0065;
			__obf_state_1267_8:
				c = text[num4];
				if (c >= (2107430259 ^ 0x7D9CD543))
				{
					goto __obf_state_1267_7;
				}
				goto IL_00d8;
			__obf_state_1267_13:
				m_Input.Clear();
				num4 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0065;
			__obf_state_1267_2:
				if (num2 < text.Length)
				{
					goto __obf_state_1267_11;
				}
				goto IL_0079;
			__obf_state_1267_6:
				if (text[num2] <= 57)
				{
					goto __obf_state_1267_3;
				}
				goto IL_00cc;
			__obf_state_1267_0:
				if (text[num2] >= (2107430259 ^ 0x7D9CD543))
				{
					goto __obf_state_1267_6;
				}
				goto IL_00cc;
			__obf_state_1267_7:
				if (c <= 57)
				{
					goto __obf_state_1267_5;
				}
				goto IL_00d8;
			__obf_state_1267_10:
				{
					((Item_NumericKeypad)(this)).RefreshInputField();
					return;
				}
			IL_00d8:
				goto __obf_state_1267_15;
			IL_00cc:
				goto __obf_state_1267_14;
			IL_0079:
				if (num3 == 0)
				{
					return;
				}
				goto __obf_state_1267_13;
			IL_0065:
				goto __obf_state_1267_1;
			IL_00a8:
				goto __obf_state_1267_10;
			IL_024f:
				goto __obf_state_1267_2;


		}

		public void ClearInput()
		{
			m_Input.Clear();
			((Item_NumericKeypad)(this)).RefreshInputField();
		}

		private void AppendDigit(char digit)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Input.Count >= m_MaxLength)
					{
						return;
					}
					break;
				case 1:
					m_Input.Add(digit);
					((Item_NumericKeypad)(this)).RefreshInputFieldAt((ExprUtility.Subtract((m_Input.Count), (1))));
					return;
				}
				num = 1;
			}
		}

		private void RemoveLastDigit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Input.Count <= 0)
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = ExprUtility.Subtract((m_Input.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					m_Input.RemoveAt(num2);
					((Item_NumericKeypad)(this)).RefreshInputFieldAt((num2));
					return;
				}
				}
				num = 1;
			}
		}

		private void RefreshInputFieldAt(int index)
		{
			int num = 2;
			Item_Keypad_InputField item_Keypad_InputField = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 0:
					text2 = m_Input[index].ToString();
					goto IL_00e4;
				default:
					if (((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList != null)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					if (index < m_Input.Count)
					{
						num = 0;
						break;
					}
					text2 = string.Empty;
					goto IL_00e4;
				case 4:
					if (index >= 0)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (index < ((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList.Count)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					item_Keypad_InputField = ((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList[index];
					if (item_Keypad_InputField == null)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					{
						string text = (string)obj;
						((UIDataValueBase<string>)(((Item_Keypad_InputFieldBase)(item_Keypad_InputField)).u_DataNum)).SetValue((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00e4:
					obj = text2;
					num = 5;
					break;
				}
			}
		}

		private void RefreshInputField()
		{
			int num = 2;
			int num2 = default;
			Item_Keypad_InputField item_Keypad_InputField = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					if (((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList == null)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					if (num2 >= ((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 7:
					text2 = m_Input[num2].ToString();
					break;
				case 3:
					item_Keypad_InputField = ((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList[num2];
					if (item_Keypad_InputField != null)
					{
						num = 5;
						continue;
					}
					goto IL_003f;
				case 5:
					if (num2 < m_Input.Count)
					{
						num = 7;
						continue;
					}
					text2 = string.Empty;
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c5;
				case 0:
				{
					string text = (string)obj;
					((UIDataValueBase<string>)(((Item_Keypad_InputFieldBase)(item_Keypad_InputField)).u_DataNum)).SetValue((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0);
					goto IL_003f;
				}
				case 4:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00c5;
					}
					IL_00c5:
					num = 6;
					continue;
					IL_003f:
					num = 4;
					continue;
				}
				obj = text2;
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 3;
			int num2 = default;
			UIEventP0 uIEventP = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num2 >= m_KeyHandles.Count) ? 0 : 6);
					break;
				case 6:
				{
					UIEventP0 uIEventP2 = m_KeyEvents[num2];
					if (uIEventP2 == null)
					{
						uIEventP = uIEventP2;
						num = 1;
					}
					else
					{
						uIEventP = uIEventP2;
						num = 4;
					}
					break;
				}
				case 4:
					((UIEventP0)(uIEventP)).Remove((UIEventHandleP0)(m_KeyHandles[num2]));
					goto case 1;
				case 1:
					num = 2;
					break;
				default:
					num2 = 0;
					goto IL_007d;
				case 2:
					num2 += 1;
					goto IL_007d;
				case 0:
					{
						m_KeyEvents.Clear();
						m_KeyHandles.Clear();
						m_Input.Clear();
						return;
					}
					IL_007d:
					num = 5;
					break;
				}
			}
		}

		protected override void OnEventCloseAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action();
					return;
				}
				System.Action onClose = OnClose;
				if (onClose == null)
				{
					action = onClose;
					num = 1;
				}
				else
				{
					action = onClose;
					num = 0;
				}
			}
		}
	}
}
