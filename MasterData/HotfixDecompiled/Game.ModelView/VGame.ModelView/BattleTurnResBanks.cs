namespace VGame.ModelView
{
	public static class BattleTurnResBanks
	{
		public static string Key(string name)
		{
			int num = 8;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 7:
					num2 = num5;
					num3 = name.Length;
					if (num3 - num2 > ".bnk".Length)
					{
						num = 6;
						break;
					}
					goto IL_00d5;
				case 2:
				{
					num4 = name.LastIndexOf((char)47);
					int num7 = name.LastIndexOf((char)ExprUtility.Multiply((1139550335), (1714057636)));
					if (num7 > num4)
					{
						num4 = num7;
					}
					num = 4;
					break;
				}
				default:
					if (string.IsNullOrEmpty(name))
					{
						return name;
					}
					num = 2;
					break;
				case 10:
					if (num3 > num2)
					{
						num = 0;
						break;
					}
					return string.Empty;
				case 5:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0197;
				case 3:
					num6 = num4 + (1);
					goto IL_0197;
				case 9:
					if (num3 == name.Length)
					{
						return name;
					}
					goto IL_00ef;
				case 4:
					num = ((num4 < 0) ? 5 : 3);
					break;
				case 6:
					if (name.EndsWith(".bnk", (StringComparison)5))
					{
						num = 1;
						break;
					}
					goto IL_00d5;
				case 1:
					num3 -= ".bnk".Length;
					goto IL_00d5;
				case 0:
					{
						return name.Substring(num2, num3 - num2);
					}
					IL_00d5:
					if (num2 == 0)
					{
						num = 9;
						break;
					}
					goto IL_00ef;
					IL_00ef:
					num = 10;
					break;
					IL_0197:
					num5 = num6;
					num = 7;
					break;
				}
			}
		}

		public static bool SameKey(string name, string key)
		{
			if (key == null)
			{
				key = string.Empty;
			}
			int num = 6;
			int num2 = default;
			int num4 = default;
			int num6 = default;
			int num3 = default;
			int num7 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 13:
					num2 = num4;
					num6 = name.Length;
					if (ExprUtility.Subtract((num6), (num2)) > ".bnk".Length)
					{
						num = 8;
						break;
					}
					goto IL_0156;
				case 11:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0258;
				case 12:
					return (byte)(0) != 0;
				case 5:
					return key.Length == 0;
				case 1:
					num = ((num3 == key.Length) ? 4 : 12);
					break;
				case 10:
				{
					num7 = name.LastIndexOf((char)47);
					int num8 = name.LastIndexOf((char)(92));
					if (num8 > num7)
					{
						num7 = num8;
					}
					num = 0;
					break;
				}
				case 2:
					return key.Length == ExprUtility.Multiply((-1691519837), (0));
				case 7:
					num6 = ExprUtility.Subtract((num6), (".bnk".Length));
					goto IL_0156;
				case 3:
					num5 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0258;
				case 0:
					num = ((num7 < 0) ? 11 : 3);
					break;
				case 8:
					if (name.EndsWith(".bnk", (StringComparison)5))
					{
						num = 7;
						break;
					}
					goto IL_0156;
				case 9:
					num3 = ExprUtility.Subtract((num6), (num2));
					num = ((num3 > 0) ? 1 : 2);
					break;
				default:
					num = ((!string.IsNullOrEmpty(name)) ? 10 : 5);
					break;
				case 4:
					{
						return string.Compare(name, num2, key, ExprUtility.Multiply((-1691519837), (0)), num3, (StringComparison)5) == 0;
					}
					IL_0258:
					num4 = num5;
					num = 13;
					break;
					IL_0156:
					num = 9;
					break;
				}
			}
		}

		public static void Load(string name)
		{
			int num = 2;
			VGameAudioManager vGameAudioManager = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				default:
					if (!string.IsNullOrEmpty(name))
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					AkBankManager.LoadBankAsync((string)(name), (AkCallbackManager.BankCallback)(null));
					VGameAudioManager vGameAudioManager2 = VGameAudioManager.Instance;
					if (vGameAudioManager2 == null)
					{
						vGameAudioManager = vGameAudioManager2;
						num = 0;
					}
					else
					{
						vGameAudioManager = vGameAudioManager2;
						num = 1;
					}
					break;
				}
				case 1:
					((VGameAudioManager)(vGameAudioManager)).OnLoadBank((string)(name));
					return;
				}
			}
		}

		public static void Unload(string name)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(name))
					{
						return;
					}
					break;
				case 1:
					AkBankManager.UnloadBank((string)(name), (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
