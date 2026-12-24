namespace VGame.Battle.Model
{
	public class BattleComponent : Entity, IAwake<EngineRuntime>, IFixedUpdate, IUpdate, ILateUpdate, ILateFixedUpdate
	{
		public class CachedParams
		{
			public Unit attacker;

			public Unit defender;

			public Unit parentAttacker;

			public AttackComponent attackComp;

			public ColliderComponent colliderComp;

			public FSMComponent defenderFSMComp;

			public HurtComponent defenderHurtComp;

			public SkillGraph attackerCurrentSkill;

			public int attackerCurrentSkillIndex;

			public CSubSkill subskillConfig;

			public CSubSkillParam curSkillParam;

			public NumericComponent defenderNumericComp;
		}

		[NonSerialized]
		public BattleRoundTableDebugState RoundTableDebug = new BattleRoundTableDebugState();

		public CachedParams CP = new CachedParams();

		public EngineRuntime Engine
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				EngineRuntime engineRuntime = default;
				BattleComponent battleComponent = default;
				while (true)
				{
					BattleComponent battleComponent2;
					EngineRuntime engineRuntime2;
					switch (num)
					{
					default:
						battleComponent2 = this;
						engineRuntime2 = value;
						if (TraceRt.On)
						{
							engineRuntime = engineRuntime2;
							battleComponent = battleComponent2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						battleComponent2 = battleComponent;
						engineRuntime2 = engineRuntime;
						TraceRt.WO((engineRuntime2), (479304831));
						goto IL_004b;
					case 1:
						{
							battleComponent.<Engine>k__BackingField = engineRuntime;
							return;
						}
						IL_004b:
						engineRuntime = engineRuntime2;
						battleComponent = battleComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public BattleRoundTableDebugState RoundTable => RoundTableDebug;
	}
}
