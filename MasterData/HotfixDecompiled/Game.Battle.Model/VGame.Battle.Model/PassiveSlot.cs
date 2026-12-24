namespace VGame.Battle.Model
{
	public class PassiveSlot : Entity, IAwake<EPSkillSlotType>, IDestroy
	{
		[fsHideInInspector]
		public List<PassiveSkillInstance> pSkillList = new List<PassiveSkillInstance>();

		[fsHideInInspector]
		public EventDispatcherComponent evtDisp;

		public EPSkillSlotType Type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				PassiveSlot passiveSlot = default;
				while (true)
				{
					PassiveSlot passiveSlot2;
					int num3;
					switch (num)
					{
					default:
						passiveSlot2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSlot = passiveSlot2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						passiveSlot2 = passiveSlot;
						num3 = TraceRt.WI((num2), (411448202));
						goto IL_0050;
					case 1:
						{
							passiveSlot.<Type>k__BackingField = (EPSkillSlotType)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						passiveSlot = passiveSlot2;
						num = 1;
						break;
					}
				}
			}
		}

		public List<PassiveSkillInstance> Skills => pSkillList;

		public EventDispatcherComponent EvtDisp => evtDisp;
	}
}
