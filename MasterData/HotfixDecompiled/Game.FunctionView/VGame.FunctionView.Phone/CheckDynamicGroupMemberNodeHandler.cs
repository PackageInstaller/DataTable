namespace VGame.FunctionView.Phone
{
	public class CheckDynamicGroupMemberNodeHandler : ACheckNodeHandler<CheckDynamicGroupMemberNode>
	{
		protected override bool CheckConditionLegality(CheckDynamicGroupMemberNode node)
		{
			int num = ((node == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogWarning((string)("[CheckDynamicGroupMemberNode] GroupId 未配置，条件非法"));
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((node.GroupId > 0) ? 2 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		protected override bool CheckCondition(CheckDynamicGroupMemberNode node)
		{
			int num = ((node != null) ? 11 : 2);
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			bool flag = default;
			bool flag2 = default;
			IStoryDataProvider storyDataProvider2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogWarning((string)("[CheckDynamicGroupMemberNode] StoryDataProvider 为空"));
					return (byte)(0) != 0;
				case 10:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 14 : 12);
					break;
				case 0:
					if (iPCharacterEnum2 == (IPCharacterEnum)-1)
					{
						goto IL_0181;
					}
					num = 7;
					break;
				case 7:
					return CheckDynamicGroupMemberNodeHandler.IsCharacterInGroup((node.GroupId), (IPCharacterEnum)((int)iPCharacterEnum2)) == node.IsInGroup;
				case 9:
					Log.LogInfo((string)(ZString.Format((string)("[CheckDynamicGroupMemberNode] 站位对应角色不匹配：期望 {0}，实际 {1}，条件不成立"), (IPCharacterEnum)((int)node.CharacterIP), (IPCharacterEnum)((int)iPCharacterEnum))));
					return (byte)(0) != 0;
				case 15:
					return CheckDynamicGroupMemberNodeHandler.IsCharacterInGroup((node.GroupId), (IPCharacterEnum)((int)node.CharacterIP)) == node.IsInGroup;
				case 6:
					if (((flag ? 1 : 0) == 0) & flag2)
					{
						num = 5;
					}
					else
					{
						num = ((!flag || flag2) ? 3 : 15);
					}
					break;
				case 14:
					Log.LogWarning((string)("[CheckDynamicGroupMemberNode] StoryDataProvider 为空"));
					return (byte)(0) != 0;
				case 5:
					storyDataProvider2 = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider2 == null) ? 1 : 13);
					break;
				case 13:
				{
					int num3 = node.Position - (1);
					iPCharacterEnum2 = ((IStoryDataProvider)(storyDataProvider2)).GetCharacterIpIdByPosition((num3));
					if (iPCharacterEnum2 != IPCharacterEnum.None)
					{
						num = 0;
						break;
					}
					goto IL_0181;
				}
				case 11:
					flag = (uint)node.CharacterIP > (uint)(0);
					flag2 = node.Position > 0;
					num = ((!(flag & flag2)) ? 6 : 10);
					break;
				case 8:
					return CheckDynamicGroupMemberNodeHandler.IsCharacterInGroup((node.GroupId), (IPCharacterEnum)((int)node.CharacterIP)) == node.IsInGroup;
				default:
					return (byte)(0) != 0;
				case 12:
				{
					int num2 = node.Position - (1);
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num2));
					num = ((iPCharacterEnum == node.CharacterIP) ? 8 : 9);
					break;
				}
				case 4:
					return (node.IsInGroup ? 1 : 0) == 0;
				case 3:
					{
						return PhoneGroupMemberBridge.IsStaticMemberInGroup((node.GroupId), (PhoneCommon.SelfId)) == node.IsInGroup;
					}
					IL_0181:
					num = 4;
					break;
				}
			}
		}

		private static bool IsCharacterInGroup(int groupId, IPCharacterEnum characterIp)
		{
			int num;
			if (characterIp != IPCharacterEnum.None)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0052;
			IL_0052:
			num = 2;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterPositionByIP((IPCharacterEnum)((int)characterIp));
					if (num3 >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 9:
					return (byte)(1) != 0;
				case 0:
				{
					int num4 = num3 + (1);
					if (PhoneGroupMemberBridge.IsDynamicPositionInGroup((groupId), (num4)))
					{
						num = 9;
						continue;
					}
					goto IL_0049;
				}
				case 7:
					num2 = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((IPCharacterEnum)((int)characterIp));
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					goto IL_005b;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 5;
						continue;
					}
					goto IL_0049;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					if (PhoneGroupMemberBridge.IsStaticMemberInGroup((groupId), (num2)))
					{
						num = 8;
						continue;
					}
					goto IL_005b;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0049:
					num = 1;
					continue;
					IL_005b:
					num = 6;
					continue;
				}
				if (characterIp == (IPCharacterEnum)-1)
				{
					break;
				}
				num = 7;
			}
			goto IL_0052;
		}
	}
}
