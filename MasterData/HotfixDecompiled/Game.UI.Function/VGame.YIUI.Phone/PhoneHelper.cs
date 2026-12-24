namespace VGame.YIUI.Phone
{
	public static class PhoneHelper
	{
		private const string EllipsisStr = "……";

		public static void SetFriendName(TextMeshProUGUI textMeshProUGUI, DirectoryFriend directoryFriend)
		{
			int num = 1;
			PhoneDirectory phoneDirectory2 = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(textMeshProUGUI)).text = (string)(string.Empty);
					phoneDirectory2 = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryFriend.DirectoryId));
					if (phoneDirectory2 == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (((PhoneDirectory)(phoneDirectory2)).Type == DirectoryType.INDIVIDUAL)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryFriend.FriendId));
					if (phoneDirectory == null)
					{
						return;
					}
					num = 5;
					break;
				default:
					num = ((directoryFriend.DirectoryId != PhoneCommon.SelfId) ? 0 : 4);
					break;
				case 4:
					((TMP_Text)(textMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 5:
					((TMP_Text)(textMeshProUGUI)).text = (string)(((PhoneDirectory)(phoneDirectory)).Name);
					return;
				}
			}
		}

		public static void SetAvatar(RawImage rawImage, DirectoryFriend directory, string loaderName, bool isSetNativeSize = false)
		{
			int num = 5;
			YIUIComponent yIUIComponent = default;
			PhoneDirectory phoneDirectory = default;
			PhoneDirectory phoneDirectory2 = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 1;
					}
					else
					{
						yIUIComponent = instance;
						num = 3;
					}
					break;
				}
				case 12:
					phoneDirectory = null;
					if (((PhoneDirectory)(phoneDirectory2)).Type == (DirectoryType)2)
					{
						num = 8;
						break;
					}
					goto IL_00ac;
				case 0:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj2;
					num = ((yIUI_PhoneComponent != null) ? 11 : 13);
					break;
				case 9:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num3));
					goto IL_0135;
				case 2:
					num3 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num2));
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 9;
						break;
					}
					goto IL_0135;
				case 6:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directory.FriendId));
					goto IL_0135;
				case 7:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(rawImage), (string)(((PhoneDirectory)(phoneDirectory2)).Icon), (string)(loaderName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0129;
				default:
					phoneDirectory2 = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directory.DirectoryId));
					if (directory.FriendId != PhoneCommon.SelfId)
					{
						if (phoneDirectory2 != null)
						{
							num = 4;
							break;
						}
						return;
					}
					goto IL_0129;
				case 4:
					if (((PhoneDirectory)(phoneDirectory2)).Type == DirectoryType.INDIVIDUAL)
					{
						num = 7;
						break;
					}
					goto IL_0129;
				case 3:
					obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_02ba;
				case 13:
					num2 = (int)((IStoryDataProvider)(StoryComponentSystem.GetStoryDataProvider())).GetCharacterIpIdByPosition((directory.FriendId - ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01cc;
				case 1:
					obj = null;
					goto IL_02ba;
				case 8:
					if (directory.FriendId > 4)
					{
						goto IL_00ac;
					}
					num = 10;
					break;
				case 11:
					num2 = ((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetTeamGroupMemberIpId((directory.DirectoryId), (directory.FriendId));
					goto IL_01cc;
				case 14:
					{
						VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(rawImage), (string)(((PhoneDirectory)(phoneDirectory)).Icon), (string)(loaderName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0135:
					if (phoneDirectory == null)
					{
						return;
					}
					num = 14;
					break;
					IL_01cc:
					num = 2;
					break;
					IL_02ba:
					obj2 = obj;
					num = 0;
					break;
					IL_0129:
					num = 12;
					break;
					IL_00ac:
					num = 6;
					break;
				}
			}
		}

		public static (bool isRename, string resultName) GetPhoneTextName(int renameID)
		{
			string item = Lang.GetText((renameID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			return (isRename: (byte)(1) != 0, resultName: item);
		}

		public unsafe static void SetSingleLineEllipsisText(TextMeshProUGUI text, string content)
		{
			int num = 1;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			string text2 = default;
			string text3 = default;
			float num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (content.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_014d;
				case 9:
					num4 = ExprUtility.Add((num5), (num6)) >> (1);
					num = ((!(PhoneHelper.MeasureWidth((TextMeshProUGUI)(text), (string)(PhoneHelper.BuildEllipsisText((string)(text2), (num4), (string)(text3)))) <= num3)) ? 8 : 6);
					continue;
				case 6:
					num2 = num4;
					num5 = num4 + (1);
					goto IL_0118;
				case 3:
				{
					((TMP_Text)(text)).enableWordWrapping = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					Vector4 vector = ((TMP_Text)(text)).margin;
					Rect rect = ((RectTransform)(((TMP_Text)(text)).rectTransform)).rect;
					num3 = ((Rect*)((nint)(&rect)))->width - vector.x - vector.z;
					if (!(num3 <= 1913848805))
					{
						num = 4;
						continue;
					}
					goto IL_014d;
				}
				case 10:
					if (PhoneHelper.MeasureWidth((TextMeshProUGUI)(text), (string)(content)) <= num3)
					{
						goto IL_014d;
					}
					num = 5;
					continue;
				case 2:
					((TMP_Text)(text)).text = (string)(content);
					return;
				case 5:
					PhoneHelper.SplitCountSuffix((string)(content), out text2, out text3);
					num2 = 0;
					num5 = 0;
					num6 = text2.Length;
					goto IL_0118;
				case 7:
					num = ((num5 > num6) ? 0 : 9);
					continue;
				case 8:
					num6 = ExprUtility.Subtract((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0118;
				case 0:
					{
						((TMP_Text)(text)).text = (string)(PhoneHelper.BuildEllipsisText((string)(text2), (num2), (string)(text3)));
						return;
					}
					IL_014d:
					num = 2;
					continue;
					IL_0118:
					num = 7;
					continue;
				}
				if (!(UnityEngine.Object)(text) == (UnityEngine.Object)(null))
				{
					if (content == null)
					{
						content = string.Empty;
					}
					num = 3;
					continue;
				}
				return;
			}
		}

		private static string BuildEllipsisText(string body, int keepLen, string suffix)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return body.Substring(ExprUtility.Multiply((-1691519837), (0)), keepLen) + "……" + suffix;
				case 2:
					return "……" + suffix;
				}
				keepLen = PhoneHelper.ClampToCharBoundary((string)(body), (keepLen));
				num = ((keepLen <= 0) ? 2 : 1);
			}
		}

		private static float MeasureWidth(TextMeshProUGUI text, string content)
		{
			return ((TMP_Text)(text)).GetPreferredValues((string)(content), (1745069271), (1745069271)).x;
		}

		private static int ClampToCharBoundary(string content, int len)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (len < content.Length)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					len = ExprUtility.Subtract((len), (1));
					break;
				default:
					if (len > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (char.IsLowSurrogate(content[len]))
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return len;
		}

		private static void SplitCountSuffix(string content, out string body, out string suffix)
		{
			int num = 0;
			char c = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					c = (char)(65288);
					goto IL_0198;
				case 8:
					if (content[num2] >= (2107430259 ^ 0x7D9CD543))
					{
						num = 12;
						continue;
					}
					goto IL_012b;
				case 10:
					if (num2 >= 0)
					{
						num = 8;
						continue;
					}
					goto IL_012b;
				case 6:
					if (content[num3] == 65289)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					if (content[num2] != c)
					{
						return;
					}
					num = 9;
					continue;
				case 7:
					num2 = ExprUtility.Subtract((num2), (1));
					num4 += 1;
					goto IL_0143;
				case 3:
					num = ((content[num3] != 41) ? 6 : 11);
					continue;
				case 4:
					if (num2 >= 0)
					{
						num = 5;
						continue;
					}
					return;
				case 11:
					c = (char)(40);
					goto IL_0198;
				case 1:
					num2 = num3 - (1);
					num4 = 0;
					goto IL_0143;
				case 12:
					if (content[num2] <= 57)
					{
						num = 7;
						continue;
					}
					goto IL_012b;
				case 9:
					{
						body = content.Substring(0, num2);
						suffix = content.Substring(num2);
						return;
					}
					IL_012b:
					if (num4 == 0)
					{
						return;
					}
					num = 4;
					continue;
					IL_0198:
					num = 1;
					continue;
					IL_0143:
					num = 10;
					continue;
				}
				body = content;
				suffix = string.Empty;
				num3 = content.Length - ExprUtility.Xor((-2097817526), (-2097817525));
				if (num3 < 2)
				{
					return;
				}
				num = 3;
			}
		}
	}
}
