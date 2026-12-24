namespace VGame.YIUI.Phone
{
	public class PhoneMessageConditionHelper : IPhoneMessageConditionParser
	{
		public T ParseDataByMessageGroupId<T>(int messageGroupId, int directoryId) where T : MessageDataBase
		{
			MessageGroup valueOrDefault = ((TbMessageGroup)(((Tables)(CfgManager.tables)).TbMessageGroup)).DataMap.GetValueOrDefault(messageGroupId);
			if (valueOrDefault == null)
			{
				return null;
			}
			if (((MessageGroup)(valueOrDefault)).MessageList.Count <= ExprUtility.Multiply((-1691519837), (0)))
			{
				return null;
			}
			T result = null;
			bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			foreach (MessageData item in ((MessageGroup)(valueOrDefault)).MessageList)
			{
				if (PhoneMessageConditionHelper.Evaluate((ConditionBase)(((MessageData)(item)).MessageCondition), (directoryId)))
				{
					if (flag)
					{
						Log.LogError((string)("[Phone][Condition] 消息组 {0} 存在多个符合条件的配置项，DirectoryId: {1}"), (messageGroupId), (directoryId));
						continue;
					}
					result = ((MessageData)(item)).Value as T;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			return result;
		}

		public static bool Evaluate(ConditionBase condition, int directoryId)
		{
			int num = ((condition != null) ? 5 : 0);
			ConditionCharacterShowPos conditionCharacterShowPos = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return PhoneMessageConditionHelper.EvaluateCharacterShowPos((ConditionCharacterShowPos)(conditionCharacterShowPos), (directoryId));
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((!(condition is ConditionNone)) ? 4 : 1);
					break;
				default:
					return (byte)(1) != 0;
				case 4:
					conditionCharacterShowPos = condition as ConditionCharacterShowPos;
					num = ((conditionCharacterShowPos == null) ? 3 : 2);
					break;
				case 3:
					Log.LogError((string)("[Phone][Condition] 未处理的 ConditionBase 子类：{0}"), (string)(condition.GetType().Name));
					return (byte)(0) != 0;
				}
			}
		}

		private unsafe static bool EvaluateCharacterShowPos(ConditionCharacterShowPos c, int directoryId)
		{
			int num = 12;
			int num2 = default;
			PhoneDirectory phoneDirectory = default;
			IStoryDataProvider storyDataProvider = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj = default;
			YIUIComponent yIUIComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 9:
					return num2 - (1) == ((ConditionCharacterShowPos)(c)).ShowOrder;
				case 6:
					if (((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2)
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 8:
					return (byte)(0) != 0;
				case 10:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 11 : 0);
					continue;
				case 1:
					obj2 = null;
					goto IL_0224;
				case 3:
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).EnsureTeamGroupSnapshot((directoryId), (PhoneDirectory)(phoneDirectory));
					num = (((YIUI_PhoneComponent)(yIUI_PhoneComponent)).TryGetTeamGroupMemberPos((directoryId), ((int)((ConditionCharacterShowPos)(c)).IpID), out num2) ? 9 : 7);
					continue;
				case 13:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj;
					if (yIUI_PhoneComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_00bf;
				case 4:
					if (directoryId > 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bf;
				case 5:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
					if (phoneDirectory != null)
					{
						num = 6;
						continue;
					}
					goto IL_00bf;
				case 2:
					obj2 = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0224;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterShowPos)(c)).IpID))) ? 8 : 14);
					continue;
				case 7:
					return (byte)(0) != 0;
				case 14:
					{
						return ((IStoryDataProvider)(storyDataProvider)).GetCharacterPositionByIP((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterShowPos)(c)).IpID)) == ((ConditionCharacterShowPos)(c)).ShowOrder;
					}
					IL_0224:
					obj = obj2;
					num = 13;
					continue;
					IL_00bf:
					num = 10;
					continue;
				}
				YIUIComponent instance = YIUIComponent.Instance;
				if (instance == null)
				{
					yIUIComponent = instance;
					num = 1;
				}
				else
				{
					yIUIComponent = instance;
					num = 2;
				}
			}
		}
	}
}
