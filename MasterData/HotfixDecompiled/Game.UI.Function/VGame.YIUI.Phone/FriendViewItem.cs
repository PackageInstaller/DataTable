namespace VGame.YIUI.Phone
{
	public sealed class FriendViewItem : FriendViewItemBase
	{
		private FriendItemData _friendItemData;

		public void UpdateSelectState(bool isSelect)
		{
		}

		public void UpdateData(FriendItemData friendItemData, bool isSelect)
		{
			int num = 1;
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
				case 0:
				{
					((FriendViewItem)(this)).RefreshName();
					string text = (string)(PhoneTxt)(friendItemData.RecentMsg);
					text = EscapeCharUtil.ToEscape((string)(text));
					((TMP_Text)(((FriendViewItemBase)(this)).u_ComTxtContentTextMeshProUGUI)).text = (string)(text);
					((FriendHeadIcon)(((FriendViewItemBase)(this)).u_UIFriendHeadIcon)).ShowHeadIcon((PhoneDirectory)(phoneDirectory));
					((GameObject)(((UnityEngine.Component)(((FriendViewItemBase)(this)).u_ComRedpointRectTransform)).gameObject)).SetActive(((friendItemData.RedPoint ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				num = 0;
			}
		}

		private void RefreshName()
		{
			int num = 1;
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
				case 0:
				{
					string text = ((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).GetDirectoryName((_friendItemData.DirectoryId));
					PhoneHelper.SetSingleLineEllipsisText((TextMeshProUGUI)(((FriendViewItemBase)(this)).u_ComTxtNameTextMeshProUGUI), (string)(text));
					return;
				}
				}
				num = 0;
			}
		}

		protected override void Initialize()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)), (((byte)(0))) != 0);
		}

		private void OnEvt_PhoneRename(Evt_PhoneRename evt)
		{
						goto __obf_state_404_default;
			__obf_state_404_default:
				if (_friendItemData == null)
				{
					return;
				}
				goto __obf_state_404_0;
			__obf_state_404_0:
				if (evt.GroupId == _friendItemData.DirectoryId)
				{
					goto __obf_state_404_2;
				}
				return;
			__obf_state_404_2:
				((FriendViewItem)(this)).RefreshName();
				return;


		}

		private void OnEvt_PhoneJoinGroup(Evt_PhoneJoinGroup evt)
		{
						goto __obf_state_405_default;
			__obf_state_405_0:
				if (evt.GroupId != _friendItemData.DirectoryId)
				{
					return;
				}
				goto __obf_state_405_2;
			__obf_state_405_default:
				if (_friendItemData == null)
				{
					return;
				}
				goto __obf_state_405_0;
			__obf_state_405_2:
				((FriendViewItem)(this)).RefreshName();
				return;


		}

		private void OnEvt_PhoneLeaveGroup(Evt_PhoneLeaveGroup evt)
		{
						goto __obf_state_406_default;
			__obf_state_406_0:
				if (evt.GroupId != _friendItemData.DirectoryId)
				{
					return;
				}
				goto __obf_state_406_2;
			__obf_state_406_default:
				if (_friendItemData == null)
				{
					return;
				}
				goto __obf_state_406_0;
			__obf_state_406_2:
				((FriendViewItem)(this)).RefreshName();
				return;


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
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)));
		}

		protected override void OnEventSelectAction()
		{
		}
	}
}
