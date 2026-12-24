namespace VGame.YIUI.GMBatEdit
{
	public sealed class GMBatEditCmdItem : GMBatEditCmdItemBase
	{
		public Action<int> OnDeleteIndex;

		public Action<int, string> OnTextEdited;

		private int _index = -1;

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((GMBatEditCmdItemBase)(this)).u_ComInput_Text) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((UnityEvent<string>)(((TMP_InputField)(((GMBatEditCmdItemBase)(this)).u_ComInput_Text)).onEndEdit)).AddListener((UnityAction<string>)(new UnityAction<string>(OnEndEdit)));
					return;
				}
				num = 1;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((GMBatEditCmdItemBase)(this)).u_ComInput_Text) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((UnityEvent<string>)(((TMP_InputField)(((GMBatEditCmdItemBase)(this)).u_ComInput_Text)).onEndEdit)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnEndEdit)));
					return;
				}
				num = 0;
			}
		}

		public void UpdateData(int index, string cmd)
		{
			int num = 1;
			TMP_InputField tMP_InputField2 = default;
			object obj = default;
			while (true)
			{
				TMP_InputField tMP_InputField;
				string text;
				switch (num)
				{
				case 2:
					((TMP_InputField)(tMP_InputField2)).SetTextWithoutNotify((string)(obj));
					return;
				case 3:
					tMP_InputField = tMP_InputField2;
					text = string.Empty;
					goto IL_0082;
				default:
					_index = index;
					if ((UnityEngine.Object)(((GMBatEditCmdItemBase)(this)).u_ComInput_Text) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					{
						tMP_InputField = ((GMBatEditCmdItemBase)(this)).u_ComInput_Text;
						text = cmd;
						if (text == null)
						{
							obj = text;
							tMP_InputField2 = tMP_InputField;
							num = 3;
							break;
						}
						goto IL_0082;
					}
					IL_0082:
					obj = text;
					tMP_InputField2 = tMP_InputField;
					num = 2;
					break;
				}
			}
		}

		private void OnEndEdit(string text)
		{
			int num = 3;
			Action<int, string> action = default;
			int num2 = default;
			Action<int, string> action3 = default;
			object arg = default;
			while (true)
			{
				Action<int, string> action2;
				int num3;
				string text2;
				switch (num)
				{
				case 5:
					action2 = action;
					num3 = num2;
					text2 = string.Empty;
					goto IL_00a0;
				case 2:
				{
					Action<int, string> onTextEdited = OnTextEdited;
					if (onTextEdited == null)
					{
						action3 = onTextEdited;
						num = 1;
					}
					else
					{
						action3 = onTextEdited;
						num = 0;
					}
					break;
				}
				case 0:
					action2 = action3;
					num3 = _index;
					text2 = text;
					if (text2 == null)
					{
						arg = text2;
						num2 = num3;
						action = action2;
						num = 5;
						break;
					}
					goto IL_00a0;
				default:
					if (_index < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					return;
				case 4:
					{
						action(num2, (string)arg);
						return;
					}
					IL_00a0:
					arg = text2;
					num2 = num3;
					action = action2;
					num = 4;
					break;
				}
			}
		}

		protected override void OnEventButton_DeleteAction()
		{
			int num = 0;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Action<int> onDeleteIndex = OnDeleteIndex;
					if (onDeleteIndex == null)
					{
						action = onDeleteIndex;
						num = 1;
					}
					else
					{
						action = onDeleteIndex;
						num = 3;
					}
					break;
				}
				default:
					if (_index >= 0)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					return;
				case 3:
					action(_index);
					return;
				}
			}
		}
	}
}
