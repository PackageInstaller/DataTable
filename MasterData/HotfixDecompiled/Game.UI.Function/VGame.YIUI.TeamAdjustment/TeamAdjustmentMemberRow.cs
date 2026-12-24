namespace VGame.YIUI.TeamAdjustment
{
	public sealed class TeamAdjustmentMemberRow : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public string tip;

			internal void <BindStandby>b__0()
			{
				string text = tip;
				int num = 0;
				int num2 = 0;
				TraceRt.ViewEnter((ExprUtility.Xor((-1238449589), (-1329709021))));
				UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
				TraceRt.ViewExit();
			}
		}

		private const int UnknownProfessionColorState = 3;

		[SerializeField]
		private UIStateBinder professionColor;

		[SerializeField]
		private Image portrait;

		[SerializeField]
		private Image restrictedPortrait;

		[SerializeField]
		private GameObject standbyLabel;

		[SerializeField]
		private Button restrictionButton;

		[SerializeField]
		private Button selectButton;

		[SerializeField]
		private UIStateBinder selectState;

		[SerializeField]
		private UIStateBinder teamState;

		public Button BindStandby(int configId, int styleId, bool full, int? restrictedDays)
		{
			int num = 8;
			UIStateBinder uIStateBinder4 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			<>c__DisplayClass9_0 obj = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				UIStateBinder uIStateBinder3;
				switch (num)
				{
				case 5:
					uIStateBinder2 = uIStateBinder4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_027b;
				case 7:
					((UIStateBinder)(uIStateBinder)).ApplyState((num2));
					((UnityEventBase)(((Button)(selectButton)).onClick)).RemoveAllListeners();
					((GameObject)(standbyLabel)).SetActive(((((restrictedDays.HasValue ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(restrictionButton)).gameObject)).SetActive(((restrictedDays.HasValue ? ((byte)1) : ((byte)0))) != 0);
					((UnityEventBase)(((Button)(restrictionButton)).onClick)).RemoveAllListeners();
					if (restrictedDays.HasValue)
					{
						num = 6;
						break;
					}
					goto IL_01c1;
				case 2:
					obj.tip += $"（剩余{restrictedDays.Value}天）";
					goto IL_0183;
				default:
					((TeamAdjustmentMemberRow)(this)).BindCharacter((configId), (styleId), ((restrictedDays.HasValue ? ((byte)1) : ((byte)0))) != 0);
					((UIStateBinder)(teamState)).ApplyState((1));
					uIStateBinder3 = selectState;
					if (!full)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 3;
						break;
					}
					goto IL_026f;
				case 0:
					uIStateBinder2 = uIStateBinder4;
					num3 = 2;
					goto IL_027b;
				case 3:
					uIStateBinder3 = uIStateBinder4;
					if (!restrictedDays.HasValue)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 5;
						break;
					}
					goto IL_026f;
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(restrictionButton)).onClick)).AddListener((UnityAction)(new UnityAction(obj.<BindStandby>b__0)));
					goto IL_01c1;
				case 6:
				{
					obj = new <>c__DisplayClass9_0();
					((UIStateBinder)(professionColor)).ApplyState((ExprUtility.Add((2018297415), (-2018297411))));
					string text = ((cfg.ip_character.CIPCharacter)(((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configId)))).IpId_Ref)).Name;
					obj.tip = text + "处于「不合作」状态，暂时无法出战";
					if (restrictedDays.Value > 0)
					{
						num = 2;
						break;
					}
					goto IL_0183;
				}
				case 4:
					{
						return selectButton;
					}
					IL_027b:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 7;
					break;
					IL_01c1:
					num = 4;
					break;
					IL_026f:
					uIStateBinder4 = uIStateBinder3;
					num = 0;
					break;
					IL_0183:
					num = 1;
					break;
				}
			}
		}

		public void BindCharacter(int configId, int styleId)
		{
			((TeamAdjustmentMemberRow)(this)).BindCharacter((configId), (styleId), (((byte)(0))) != 0);
		}

		private void BindCharacter(int configId, int styleId, bool restricted)
		{
			int num = (restricted ? 7 : 8);
			int num6 = default;
			bool flag = default;
			int num3 = default;
			Image image = default;
			while (true)
			{
				Image image2;
				int num4;
				int num2;
				switch (num)
				{
				case 0:
				{
					int num5 = num6;
					((UIStateBinder)(professionColor)).ApplyState((num5));
					if (flag)
					{
						image2 = restrictedPortrait;
						goto IL_0191;
					}
					num = 1;
					break;
				}
				case 4:
					if (styleId <= 0)
					{
						num4 = 3;
						goto IL_0184;
					}
					num = 3;
					break;
				case 3:
					num4 = (int)((CCharacterStyle)(((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((configId), (styleId)))).Tag;
					goto IL_0184;
				case 1:
					image2 = portrait;
					goto IL_0191;
				case 6:
					flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(portrait)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(restrictedPortrait) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_012e;
				case 5:
					((GameObject)(((UnityEngine.Component)(restrictedPortrait)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_012e;
				default:
					num2 = ((UnityEngine.Object)(restrictedPortrait) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0178;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0178;
				case 2:
					{
						((ETTask)(((Image)(image)).SetCharacterIconByID((configId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (ECharacterIconSize)(1)))).Coroutine();
						return;
					}
					IL_0178:
					num3 = num2;
					num = 6;
					break;
					IL_0191:
					image = image2;
					num = 2;
					break;
					IL_012e:
					num = 4;
					break;
					IL_0184:
					num6 = num4;
					num = 0;
					break;
				}
			}
		}
	}
}
