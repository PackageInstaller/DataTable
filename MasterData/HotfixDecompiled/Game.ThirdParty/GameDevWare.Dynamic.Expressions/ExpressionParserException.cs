namespace GameDevWare.Dynamic.Expressions
{
	public sealed class ExpressionParserException : Exception, ILineInfo
	{
		public int LineNumber { get; set; }

		public int ColumnNumber { get; set; }

		public int TokenLength { get; set; }

		internal ExpressionParserException()
		{
		}

		internal ExpressionParserException(string message, int lineNumber = 0, int columnNumber = 0, int tokenLength = 0)
			: base(message)
		{
			LineNumber = lineNumber;
			ColumnNumber = columnNumber;
			TokenLength = tokenLength;
		}

		internal ExpressionParserException(string message, Exception innerException, int lineNumber = 0, int columnNumber = 0, int tokenLength = 0)
			: base(message, innerException)
		{
			LineNumber = lineNumber;
			ColumnNumber = columnNumber;
			TokenLength = tokenLength;
		}

		internal ExpressionParserException(string message, ILineInfo lineInfo)
			: base(message)
		{
			if (lineInfo != null)
			{
				LineNumber = lineInfo.GetLineNumber();
				ColumnNumber = lineInfo.GetColumnNumber();
				TokenLength = lineInfo.GetTokenLength();
			}
		}

		internal ExpressionParserException(string message, Exception innerException, ILineInfo lineInfo)
			: base(message, innerException)
		{
			if (lineInfo != null)
			{
				LineNumber = lineInfo.GetLineNumber();
				ColumnNumber = lineInfo.GetColumnNumber();
				TokenLength = lineInfo.GetTokenLength();
			}
		}

		private ExpressionParserException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			LineNumber = info.GetInt32("LineNumber");
			ColumnNumber = info.GetInt32("ColumnNumber");
			TokenLength = info.GetInt32("TokenLength");
		}

		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("LineNumber", LineNumber);
			info.AddValue("ColumnNumber", ColumnNumber);
			info.AddValue("TokenLength", TokenLength);
			base.GetObjectData(info, context);
		}

		int ILineInfo.GetLineNumber()
		{
			return LineNumber;
		}

		int ILineInfo.GetColumnNumber()
		{
			return ColumnNumber;
		}

		int ILineInfo.GetTokenLength()
		{
			return TokenLength;
		}

		public override string ToString()
		{
			if (TokenLength != 0)
			{
				return $"[{LineNumber.ToString()},{ColumnNumber.ToString()}+{TokenLength.ToString()}]{base.ToString()}";
			}
			return base.ToString();
		}
	}
}
