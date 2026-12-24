namespace VGame.Model
{
	public static class GCloudExtensions
	{
		private static Dictionary<string, ChannelType> toGCloudChannelDict = new Dictionary<string, ChannelType>();

		private static Dictionary<int, string> toMSDKChannelDict = new Dictionary<int, string>();

		public static ChannelType ToGCloudChannel(this string channel)
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 4:
					toGCloudChannelDict.Add(channel, (ChannelType)6);
					return (ChannelType)6;
				case 6:
					num = ((!(channel == "WeChat")) ? 9 : 0);
					break;
				case 10:
					num = (Enum.IsDefined(typeof(ChannelType), channel) ? 1 : 6);
					break;
				case 0:
					toGCloudChannelDict.Add(channel, (ChannelType)(1));
					return (ChannelType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 7:
					return (ChannelType)(0);
				default:
					num = (string.IsNullOrEmpty(channel) ? 7 : 2);
					break;
				case 1:
				{
					ChannelType channelType = (ChannelType)Enum.Parse(typeof(ChannelType), channel);
					toGCloudChannelDict.Add(channel, channelType);
					return channelType;
				}
				case 2:
					num = ((!toGCloudChannelDict.ContainsKey(channel)) ? 10 : 5);
					break;
				case 9:
					num = ((channel == "Google") ? 4 : 3);
					break;
				case 5:
					return toGCloudChannelDict[channel];
				case 3:
					return (ChannelType)ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		public static string ToMSDKChannel(this ChannelType channelType)
		{
			int num = 5;
			string text = default;
			int key = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					text = "Guest";
					goto IL_004d;
				case 1:
					text = "";
					switch (channelType - (1))
					{
					case ChannelType.Guest:
						num = 0;
						continue;
					case ChannelType.TWChat:
						num = 6;
						continue;
					case ChannelType.TQChat:
						num = 9;
						continue;
					case ChannelType.Facebook:
						num = 4;
						continue;
					case ChannelType.GameCenter:
						num = 3;
						continue;
					case ChannelType.None:
						num = 7;
						continue;
					}
					text = "None";
					goto IL_004d;
				case 6:
					text = "QQ";
					goto IL_004d;
				case 2:
					return toMSDKChannelDict[key];
				case 10:
					toMSDKChannelDict[key] = text;
					break;
				case 0:
					text = "Facebook";
					goto IL_004d;
				case 8:
					if (text != "None")
					{
						num = 10;
						continue;
					}
					break;
				case 3:
					text = "Google";
					goto IL_004d;
				case 4:
					text = "GameCenter";
					goto IL_004d;
				case 7:
					text = "WeChat";
					goto IL_004d;
				default:
					{
						key = (int)channelType;
						num = (toMSDKChannelDict.ContainsKey(key) ? 2 : 1);
						continue;
					}
					IL_004d:
					num = 8;
					continue;
				}
				break;
			}
			return text;
		}
	}
}
