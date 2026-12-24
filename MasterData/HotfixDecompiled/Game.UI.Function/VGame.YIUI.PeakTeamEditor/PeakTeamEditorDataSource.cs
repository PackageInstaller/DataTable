namespace VGame.YIUI.PeakTeamEditor
{
	public sealed class PeakTeamEditorDataSource : IBattleTeamEditorDataSource
	{
		private YIUI_BattleTeamEditorComponent _component;

		public bool AllowMove;

		public int CurRound
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return _component.CurRound;
					}
					num = ((_component == null) ? 1 : 0);
				}
			}
		}

		public PeakTeamEditorDataSource(YIUI_BattleTeamEditorComponent component)
		{
			_component = component;
		}

		public BattleTeamEditorPageData ToPageData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_component == null)
					{
						return null;
					}
					break;
				case 1:
					return ((YIUI_BattleTeamEditorComponent)(_component)).ToPageData();
				}
				num = 1;
			}
		}

		public void RefreshContextData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_component == null)
					{
						return;
					}
					break;
				case 1:
					_component.IsInBattle = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				num = 1;
			}
		}

		public bool CanMoveMyTeamMember(int currentRoleIndex, int targetRoleIndex, int currentSlotIndex, int targetSlotIndex)
		{
						goto __obf_state_443_default;
			__obf_state_443_3:
				if (_component == null)
				{
					goto IL_001e;
				}
				goto __obf_state_443_2;
			__obf_state_443_default:
				if (AllowMove)
				{
					goto __obf_state_443_3;
				}
				goto IL_001e;
			__obf_state_443_0:
				return (byte)(0) != 0;
			__obf_state_443_2:
				{
					return ((YIUI_BattleTeamEditorComponent)(_component)).CanMoveMyTeamMember((currentRoleIndex), (targetRoleIndex), (currentSlotIndex), (targetSlotIndex));
				}
			IL_001e:
				goto __obf_state_443_0;


		}

		public bool TryMoveMyTeamMember(int currentRoleIndex, int targetSlotIndex)
		{
			int num = 1;
			YIUIComponent yIUIComponent = default;
			YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent2 = ((YIUIComponent)(yIUIComponent)).PeakComp();
					if (yIUI_PeakTeamEditorComponent2 == null)
					{
						yIUI_PeakTeamEditorComponent = yIUI_PeakTeamEditorComponent2;
						num = 3;
					}
					else
					{
						yIUI_PeakTeamEditorComponent = yIUI_PeakTeamEditorComponent2;
						num = 6;
					}
					break;
				}
				case 5:
					num = (((YIUI_BattleTeamEditorComponent)(_component)).TryMoveMyTeamMember((currentRoleIndex), (targetSlotIndex)) ? 4 : 2);
					break;
				case 4:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 9;
					}
					else
					{
						yIUIComponent = instance;
						num = 7;
					}
					break;
				}
				case 0:
					if (_component != null)
					{
						num = 5;
						break;
					}
					goto IL_00e5;
				case 6:
					((YIUI_PeakTeamEditorComponent)(yIUI_PeakTeamEditorComponent)).ApplyMovedBattleOrder();
					goto case 3;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				case 9:
					num = 10;
					break;
				default:
					if (AllowMove)
					{
						num = 0;
						break;
					}
					goto IL_00e5;
				case 2:
					return (byte)(0) != 0;
				case 10:
					{
						return (byte)(1) != 0;
					}
					IL_00e5:
					num = 8;
					break;
				}
			}
		}

		public bool CommitMyTeamData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((YIUI_BattleTeamEditorComponent)(_component)).CommitMyTeamData();
				}
				num = ((_component == null) ? 0 : 2);
			}
		}
	}
}
