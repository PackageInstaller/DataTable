namespace VGame.FunctionView
{
	public sealed class BattleTextConfigData : IBattleTextData
	{
		private readonly Tables _tables;

		private Tables Tables
		{
			get
			{
				int num = 1;
				Tables result = default;
				while (true)
				{
					Tables tables;
					switch (num)
					{
					default:
						tables = _tables;
						if (tables == null)
						{
							result = tables;
							num = 2;
							break;
						}
						goto IL_0044;
					case 2:
						tables = CfgManager.tables;
						goto IL_0044;
					case 0:
						{
							return result;
						}
						IL_0044:
						result = tables;
						num = 0;
						break;
					}
				}
			}
		}

		public BattleTextConfigData()
		{
		}

		public BattleTextConfigData(Tables tables)
		{
			_tables = tables;
		}

		public PassiveSkill GetPassive(int id, int level)
		{
			return ((TBPassiveSkill)(((Tables)(((BattleTextConfigData)(this)).Tables)).TBPassiveSkill)).Get((id), (level));
		}

		public CNumericSkill GetNumeric(int id)
		{
			return ((TBNumericSkill)(((Tables)(((BattleTextConfigData)(this)).Tables)).TBNumericSkill)).GetOrDefault((id));
		}

		public CToken GetToken(ETokenType type)
		{
			return ((TbToken)(((Tables)(((BattleTextConfigData)(this)).Tables)).TbToken)).Get((ETokenType)((int)type), (0));
		}

		public CChessNumericConf GetNumericType(EChessNumericType type)
		{
			return ((TbChessNumericConf)(((Tables)(((BattleTextConfigData)(this)).Tables)).TbChessNumericConf)).GetOrDefault((EChessNumericType)((int)type));
		}

		public Numeric GetNumericFormat(ENumericId id)
		{
			return ((TbNumeric)(((Tables)(((BattleTextConfigData)(this)).Tables)).TbNumeric)).GetOrDefault((ENumericId)((int)id));
		}
	}
}
