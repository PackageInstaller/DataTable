namespace VGame.YIUI.Dorm
{
	public static class DormRedPointHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public cfg.ip_character.IPCharacterEnum current;

			internal bool <RefreshInDorm>b__0(IPCharacterData x)
			{
				return x.IP == current;
			}
		}

		public static void RefreshEntrance()
		{
			int num = 2;
			Scene scene = default;
			int num5 = default;
			CharacterComponent characterComponent = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				int num6;
				int num7;
				switch (num)
				{
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 8;
					}
					break;
				}
				case 6:
					obj2 = null;
					goto IL_00fc;
				case 8:
					obj2 = ((Entity)(scene)).CharacterComp();
					goto IL_00fc;
				case 7:
					num6 = num5;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0122;
				case 3:
					num6 = num5;
					num7 = 1;
					goto IL_0122;
				case 5:
				{
					int num4 = 13;
					if (!((CharacterComponent)(characterComponent)).HasAnyUnlockedFavorRewardCanClaim())
					{
						num5 = num4;
						num = 7;
					}
					else
					{
						num5 = num4;
						num = 3;
					}
					break;
				}
				case 4:
					RedDotHelper.SetCount((ERedDot)(13), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 0:
					characterComponent = (CharacterComponent)obj;
					num = ((characterComponent == null) ? 4 : 5);
					break;
				case 1:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_00fc:
					obj = obj2;
					num = 0;
					break;
					IL_0122:
					num3 = num7;
					num2 = num6;
					num = 1;
					break;
				}
			}
		}

		public static void RefreshInDorm(cfg.ip_character.IPCharacterEnum current)
		{
			int num = 3;
			Scene scene = default;
			int num5 = default;
			int num9 = default;
			CharacterComponent characterComponent = default;
			object obj3 = default;
			IPCharacterData iPCharacterData = default;
			int num6 = default;
			int num7 = default;
			<>c__DisplayClass1_0 obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				int num10;
				int num11;
				int num12;
				int num13;
				int num4;
				switch (num)
				{
				case 0:
					obj2 = ((Entity)(scene)).CharacterComp();
					goto IL_01dc;
				case 9:
					num10 = num5;
					num11 = 1;
					goto IL_0210;
				case 11:
					obj2 = null;
					goto IL_01dc;
				case 12:
					RedDotHelper.SetCount((ERedDot)(20), (0));
					RedDotHelper.SetCount((ERedDot)(19), (ExprUtility.Multiply((-1691519837), (0))));
					RedDotHelper.SetCount((ERedDot)(13), (0));
					return;
				case 7:
					num12 = num9;
					num13 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0239;
				case 5:
					num12 = num9;
					num13 = 0;
					goto IL_0239;
				case 2:
					num10 = num5;
					num11 = 0;
					goto IL_0210;
				case 6:
					characterComponent = (CharacterComponent)obj3;
					num = ((characterComponent != null) ? 10 : 12);
					continue;
				case 1:
					num4 = num5;
					if (!iPCharacterData.RedPoint)
					{
						goto IL_01f6;
					}
					num5 = num4;
					num = 9;
					continue;
				case 4:
				{
					RedDotHelper.SetCount((ERedDot)(num6), (num7));
					int num8 = 19;
					if (!((CharacterComponent)(characterComponent)).HasOtherUnlockedFavorRewardCanClaim((cfg.ip_character.IPCharacterEnum)((int)obj.current)))
					{
						num9 = num8;
						num = 5;
					}
					else
					{
						num9 = num8;
						num = 7;
					}
					continue;
				}
				case 10:
					iPCharacterData = ((CharacterComponent)(characterComponent)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj.<RefreshInDorm>b__0)));
					num4 = 20;
					if (iPCharacterData != null)
					{
						num5 = num4;
						num = 1;
						continue;
					}
					goto IL_01f6;
				case 8:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						DormRedPointHelper.RefreshEntrance();
						return;
					}
					IL_01dc:
					obj3 = obj2;
					num = 6;
					continue;
					IL_01f6:
					num5 = num4;
					num = 2;
					continue;
					IL_0210:
					num7 = num11;
					num6 = num10;
					num = 4;
					continue;
					IL_0239:
					num3 = num13;
					num2 = num12;
					num = 8;
					continue;
				}
				obj = new <>c__DisplayClass1_0();
				obj.current = current;
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 11;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}
	}
}
