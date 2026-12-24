namespace VGame.YIUI.CharacterDetails
{
	public static class CharacterDetailsUtil
	{
		public static void ShowStyleTips(int battleCharacterID, int styleID, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			List<int> value = default;
			IPCharacterData iPCharacterData = default;
			BattleCharacterData battleCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					int num2 = value.IndexOf(styleID);
					if (iPCharacterData.Unlocked || num2 != 0)
					{
						if (battleCharacterData == null)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 1;
					}
					break;
				}
				default:
					iPCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => x.IP == ip)));
					battleCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetBattleCharacterData((battleCharacterID));
					if (((TeamPresetComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>())).styleList.TryGetValue(battleCharacterID, out value))
					{
						num = 4;
						break;
					}
					return;
				case 2:
				{
					string text2 = Lang.GetText((300062), (((byte)(0))) != 0);
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					int num6 = 0;
					TraceRt.ViewEnter((161834377));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
				case 1:
				{
					string text = Lang.GetText((300839), (((byte)(0))) != 0);
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					int num4 = 0;
					TraceRt.ViewEnter((16034447));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					if (!((BattleCharacterData)(battleCharacterData)).IsStyleUnlockInBattleCharacter((styleID)))
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}
	}
}
