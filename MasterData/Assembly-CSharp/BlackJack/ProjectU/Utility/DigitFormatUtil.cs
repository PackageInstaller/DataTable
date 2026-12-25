namespace BlackJack.ProjectU.Utility;

public class DigitFormatUtil
{
	public enum DigitFormatType
	{
		None,
		Abbreviation
	}

	private abstract class DigitFormatExecutor
	{
		public abstract string ExecuteDigitFormat(ref int p1);

		public abstract string ExecuteDigitFormat(ref uint p1);

		public abstract string ExecuteDigitFormat(ref short p1);

		public abstract string ExecuteDigitFormat(ref ushort p1);

		public abstract string ExecuteDigitFormat(ref long p1);

		public abstract string ExecuteDigitFormat(ref ulong p1);

		public abstract string ExecuteDigitFormat(ref float p1);

		public abstract string ExecuteDigitFormat(ref double p1);

		public abstract DigitFormatType GetDigitFormatType();
	}

	private class AbbreviationExecutor : DigitFormatExecutor
	{
		private const string m_postfixK = "K";

		private const string m_postfixM = "M";

		private const string m_postfixB = "B";

		public override string ExecuteDigitFormat(ref short p1)
		{
			if (p1 >= 1000)
			{
				float num = (float)p1 / 1000f - 0.05f;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			return p1.ToString();
		}

		public override string ExecuteDigitFormat(ref ushort p1)
		{
			if (p1 >= 1000)
			{
				float num = (float)(int)p1 / 1000f - 0.05f;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			return p1.ToString();
		}

		public override string ExecuteDigitFormat(ref int p1)
		{
			if (p1 < 1000)
			{
				return p1.ToString();
			}
			if (p1 < 1000000)
			{
				double num = (double)p1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (p1 < 1000000000)
			{
				double num2 = (double)p1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(p1 / 1000000000) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref uint p1)
		{
			if (p1 < 1000)
			{
				return p1.ToString();
			}
			if (p1 < 1000000)
			{
				double num = (double)p1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			double num2 = (double)p1 / 1000000.0 - 0.05;
			return string.Format("{0:0.#}{1}", num2, "M");
		}

		public override string ExecuteDigitFormat(ref long p1)
		{
			if (p1 < 1000)
			{
				return p1.ToString();
			}
			if (p1 < 1000000)
			{
				double num = (double)p1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (p1 < 1000000000)
			{
				double num2 = (double)p1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(p1 / 1000000000) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref ulong p1)
		{
			if (p1 < 1000)
			{
				return p1.ToString();
			}
			if (p1 < 1000000)
			{
				double num = (double)p1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (p1 < 1000000000)
			{
				double num2 = (double)p1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(p1 / 1000000000) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref float p1)
		{
			if (p1 < 1000f)
			{
				return p1.ToString();
			}
			if (p1 < 1000000f)
			{
				double num = (double)p1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (p1 < 1E+09f)
			{
				double num2 = (double)p1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(p1 / 1E+09f) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref double p1)
		{
			if (p1 < 1000.0)
			{
				return p1.ToString();
			}
			if (p1 < 1000000.0)
			{
				double num = p1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (p1 < 1000000000.0)
			{
				double num2 = p1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = p1 / 1000000000.0 - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override DigitFormatType GetDigitFormatType()
		{
			return DigitFormatType.Abbreviation;
		}
	}

	private static AbbreviationExecutor m_abbreviationExecutor;

	private static AbbreviationExecutor AbbreviationExecutorInstance
	{
		get
		{
			if (m_abbreviationExecutor == null)
			{
				m_abbreviationExecutor = new AbbreviationExecutor();
			}
			return m_abbreviationExecutor;
		}
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref int p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref uint p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref short p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref ushort p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref long p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref ulong p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref float p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString("0.#");
	}

	public static string GetDigitFormatResult(DigitFormatType p1, ref double p2)
	{
		if (p1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref p2);
		}
		return p2.ToString("0.#");
	}
}
