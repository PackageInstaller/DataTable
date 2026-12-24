namespace StoryFlowSys
{
	public static class StoryFlowDataTableUtils
	{
		public static bool Convert01StringToBool(string str, bool defaultValue)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					num = ((!(str == "0")) ? 2 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					if (str == "1")
					{
						num = 1;
						break;
					}
					return defaultValue;
				}
			}
		}

		public static int ConvertNumStringToInt(string str, int DefaultValue)
		{
			try
			{
				int num = 3;
				int result = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(str))
						{
							num2 = DefaultValue;
							goto IL_0093;
						}
						num = 5;
						break;
					case 0:
						if (!(str == "Null"))
						{
							num = 1;
							break;
						}
						goto IL_002e;
					case 5:
						if (!(str == "null"))
						{
							num = 0;
							break;
						}
						goto IL_002e;
					case 1:
						if (!(str == "NULL"))
						{
							num = 4;
							break;
						}
						goto IL_002e;
					case 4:
						num2 = Convert.ToInt32(str);
						goto IL_0093;
					case 2:
						{
							return result;
						}
						IL_002e:
						num2 = DefaultValue;
						goto IL_0093;
						IL_0093:
						result = num2;
						num = 2;
						break;
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => DefaultValue, 
				};
			}
		}

		public static float ConvertNumStringToFloat(string str, float DefaultValue)
		{
			try
			{
				int num = 0;
				float result = default;
				while (true)
				{
					float num2;
					switch (num)
					{
					case 2:
						if (!(str == "Null"))
						{
							num = 1;
							break;
						}
						goto IL_0096;
					case 5:
						num2 = Convert.ToSingle(str);
						goto IL_0099;
					default:
						if (!string.IsNullOrEmpty(str))
						{
							num = 3;
							break;
						}
						num2 = DefaultValue;
						goto IL_0099;
					case 1:
						if (!(str == "NULL"))
						{
							num = 5;
							break;
						}
						goto IL_0096;
					case 3:
						if (!(str == "null"))
						{
							num = 2;
							break;
						}
						goto IL_0096;
					case 4:
						{
							return result;
						}
						IL_0099:
						result = num2;
						num = 4;
						break;
						IL_0096:
						num2 = DefaultValue;
						goto IL_0099;
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => DefaultValue, 
				};
			}
		}

		public static BodyPosture StringToBodyPosture(string tag, bool hasPostureChange)
		{
			if (hasPostureChange)
			{
				return (BodyPosture)2;
			}
			int num = 6;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(tag))
					{
						return (BodyPosture)3;
					}
					num = 1;
					break;
				case 1:
					text = tag.ToLower();
					num = ((text == "stand") ? 4 : 0);
					break;
				case 0:
					num = ((!(text == "set")) ? 3 : 5);
					break;
				case 5:
					return (BodyPosture)ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					if (text == "other")
					{
						return (BodyPosture)3;
					}
					return (BodyPosture)3;
				case 3:
					if (text == "others")
					{
						return (BodyPosture)3;
					}
					num = 2;
					break;
				case 4:
					return (BodyPosture)ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}
	}
}
