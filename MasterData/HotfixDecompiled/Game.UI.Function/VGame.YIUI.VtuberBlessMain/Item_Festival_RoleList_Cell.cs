namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_RoleList_Cell : Item_Festival_RoleList_CellBase
	{
		private cfg.ip_character.IPCharacterEnum characterIp;

		private int dataIndex;

		private bool characterUnlocked;

		private bool isSelected;

		private const string SoundClick = "Play_ui_system_common_char_circle";

		public cfg.ip_character.IPCharacterEnum CharacterIp => characterIp;

		public int DataIndex => dataIndex;

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessSelectRole>)(new Action<Evt_UI_VtuberBlessSelectRole>(OnSelectRole)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessSelectRole>)(new Action<Evt_UI_VtuberBlessSelectRole>(OnSelectRole)));
		}

		public void SetData(cfg.ip_character.IPCharacterEnum ip, bool unlocked, int index, bool select)
		{
			characterIp = ip;
			dataIndex = index;
			characterUnlocked = unlocked;
			((Item_Festival_RoleList_CellBase)(this)).ApplyStateRoleSize((Item_Festival_RoleList_CellBase.ERoleSize)(0));
			((Item_Festival_RoleList_Cell)(this)).RefreshStates(((select ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEventClickItemAction()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_common_char_circle"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					num = (characterUnlocked ? 2 : 1);
					break;
				case 2:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (!isSelected)
					{
						num = 3;
						break;
					}
					return;
				case 1:
				{
					string text = Lang.GetText((ExprUtility.Xor((-903737426), (-902501269))), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((345434554));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_UI_VtuberBlessSelectRole
					{
						RoleCell = this
					}));
					return;
				}
			}
		}

		private void OnSelectRole(Evt_UI_VtuberBlessSelectRole evt)
		{
			((Item_Festival_RoleList_Cell)(this)).RefreshStates((((evt.RoleCell == this) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RefreshStates(bool select)
		{
			int num = 2;
			Item_Festival_RoleList_Cell item_Festival_RoleList_Cell3 = default;
			ERoleStates eRoleStates = default;
			EVtuberBlessPortraitState eVtuberBlessPortraitState = default;
			Item_Festival_RoleList_Cell item_Festival_RoleList_Cell = default;
			int num2 = default;
			while (true)
			{
				Item_Festival_RoleList_Cell item_Festival_RoleList_Cell2;
				int num3;
				switch (num)
				{
				case 0:
					item_Festival_RoleList_Cell2 = item_Festival_RoleList_Cell3;
					num3 = (characterUnlocked ? 1 : 0);
					goto IL_0114;
				case 8:
					item_Festival_RoleList_Cell2 = item_Festival_RoleList_Cell3;
					num3 = 0;
					goto IL_0114;
				case 3:
					eRoleStates = (ERoleStates)(0);
					eVtuberBlessPortraitState = (EVtuberBlessPortraitState)(1);
					goto IL_00e6;
				case 1:
					num = (isSelected ? 3 : 4);
					continue;
				case 6:
					item_Festival_RoleList_Cell.isSelected = (byte)num2 != 0;
					num = ((!characterUnlocked) ? 5 : 1);
					continue;
				case 5:
					eRoleStates = (ERoleStates)2;
					eVtuberBlessPortraitState = (EVtuberBlessPortraitState)2;
					goto IL_00e6;
				case 4:
					eRoleStates = (ERoleStates)ExprUtility.Xor((-2097817526), (-2097817525));
					eVtuberBlessPortraitState = (EVtuberBlessPortraitState)(0);
					goto IL_00e6;
				case 7:
					{
						((Item_Festival_RoleList_CellBase)(this)).ApplyStateRoleStates((Item_Festival_RoleList_CellBase.ERoleStates)((int)eRoleStates));
						((Image)(((Item_Festival_RoleList_CellBase)(this)).u_ComImg_Role_NormalImage)).sprite = (Sprite)(FestivalBlessContentHelper.GetPortraitSprite((cfg.ip_character.IPCharacterEnum)((int)characterIp), (EVtuberBlessPortraitState)((int)eVtuberBlessPortraitState)));
						return;
					}
					IL_0114:
					num2 = num3;
					item_Festival_RoleList_Cell = item_Festival_RoleList_Cell2;
					num = 6;
					continue;
					IL_00e6:
					num = 7;
					continue;
				}
				if (select)
				{
					item_Festival_RoleList_Cell3 = this;
					num = 0;
				}
				else
				{
					item_Festival_RoleList_Cell3 = this;
					num = 8;
				}
			}
		}
	}
}
