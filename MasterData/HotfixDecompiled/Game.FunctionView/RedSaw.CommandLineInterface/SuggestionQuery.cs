namespace RedSaw.CommandLineInterface
{
	public readonly struct SuggestionQuery(SuggestionType suggestionType, string queryStr, System.Type queryType)
	{
		public static readonly SuggestionQuery None = new SuggestionQuery((SuggestionType)(0), string.Empty);

		public readonly SuggestionType suggestionType = suggestionType;

		public readonly string queryStr = queryStr;

		public readonly System.Type queryType = queryType;

		public SuggestionQuery(SuggestionType suggestionType, string queryStr)
			: this(suggestionType, queryStr, null)
		{
		}

		public override string ToString()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string[] array = new string[5];
					array[ExprUtility.Multiply((-1691519837), (0))] = "Member -> \"";
					array[1] = queryType.Name;
					array[2] = ".";
					array[3] = queryStr;
					array[4] = "\"";
					return string.Concat(array);
				}
				case 1:
					return "Command -> \"" + queryStr + "\"";
				case 2:
					return "Variable -> \"" + queryStr + "\"";
				}
				SuggestionType suggestionType = this.suggestionType;
				switch (suggestionType - (1))
				{
				default:
					return "No Suggestions";
				case SuggestionType.Member:
					num = 1;
					break;
				case SuggestionType.Variable:
					num = 0;
					break;
				case SuggestionType.None:
					num = 2;
					break;
				}
			}
		}
	}
}
