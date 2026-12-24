namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class PCDeviceGradeRule
	{
		public int Grade { get; }

		public string MatchName { get; }

		public float BaseFreqGhz { get; }

		public int VramMB { get; }

		public PCDeviceGradeRule(int grade, string matchName, float baseFreqGhz, int vramMB = 0)
		{
			int num = 2;
			PCDeviceGradeRule pCDeviceGradeRule = default;
			object obj = default;
			while (true)
			{
				PCDeviceGradeRule pCDeviceGradeRule2;
				string text;
				switch (num)
				{
				case 0:
					pCDeviceGradeRule2 = pCDeviceGradeRule;
					text = string.Empty;
					goto IL_004a;
				default:
					base..ctor();
					Grade = grade;
					pCDeviceGradeRule2 = this;
					text = matchName;
					if (text == null)
					{
						obj = text;
						pCDeviceGradeRule = pCDeviceGradeRule2;
						num = 0;
						break;
					}
					goto IL_004a;
				case 1:
					{
						pCDeviceGradeRule.MatchName = ((string)obj).Trim();
						BaseFreqGhz = baseFreqGhz;
						VramMB = vramMB;
						return;
					}
					IL_004a:
					obj = text;
					pCDeviceGradeRule = pCDeviceGradeRule2;
					num = 1;
					break;
				}
			}
		}
	}
}
