namespace VGame.YIUI.Phone
{
	public static class PhoneStorageContextUtil
	{
		public static bool CanPersistLocal
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (PhoneStorageContextUtil.IsInStoryReviewScope() ? 1 : 0) == 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((PhoneStorageContextUtil.GetCultivationScriptId() > 0) ? 2 : 1);
				}
			}
		}

		public static int GetCultivationScriptId()
		{
			int num = 4;
			CultivationComponent cultivationComponent = default;
			SystemDomainComponent systemDomainComponent = default;
			Scene clientScene = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					if (((Entity)(cultivationComponent)).IsDisposed)
					{
						goto IL_007d;
					}
					num = 8;
					break;
				case 0:
					num2 = (((((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(2)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_016a;
				case 10:
					if (!((Entity)(clientScene)).IsDisposed)
					{
						num = 9;
						break;
					}
					goto IL_0147;
				case 9:
				{
					SystemDomainComponent systemDomainComponent2 = ((Entity)(clientScene)).SystemDomainComp();
					if (systemDomainComponent2 == null)
					{
						systemDomainComponent = systemDomainComponent2;
						num = 2;
					}
					else
					{
						systemDomainComponent = systemDomainComponent2;
						num = 0;
					}
					break;
				}
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 10;
						break;
					}
					goto IL_0147;
				case 11:
					return 0;
				case 7:
					num = ((num3 == 0) ? 5 : 11);
					break;
				case 6:
					return 0;
				case 5:
					cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					if (cultivationComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_007d;
				case 2:
					num2 = 1;
					goto IL_016a;
				case 8:
					{
						return ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
					}
					IL_0147:
					num = 6;
					break;
					IL_016a:
					num3 = num2;
					num = 7;
					break;
					IL_007d:
					num = 1;
					break;
				}
			}
		}

		public static bool IsInStoryReviewScope()
		{
			Scene clientScene = default;
						goto __obf_state_424_default;
			__obf_state_424_default:
				clientScene = YIUIComponent.ClientScene;
				if (clientScene != null)
				{
					goto __obf_state_424_2;
				}
				goto IL_0039;
			__obf_state_424_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_424_2:
				if (!((Entity)(clientScene)).IsDisposed)
				{
					goto __obf_state_424_3;
				}
				goto IL_0039;
			__obf_state_424_3:
				{
					return ((StoryComponent)(((Entity)(clientScene)).GetComponent<StoryComponent>())).IsInStoryReviewScope();
				}
			IL_0039:
				goto __obf_state_424_0;


		}
	}
}
