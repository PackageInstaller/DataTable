namespace VGame.YIUI.CharacterCreatTeam
{
	public static class LeaderStatusPreviewHelper
	{
		public static int GetPreviewLeaderStatusId(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 2;
			cfg.ip_character.CUpgradeIPCharacter cUpgradeIPCharacter = default;
			object obj = default;
			cfg.ip_character.UpgradeIPCharacterAttr current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					cUpgradeIPCharacter = ((cfg.ip_character.TbUpgradeIPCharacter)(((Tables)(CfgManager.tables)).TbUpgradeIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cUpgradeIPCharacter == null)
					{
						obj2 = null;
						goto IL_0092;
					}
					num = 1;
					break;
				case 0:
					return 0;
				case 1:
					obj2 = ((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList;
					goto IL_0092;
				case 3:
					num = ((obj != null) ? 4 : 0);
					break;
				case 4:
					{
						int result = 0;
						int num2 = ExprUtility.Multiply((1818923289), (1456587991));
						List<cfg.ip_character.UpgradeIPCharacterAttr>.Enumerator enumerator = ((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((cfg.ip_character.UpgradeIPCharacterAttr)(current)).LeaderStatus != 0)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return result;
									case 1:
										if (((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level < num2)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										result = ((cfg.ip_character.UpgradeIPCharacterAttr)(current)).LeaderStatus;
										num2 = ((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level;
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0092:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}
	}
}
