namespace VGame.YIUI.Lobby
{
	public static class LobbyCoachLv3TipRedDotHelper
	{
		public const int TipsTextID = 1440014;

		private const ERedDot Key = ERedDot.LobbyCoachLv3Tip;

		private const int TargetPassedLevel = 3;

		public static bool IsActive
		{
			get
			{
				int num = 12;
				Scene clientScene = default;
				FunctionUnlockComponent functionUnlockComponent = default;
				CoachComponent coachComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					default:
						clientScene = YIUIComponent.ClientScene;
						if (clientScene != null)
						{
							num = 5;
							break;
						}
						goto IL_00e1;
					case 4:
						if (CfgManager.tables != null)
						{
							num = 9;
							break;
						}
						goto IL_0060;
					case 2:
						functionUnlockComponent = ((Entity)(clientScene)).FunctionUnlockComp();
						num = ((functionUnlockComponent != null) ? 10 : 3);
						break;
					case 13:
						return (byte)(0) != 0;
					case 8:
						return (byte)(0) != 0;
					case 0:
						return (byte)(0) != 0;
					case 11:
						coachComponent = ((Entity)(clientScene)).CoachComp();
						if (coachComponent != null)
						{
							num = 6;
							break;
						}
						goto IL_0114;
					case 3:
						return (byte)(0) != 0;
					case 9:
						if (((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)(63)) != null)
						{
							num = 2;
							break;
						}
						goto IL_0060;
					case 6:
						if (coachComponent.CoachLevel > 0)
						{
							num = 7;
							break;
						}
						goto IL_0114;
					case 5:
						if (!((Entity)(clientScene)).IsDisposed)
						{
							num = 4;
							break;
						}
						goto IL_00e1;
					case 10:
						num = (((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(26)) ? 11 : 1);
						break;
					case 7:
						{
							return ExprUtility.Subtract((coachComponent.CoachLevel), (ExprUtility.Xor((-2097817526), (-2097817525)))) < 3;
						}
						IL_00e1:
						num = 8;
						break;
						IL_0060:
						num = 13;
						break;
						IL_0114:
						num = 0;
						break;
					}
				}
			}
		}

		public static void Refresh(VGameRedDotBindMultiple bind)
		{
			int num = 6;
			Scene clientScene = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 8:
					if (((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)(ExprUtility.Add((575908696), (-575908633)))) == null)
					{
						return;
					}
					if ((object)bind != null)
					{
						num = 5;
						break;
					}
					goto IL_012e;
				case 4:
					if (!((Entity)(clientScene)).IsDisposed)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					((VGameRedDotBindMultiple)(bind)).SetExtra((ERedDot)(63), (string)(Lang.GetText((1440014), (((byte)(0))) != 0)));
					goto IL_012e;
				case 2:
				{
					int num7 = ExprUtility.Add((575908696), (-575908633));
					if (!LobbyCoachLv3TipRedDotHelper.IsActive)
					{
						num5 = num7;
						num = 3;
					}
					else
					{
						num5 = num7;
						num = 9;
					}
					break;
				}
				case 3:
					num4 = num5;
					num6 = 0;
					goto IL_0198;
				case 1:
					if (((Entity)(clientScene)).GetComponent<UIRedDotComponent>() == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (CfgManager.tables != null)
					{
						num = 8;
						break;
					}
					return;
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						return;
					}
					num = 4;
					break;
				case 9:
					num4 = num5;
					num6 = 1;
					goto IL_0198;
				case 7:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_0198:
					num3 = num6;
					num2 = num4;
					num = 7;
					break;
					IL_012e:
					num = 2;
					break;
				}
			}
		}

		public static void Dismiss()
		{
						goto __obf_state_825_default;
			__obf_state_825_0:
				if (!OneShotRedDotHelper.Dismiss((ERedDot)(63)))
				{
					goto __obf_state_825_3;
				}
				return;
			__obf_state_825_3:
				RedDotHelper.SetCount((ERedDot)(ExprUtility.Add((575908696), (-575908633))), (ExprUtility.Multiply((-1691519837), (0))));
				return;
			__obf_state_825_default:
				if (!LobbyCoachLv3TipRedDotHelper.IsActive)
				{
					return;
				}
				goto __obf_state_825_2;
			__obf_state_825_2:
				if (((Entity)(YIUIComponent.ClientScene)).GetComponent<UIRedDotComponent>() == null)
				{
					return;
				}
				goto __obf_state_825_0;


		}
	}
}
