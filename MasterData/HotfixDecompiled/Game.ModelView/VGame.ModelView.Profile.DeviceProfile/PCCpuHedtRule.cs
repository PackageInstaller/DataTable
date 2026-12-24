namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class PCCpuHedtRule
	{
		public string MatchKeyword { get; }

		public int MinThreads { get; }

		public int Grade { get; }

		public PCCpuHedtRule(string matchKeyword, int minThreads, int grade)
		{
			int num = 1;
			object obj = default;
			PCCpuHedtRule pCCpuHedtRule = default;
			while (true)
			{
				PCCpuHedtRule pCCpuHedtRule2;
				string text;
				switch (num)
				{
				default:
					base..ctor();
					pCCpuHedtRule2 = this;
					text = matchKeyword;
					if (text == null)
					{
						obj = text;
						pCCpuHedtRule = pCCpuHedtRule2;
						num = 2;
						break;
					}
					goto IL_0043;
				case 2:
					pCCpuHedtRule2 = pCCpuHedtRule;
					text = string.Empty;
					goto IL_0043;
				case 0:
					{
						pCCpuHedtRule.MatchKeyword = ((string)obj).Trim();
						MinThreads = minThreads;
						Grade = grade;
						return;
					}
					IL_0043:
					obj = text;
					pCCpuHedtRule = pCCpuHedtRule2;
					num = 0;
					break;
				}
			}
		}
	}
}
