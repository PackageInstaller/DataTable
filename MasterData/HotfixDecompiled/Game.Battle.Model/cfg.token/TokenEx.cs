namespace cfg.token
{
	public static class TokenEx
	{
		public static CToken GetTokenCfg(this ETokenType type, int state = 0)
		{
			return ((cfg.token.TbToken)(((Tables)(CfgManager.tables)).TbToken)).Get((cfg.token.ETokenType)((int)type), (state));
		}

		public static int GetTokenState(this Entity owner, ETokenType type)
		{
			int num = ((owner == null) ? 1 : 0);
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((NumericComponent)(numericComponent)).GetTokenState((cfg.token.ETokenType)((int)type));
				default:
					return 0;
				case 0:
					numericComponent = ((Entity)(owner)).GetComponent<NumericComponent>();
					num = ((numericComponent != null) ? 3 : 2);
					break;
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		public static CToken GetTokenCfg(this ETokenType type, Entity owner)
		{
			return ((cfg.token.TbToken)(((Tables)(CfgManager.tables)).TbToken)).Get((cfg.token.ETokenType)((int)type), (((Entity)(owner)).GetTokenState((cfg.token.ETokenType)((int)type))));
		}

		public static IEnumerable<CToken> GetTokenList(this ETokenFlag flag)
		{
			return ((IEnumerable<cfg.token.CToken>)(((cfg.token.TbToken)(((Tables)(CfgManager.tables)).TbToken)).DataList)).Where((Func<cfg.token.CToken, bool>)((Func<CToken, bool>)((CToken x) => (((cfg.token.CToken)(x)).TokenFlag & flag) == flag)));
		}
	}
}
