namespace VGame.YIUI.GMBat
{
	public sealed class GMBatItem : GMBatItemBase
	{
		public Action<GMBatGroupData> OnExecute;

		public Action<GMBatGroupData> OnEdit;

		public Action<GMBatGroupData> OnDelete;

		public Action<GMBatGroupData> OnCopy;

		public Action<GMBatGroupData> OnPin;

		private GMBatGroupData _data;

		private TextMeshProUGUI _cmdLabel;

		private TextMeshProUGUI _pinLabel;

		protected override void Initialize()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					_pinLabel = ((UnityEngine.Component)(((GMBatItemBase)(this)).u_ComButton_Pin)).GetComponentInChildren<TextMeshProUGUI>((((byte)(1))) != 0);
					return;
				case 3:
					if ((UnityEngine.Object)(((GMBatItemBase)(this)).u_ComButton_Pin) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					_cmdLabel = ((UnityEngine.Component)(((GMBatItemBase)(this)).u_ComButton_Cmd)).GetComponentInChildren<TextMeshProUGUI>((((byte)(1))) != 0);
					break;
				default:
					if ((UnityEngine.Object)(((GMBatItemBase)(this)).u_ComButton_Cmd) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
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
		}

		public void UpdateData(GMBatGroupData data)
		{
			int num = 11;
			string text = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text2;
				switch (num)
				{
				case 2:
					((TMP_Text)(((GMBatItemBase)(this)).u_ComText_Id)).text = (string)(data.Id.ToString());
					goto IL_00b7;
				case 0:
					num = (string.IsNullOrEmpty(data.Name) ? 9 : 4);
					break;
				case 14:
					text = ZString.Format((string)("ID {0}"), (data.Id));
					goto IL_00a1;
				case 12:
					if ((UnityEngine.Object)(((GMBatItemBase)(this)).u_ComText_Id) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00b7;
				case 10:
				{
					TextMeshProUGUI pinLabel = _pinLabel;
					if (!GMBatLocalPrefs.IsPinned((data.Id)))
					{
						textMeshProUGUI2 = pinLabel;
						num = 13;
					}
					else
					{
						textMeshProUGUI2 = pinLabel;
						num = 1;
					}
					break;
				}
				case 9:
					if (data.Cmds != null)
					{
						num = 7;
						break;
					}
					goto IL_0218;
				default:
					_data = data;
					if (data == null)
					{
						return;
					}
					num = 12;
					break;
				case 5:
					if ((UnityEngine.Object)(_cmdLabel) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_01a6;
				case 8:
					if (!string.IsNullOrEmpty(data.Cmds[0]))
					{
						num = 3;
						break;
					}
					goto IL_0218;
				case 7:
					if (data.Cmds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_0218;
				case 15:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					return;
				case 13:
					textMeshProUGUI = textMeshProUGUI2;
					text2 = "☆";
					goto IL_028b;
				case 3:
					text = data.Cmds[0];
					goto IL_00a1;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text2 = "★";
					goto IL_028b;
				case 6:
					((TMP_Text)(_cmdLabel)).text = (string)(text);
					goto IL_01a6;
				case 4:
					text = data.Name;
					goto IL_00a1;
				case 16:
					{
						if ((UnityEngine.Object)(_pinLabel) != (UnityEngine.Object)(null))
						{
							num = 10;
							break;
						}
						return;
					}
					IL_028b:
					obj = text2;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 15;
					break;
					IL_00b7:
					num = 5;
					break;
					IL_01a6:
					num = 16;
					break;
					IL_00a1:
					num = 6;
					break;
					IL_0218:
					num = 14;
					break;
				}
			}
		}

		protected override void OnEventButton_CmdAction()
		{
			int num = 0;
			Action<GMBatGroupData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(_data);
					return;
				}
				Action<GMBatGroupData> onExecute = OnExecute;
				if (onExecute == null)
				{
					action = onExecute;
					num = 1;
				}
				else
				{
					action = onExecute;
					num = 2;
				}
			}
		}

		protected override void OnEventButton_EditAction()
		{
			int num = 2;
			Action<GMBatGroupData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(_data);
					return;
				}
				Action<GMBatGroupData> onEdit = OnEdit;
				if (onEdit == null)
				{
					action = onEdit;
					num = 1;
				}
				else
				{
					action = onEdit;
					num = 0;
				}
			}
		}

		protected override void OnEventButton_DeleteAction()
		{
			int num = 1;
			Action<GMBatGroupData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(_data);
					return;
				}
				Action<GMBatGroupData> onDelete = OnDelete;
				if (onDelete == null)
				{
					action = onDelete;
					num = 2;
				}
				else
				{
					action = onDelete;
					num = 0;
				}
			}
		}

		protected override void OnEventButton_CopyAction()
		{
			int num = 1;
			Action<GMBatGroupData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(_data);
					return;
				}
				Action<GMBatGroupData> onCopy = OnCopy;
				if (onCopy == null)
				{
					action = onCopy;
					num = 2;
				}
				else
				{
					action = onCopy;
					num = 0;
				}
			}
		}

		protected override void OnEventButton_PinAction()
		{
			int num = 2;
			Action<GMBatGroupData> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(_data);
					return;
				}
				Action<GMBatGroupData> onPin = OnPin;
				if (onPin == null)
				{
					action = onPin;
					num = 0;
				}
				else
				{
					action = onPin;
					num = 1;
				}
			}
		}
	}
}
