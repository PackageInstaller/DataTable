namespace VGame.YIUI.CultivationMain
{
	public sealed class CultivationAvatarIcon : CultivationAvatarIconBase
	{
		public void Update(CultivationCharacterBriefData data)
		{
			int num = 1;
			CultivationAvatarIcon cultivationAvatarIcon3 = default;
			CultivationAvatarIcon cultivationAvatarIcon = default;
			int num2 = default;
			while (true)
			{
				CultivationAvatarIcon cultivationAvatarIcon2;
				int num3;
				switch (num)
				{
				case 3:
					cultivationAvatarIcon2 = cultivationAvatarIcon3;
					num3 = 0;
					goto IL_0070;
				case 2:
					cultivationAvatarIcon2 = cultivationAvatarIcon3;
					num3 = 1;
					goto IL_0070;
				case 0:
					{
						((CultivationAvatarIconBase)(cultivationAvatarIcon)).ApplyStateTeam((CultivationAvatarIconBase.ETeam)(num2));
						return;
					}
					IL_0070:
					num2 = num3;
					cultivationAvatarIcon = cultivationAvatarIcon2;
					num = 0;
					continue;
				}
				((CultivationAvatarIcon)(this)).UpdateAvatarIcon((cfg.ip_character.IPCharacterEnum)((int)data.IP));
				if (!data.IsLeader)
				{
					cultivationAvatarIcon3 = this;
					num = 3;
				}
				else
				{
					cultivationAvatarIcon3 = this;
					num = 2;
				}
			}
		}

		private void UpdateAvatarIcon(cfg.ip_character.IPCharacterEnum characterID)
		{
			((ETTask)(((Image)(((CultivationAvatarIconBase)(this)).u_ComIconImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)characterID), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
