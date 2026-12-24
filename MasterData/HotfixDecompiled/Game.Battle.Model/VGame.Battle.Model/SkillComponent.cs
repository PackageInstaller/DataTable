namespace VGame.Battle.Model
{
	public class SkillComponent : Entity, IAwake, ILateUpdate, IFixedUpdate, IDestroy, IReset, IBattleLogicComponent
	{
		public bool bDelayBreakDefense;

		public Dictionary<EInputKey, int> AbortInputCnt = new Dictionary<EInputKey, int>();

		public bool bInPreCast;

		public FP RestPreCastDelay;

		public List<SkillGraph> SkillList { get; } = new List<SkillGraph>();

		public SkillGraph CurrentSkill
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				SkillGraph skillGraph = default;
				SkillComponent skillComponent = default;
				while (true)
				{
					SkillComponent skillComponent2;
					SkillGraph skillGraph2;
					switch (num)
					{
					default:
						skillComponent2 = this;
						skillGraph2 = value;
						if (TraceRt.On)
						{
							skillGraph = skillGraph2;
							skillComponent = skillComponent2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						skillComponent2 = skillComponent;
						skillGraph2 = skillGraph;
						TraceRt.WO((skillGraph2), (284601795));
						goto IL_004b;
					case 1:
						{
							skillComponent.<CurrentSkill>k__BackingField = skillGraph;
							return;
						}
						IL_004b:
						skillGraph = skillGraph2;
						skillComponent = skillComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public int CurrentSubSkillIndex
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				SkillComponent skillComponent = default;
				while (true)
				{
					SkillComponent skillComponent2;
					int num3;
					switch (num)
					{
					default:
						skillComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							skillComponent = skillComponent2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						skillComponent2 = skillComponent;
						num3 = TraceRt.WI((num2), (404906127));
						goto IL_004a;
					case 2:
						{
							skillComponent.<CurrentSubSkillIndex>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						skillComponent = skillComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public SkillGraph AtkSourceSkill
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				SkillGraph skillGraph = default;
				SkillComponent skillComponent = default;
				while (true)
				{
					SkillComponent skillComponent2;
					SkillGraph skillGraph2;
					switch (num)
					{
					default:
						skillComponent2 = this;
						skillGraph2 = value;
						if (TraceRt.On)
						{
							skillGraph = skillGraph2;
							skillComponent = skillComponent2;
							num = 1;
							break;
						}
						goto IL_005a;
					case 1:
						skillComponent2 = skillComponent;
						skillGraph2 = skillGraph;
						TraceRt.WO((skillGraph2), (ExprUtility.Xor((-264682507), (-366433513))));
						goto IL_005a;
					case 0:
						{
							skillComponent.<AtkSourceSkill>k__BackingField = skillGraph;
							return;
						}
						IL_005a:
						skillGraph = skillGraph2;
						skillComponent = skillComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public int AtkSourceSubSkillIndex
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				SkillComponent skillComponent = default;
				while (true)
				{
					SkillComponent skillComponent2;
					int num3;
					switch (num)
					{
					default:
						skillComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							skillComponent = skillComponent2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 1:
						skillComponent2 = skillComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1390221105), (-2011177996))));
						goto IL_0059;
					case 0:
						{
							skillComponent.<AtkSourceSubSkillIndex>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						skillComponent = skillComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public CSubSkill SubSkillConfigClone { get; } = new CSubSkill();

		public cfg.attackCombo.EPoseDirection PoseDirection
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				SkillComponent skillComponent = default;
				int num2 = default;
				while (true)
				{
					SkillComponent skillComponent2;
					int num3;
					switch (num)
					{
					case 0:
						skillComponent2 = skillComponent;
						num3 = TraceRt.WI((num2), (0x42682956 ^ 1162548827));
						goto IL_0050;
					default:
						skillComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							skillComponent = skillComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							skillComponent.<PoseDirection>k__BackingField = (cfg.attackCombo.EPoseDirection)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						skillComponent = skillComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public FP elapsedTime => ET.Game.FixedTime;

		public HashSet<EInputKey> AbortInput { get; } = new HashSet<EInputKey>();

		public cfg.attackCombo.EMoveSkillType CurMoveSkillType
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				SkillComponent skillComponent = default;
				int num2 = default;
				while (true)
				{
					SkillComponent skillComponent2;
					int num3;
					switch (num)
					{
					case 0:
						skillComponent2 = skillComponent;
						num3 = TraceRt.WI((num2), (31224915));
						goto IL_0050;
					default:
						skillComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							skillComponent = skillComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							skillComponent.<CurMoveSkillType>k__BackingField = (cfg.attackCombo.EMoveSkillType)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						skillComponent = skillComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public TSVector CurPredictPos
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				TSVector tSVector = default;
				SkillComponent skillComponent = default;
				while (true)
				{
					SkillComponent skillComponent2;
					TSVector tSVector2;
					switch (num)
					{
					default:
						skillComponent2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							skillComponent = skillComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						skillComponent2 = skillComponent;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (413748068));
						goto IL_0050;
					case 0:
						{
							skillComponent.<CurPredictPos>k__BackingField = tSVector;
							return;
						}
						IL_0050:
						tSVector = tSVector2;
						skillComponent = skillComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool bInDodge
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				SkillComponent skillComponent = default;
				while (true)
				{
					SkillComponent skillComponent2;
					int num3;
					switch (num)
					{
					default:
						skillComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							skillComponent = skillComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						skillComponent2 = skillComponent;
						num3 = TraceRt.WI((num2), (207107581));
						goto IL_0050;
					case 2:
						{
							skillComponent.<bInDodge>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						skillComponent = skillComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
