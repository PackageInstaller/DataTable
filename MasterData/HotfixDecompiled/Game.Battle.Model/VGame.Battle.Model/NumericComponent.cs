namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Unit))]
	public class NumericComponent : Entity, IAwake, ITransfer, IReset, IBattleLogicComponent
	{
		public static Action<Entity, int, FP, FP, FP, FP> OnNumericFinalChanged;

		public NumericInfoArray numericInfos;

		public DeterministicDictionary<cfg.numeric.EExpression, int> RandExpFTimes = new DeterministicDictionary<cfg.numeric.EExpression, int>(ExprUtility.Multiply((1057169443), (1866974592)));

		public DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>> RandSkillFTimes = new DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>(ExprUtility.Multiply((1057169443), (1866974592)));

		public FP RoundTableSpecialDebt;

		public Dictionary<cfg.token.ETokenType, TokenNumericBuff> tokenModifiers = new Dictionary<cfg.token.ETokenType, TokenNumericBuff>();

		public cfg.numeric.ENumericId forceClearingTokenHold;

		public Dictionary<cfg.token.ETokenType, int> tokenStates = new Dictionary<cfg.token.ETokenType, int>();

		public HashSet<cfg.token.ETokenType> suppressedTokenTypes = new HashSet<cfg.token.ETokenType>();

		public HashSet<cfg.token.ETokenType> protectedTokenTypes = new HashSet<cfg.token.ETokenType>();

		public List<AttackModify> waitAddAtkModifiers = new List<AttackModify>();

		public List<AttackModify> atkModifiers = new List<AttackModify>();

		public static int NumericIdMax;

		public bool locked;

		public Dictionary<int, ModifierHandle> DebugModifiers;

		public NumericInfoArray NumericInfos => numericInfos;

		public Dictionary<cfg.token.ETokenType, int> TokenStates => tokenStates;

		public bool Cleared => ((NumericComponent)(this)).bCleared;

		public bool Locked => locked;

		public bool bCleared
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				NumericComponent numericComponent = default;
				while (true)
				{
					NumericComponent numericComponent2;
					int num3;
					switch (num)
					{
					default:
						numericComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							numericComponent = numericComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						numericComponent2 = numericComponent;
						num3 = TraceRt.WI((num2), (853142329 ^ 0x28CF2EBF));
						goto IL_0050;
					case 2:
						{
							numericComponent.<bCleared>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						numericComponent = numericComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsForceClearingTokenHold(int numericId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return forceClearingTokenHold == (cfg.numeric.ENumericId)numericId;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((forceClearingTokenHold != cfg.numeric.ENumericId.None) ? 1 : 2);
			}
		}

		public int GetTokenState(cfg.token.ETokenType type)
		{
						goto __obf_state_2415_default;
			__obf_state_2415_1:
				{
					if (!tokenStates.TryGetValue(type, out var value))
					{
						goto IL_003e;
					}
					return value;
				}
			__obf_state_2415_default:
				if (tokenStates != null)
				{
					goto __obf_state_2415_1;
				}
				goto IL_003e;
			__obf_state_2415_2:
				{
					return 0;
				}
			IL_003e:
				goto __obf_state_2415_2;


		}

		static NumericComponent()
		{
			switch (0)
			{
			}
			IEnumerator enumerator = Enum.GetValues(typeof(cfg.numeric.ENumericId)).GetEnumerator();
			try
			{
				int num2 = default;
				while (true)
				{
					IL_008f:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							num2 = (int)enumerator.Current;
							if (num2 != 10000)
							{
								num = 2;
								continue;
							}
							break;
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0037;
							}
							num = 1;
							continue;
						case 2:
							if (num2 > NumericIdMax)
							{
								NumericIdMax = num2;
							}
							break;
						}
						goto IL_008f;
						continue;
						end_IL_0037:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
					break;
				}
			}
			switch (0)
			{
			}
			NumericIdMax += 1;
		}
	}
}
