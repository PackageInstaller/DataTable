namespace VGame.YIUI.Common
{
	public sealed class Item_SkillList_Type_2 : Item_SkillList_Type_2Base
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public Action<int> onClickSkill;

			public int skillId;

			internal void <SetData>b__0(Item_SkillCard_2 _)
			{
				int num = 1;
				Action<int> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						action(skillId);
						return;
					}
					Action<int> action2 = onClickSkill;
					if (action2 == null)
					{
						action = action2;
						num = 2;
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

		public void SetData(CNumericSkill conf, int curLogic, bool preview, bool isRoundedCorner)
		{
			int num = 1;
			Item_SkillCard_2 item_SkillCard_ = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((Item_SkillCard_2)(item_SkillCard_)).SetData((CNumericSkill)(conf), (curLogic), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((((uint)((CNumericSkill)(conf)).IconType > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0, ((isRoundedCorner ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				Item_SkillCard_2 item_SkillCard_2 = ((Item_SkillList_Type_2Base)(this)).u_UISlot_Item_SkillCard;
				if (item_SkillCard_2 == null)
				{
					item_SkillCard_ = item_SkillCard_2;
					num = 0;
				}
				else
				{
					item_SkillCard_ = item_SkillCard_2;
					num = 2;
				}
			}
		}

		public void SetData(CNumericSkill conf, int curLogic, Action<int> onClickSkill, bool preview, bool isRoundedCorner = false, int clickAudioId = 0)
		{
			int num = 8;
			Item_SkillCard_2 item_SkillCard_ = default;
			<>c__DisplayClass6_0 obj = default;
			<>c__DisplayClass6_0 obj4 = default;
			Item_SkillCard_2 item_SkillCard_3 = default;
			<>c__DisplayClass6_0 obj2 = default;
			int skillId = default;
			while (true)
			{
				<>c__DisplayClass6_0 obj3;
				int num2;
				switch (num)
				{
				case 3:
					((Item_SkillCard_2)(item_SkillCard_)).OnClickAddListener((Action<Item_SkillCard_2>)(new Action<Item_SkillCard_2>(obj.<SetData>b__0)));
					goto case 0;
				case 2:
					obj3 = obj4;
					num2 = ((CNumericSkill)(conf)).Id;
					goto IL_0116;
				case 4:
				{
					Item_SkillCard_2 item_SkillCard_4 = ((Item_SkillList_Type_2Base)(this)).u_UISlot_Item_SkillCard;
					if (item_SkillCard_4 == null)
					{
						item_SkillCard_3 = item_SkillCard_4;
						num = 7;
					}
					else
					{
						item_SkillCard_3 = item_SkillCard_4;
						num = 1;
					}
					continue;
				}
				case 6:
					obj3 = obj4;
					num2 = 0;
					goto IL_0116;
				case 1:
					((Item_SkillCard_2)(item_SkillCard_3)).SetClickAudio((clickAudioId));
					return;
				case 0:
					if (clickAudioId != 0)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					return;
				case 5:
					{
						obj2.skillId = skillId;
						Item_SkillCard_2 item_SkillCard_2 = ((Item_SkillList_Type_2Base)(this)).u_UISlot_Item_SkillCard;
						if (item_SkillCard_2 == null)
						{
							item_SkillCard_ = item_SkillCard_2;
							num = 0;
						}
						else
						{
							item_SkillCard_ = item_SkillCard_2;
							num = 3;
						}
						continue;
					}
					IL_0116:
					skillId = num2;
					obj2 = obj3;
					num = 5;
					continue;
				}
				obj = new <>c__DisplayClass6_0();
				obj.onClickSkill = onClickSkill;
				((Item_SkillList_Type_2)(this)).SetData((CNumericSkill)(conf), (curLogic), ((preview ? ((byte)1) : ((byte)0))) != 0, ((isRoundedCorner ? ((byte)1) : ((byte)0))) != 0);
				<>c__DisplayClass6_0 obj5 = obj;
				if (conf == null)
				{
					obj4 = obj5;
					num = 6;
				}
				else
				{
					obj4 = obj5;
					num = 2;
				}
			}
		}

		public void SetSelectedSkill(int skillId)
		{
			((Item_SkillCard_2)(((Item_SkillList_Type_2Base)(this)).u_UISlot_Item_SkillCard)).SetSelectedSkill((skillId));
		}
	}
}
