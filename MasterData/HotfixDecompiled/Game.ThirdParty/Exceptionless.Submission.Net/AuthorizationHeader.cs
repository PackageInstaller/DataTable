namespace Exceptionless.Submission.Net
{
	public class AuthorizationHeader
	{
		private string _parameterText;

		public string Scheme { get; set; }

		public IDictionary<string, string> Parameters { get; private set; }

		public string ParameterText
		{
			get
			{
				return _parameterText;
			}
			set
			{
				_parameterText = value;
			}
		}

		public AuthorizationHeader()
		{
			Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		public AuthorizationHeader(string headerText)
			: this()
		{
			Parse(headerText);
		}

		public void Parse(string header)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringReader stringReader = new StringReader(header);
			StringBuilder stringBuilder2 = new StringBuilder();
			bool flag = false;
			do
			{
				char c = (char)stringReader.Read();
				if (!string.IsNullOrEmpty(Scheme))
				{
					stringBuilder2.Append(c);
				}
				if (c == '"')
				{
					flag = !flag;
				}
				else if (!char.IsWhiteSpace(c) || stringBuilder.Length != 0 || flag)
				{
					if ((c == ',' || char.IsWhiteSpace(c)) && stringBuilder.Length > 0 && !flag)
					{
						ReadToken(stringBuilder);
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
			}
			while (stringReader.Peek() != -1);
			ReadToken(stringBuilder);
			_parameterText = stringBuilder2.ToString();
		}

		private void ReadToken(StringBuilder buffer)
		{
			if (buffer.Length == 0)
			{
				return;
			}
			string text = buffer.ToString();
			if (string.IsNullOrEmpty(Scheme))
			{
				Scheme = text.Trim();
				buffer.Length = 0;
				return;
			}
			string[] array = text.Split('=');
			if (array.Length == 2)
			{
				Parameters[array[0]] = array[1];
			}
			buffer.Length = 0;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Scheme);
			stringBuilder.Append(" ");
			bool flag = false;
			foreach (KeyValuePair<string, string> parameter in Parameters)
			{
				if (flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(parameter.Key);
				stringBuilder.Append("=");
				stringBuilder.Append("\"");
				stringBuilder.Append(parameter.Value);
				stringBuilder.Append("\"");
				flag = true;
			}
			if (!flag && !string.IsNullOrEmpty(ParameterText))
			{
				stringBuilder.Append(ParameterText);
			}
			return stringBuilder.ToString();
		}
	}
}
