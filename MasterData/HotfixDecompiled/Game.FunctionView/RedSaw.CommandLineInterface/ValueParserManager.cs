namespace RedSaw.CommandLineInterface
{
	public class ValueParserManager
	{
		private readonly Dictionary<System.Type, ValueParser> parsers = new Dictionary<System.Type, ValueParser>();

		private readonly Dictionary<string, System.Type> typeAlias = new Dictionary<string, System.Type>();

		public ValueParserManager()
		{
		}

		public ValueParserManager(Dictionary<System.Type, ValueParser> parsers, Dictionary<string, System.Type> typeAlias)
		{
			this.parsers = parsers;
			this.typeAlias = typeAlias;
		}

		public void RegisterParser(System.Type type, ValueParser parser, string typeAlias = null)
		{
			int num = 4;
			object obj = default;
			string key = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
					text = typeAlias;
					if (text == null)
					{
						obj = text;
						num = 2;
						break;
					}
					goto IL_00d7;
				case 6:
					key = (string)obj;
					num = ((!this.typeAlias.ContainsKey(key)) ? 7 : 0);
					break;
				default:
					num = ((!parsers.ContainsKey(type)) ? 1 : 5);
					break;
				case 2:
					text = type.Name;
					goto IL_00d7;
				case 1:
					parsers.Add(type, parser);
					goto IL_003a;
				case 5:
					parsers[type] = parser;
					goto IL_003a;
				case 0:
					this.typeAlias[key] = type;
					return;
				case 7:
					{
						this.typeAlias.Add(key, type);
						return;
					}
					IL_003a:
					num = 3;
					break;
					IL_00d7:
					obj = text;
					num = 6;
					break;
				}
			}
		}

		public bool TryParse(System.Type type, string inputStr, out object data)
		{
			int num = 2;
			ValueParser value = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!parsers.TryGetValue(type, out value)) ? 1 : 0);
					break;
				case 0:
					return value(inputStr, out data);
				case 1:
					data = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public bool TryParseSafe(System.Type type, string inputStr, out object data)
		{
			switch (0)
			{
			default:
			{
				if (parsers.TryGetValue(type, out var value))
				{
					try
					{
						return 0 switch
						{
							_ => value(inputStr, out data), 
						};
					}
					catch (Exception)
					{
						switch (0)
						{
						default:
							data = null;
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
					}
				}
				switch (0)
				{
				default:
					data = null;
					return (byte)(0) != 0;
				}
			}
			}
		}

		public bool QueryType(string alias, out System.Type type)
		{
			return typeAlias.TryGetValue(alias, out type);
		}
	}
}
