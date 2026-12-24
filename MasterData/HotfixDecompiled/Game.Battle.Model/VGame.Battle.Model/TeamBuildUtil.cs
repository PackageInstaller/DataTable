namespace VGame.Battle.Model
{
	public class TeamBuildUtil
	{
		public static CharacterBuildData GetMercenaryBuildData(int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_004f;
			IL_004f:
			num = 4;
			goto IL_000b;
			IL_000b:
			cfg.Board.CMercenary cMercenary = default;
			CharacterBuildData result = default;
			cfg.character.CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cMercenary = ((cfg.Board.TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).GetOrDefault((id));
					result.VTypeID = -1;
					result.StyleID = -1;
					result.bMercenary = (byte)(0) != 0;
					result.Level = ExprUtility.Xor((-2097817526), (-2097817525));
					result.ipid = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					if (cMercenary != null)
					{
						num = 3;
						continue;
					}
					goto IL_0195;
				case 3:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((cfg.Board.CMercenary)(cMercenary)).VTypeID));
					if (cCharacter != null)
					{
						num = 1;
						continue;
					}
					goto IL_018a;
				case 2:
					result.VTypeID = ((cfg.Board.CMercenary)(cMercenary)).VTypeID;
					result.StyleID = ((cfg.Board.CMercenary)(cMercenary)).StyleID;
					result.Level = ((cfg.Board.CMercenary)(cMercenary)).Level;
					result.bMercenary = (byte)(1) != 0;
					goto IL_0195;
				case 1:
					{
						result.ipid = ((cfg.character.CCharacter)(cCharacter)).IpId;
						goto IL_018a;
					}
					IL_0195:
					return result;
					IL_018a:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((352971081), (id));
			goto IL_004f;
		}
	}
}
