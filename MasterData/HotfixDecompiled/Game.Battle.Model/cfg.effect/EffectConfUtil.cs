namespace cfg.effect
{
	public static class EffectConfUtil
	{
		public unsafe static string ResolveEffectPath(int vTypeId, int effectId, out bool suppress)
		{
			int num = 3;
			Effect effect = default;
			string result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					effect = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((effectId));
					num = ((effect != null) ? 2 : 4);
					break;
				default:
					if (TbCommonEffect.TryGetOverride((vTypeId), (effectId), out result, out suppress))
					{
						return result;
					}
					num = 1;
					break;
				case 4:
					Log.Error((string)(ZString.Format((string)("TbEffect 缺少特效配置: effectId = {0}"), (effectId))));
					suppress = (byte)(1) != 0;
					return null;
				case 1:
					if (TbBodyTypeEffect.TryGetOverride((cfg.character.EBattleBodyType)((int)EffectConfUtil.GetBattleBodyType((vTypeId))), (effectId), out result, out suppress))
					{
						return result;
					}
					num = 0;
					break;
				case 2:
					return ((Effect)(effect)).EffectPrefab;
				}
			}
		}

		private static cfg.character.EBattleBodyType GetBattleBodyType(int vTypeId)
		{
			int num = 2;
			cfg.character.CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.character.EBattleBodyType)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return ((cfg.character.CCharacter)(cCharacter)).BattleBodyType;
				}
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((vTypeId)) as cfg.character.CCharacter;
				num = ((cCharacter == null) ? 1 : 0);
			}
		}
	}
}
