namespace Exceptionless.Logging
{
	public sealed class LogLevel : IComparable, IEquatable<LogLevel>
	{
		public static readonly LogLevel Other = new LogLevel("Other", -1);

		public static readonly LogLevel Trace = new LogLevel("Trace", 0);

		public static readonly LogLevel Debug = new LogLevel("Debug", 1);

		public static readonly LogLevel Info = new LogLevel("Info", 2);

		public static readonly LogLevel Warn = new LogLevel("Warn", 3);

		public static readonly LogLevel Error = new LogLevel("Error", 4);

		public static readonly LogLevel Fatal = new LogLevel("Fatal", 5);

		public static readonly LogLevel Off = new LogLevel("Off", 6);

		private readonly int _ordinal;

		private readonly string _name;

		public string Name => _name;

		internal static LogLevel MaxLevel => Fatal;

		internal static LogLevel MinLevel => Trace;

		public int Ordinal => _ordinal;

		private LogLevel(string name, int ordinal)
		{
			_name = name;
			_ordinal = ordinal;
		}

		public static bool operator ==(LogLevel level1, LogLevel level2)
		{
			if ((object)level1 == null)
			{
				return (object)level2 == null;
			}
			if ((object)level2 == null)
			{
				return false;
			}
			return level1.Ordinal == level2.Ordinal;
		}

		public static bool operator !=(LogLevel level1, LogLevel level2)
		{
			if ((object)level1 == null)
			{
				return (object)level2 != null;
			}
			if ((object)level2 == null)
			{
				return true;
			}
			return level1.Ordinal != level2.Ordinal;
		}

		public static bool operator >(LogLevel level1, LogLevel level2)
		{
			if (level1 == null)
			{
				throw new ArgumentNullException("level1");
			}
			if (level2 == null)
			{
				throw new ArgumentNullException("level2");
			}
			return level1.Ordinal > level2.Ordinal;
		}

		public static bool operator >=(LogLevel level1, LogLevel level2)
		{
			if (level1 == null)
			{
				throw new ArgumentNullException("level1");
			}
			if (level2 == null)
			{
				throw new ArgumentNullException("level2");
			}
			return level1.Ordinal >= level2.Ordinal;
		}

		public static bool operator <(LogLevel level1, LogLevel level2)
		{
			if (level1 == null)
			{
				throw new ArgumentNullException("level1");
			}
			if (level2 == null)
			{
				throw new ArgumentNullException("level2");
			}
			return level1.Ordinal < level2.Ordinal;
		}

		public static bool operator <=(LogLevel level1, LogLevel level2)
		{
			if (level1 == null)
			{
				throw new ArgumentNullException("level1");
			}
			if (level2 == null)
			{
				throw new ArgumentNullException("level2");
			}
			return level1.Ordinal <= level2.Ordinal;
		}

		public static LogLevel FromOrdinal(int ordinal)
		{
			return ordinal switch
			{
				-1 => Other, 
				0 => Trace, 
				1 => Debug, 
				2 => Info, 
				3 => Warn, 
				4 => Error, 
				5 => Fatal, 
				6 => Off, 
				_ => throw new ArgumentException("Invalid ordinal."), 
			};
		}

		public static LogLevel FromString(string levelName)
		{
			if (levelName == null)
			{
				throw new ArgumentNullException("levelName");
			}
			if (levelName.Equals("Trace", StringComparison.OrdinalIgnoreCase) || levelName.Equals("true", StringComparison.OrdinalIgnoreCase) || levelName.Equals("1", StringComparison.OrdinalIgnoreCase) || levelName.Equals("yes", StringComparison.OrdinalIgnoreCase))
			{
				return Trace;
			}
			if (levelName.Equals("Debug", StringComparison.OrdinalIgnoreCase))
			{
				return Debug;
			}
			if (levelName.Equals("Info", StringComparison.OrdinalIgnoreCase))
			{
				return Info;
			}
			if (levelName.Equals("Warn", StringComparison.OrdinalIgnoreCase))
			{
				return Warn;
			}
			if (levelName.Equals("Error", StringComparison.OrdinalIgnoreCase))
			{
				return Error;
			}
			if (levelName.Equals("Fatal", StringComparison.OrdinalIgnoreCase))
			{
				return Fatal;
			}
			if (levelName.Equals("Off", StringComparison.OrdinalIgnoreCase) || levelName.Equals("false", StringComparison.OrdinalIgnoreCase) || levelName.Equals("0", StringComparison.OrdinalIgnoreCase) || levelName.Equals("no", StringComparison.OrdinalIgnoreCase))
			{
				return Off;
			}
			return Other;
		}

		public override string ToString()
		{
			return Name;
		}

		public override int GetHashCode()
		{
			return Ordinal;
		}

		public override bool Equals(object obj)
		{
			LogLevel logLevel = obj as LogLevel;
			if (logLevel == null)
			{
				return false;
			}
			return Ordinal == logLevel.Ordinal;
		}

		public bool Equals(LogLevel other)
		{
			if (!(other == null))
			{
				return Ordinal == other.Ordinal;
			}
			return false;
		}

		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			return Ordinal - ((LogLevel)obj).Ordinal;
		}
	}
}
