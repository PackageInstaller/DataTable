namespace RedSaw.CommandLineInterface
{
	internal class InputHistory
	{
		private readonly List<string> history;

		private readonly int capacity;

		private int lastIndex;

		public string Last
		{
			get
			{
								goto __obf_state_5_default;
				__obf_state_5_4:
					lastIndex = history.Count - (1);
					goto IL_0041;
				__obf_state_5_1:
					if (lastIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_5_0;
					}
					goto IL_0097;
				__obf_state_5_default:
					if (history.Count != 0)
					{
						goto __obf_state_5_1;
					}
					return string.Empty;
				__obf_state_5_0:
					if (lastIndex < history.Count)
					{
						goto IL_0041;
					}
					goto IL_0097;
				__obf_state_5_3:
					{
						List<string> list = history;
						int num2 = lastIndex;
						lastIndex = ExprUtility.Subtract((num2), (1));
						return list[num2];
					}
				IL_0097:
					goto __obf_state_5_4;
				IL_0041:
					goto __obf_state_5_3;


			}
		}

		public string Next
		{
			get
			{
								goto __obf_state_6_default;
				__obf_state_6_0:
					if (lastIndex < history.Count)
					{
						goto __obf_state_6_1;
					}
					goto IL_003f;
				__obf_state_6_2:
					lastIndex = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004f;
				__obf_state_6_1:
					if (lastIndex < 0)
					{
						goto IL_003f;
					}
					goto IL_004f;
				__obf_state_6_default:
					if (history.Count != 0)
					{
						goto __obf_state_6_0;
					}
					return string.Empty;
				__obf_state_6_3:
					{
						List<string> list = history;
						int num2 = lastIndex;
						lastIndex = num2 + (1);
						return list[num2];
					}
				IL_003f:
					goto __obf_state_6_2;
				IL_004f:
					goto __obf_state_6_3;


			}
		}

		public InputHistory(int capacity)
		{
			lastIndex = ExprUtility.Multiply((-1691519837), (0));
			this.capacity = capacity;
			history = new List<string>();
		}

		public void Record(string input)
		{
						goto __obf_state_7_default;
			__obf_state_7_default:
				if (history.Count == capacity)
				{
					goto __obf_state_7_2;
				}
				goto IL_0037;
			__obf_state_7_2:
				history.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
				goto IL_0037;
			__obf_state_7_0:
				{
					history.Add(input);
					lastIndex = ExprUtility.Subtract((history.Count), (1));
					return;
				}
			IL_0037:
				goto __obf_state_7_0;


		}
	}
}
