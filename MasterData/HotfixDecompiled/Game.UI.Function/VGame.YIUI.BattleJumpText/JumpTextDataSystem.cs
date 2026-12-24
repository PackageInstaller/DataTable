namespace VGame.YIUI.BattleJumpText
{
	public static class JumpTextDataSystem
	{
		public static JumpTextSetting GetSetting(this JumpTextType self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return JumpTextSetting.Create((1908845755), (1671585825), (479382049), (-599366940), (-954085569));
				case 0:
					return YIUI_BattleJumpTextComponent.JumpTextSettingDic[self];
				}
				num = ((!YIUI_BattleJumpTextComponent.JumpTextSettingDic.ContainsKey(self)) ? 2 : 0);
			}
		}

		public static float GetBaseDuration(this JumpTextType self)
		{
			return ((JumpTextType)((int)self)).GetSetting().BaseDuration;
		}

		public static float GetBaseScale(this JumpTextType self)
		{
			return ((JumpTextType)((int)self)).GetSetting().BaseScale;
		}

		public static float GetMinRadius(this JumpTextType self)
		{
			return ((JumpTextType)((int)self)).GetSetting().MinRadius;
		}

		public static float GetRadius(this JumpTextType self)
		{
			return ((JumpTextType)((int)self)).GetSetting().Radius;
		}

		public static float GetAngleRange(this JumpTextType self)
		{
			return ((JumpTextType)((int)self)).GetSetting().AngleRange;
		}
	}
}
