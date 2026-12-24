namespace VGame.Battle.Function
{
	[FriendOf(typeof(PassiveSlotComponent))]
	public static class SkillSlotComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_PassiveSlotComponent_AwakeSystem : AwakeSystem<PassiveSlotComponent>
		{
			protected override void Awake(PassiveSlotComponent self)
			{
				SkillSlotComponentSystem.Awake((PassiveSlotComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PassiveSlotComponent_DestroySystem : DestroySystem<PassiveSlotComponent>
		{
			protected override void Destroy(PassiveSlotComponent self)
			{
				SkillSlotComponentSystem.Destroy((PassiveSlotComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this PassiveSlotComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			PassiveSlotComponent passiveSlotComponent = default;
			Dictionary<EPSkillSlotType, PassiveSlot> dictionary = default;
			while (true)
			{
				PassiveSlotComponent passiveSlotComponent2;
				Dictionary<EPSkillSlotType, PassiveSlot> dictionary2;
				switch (num)
				{
				case 2:
					passiveSlotComponent2 = passiveSlotComponent;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (258877732));
					goto IL_0078;
				case 1:
					passiveSlotComponent2 = self;
					dictionary2 = new Dictionary<EPSkillSlotType, PassiveSlot>();
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						passiveSlotComponent = passiveSlotComponent2;
						num = 2;
						continue;
					}
					goto IL_0078;
				case 3:
					{
						passiveSlotComponent.PassiveSlots = dictionary;
						return;
					}
					IL_0078:
					dictionary = dictionary2;
					passiveSlotComponent = passiveSlotComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((429884134));
			goto IL_0020;
		}

		[EntitySystem]
		private static void Destroy(this PassiveSlotComponent self)
		{
		}

		public static PassiveSlot AddOrGetSlot(this PassiveSlotComponent self, EPSkillSlotType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 0;
			goto IL_0008;
			IL_0008:
			PassiveSlot passiveSlot = default;
			int num2 = default;
			Dictionary<EPSkillSlotType, PassiveSlot> dictionary = default;
			while (true)
			{
				Dictionary<EPSkillSlotType, PassiveSlot> dictionary2;
				int num3;
				PassiveSlot passiveSlot2;
				switch (num)
				{
				case 5:
					dictionary2 = self.PassiveSlots;
					num3 = (int)type;
					passiveSlot2 = ((Entity)(self)).AddChild<PassiveSlot, EPSkillSlotType>((EPSkillSlotType)((int)type), (((byte)(0))) != 0);
					if (TraceRt.On)
					{
						passiveSlot = passiveSlot2;
						num2 = num3;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00db;
				case 0:
					if (!self.PassiveSlots.ContainsKey(type))
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 3:
					dictionary2 = dictionary;
					num3 = num2;
					passiveSlot2 = passiveSlot;
					TraceRt.WS((226687990));
					goto IL_00db;
				case 1:
					dictionary.Add((EPSkillSlotType)num2, passiveSlot);
					goto IL_0074;
				case 4:
					{
						return self.PassiveSlots[type];
					}
					IL_00db:
					passiveSlot = passiveSlot2;
					num2 = num3;
					dictionary = dictionary2;
					num = 1;
					continue;
					IL_0074:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((358729841));
			goto IL_0063;
		}

		public static PassiveSkillInstance TryGetFirstPassiveSkill(this Entity self, int skillId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 3;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			PassiveSlotComponent passiveSlotComponent = default;
			PassiveSkillInstance result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 4 : 6);
					continue;
				case 2:
					unit = self as Unit;
					passiveSlotComponent = ((Entity)(unit)).GetComponent<PassiveSlotComponent>();
					if (passiveSlotComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_014b;
				case 0:
					result = ((PassiveSlot)(((TeamEntity)(self as TeamEntity)).GetTeamFeatureSlot())).GetFirstSkillById((skillId));
					goto IL_014b;
				case 3:
					result = null;
					num = ((!(self is TeamEntity)) ? 2 : 0);
					continue;
				case 6:
					result = ((PassiveSlot)(((PassiveSlotComponent)(passiveSlotComponent)).GetSlot((EPSkillSlotType)(3)))).GetFirstSkillById((skillId));
					goto IL_014b;
				case 4:
					{
						result = ((PassiveSlot)(((PassiveSlotComponent)(passiveSlotComponent)).GetSlot((EPSkillSlotType)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetFirstSkillById((skillId));
						goto IL_014b;
					}
					IL_014b:
					return result;
				}
				break;
			}
			TraceRt.E1((185777475), (skillId));
			goto IL_0066;
		}

		[LogTrackIgnore]
		public static PassiveSlot GetSlot(this PassiveSlotComponent self, EPSkillSlotType type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.PassiveSlots.ContainsKey(type))
					{
						break;
					}
					return null;
				case 1:
					return self.PassiveSlots[type];
				}
				num = 1;
			}
		}
	}
}
