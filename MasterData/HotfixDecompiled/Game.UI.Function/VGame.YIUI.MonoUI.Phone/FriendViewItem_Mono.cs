namespace VGame.YIUI.MonoUI.Phone
{
	public class FriendViewItem_Mono : VGameMonoUIBase
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/FriendViewItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "FriendViewItem";

		public RectTransform u_ComRedpointRectTransform;

		public TextMeshProUGUI u_ComTxtContentTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI;

		public UIButton u_ComClickableUIButton;

		public FriendHeadIcon_Mono u_UIFriendHeadIcon;

		public Action<FriendViewItem_Mono> OnClickAction;

		private FriendItemData _friendItemData;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public void UpdateSelectState(bool isSelect)
		{
		}

		public void UpdateData(FriendItemData friendItemData, bool isSelect)
		{
			int num = 0;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				switch (num)
				{
				default:
					_friendItemData = friendItemData;
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((friendItemData.DirectoryId));
					if (phoneDirectory == null)
					{
						return;
					}
					break;
				case 1:
				{
					((FriendViewItem_Mono)(this)).RefreshName();
					string text = (string)(PhoneTxt)(friendItemData.RecentMsg);
					text = EscapeCharUtil.ToEscape((string)(text));
					((TMP_Text)(u_ComTxtContentTextMeshProUGUI)).text = (string)(text);
					((FriendHeadIcon_Mono)(u_UIFriendHeadIcon)).ShowHeadIcon((PhoneDirectory)(phoneDirectory));
					((GameObject)(((UnityEngine.Component)(u_ComRedpointRectTransform)).gameObject)).SetActive(((friendItemData.RedPoint ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		private void RefreshName()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_friendItemData == null)
					{
						return;
					}
					break;
				case 1:
				{
					string text = ((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).GetDirectoryName((_friendItemData.DirectoryId));
					PhoneHelper.SetSingleLineEllipsisText((TextMeshProUGUI)(u_ComTxtNameTextMeshProUGUI), (string)(text));
					return;
				}
				}
				num = 1;
			}
		}

		protected override void Initialize()
		{
						goto __obf_state_1164_default;
			__obf_state_1164_default:
				if ((UnityEngine.Object)(u_ComClickableUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1164_0;
				}
				goto IL_0022;
			__obf_state_1164_0:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComClickableUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventSelectAction)));
				goto IL_0022;
			__obf_state_1164_1:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)), (((byte)(0))) != 0);
					return;
				}
			IL_0022:
				goto __obf_state_1164_1;


		}

		private void OnEvt_PhoneRename(Evt_PhoneRename evt)
		{
						goto __obf_state_1165_default;
			__obf_state_1165_2:
				if (evt.GroupId != _friendItemData.DirectoryId)
				{
					return;
				}
				goto __obf_state_1165_1;
			__obf_state_1165_default:
				if (_friendItemData != null)
				{
					goto __obf_state_1165_2;
				}
				return;
			__obf_state_1165_1:
				((FriendViewItem_Mono)(this)).RefreshName();
				return;


		}

		private void OnEvt_PhoneJoinGroup(Evt_PhoneJoinGroup evt)
		{
						goto __obf_state_1166_default;
			__obf_state_1166_1:
				if (evt.GroupId != _friendItemData.DirectoryId)
				{
					return;
				}
				goto __obf_state_1166_0;
			__obf_state_1166_default:
				if (_friendItemData != null)
				{
					goto __obf_state_1166_1;
				}
				return;
			__obf_state_1166_0:
				((FriendViewItem_Mono)(this)).RefreshName();
				return;


		}

		private void OnEvt_PhoneLeaveGroup(Evt_PhoneLeaveGroup evt)
		{
						goto __obf_state_1167_default;
			__obf_state_1167_default:
				if (_friendItemData != null)
				{
					goto __obf_state_1167_2;
				}
				return;
			__obf_state_1167_2:
				if (evt.GroupId != _friendItemData.DirectoryId)
				{
					return;
				}
				goto __obf_state_1167_1;
			__obf_state_1167_1:
				((FriendViewItem_Mono)(this)).RefreshName();
				return;


		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					eventDispatcherComponent = (EventDispatcherComponent)obj;
					if (eventDispatcherComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_0091;
				case 1:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_00c9;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)));
					goto IL_0091;
				case 5:
					obj2 = null;
					goto IL_00c9;
				case 0:
					{
						((VGameMonoUIBase)(this)).OnDestroy();
						return;
					}
					IL_0091:
					num = 0;
					continue;
					IL_00c9:
					obj = obj2;
					num = 3;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 5;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		public void OnEventSelectAction()
		{
			int num = 2;
			Action<FriendViewItem_Mono> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(this);
					return;
				}
				Action<FriendViewItem_Mono> onClickAction = OnClickAction;
				if (onClickAction == null)
				{
					action = onClickAction;
					num = 0;
				}
				else
				{
					action = onClickAction;
					num = 1;
				}
			}
		}
	}
}
