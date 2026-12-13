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
		public abstract string ExecuteDigitFormat(ref int _1);

		public abstract string ExecuteDigitFormat(ref uint _1);

		public abstract string ExecuteDigitFormat(ref short _1);

		public abstract string ExecuteDigitFormat(ref ushort _1);

		public abstract string ExecuteDigitFormat(ref long _1);

		public abstract string ExecuteDigitFormat(ref ulong _1);

		public abstract string ExecuteDigitFormat(ref float _1);

		public abstract string ExecuteDigitFormat(ref double _1);

		public abstract DigitFormatType GetDigitFormatType();
	}

	private class AbbreviationExecutor : DigitFormatExecutor
	{
		private const string m_postfixK = "K";

		private const string m_postfixM = "M";

		private const string m_postfixB = "B";

		public override string ExecuteDigitFormat(ref short _1)
		{
			if (_1 >= 1000)
			{
				float num = (float)_1 / 1000f - 0.05f;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			return _1.ToString();
		}

		public override string ExecuteDigitFormat(ref ushort _1)
		{
			if (_1 >= 1000)
			{
				float num = (float)(int)_1 / 1000f - 0.05f;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			return _1.ToString();
		}

		public override string ExecuteDigitFormat(ref int _1)
		{
			if (_1 < 1000)
			{
				return _1.ToString();
			}
			if (_1 < 1000000)
			{
				double num = (double)_1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (_1 < 1000000000)
			{
				double num2 = (double)_1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(_1 / 1000000000) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref uint _1)
		{
			if (_1 < 1000)
			{
				return _1.ToString();
			}
			if (_1 < 1000000)
			{
				double num = (double)_1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			double num2 = (double)_1 / 1000000.0 - 0.05;
			return string.Format("{0:0.#}{1}", num2, "M");
		}

		public override string ExecuteDigitFormat(ref long _1)
		{
			if (_1 < 1000)
			{
				return _1.ToString();
			}
			if (_1 < 1000000)
			{
				double num = (double)_1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (_1 < 1000000000)
			{
				double num2 = (double)_1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(_1 / 1000000000) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref ulong _1)
		{
			if (_1 < 1000)
			{
				return _1.ToString();
			}
			if (_1 < 1000000)
			{
				double num = (double)_1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (_1 < 1000000000)
			{
				double num2 = (double)_1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(_1 / 1000000000) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref float _1)
		{
			if (_1 < 1000f)
			{
				return _1.ToString();
			}
			if (_1 < 1000000f)
			{
				double num = (double)_1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (_1 < 1E+09f)
			{
				double num2 = (double)_1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = (double)(_1 / 1E+09f) - 0.05;
			return string.Format("{0:0.#}{1}", num3, "B");
		}

		public override string ExecuteDigitFormat(ref double _1)
		{
			if (_1 < 1000.0)
			{
				return _1.ToString();
			}
			if (_1 < 1000000.0)
			{
				double num = _1 / 1000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num, "K");
			}
			if (_1 < 1000000000.0)
			{
				double num2 = _1 / 1000000.0 - 0.05;
				return string.Format("{0:0.#}{1}", num2, "M");
			}
			double num3 = _1 / 1000000000.0 - 0.05;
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

	public static string GetDigitFormatResult(DigitFormatType _1, ref int _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref uint _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref short _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref ushort _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref long _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref ulong _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString();
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref float _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString("0.#");
	}

	public static string GetDigitFormatResult(DigitFormatType _1, ref double _1)
	{
		if (_1 == DigitFormatType.Abbreviation)
		{
			return AbbreviationExecutorInstance.ExecuteDigitFormat(ref _1);
		}
		return _1.ToString("0.#");
	}
}
