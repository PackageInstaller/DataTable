namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class PCCpuGenerationRule
	{
		public string Brand { get; }

		public string Tier { get; }

		public int Generation { get; }

		public int Grade { get; }

		public PCCpuGenerationRule(string brand, string tier, int generation, int grade)
		{
			int num = 1;
			PCCpuGenerationRule pCCpuGenerationRule = default;
			object obj2 = default;
			PCCpuGenerationRule pCCpuGenerationRule3 = default;
			object obj = default;
			while (true)
			{
				PCCpuGenerationRule pCCpuGenerationRule4;
				string text2;
				PCCpuGenerationRule pCCpuGenerationRule2;
				string text;
				switch (num)
				{
				case 0:
					pCCpuGenerationRule4 = pCCpuGenerationRule;
					text2 = string.Empty;
					goto IL_007e;
				default:
					base..ctor();
					pCCpuGenerationRule2 = this;
					text = brand;
					if (text == null)
					{
						obj2 = text;
						pCCpuGenerationRule3 = pCCpuGenerationRule2;
						num = 4;
						break;
					}
					goto IL_0069;
				case 3:
					pCCpuGenerationRule3.Brand = ((string)obj2).Trim();
					pCCpuGenerationRule4 = this;
					text2 = tier;
					if (text2 == null)
					{
						obj = text2;
						pCCpuGenerationRule = pCCpuGenerationRule4;
						num = 0;
						break;
					}
					goto IL_007e;
				case 4:
					pCCpuGenerationRule2 = pCCpuGenerationRule3;
					text = string.Empty;
					goto IL_0069;
				case 2:
					{
						pCCpuGenerationRule.Tier = ((string)obj).Trim();
						Generation = generation;
						Grade = grade;
						return;
					}
					IL_007e:
					obj = text2;
					pCCpuGenerationRule = pCCpuGenerationRule4;
					num = 2;
					break;
					IL_0069:
					obj2 = text;
					pCCpuGenerationRule3 = pCCpuGenerationRule2;
					num = 3;
					break;
				}
			}
		}
	}
}
