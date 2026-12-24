namespace VGame.YIUI.GM.Bat
{
	public static class GMBatSharedFile
	{
		private const string AssetRelPath = "Assets/GameAssets/GM/GMBat.json";

		private const int StartingId = 1001;

		private static string AbsolutePath => System.IO.Path.Combine(Application.dataPath, "GameAssets/GM/GMBat.json");

		public static List<GMBatGroupData> Load()
		{
			switch (0)
			{
			default:
			{
				string text = GMBatSharedFile.AbsolutePath;
				if (!File.Exists(text))
				{
					return new List<GMBatGroupData>();
				}
				try
				{
					int num = 1;
					string text2 = default;
					GMBatGroupListWrapper gMBatGroupListWrapper = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							return new List<GMBatGroupData>();
						default:
							text2 = File.ReadAllText(text);
							num = (string.IsNullOrWhiteSpace(text2) ? 2 : 3);
							break;
						case 3:
							gMBatGroupListWrapper = JsonUtility.FromJson<GMBatGroupListWrapper>((string)(text2));
							if (gMBatGroupListWrapper != null)
							{
								num = 4;
								break;
							}
							goto IL_006c;
						case 5:
							Log.LogWarning((string)(ZString.Format((string)("[GMBat] 共用 json 解析失败：{0}"), (string)(text))));
							return new List<GMBatGroupData>();
						case 4:
							if (gMBatGroupListWrapper.groups != null)
							{
								num = 0;
								break;
							}
							goto IL_006c;
						case 0:
							{
								return gMBatGroupListWrapper.groups;
							}
							IL_006c:
							num = 5;
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.LogError((string)(ZString.Format((string)("[GMBat] 读取共用 json 异常：{0} {1}"), (string)(text), (string)(ex2.Message))));
						return new List<GMBatGroupData>();
					}
					}
				}
			}
			}
		}

		public static int AllocateNewId(IEnumerable<GMBatGroupData> all)
		{
			int num = 0;
			int num2 = default;
			GMBatGroupData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1000;
					if (all != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
				{
					using (IEnumerator<GMBatGroupData> enumerator = all.GetEnumerator())
					{
						while (true)
						{
							IL_0090:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (current.Id > num2)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									num2 = current.Id;
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0049;
								}
								goto IL_0090;
								continue;
								end_IL_0049:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_001e:
				num = 1;
			}
			return 0 switch
			{
				_ => num2 + ExprUtility.Xor((-2097817526), (-2097817525)), 
			};
		}

		public static bool ContainsId(IEnumerable<GMBatGroupData> all, int id)
		{
			switch ((all == null) ? 0 : 1)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
			{
				using (IEnumerator<GMBatGroupData> enumerator = all.GetEnumerator())
				{
					GMBatGroupData current = default;
					while (true)
					{
						IL_008e:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (current.Id == id)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0051;
							case 3:
								return (byte)(1) != 0;
							}
							goto IL_008e;
							continue;
							end_IL_0051:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public static void Save(List<GMBatGroupData> groups)
		{
			Log.LogWarning((string)("[GMBat] 共用 json 仅允许在 Editor 下保存，当前调用被忽略"));
		}
	}
}
