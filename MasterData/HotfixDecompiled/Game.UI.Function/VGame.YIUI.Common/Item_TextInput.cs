namespace VGame.YIUI.Common
{
	public sealed class Item_TextInput : Item_TextInputBase
	{
		private int _maxLength;

		public Action<string> OnValueChanged;

		public string Text => ((TMP_InputField)(((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField)).text;

		protected override void Initialize()
		{
			((UnityEvent<string>)(((TMP_InputField)(((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField)).onValueChanged)).AddListener((UnityAction<string>)(new UnityAction<string>(OnInputValueChanged)));
		}

		protected override void OnDestroy()
		{
			((UnityEvent<string>)(((TMP_InputField)(((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField)).onValueChanged)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnInputValueChanged)));
			OnValueChanged = null;
		}

		public void SetConfig(string title, int maxLength)
		{
			int num = 1;
			TMP_InputField tMP_InputField3 = default;
			TMP_InputField tMP_InputField = default;
			int num2 = default;
			while (true)
			{
				TMP_InputField tMP_InputField2;
				int num3;
				switch (num)
				{
				case 0:
					tMP_InputField2 = tMP_InputField3;
					num3 = maxLength;
					goto IL_0082;
				case 2:
					tMP_InputField2 = tMP_InputField3;
					num3 = 0;
					goto IL_0082;
				case 3:
					{
						((TMP_InputField)(tMP_InputField)).characterLimit = (num2);
						((TMP_Text)(((Item_TextInputBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (((TMP_InputField)(((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField)).text.Length), (_maxLength)));
						return;
					}
					IL_0082:
					num2 = num3;
					tMP_InputField = tMP_InputField2;
					num = 3;
					continue;
				}
				((TMP_Text)(((Item_TextInputBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
				_maxLength = maxLength;
				TMP_InputField tMP_InputField4 = ((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField;
				if (maxLength > 0)
				{
					tMP_InputField3 = tMP_InputField4;
					num = 0;
				}
				else
				{
					tMP_InputField3 = tMP_InputField4;
					num = 2;
				}
			}
		}

		public void SetText(string value)
		{
			int num = 0;
			TMP_InputField tMP_InputField = default;
			object obj = default;
			while (true)
			{
				TMP_InputField tMP_InputField2;
				string text;
				switch (num)
				{
				case 2:
					tMP_InputField2 = tMP_InputField;
					text = string.Empty;
					goto IL_0047;
				default:
					tMP_InputField2 = ((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField;
					text = value;
					if (text == null)
					{
						obj = text;
						tMP_InputField = tMP_InputField2;
						num = 2;
						break;
					}
					goto IL_0047;
				case 1:
					{
						((TMP_InputField)(tMP_InputField)).text = (string)(obj);
						return;
					}
					IL_0047:
					obj = text;
					tMP_InputField = tMP_InputField2;
					num = 1;
					break;
				}
			}
		}

		private void OnInputValueChanged(string value)
		{
			int num = 2;
			Action<string> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(value);
					return;
				}
				((TMP_Text)(((Item_TextInputBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (value.Length), (_maxLength)));
				Action<string> onValueChanged = OnValueChanged;
				if (onValueChanged == null)
				{
					action = onValueChanged;
					num = 0;
				}
				else
				{
					action = onValueChanged;
					num = 1;
				}
			}
		}
	}
}
