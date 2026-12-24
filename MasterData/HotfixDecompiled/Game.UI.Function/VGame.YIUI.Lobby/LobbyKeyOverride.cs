namespace VGame.YIUI.Lobby
{
	public static class LobbyKeyOverride
	{
		private static readonly List<CharacterPerformanceKey> FixedKeys = new List<CharacterPerformanceKey>();

		public static void ClearFixedKeys()
		{
			FixedKeys.Clear();
		}

		public unsafe static bool TrySetFixedKeys(IReadOnlyList<LobbyFixedPair> pairs, out string errorMsg)
		{
			int num;
			if (pairs != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<CharacterPerformanceKey> collection = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 1:
					errorMsg = string.Empty;
					FixedKeys.Clear();
					return (byte)(1) != 0;
				case 4:
					num = (LobbyKeyOverride.TryBuildKeys((IReadOnlyList<LobbyFixedPair>)(pairs), out collection, out errorMsg) ? 0 : 3);
					continue;
				case 0:
					FixedKeys.Clear();
					FixedKeys.AddRange(collection);
					return (byte)(1) != 0;
				}
				if (pairs.Count != 0)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_003d;
		}

		public unsafe static bool TryBuildKeys(IReadOnlyList<LobbyFixedPair> pairs, out List<CharacterPerformanceKey> keys, out string errorMsg)
		{
			int num = 1;
			Dictionary<int, int> dictionary = default;
			int characterID = default;
			int num3 = default;
			int performID = default;
			List<CharacterPerformanceKey> list = default;
			int num2 = default;
			CPerformance cPerformance = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					errorMsg = "角色与表演列表为空";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					keys = null;
					errorMsg = string.Empty;
					if (pairs != null)
					{
						num = 0;
						break;
					}
					goto IL_0067;
				case 0:
					if (pairs.Count == 0)
					{
						goto IL_0067;
					}
					num = 3;
					break;
				case 3:
					{
						VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out dictionary);
						try
						{
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 0:
									characterID = pairs[num3].CharacterID;
									performID = pairs[num3].PerformID;
									if (characterID > 0)
									{
										num = 10;
										break;
									}
									goto IL_0118;
								default:
									list = new List<CharacterPerformanceKey>(pairs.Count);
									num3 = 0;
									goto IL_01a3;
								case 6:
									num2 = ((CPerformance)(cPerformance)).SpotId;
									num = (dictionary.TryGetValue(num2, out value) ? 8 : 4);
									break;
								case 3:
									num = ((num3 >= pairs.Count) ? 1 : 0);
									break;
								case 9:
									errorMsg = ZString.Format((string)("Performance不存在 PerformID:{0}"), (performID));
									return (byte)(0) != 0;
								case 4:
									dictionary[num2] = characterID;
									list.Add(new CharacterPerformanceKey
									{
										characterID = characterID,
										spotID = num2,
										performance = cPerformance
									});
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_01a3;
								case 10:
									if (performID > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 7;
										break;
									}
									goto IL_0118;
								case 2:
									errorMsg = ZString.Format((string)("参数无效 CharacterID:{0}, PerformID:{1}"), (characterID), (performID));
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								case 8:
									errorMsg = ZString.Format((string)("点位重复 CharacterID:{0}, SpotID:{1}，已被 CharacterID:{2} 使用"), (characterID), (num2), (value));
									return (byte)(0) != 0;
								case 7:
									cPerformance = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((performID));
									num = ((cPerformance != null) ? 6 : 9);
									break;
								case 1:
									{
										keys = list;
										return (byte)(1) != 0;
									}
									IL_0118:
									num = 2;
									break;
									IL_01a3:
									num = 3;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0067:
					num = 2;
					break;
				}
			}
		}

		public static IReadOnlyList<CharacterPerformanceKey> GetFixedKeys()
		{
			return FixedKeys;
		}
	}
}
