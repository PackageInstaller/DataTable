namespace VGame.Model
{
	public class PVPBattleCharacterData
	{
		public int CharacterID { get; set; }

		public int Status { get; set; }

		public int Logic { get; set; }

		public int StyleID { get; set; }

		public List<PVPBattleCharacterStyleData> Styles { get; set; }

		public Cfg.Numeric.CCharacterNumeric NumericCfg { get; set; }

		public int GetSelectedOrFirstUnlockedStyleId()
		{
			int num = 3;
			PVPBattleCharacterStyleData pVPBattleCharacterStyleData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((PVPBattleCharacterData)(this)).StyleID > 0) ? 7 : 9);
					break;
				case 9:
					num = ((((PVPBattleCharacterData)(this)).Styles != null) ? 8 : 1);
					break;
				case 5:
					pVPBattleCharacterStyleData = ((PVPBattleCharacterData)(this)).Styles[num2];
					if (pVPBattleCharacterStyleData != null)
					{
						num = 6;
						break;
					}
					goto IL_015f;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_012e;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012e;
				case 7:
					return ((PVPBattleCharacterData)(this)).StyleID;
				case 0:
					num = ((num2 >= ((PVPBattleCharacterData)(this)).Styles.Count) ? 2 : 5);
					break;
				case 6:
					if (((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_015f;
				case 1:
					return 0;
				case 4:
					return ((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID;
				case 2:
					{
						return 0;
					}
					IL_015f:
					num = 10;
					break;
					IL_012e:
					num = 0;
					break;
				}
			}
		}
	}
}
