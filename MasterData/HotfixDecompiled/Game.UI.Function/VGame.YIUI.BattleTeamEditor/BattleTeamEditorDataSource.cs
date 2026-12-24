namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorDataSource : IBattleTeamEditorDataSource
	{
		private readonly YIUI_BattleTeamEditorComponent _component;

		public int CurRound
		{
			get
			{
				int num = 1;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return yIUI_BattleTeamEditorComponent.CurRound;
					}
					YIUI_BattleTeamEditorComponent component = _component;
					if (component == null)
					{
						yIUI_BattleTeamEditorComponent = component;
						num = 2;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = component;
						num = 0;
					}
				}
			}
		}

		public BattleTeamEditorDataSource(YIUI_BattleTeamEditorComponent component)
		{
			_component = component;
		}

		public BattleTeamEditorPageData ToPageData()
		{
			int num = 2;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).ToPageData();
				}
				YIUI_BattleTeamEditorComponent component = _component;
				if (component == null)
				{
					yIUI_BattleTeamEditorComponent = component;
					num = 1;
				}
				else
				{
					yIUI_BattleTeamEditorComponent = component;
					num = 0;
				}
			}
		}

		public void RefreshContextData()
		{
			int num = 2;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshContextData();
					return;
				}
				YIUI_BattleTeamEditorComponent component = _component;
				if (component == null)
				{
					yIUI_BattleTeamEditorComponent = component;
					num = 1;
				}
				else
				{
					yIUI_BattleTeamEditorComponent = component;
					num = 0;
				}
			}
		}

		public bool CanMoveMyTeamMember(int currentRoleIndex, int targetRoleIndex, int currentSlotIndex, int targetSlotIndex)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((YIUI_BattleTeamEditorComponent)(_component)).CanMoveMyTeamMember((currentRoleIndex), (targetRoleIndex), (currentSlotIndex), (targetSlotIndex));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((_component == null) ? 0 : 1);
			}
		}

		public bool TryMoveMyTeamMember(int currentRoleIndex, int targetSlotIndex)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((YIUI_BattleTeamEditorComponent)(_component)).TryMoveMyTeamMember((currentRoleIndex), (targetSlotIndex));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((_component == null) ? 0 : 1);
			}
		}

		public bool CommitMyTeamData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((YIUI_BattleTeamEditorComponent)(_component)).CommitMyTeamData();
				case 0:
					return (byte)(0) != 0;
				}
				num = ((_component == null) ? 0 : 2);
			}
		}
	}
}
