namespace VGame.Battle.Model
{
	public class HurtComponent : Entity, IAwake, IDestroy, IUpdate, IReset, IBattleLogicComponent
	{
		public Unit lastAtker;

		public Unit lastRealAtker;

		public AttackInfo AttackInfo
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				AttackInfo attackInfo = default;
				HurtComponent hurtComponent = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					AttackInfo attackInfo2;
					switch (num)
					{
					default:
						hurtComponent2 = this;
						attackInfo2 = value;
						if (TraceRt.On)
						{
							attackInfo = attackInfo2;
							hurtComponent = hurtComponent2;
							num = 0;
							break;
						}
						goto IL_005a;
					case 0:
						hurtComponent2 = hurtComponent;
						attackInfo2 = attackInfo;
						TraceRt.WO((attackInfo2), (ExprUtility.Xor((-445977829), (-158725501))));
						goto IL_005a;
					case 1:
						{
							hurtComponent.<AttackInfo>k__BackingField = attackInfo;
							return;
						}
						IL_005a:
						attackInfo = attackInfo2;
						hurtComponent = hurtComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool CacheCrush
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				HurtComponent hurtComponent = default;
				int num2 = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					int num3;
					switch (num)
					{
					case 1:
						hurtComponent2 = hurtComponent;
						num3 = TraceRt.WI((num2), (0x4B225928 ^ 1589362055));
						goto IL_0050;
					default:
						hurtComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							hurtComponent = hurtComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							hurtComponent.<CacheCrush>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						hurtComponent = hurtComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool CacheFocus
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				HurtComponent hurtComponent = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					int num3;
					switch (num)
					{
					default:
						hurtComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							hurtComponent = hurtComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						hurtComponent2 = hurtComponent;
						num3 = TraceRt.WI((num2), (553944));
						goto IL_0050;
					case 0:
						{
							hurtComponent.<CacheFocus>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						hurtComponent = hurtComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool enableEffect
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				HurtComponent hurtComponent = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					int num3;
					switch (num)
					{
					default:
						hurtComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							hurtComponent = hurtComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						hurtComponent2 = hurtComponent;
						num3 = TraceRt.WI((num2), (282584626));
						goto IL_0050;
					case 0:
						{
							hurtComponent.<enableEffect>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						hurtComponent = hurtComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool enableFreeze
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				HurtComponent hurtComponent = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					int num3;
					switch (num)
					{
					default:
						hurtComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							hurtComponent = hurtComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						hurtComponent2 = hurtComponent;
						num3 = TraceRt.WI((num2), (365293839));
						goto IL_0050;
					case 2:
						{
							hurtComponent.<enableFreeze>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						hurtComponent = hurtComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool enableHitPower
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				HurtComponent hurtComponent = default;
				int num2 = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					int num3;
					switch (num)
					{
					case 2:
						hurtComponent2 = hurtComponent;
						num3 = TraceRt.WI((num2), (102757212));
						goto IL_004a;
					default:
						hurtComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							hurtComponent = hurtComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 1:
						{
							hurtComponent.<enableHitPower>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						hurtComponent = hurtComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public cfg.skill.EAttackResult overrideAtkResult
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				HurtComponent hurtComponent = default;
				while (true)
				{
					HurtComponent hurtComponent2;
					int num3;
					switch (num)
					{
					default:
						hurtComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							hurtComponent = hurtComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						hurtComponent2 = hurtComponent;
						num3 = TraceRt.WI((num2), (323060326));
						goto IL_004a;
					case 1:
						{
							hurtComponent.<overrideAtkResult>k__BackingField = (cfg.skill.EAttackResult)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						hurtComponent = hurtComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public HurtComponent()
		{
			AttackInfo = new AttackInfo();
			enableEffect = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			enableFreeze = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			enableHitPower = (byte)(1) != 0;
			base..ctor();
		}
	}
}
