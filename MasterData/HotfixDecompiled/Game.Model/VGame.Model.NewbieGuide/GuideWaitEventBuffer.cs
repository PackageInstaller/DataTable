namespace VGame.Model.NewbieGuide
{
	public static class GuideWaitEventBuffer
	{
		private const int MaxCount = 8;

		private static readonly List<string> s_pendingKeys = new List<string>();

		public static void Record(string key)
		{
						goto __obf_state_1242_default;
			__obf_state_1242_0:
				if (s_pendingKeys.Count >= 8)
				{
					goto __obf_state_1242_3;
				}
				goto IL_0056;
			__obf_state_1242_default:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_1242_2;
				}
				return;
			__obf_state_1242_3:
				s_pendingKeys.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
				goto IL_0056;
			__obf_state_1242_2:
				if (!s_pendingKeys.Contains(key))
				{
					goto __obf_state_1242_0;
				}
				return;
			__obf_state_1242_4:
				{
					s_pendingKeys.Add(key);
					return;
				}
			IL_0056:
				goto __obf_state_1242_4;


		}

		public static bool TryConsumeOrClear(string key)
		{
						goto __obf_state_1243_default;
			__obf_state_1243_1:
				if (s_pendingKeys.Remove(key))
				{
					goto __obf_state_1243_2;
				}
				goto IL_005b;
			__obf_state_1243_default:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_1243_1;
				}
				goto IL_005b;
			__obf_state_1243_2:
				return (byte)(1) != 0;
			__obf_state_1243_0:
				{
					s_pendingKeys.Clear();
					return (byte)(0) != 0;
				}
			IL_005b:
				goto __obf_state_1243_0;


		}

		public static void Clear()
		{
			s_pendingKeys.Clear();
		}
	}
}
