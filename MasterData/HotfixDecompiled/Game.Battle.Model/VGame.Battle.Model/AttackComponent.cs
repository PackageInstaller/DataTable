namespace VGame.Battle.Model
{
	public class AttackComponent : Entity, IAwake, IDestroy, IUpdate, IReset, IBattleLogicComponent
	{
		public int lastTimeline = -1;

		protected cfg.skill.EAttackResult _AttackResult;

		public DamageJumpTextInfo dmgJmpTxtInfo;

		public int Turn
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				AttackComponent attackComponent = default;
				int num2 = default;
				while (true)
				{
					AttackComponent attackComponent2;
					int num3;
					switch (num)
					{
					case 1:
						attackComponent2 = attackComponent;
						num3 = TraceRt.WI((num2), (109832427));
						goto IL_0050;
					default:
						attackComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							attackComponent = attackComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							attackComponent.<Turn>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						attackComponent = attackComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public List<cfg.Perform.EActionTag> curActionTag
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				List<cfg.Perform.EActionTag> list = default;
				AttackComponent attackComponent = default;
				while (true)
				{
					AttackComponent attackComponent2;
					List<cfg.Perform.EActionTag> list2;
					switch (num)
					{
					default:
						attackComponent2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							attackComponent = attackComponent2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						attackComponent2 = attackComponent;
						list2 = list;
						TraceRt.WO((list2), (519076983));
						goto IL_004b;
					case 1:
						{
							attackComponent.<curActionTag>k__BackingField = list;
							return;
						}
						IL_004b:
						list = list2;
						attackComponent = attackComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public List<cfg.Perform.EActionTag> curResultActionTag
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				AttackComponent attackComponent = default;
				List<cfg.Perform.EActionTag> list = default;
				while (true)
				{
					AttackComponent attackComponent2;
					List<cfg.Perform.EActionTag> list2;
					switch (num)
					{
					case 0:
						attackComponent2 = attackComponent;
						list2 = list;
						TraceRt.WO((list2), (282466787));
						goto IL_0051;
					default:
						attackComponent2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							attackComponent = attackComponent2;
							num = 0;
							break;
						}
						goto IL_0051;
					case 1:
						{
							attackComponent.<curResultActionTag>k__BackingField = list;
							return;
						}
						IL_0051:
						list = list2;
						attackComponent = attackComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public cfg.skill.EAttackResult AttackResult
		{
			get
			{
				return _AttackResult;
			}
			set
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
				int num2 = default;
				AttackComponent attackComponent = default;
				while (true)
				{
					AttackComponent attackComponent2;
					int num3;
					switch (num)
					{
					case 1:
						attackComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							attackComponent = attackComponent2;
							num = 2;
							continue;
						}
						goto IL_0088;
					case 2:
						attackComponent2 = attackComponent;
						num3 = TraceRt.WI((num2), (40533891));
						goto IL_0088;
					case 3:
						{
							attackComponent._AttackResult = (cfg.skill.EAttackResult)num2;
							((AttackComponent)(this)).BTriggerAttackPostFunc = (((byte)(0))) != 0;
							return;
						}
						IL_0088:
						num2 = num3;
						attackComponent = attackComponent2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((1824556473), (2076626623))));
				goto IL_0020;
			}
		}

		public bool BTriggerAttackPostFunc
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				AttackComponent attackComponent = default;
				int num2 = default;
				while (true)
				{
					AttackComponent attackComponent2;
					int num3;
					switch (num)
					{
					case 2:
						attackComponent2 = attackComponent;
						num3 = TraceRt.WI((num2), (64159973));
						goto IL_004a;
					default:
						attackComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							attackComponent = attackComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 1:
						{
							attackComponent.<BTriggerAttackPostFunc>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						attackComponent = attackComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public int AttackSessionId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				AttackComponent attackComponent = default;
				int num2 = default;
				while (true)
				{
					AttackComponent attackComponent2;
					int num3;
					switch (num)
					{
					case 2:
						attackComponent2 = attackComponent;
						num3 = TraceRt.WI((num2), (255017180));
						goto IL_0050;
					default:
						attackComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							attackComponent = attackComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							attackComponent.<AttackSessionId>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						attackComponent = attackComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool bHoldAttackResult
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				AttackComponent attackComponent = default;
				while (true)
				{
					AttackComponent attackComponent2;
					int num3;
					switch (num)
					{
					default:
						attackComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							attackComponent = attackComponent2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						attackComponent2 = attackComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-2107023006), (-1764183049))));
						goto IL_0059;
					case 1:
						{
							attackComponent.<bHoldAttackResult>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						attackComponent = attackComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public AttackResultDetailInfo HoldAttackResult_Detail { get; }

		public AttackComponent()
		{
			curActionTag = new List<cfg.Perform.EActionTag>();
			curResultActionTag = new List<cfg.Perform.EActionTag>();
			HoldAttackResult_Detail = new AttackResultDetailInfo();
			base..ctor();
		}
	}
}
