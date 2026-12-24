namespace VGame.YIUI.SocialContact
{
	public sealed class FriendListItem : FriendListItemBase
	{
		private ZoneFriendListItem _data;

		private bool _isRequest;

		private bool _isManageMode;

		private bool _isSelected;

		private Action<ZoneFriendListItem> _onItemClick;

		private Action<ZoneFriendListItem> _onAccept;

		private Action<ZoneFriendListItem> _onRefuse;

		private Action<ZoneFriendListItem> _onDelete;

		public bool IsSelected => _isSelected;

		protected override void Initialize()
		{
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

		public void SetData(ZoneFriendListItem data, bool isRequest, bool isManageMode, Action<ZoneFriendListItem> onItemClick = null, Action<ZoneFriendListItem> onAccept = null, Action<ZoneFriendListItem> onRefuse = null, Action<ZoneFriendListItem> onDelete = null)
		{
			_data = data;
			_isRequest = isRequest;
			_isManageMode = isManageMode;
			_onItemClick = onItemClick;
			_onAccept = onAccept;
			_onRefuse = onRefuse;
			_onDelete = onDelete;
			_isSelected = (byte)(0) != 0;
			((FriendListItem)(this)).RefreshUI();
		}

		private void RefreshUI()
		{
			int num = 2;
			UIStateBinder uIStateBinder2 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI = default;
			UIStateBinder uIStateBinder4 = default;
			int num3 = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 11:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_AgreeObj) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00a8;
				case 5:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					goto IL_042f;
				case 20:
					textMeshProUGUI2 = ((FriendListItemBase)(this)).u_ComU_FriendName;
					text = ((ZoneFriendListItem)(_data)).Name;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 22;
						break;
					}
					goto IL_040a;
				case 19:
					((GameObject)(((UnityEngine.Component)(((FriendListItemBase)(this)).u_ComU_DeleteObj)).gameObject)).SetActive(((_isManageMode ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009d;
				case 7:
				{
					UIStateBinder uIStateBinder3 = ((FriendListItemBase)(this)).u_ComSelect;
					if (!_isSelected)
					{
						uIStateBinder2 = uIStateBinder3;
						num = 0;
					}
					else
					{
						uIStateBinder2 = uIStateBinder3;
						num = 5;
					}
					break;
				}
				default:
					if (_data != null)
					{
						num = 18;
						break;
					}
					return;
				case 22:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_040a;
				case 9:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_RefuseObj) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_00b3;
				case 16:
					((UIStateBinder)(uIStateBinder4)).ApplyState((num3));
					return;
				case 13:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_AgreeObj) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00d4;
				case 17:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_RefuseObj) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0092;
				case 21:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_DeleteObj) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_009d;
				case 4:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_DeleteObj) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_009d;
				case 10:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComSelect) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(((FriendListItemBase)(this)).u_ComU_AgreeObj)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00d4;
				case 18:
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComU_FriendName) != (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_01a2;
				case 15:
					((GameObject)(((UnityEngine.Component)(((FriendListItemBase)(this)).u_ComU_RefuseObj)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0092;
				case 3:
					((GameObject)(((UnityEngine.Component)(((FriendListItemBase)(this)).u_ComU_AgreeObj)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_00a8;
				case 12:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_01a2;
				case 8:
					((GameObject)(((UnityEngine.Component)(((FriendListItemBase)(this)).u_ComU_DeleteObj)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_009d;
				case 1:
					num = (_isRequest ? 11 : 13);
					break;
				case 0:
					uIStateBinder = uIStateBinder2;
					num2 = 0;
					goto IL_042f;
				case 14:
					{
						((GameObject)(((UnityEngine.Component)(((FriendListItemBase)(this)).u_ComU_RefuseObj)).gameObject)).SetActive((((byte)(1))) != 0);
						goto IL_00b3;
					}
					IL_042f:
					num3 = num2;
					uIStateBinder4 = uIStateBinder;
					num = 16;
					break;
					IL_01a2:
					num = 1;
					break;
					IL_009d:
					num = 10;
					break;
					IL_0092:
					num = 21;
					break;
					IL_00a8:
					num = 9;
					break;
					IL_00d4:
					num = 17;
					break;
					IL_040a:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 12;
					break;
					IL_00b3:
					num = 4;
					break;
				}
			}
		}

		public void SetSelected(bool isSelected)
		{
			int num = 2;
			UIStateBinder uIStateBinder4 = default;
			int num3 = default;
			UIStateBinder uIStateBinder2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				switch (num)
				{
				case 3:
					((UIStateBinder)(uIStateBinder4)).ApplyState((num3));
					return;
				default:
					_isSelected = isSelected;
					if ((UnityEngine.Object)(((FriendListItemBase)(this)).u_ComSelect) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					uIStateBinder = uIStateBinder2;
					num2 = 0;
					break;
				case 0:
				{
					UIStateBinder uIStateBinder3 = ((FriendListItemBase)(this)).u_ComSelect;
					if (!_isSelected)
					{
						uIStateBinder2 = uIStateBinder3;
						num = 4;
					}
					else
					{
						uIStateBinder2 = uIStateBinder3;
						num = 1;
					}
					continue;
				}
				case 1:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					break;
				}
				num3 = num2;
				uIStateBinder4 = uIStateBinder;
				num = 3;
			}
		}

		public ZoneFriendListItem GetData()
		{
			return _data;
		}

		protected override void OnEventItemBtnClickAction()
		{
			int num = 1;
			Action<ZoneFriendListItem> action = default;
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
				Action<ZoneFriendListItem> onItemClick = _onItemClick;
				if (onItemClick == null)
				{
					action = onItemClick;
					num = 2;
				}
				else
				{
					action = onItemClick;
					num = 0;
				}
			}
		}

		protected override void OnEventU_AgreeBtnClickAction()
		{
			int num = 2;
			Action<ZoneFriendListItem> action = default;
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
				Action<ZoneFriendListItem> onAccept = _onAccept;
				if (onAccept == null)
				{
					action = onAccept;
					num = 1;
				}
				else
				{
					action = onAccept;
					num = 0;
				}
			}
		}

		protected override void OnEventU_RefuseBtnClickAction()
		{
			int num = 0;
			Action<ZoneFriendListItem> action = default;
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
				Action<ZoneFriendListItem> onRefuse = _onRefuse;
				if (onRefuse == null)
				{
					action = onRefuse;
					num = 1;
				}
				else
				{
					action = onRefuse;
					num = 2;
				}
			}
		}

		protected override void OnEventU_DeleteBtnClickAction()
		{
			int num = 1;
			Action<ZoneFriendListItem> action = default;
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
				Action<ZoneFriendListItem> onDelete = _onDelete;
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
	}
}
