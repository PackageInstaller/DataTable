namespace VGame.Battle.Model
{
	public class PassiveSkillInstance : Entity, IAwake<PassiveSkillInfo, BlackboardSource>
	{
		public bool bIvoked;

		public bool bInit;

		public bool bUnIvoked;

		public BlackboardSource extraArgs;

		public FP curCharge;

		public FP costCharge;

		private SimpleBuff _buff;

		public Dictionary<string, long> buffViewHandlers = new Dictionary<string, long>();

		public PassiveSkillInfo skill
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				PassiveSkillInfo passiveSkillInfo = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					PassiveSkillInfo passiveSkillInfo2;
					switch (num)
					{
					default:
						passiveSkillInstance2 = this;
						passiveSkillInfo2 = value;
						if (TraceRt.On)
						{
							passiveSkillInfo = passiveSkillInfo2;
							passiveSkillInstance = passiveSkillInstance2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						passiveSkillInstance2 = passiveSkillInstance;
						passiveSkillInfo2 = passiveSkillInfo;
						TraceRt.WS((458876241));
						goto IL_0050;
					case 0:
						{
							passiveSkillInstance.<skill>k__BackingField = passiveSkillInfo;
							return;
						}
						IL_0050:
						passiveSkillInfo = passiveSkillInfo2;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public cfg.passive.EAgainstTag tacticType => ((PassiveSkillInstance)(this)).skill.tacticType;

		public FP CurCharge => curCharge;

		public int useTime
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					int num3;
					switch (num)
					{
					default:
						passiveSkillInstance2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillInstance = passiveSkillInstance2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						passiveSkillInstance2 = passiveSkillInstance;
						num3 = TraceRt.WI((num2), (62558572));
						goto IL_004a;
					case 0:
						{
							passiveSkillInstance.<useTime>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public int showState
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				PassiveSkillInstance passiveSkillInstance = default;
				int num2 = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					int num3;
					switch (num)
					{
					case 2:
						passiveSkillInstance2 = passiveSkillInstance;
						num3 = TraceRt.WI((num2), (44468190));
						goto IL_004a;
					default:
						passiveSkillInstance2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillInstance = passiveSkillInstance2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							passiveSkillInstance.<showState>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool bAttrInsufficient
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					int num3;
					switch (num)
					{
					default:
						passiveSkillInstance2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillInstance = passiveSkillInstance2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						passiveSkillInstance2 = passiveSkillInstance;
						num3 = TraceRt.WI((num2), (0x3A849FFB ^ 667518339));
						goto IL_0050;
					case 0:
						{
							passiveSkillInstance.<bAttrInsufficient>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public EPSkillSlotType slotType => ((PassiveSlot)(((Entity)(this)).GetParent<PassiveSlot>())).Type;

		public int priority
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					int num3;
					switch (num)
					{
					default:
						passiveSkillInstance2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillInstance = passiveSkillInstance2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						passiveSkillInstance2 = passiveSkillInstance;
						num3 = TraceRt.WI((num2), (493350969));
						goto IL_004a;
					case 0:
						{
							passiveSkillInstance.<priority>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public int skillID
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					int num3;
					switch (num)
					{
					default:
						passiveSkillInstance2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillInstance = passiveSkillInstance2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						passiveSkillInstance2 = passiveSkillInstance;
						num3 = TraceRt.WI((num2), (0x1A3E0F81 ^ 257913135));
						goto IL_0050;
					case 0:
						{
							passiveSkillInstance.<skillID>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public int level
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					int num3;
					switch (num)
					{
					default:
						passiveSkillInstance2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillInstance = passiveSkillInstance2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						passiveSkillInstance2 = passiveSkillInstance;
						num3 = TraceRt.WI((num2), (83240917));
						goto IL_0050;
					case 0:
						{
							passiveSkillInstance.<level>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 0;
						break;
					}
				}
			}
		}

		public SimpleBuff buff
		{
			get
			{
				return _buff;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0054;
				IL_0054:
				num = 0;
				goto IL_0008;
				IL_0008:
				SimpleBuff simpleBuff = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					SimpleBuff simpleBuff2;
					switch (num)
					{
					case 0:
						passiveSkillInstance2 = this;
						simpleBuff2 = value;
						if (TraceRt.On)
						{
							simpleBuff = simpleBuff2;
							passiveSkillInstance = passiveSkillInstance2;
							num = 3;
							continue;
						}
						goto IL_007a;
					case 3:
						passiveSkillInstance2 = passiveSkillInstance;
						simpleBuff2 = simpleBuff;
						TraceRt.WO((simpleBuff2), (20675289));
						goto IL_007a;
					case 2:
						{
							passiveSkillInstance._buff = simpleBuff;
							return;
						}
						IL_007a:
						simpleBuff = simpleBuff2;
						passiveSkillInstance = passiveSkillInstance2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((181057853));
				goto IL_0054;
			}
		}

		protected override string ViewName
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_009b;
				IL_009b:
				num = 1;
				goto IL_0008;
				IL_0008:
				cfg.passiveSkill.PassiveSkill passiveSkill = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						passiveSkill = ((cfg.passiveSkill.TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((PassiveSkillInstance)(this)).skill.skillID), (((PassiveSkillInstance)(this)).skill.level));
						num = ((passiveSkill != null) ? 3 : 2);
						continue;
					case 2:
						return ((Entity)(this)).ViewName;
					case 3:
						return ZString.Format((string)("{0}_{1}"), (string)(((Entity)(this)).ViewName), (string)(((cfg.passiveSkill.PassiveSkill)(passiveSkill)).Name));
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((905383139), (-1634112749))));
				goto IL_009b;
			}
		}
	}
}
