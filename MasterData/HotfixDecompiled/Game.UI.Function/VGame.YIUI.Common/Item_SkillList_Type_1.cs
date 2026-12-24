namespace VGame.YIUI.Common
{
	public sealed class Item_SkillList_Type_1 : Item_SkillList_Type_1Base
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public Action<int> onClickSkill;

			public int skillId;

			internal void <SetSkillInfo>b__0()
			{
				int num = 2;
				Action<int> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 0:
						action(skillId);
						return;
					}
					Action<int> action2 = onClickSkill;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 0;
					}
				}
			}
		}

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

		public void SetSkillInfo(CNumericSkill conf, int curLogic, bool preview)
		{
			int num = 1;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetSkillInfo((CNumericSkill)(conf), (curLogic), (((byte)(1))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 2;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
				}
			}
		}

		public void SetSkillInfo(CNumericSkill conf, int curLogic, Action<int> onClickSkill, bool preview)
		{
			int num = 1;
			<>c__DisplayClass6_0 obj4 = default;
			<>c__DisplayClass6_0 obj = default;
			int skillId = default;
			<>c__DisplayClass6_0 obj2 = default;
			while (true)
			{
				<>c__DisplayClass6_0 obj3;
				int num2;
				switch (num)
				{
				case 2:
					obj3 = obj4;
					num2 = 0;
					goto IL_0076;
				case 0:
					obj3 = obj4;
					num2 = ((CNumericSkill)(conf)).Id;
					goto IL_0076;
				case 3:
					{
						obj.skillId = skillId;
						((Item_SkillList_Type_1)(this)).OnPointDownAddListener((System.Action)(new System.Action(obj2.<SetSkillInfo>b__0)));
						return;
					}
					IL_0076:
					skillId = num2;
					obj = obj3;
					num = 3;
					continue;
				}
				obj2 = new <>c__DisplayClass6_0();
				obj2.onClickSkill = onClickSkill;
				((Item_SkillList_Type_1)(this)).SetSkillInfo((CNumericSkill)(conf), (curLogic), ((preview ? ((byte)1) : ((byte)0))) != 0);
				<>c__DisplayClass6_0 obj5 = obj2;
				if (conf == null)
				{
					obj4 = obj5;
					num = 2;
				}
				else
				{
					obj4 = obj5;
					num = 0;
				}
			}
		}

		public void SetInfoState(UnityAction<bool> onValueChange)
		{
			int num = 1;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetInfoState((UnityAction<bool>)(onValueChange));
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 2;
				}
			}
		}

		public void SetClickState(UnityAction<bool> onValueChange)
		{
			int num = 2;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetClickState((UnityAction<bool>)(onValueChange));
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 1;
				}
			}
		}

		public void ActivateToggle()
		{
			int num = 1;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((Item_LogicSkill_2)(item_LogicSkill_)).ActivateToggle();
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 2;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
				}
			}
		}

		public void SetSkillState()
		{
			int num = 2;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetSkillState();
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 1;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
				}
			}
		}

		public void SetClickAreaActive(bool active)
		{
			int num = 1;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetClickAreaActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 2;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
				}
			}
		}

		public void OnPointDownAddListener(System.Action action)
		{
			int num = 0;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((Item_LogicSkill_2)(item_LogicSkill_)).OnPointDownAddListener((System.Action)(action));
					return;
				}
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 2;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 1;
				}
			}
		}
	}
}
