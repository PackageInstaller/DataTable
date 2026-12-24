namespace VGame.YIUI.Phone
{
	public class PhoneGroupMemberHelper : IPhoneGroupMemberQuerier
	{
		public bool IsStaticMemberInGroup(int groupId, int contactDirectoryId)
		{
			int num = 1;
			YIUIComponent yIUIComponent = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj = default;
			List<int> value = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 10:
					obj2 = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0137;
				case 3:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj;
					num = ((yIUI_PhoneComponent != null) ? 2 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					obj2 = null;
					goto IL_0137;
				case 5:
					if (contactDirectoryId > 0)
					{
						num = 6;
						break;
					}
					goto IL_0114;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((!yIUI_PhoneComponent.RuntimeGroupStaticMembers.TryGetValue(groupId, out value) || value == null) ? 8 : 0);
					break;
				case 6:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 9;
					}
					else
					{
						yIUIComponent = instance;
						num = 10;
					}
					break;
				}
				default:
					if (groupId > 0)
					{
						num = 5;
						break;
					}
					goto IL_0114;
				case 0:
					return value.Contains(contactDirectoryId);
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0114:
					num = 7;
					break;
					IL_0137:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		public bool IsDynamicPositionInGroup(int groupId, int position1Based)
		{
			int num = 9;
			List<int> value = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			YIUIComponent yIUIComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					if (position1Based <= 0)
					{
						goto IL_00a4;
					}
					num = 6;
					break;
				case 7:
					return value.Contains(position1Based);
				case 10:
					num = ((!yIUI_PhoneComponent.RuntimeGroupDynamicMembers.TryGetValue(groupId, out value) || value == null) ? 0 : 7);
					break;
				case 3:
					obj2 = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0146;
				case 8:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj;
					num = ((yIUI_PhoneComponent == null) ? 1 : 10);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					obj2 = null;
					goto IL_0146;
				case 6:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 2;
					}
					else
					{
						yIUIComponent = instance;
						num = 3;
					}
					break;
				}
				default:
					if (groupId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_00a4;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0146:
					obj = obj2;
					num = 8;
					break;
					IL_00a4:
					num = 4;
					break;
				}
			}
		}

		public bool IsContactInGroup(int groupId, int contactDirectoryId)
		{
			int num = 15;
			PhoneDirectory phoneDirectory = default;
			YIUIComponent yIUIComponent = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj2 = default;
			List<int> value2 = default;
			List<int> list = default;
			List<int> value = default;
			List<int> list2 = default;
			int num6 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				List<int> list3;
				object obj;
				IStoryDataProvider storyDataProvider;
				List<int>.Enumerator enumerator2;
				switch (num)
				{
				case 9:
					list3 = new List<int>(((PhoneDirectory)(phoneDirectory)).Parameter);
					goto IL_0394;
				case 1:
					if (((PhoneDirectory)(phoneDirectory)).Parameter != null)
					{
						num = 9;
						continue;
					}
					list3 = new List<int>();
					goto IL_0394;
				case 0:
					return (byte)(1) != 0;
				case 12:
					obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0386;
				case 17:
					if (((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2)
					{
						goto IL_0228;
					}
					goto IL_0272;
				case 16:
					num = ((((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)2) ? 1 : 24);
					continue;
				case 4:
					return (byte)(0) != 0;
				default:
					if (groupId > 0)
					{
						num = 8;
						continue;
					}
					goto IL_01be;
				case 8:
					if (contactDirectoryId <= 0)
					{
						goto IL_01be;
					}
					num = 10;
					continue;
				case 19:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj2;
					num = ((yIUI_PhoneComponent == null) ? 4 : 2);
					continue;
				case 14:
					if (value2.Contains(contactDirectoryId))
					{
						num = 23;
						continue;
					}
					goto IL_0090;
				case 23:
					return (byte)(1) != 0;
				case 6:
					if (list.Contains(contactDirectoryId))
					{
						num = 0;
						continue;
					}
					goto IL_0090;
				case 24:
					list = YIUI_PhoneComponentSystem.BuildTeamGroupDefaultStaticList((PhoneDirectory)(phoneDirectory));
					goto IL_023e;
				case 11:
					value = new List<int>();
					if (((PhoneDirectory)(phoneDirectory)).DynamicParameter != null)
					{
						num = 25;
						continue;
					}
					goto IL_0442;
				case 18:
					num = ((!yIUI_PhoneComponent.RuntimeGroupStaticMembers.TryGetValue(groupId, out value2) || value2 == null) ? 16 : 14);
					continue;
				case 10:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 20;
					}
					else
					{
						yIUIComponent = instance;
						num = 12;
					}
					continue;
				}
				case 2:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((groupId));
					if (phoneDirectory != null)
					{
						num = 13;
						continue;
					}
					goto IL_0272;
				case 13:
					if (((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)(1))
					{
						num = 17;
						continue;
					}
					goto IL_0228;
				case 21:
					list = list2;
					goto IL_023e;
				case 5:
					value = null;
					if (!yIUI_PhoneComponent.RuntimeGroupDynamicMembers.TryGetValue(groupId, out value) || value == null)
					{
						num = 11;
						continue;
					}
					goto IL_0442;
				case 20:
					obj = null;
					goto IL_0386;
				case 7:
					if (((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 25:
					{
						List<SpeakerPosition>.Enumerator enumerator = ((PhoneDirectory)(phoneDirectory)).DynamicParameter.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03ed:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_03bd;
									}
									SpeakerPosition current = enumerator.Current;
									value.Add((int)current);
									goto IL_03ed;
									continue;
									end_IL_03bd:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0442;
					}
					IL_0386:
					obj2 = obj;
					num = 19;
					continue;
					IL_01be:
					num = 22;
					continue;
					IL_0394:
					list2 = list3;
					num = 21;
					continue;
					IL_0442:
					switch (0)
					{
					}
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					enumerator2 = value.GetEnumerator();
					try
					{
						while (true)
						{
							IL_052f:
							num = 3;
							while (true)
							{
								int num4;
								switch (num)
								{
								case 4:
									num4 = 0;
									goto IL_059e;
								default:
									num6 = enumerator2.Current - ExprUtility.Xor((-2097817526), (-2097817525));
									num = ((storyDataProvider != null) ? 6 : 4);
									continue;
								case 7:
									num5 = num3;
									if (num5 > 0)
									{
										num = 0;
										continue;
									}
									break;
								case 6:
									num4 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num6));
									goto IL_059e;
								case 3:
									if (enumerator2.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_046c;
								case 0:
									num2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num5));
									if (num2 > 0)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									return (byte)(1) != 0;
								case 1:
									{
										if (num2 == contactDirectoryId)
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_059e:
									num3 = num4;
									num = 7;
									continue;
								}
								goto IL_052f;
								continue;
								end_IL_046c:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
					IL_023e:
					num = 6;
					continue;
					IL_0272:
					num = 3;
					continue;
					IL_0228:
					num = 18;
					continue;
					IL_0090:
					num = 7;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}
	}
}
