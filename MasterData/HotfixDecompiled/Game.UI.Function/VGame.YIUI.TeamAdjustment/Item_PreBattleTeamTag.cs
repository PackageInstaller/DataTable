namespace VGame.YIUI.TeamAdjustment
{
	public sealed class Item_PreBattleTeamTag : Item_PreBattleTeamTagBase
	{
		private System.Action clickAction;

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
			clickAction = null;
		}

		protected override void OnEventClickAddBtnAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				System.Action action2 = clickAction;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 2;
				}
			}
		}

		public void SetTag(string text)
		{
			if (text == null)
			{
				text = string.Empty;
			}
			int num = 0;
			Item_PreBattleTeamTag item_PreBattleTeamTag3 = default;
			Item_PreBattleTeamTag item_PreBattleTeamTag = default;
			int num2 = default;
			while (true)
			{
				Item_PreBattleTeamTag item_PreBattleTeamTag2;
				int num3;
				switch (num)
				{
				case 1:
					item_PreBattleTeamTag2 = item_PreBattleTeamTag3;
					num3 = 1;
					goto IL_007e;
				case 2:
					item_PreBattleTeamTag2 = item_PreBattleTeamTag3;
					num3 = 0;
					goto IL_007e;
				case 3:
					{
						((Item_PreBattleTeamTagBase)(item_PreBattleTeamTag)).ApplyStateTagStates((Item_PreBattleTeamTagBase.ETagStates)(num2));
						((TMP_Text)(((Item_PreBattleTeamTagBase)(this)).u_ComTxt_TagTextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_007e:
					num2 = num3;
					item_PreBattleTeamTag = item_PreBattleTeamTag2;
					num = 3;
					continue;
				}
				if ((string.IsNullOrEmpty(text) ? 1 : 0) != 0)
				{
					item_PreBattleTeamTag3 = this;
					num = 2;
				}
				else
				{
					item_PreBattleTeamTag3 = this;
					num = 1;
				}
			}
		}

		public void SetClickAction(System.Action action)
		{
			clickAction = action;
		}
	}
}
