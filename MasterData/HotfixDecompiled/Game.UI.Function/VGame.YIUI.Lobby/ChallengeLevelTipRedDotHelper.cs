namespace VGame.YIUI.Lobby
{
	public static class ChallengeLevelTipRedDotHelper
	{
		public const int TipsTextID = 1433302;

		private const string DismissedPrefKey = "Lobby.ChallengeLevelTip.Dismissed";

		private static bool GuideEnabled => Game.Base.Runtime.Config.RuntimeSettings.NewbieGuideEnable;

		public static bool IsActive
		{
			get
			{
								goto __obf_state_821_default;
				__obf_state_821_2:
					return (ChallengeLevelTipRedDotHelper.IsDismissed() ? 1 : 0) == 0;
				__obf_state_821_default:
					if (ChallengeLevelTipRedDotHelper.GuideEnabled)
					{
						goto __obf_state_821_1;
					}
					goto IL_009a;
				__obf_state_821_1:
					if (DungeonNewbieGuide.IsCompleted((3003301)))
					{
						goto __obf_state_821_3;
					}
					goto IL_009a;
				__obf_state_821_3:
					if (!DungeonNewbieGuide.IsCompleted((3003302)))
					{
						goto __obf_state_821_2;
					}
					goto IL_009a;
				__obf_state_821_4:
					{
						return (byte)(0) != 0;
					}
				IL_009a:
					goto __obf_state_821_4;


			}
		}

		private static bool IsDismissed()
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = null;
					goto IL_00ae;
				case 3:
					return ((LocalStorageComponent)(localStorageComponent)).GetBoolAccountPref((string)("Lobby.ChallengeLevelTip.Dismissed"), (((byte)(0))) != 0);
				case 2:
					if (localStorageComponent.CurrentUid != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0071;
				case 6:
					obj2 = ((Entity)(scene)).LocalStorageComp();
					goto IL_00ae;
				case 4:
					localStorageComponent = (LocalStorageComponent)obj;
					if (localStorageComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_0071:
					num = 5;
					continue;
					IL_00ae:
					obj = obj2;
					num = 4;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 0;
				}
				else
				{
					scene = clientScene;
					num = 6;
				}
			}
		}

		public static void Refresh(VGameRedDotBindMultiple bind)
		{
			int num = 5;
			Scene scene = default;
			int num5 = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj;
				int num4;
				int num6;
				switch (num)
				{
				case 4:
					obj = ((Entity)(scene)).GetComponent<UIRedDotComponent>();
					goto IL_0108;
				case 7:
					num4 = num5;
					num6 = 0;
					goto IL_012c;
				case 8:
				{
					int num7 = 57;
					if (!ChallengeLevelTipRedDotHelper.IsActive)
					{
						num5 = num7;
						num = 7;
					}
					else
					{
						num5 = num7;
						num = 2;
					}
					break;
				}
				case 6:
					((VGameRedDotBindMultiple)(bind)).SetExtra((ERedDot)(57), (string)(Lang.GetText((1433302), (((byte)(0))) != 0)));
					goto IL_00da;
				case 0:
					obj = null;
					goto IL_0108;
				case 3:
					if (obj2 != null)
					{
						if ((object)bind != null)
						{
							num = 6;
							break;
						}
						goto IL_00da;
					}
					return;
				case 2:
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012c;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 4;
					}
					break;
				}
				case 1:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_0108:
					obj2 = obj;
					num = 3;
					break;
					IL_012c:
					num3 = num6;
					num2 = num4;
					num = 1;
					break;
					IL_00da:
					num = 8;
					break;
				}
			}
		}

		public static void Dismiss()
		{
			int num = 0;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_00a2;
				case 2:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					obj = ((Entity)(scene)).LocalStorageComp();
					goto IL_00a2;
				case 4:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 5:
					if (localStorageComponent.CurrentUid == 0L)
					{
						return;
					}
					num = 6;
					break;
				default:
					if (!ChallengeLevelTipRedDotHelper.IsActive)
					{
						return;
					}
					num = 4;
					break;
				case 6:
					{
						((LocalStorageComponent)(localStorageComponent)).SetBoolAccountPref((string)("Lobby.ChallengeLevelTip.Dismissed"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (string)("default"));
						RedDotHelper.SetCount((ERedDot)(57), (0));
						return;
					}
					IL_00a2:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}
	}
}
