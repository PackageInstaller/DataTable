namespace Cysharp.Text
{
	public struct Utf8ValueStringBuilder : IDisposable, IBufferWriter<byte>, IResettableBufferWriter<byte>
	{
		public delegate bool TryFormat<T>(T value, Span<byte> destination, out int written, StandardFormat format);

		public static class FormatterCache<T>
		{
			public static TryFormat<T> TryFormatDelegate;

			static FormatterCache()
			{
				TryFormat<T> tryFormat = (TryFormat<T>)CreateFormatter(typeof(T));
				if (tryFormat == null)
				{
					tryFormat = ((!typeof(T).IsEnum) ? new TryFormat<T>(TryFormatDefault) : new TryFormat<T>(EnumUtil<T>.TryFormatUtf8));
				}
				TryFormatDelegate = tryFormat;
			}

			private static bool TryFormatDefault(T value, Span<byte> dest, out int written, StandardFormat format)
			{
				if (value == null)
				{
					written = 0;
					return true;
				}
				string text;
				if (typeof(T) == typeof(string))
				{
					text = Unsafe.As<string>(value);
				}
				else
				{
					text = ((value is IFormattable formattable && format != default(StandardFormat)) ? formattable.ToString(format.ToString(), null) : value.ToString());
				}
				written = UTF8NoBom.GetMaxByteCount(text.Length);
				if (dest.Length < written)
				{
					return false;
				}
				written = UTF8NoBom.GetBytes(text, dest);
				return true;
			}
		}

		private const int ThreadStaticBufferSize = 64444;

		private const int DefaultBufferSize = 65536;

		private static Encoding UTF8NoBom;

		private static byte newLine1;

		private static byte newLine2;

		private static bool crlf;

		[ThreadStatic]
		private static byte[] scratchBuffer;

		[ThreadStatic]
		internal static bool scratchBufferUsed;

		private byte[] buffer;

		private int index;

		private bool disposeImmediately;

		public int Length => index;

		public void AppendJoin<T>(char separator, params T[] values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values.AsSpan());
		}

		public void AppendJoin<T>(char separator, List<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, (IReadOnlyList<T>)values);
		}

		public void AppendJoin<T>(char separator, ReadOnlySpan<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values);
		}

		public void AppendJoin<T>(char separator, IEnumerable<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values);
		}

		public void AppendJoin<T>(char separator, ICollection<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values.AsEnumerable());
		}

		public void AppendJoin<T>(char separator, IList<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values);
		}

		public void AppendJoin<T>(char separator, IReadOnlyList<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values);
		}

		public void AppendJoin<T>(char separator, IReadOnlyCollection<T> values)
		{
			ReadOnlySpan<char> separator2 = stackalloc char[1] { separator };
			AppendJoinInternal(separator2, values.AsEnumerable());
		}

		public void AppendJoin<T>(string separator, params T[] values)
		{
			AppendJoinInternal(separator, values.AsSpan());
		}

		public void AppendJoin<T>(string separator, List<T> values)
		{
			AppendJoinInternal((ReadOnlySpan<char>)separator, (IReadOnlyList<T>)values);
		}

		public void AppendJoin<T>(string separator, ReadOnlySpan<T> values)
		{
			AppendJoinInternal(separator, values);
		}

		public void AppendJoin<T>(string separator, IEnumerable<T> values)
		{
			AppendJoinInternal(separator, values);
		}

		public void AppendJoin<T>(string separator, ICollection<T> values)
		{
			AppendJoinInternal(separator, values.AsEnumerable());
		}

		public void AppendJoin<T>(string separator, IList<T> values)
		{
			AppendJoinInternal(separator, values);
		}

		public void AppendJoin<T>(string separator, IReadOnlyList<T> values)
		{
			AppendJoinInternal(separator, values);
		}

		public void AppendJoin<T>(string separator, IReadOnlyCollection<T> values)
		{
			AppendJoinInternal(separator, values.AsEnumerable());
		}

		internal void AppendJoinInternal<T>(ReadOnlySpan<char> separator, IList<T> values)
		{
			IReadOnlyList<T> readOnlyList = values as IReadOnlyList<T>;
			readOnlyList = (IReadOnlyList<T>)(readOnlyList ?? ((object)new ReadOnlyListAdaptor<T>(values)));
			AppendJoinInternal(separator, readOnlyList);
		}

		internal void AppendJoinInternal<T>(ReadOnlySpan<char> separator, IReadOnlyList<T> values)
		{
			int count = values.Count;
			for (int i = 0; i < count; i++)
			{
				if (i != 0)
				{
					Append(separator);
				}
				T val = values[i];
				if (typeof(T) == typeof(string))
				{
					string value = Unsafe.As<string>(val);
					if (!string.IsNullOrEmpty(value))
					{
						Append(value);
					}
				}
				else
				{
					Append(val);
				}
			}
		}

		internal void AppendJoinInternal<T>(ReadOnlySpan<char> separator, ReadOnlySpan<T> values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				if (i != 0)
				{
					Append(separator);
				}
				T val = values[i];
				if (typeof(T) == typeof(string))
				{
					string value = Unsafe.As<string>(val);
					if (!string.IsNullOrEmpty(value))
					{
						Append(value);
					}
				}
				else
				{
					Append(val);
				}
			}
		}

		internal void AppendJoinInternal<T>(ReadOnlySpan<char> separator, IEnumerable<T> values)
		{
			bool flag = true;
			foreach (T value2 in values)
			{
				if (!flag)
				{
					Append(separator);
				}
				else
				{
					flag = false;
				}
				if (typeof(T) == typeof(string))
				{
					string value = Unsafe.As<string>(value2);
					if (!string.IsNullOrEmpty(value))
					{
						Append(value);
					}
				}
				else
				{
					Append(value2);
				}
			}
		}

		public void AppendFormat<T1>(string format, T1 arg1)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					if (parseResult.Index == 0)
					{
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					case 10:
						AppendFormatInternal(arg11, parseResult.Alignment, format2, "arg11");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					case 10:
						AppendFormatInternal(arg11, parseResult.Alignment, format2, "arg11");
						break;
					case 11:
						AppendFormatInternal(arg12, parseResult.Alignment, format2, "arg12");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					case 10:
						AppendFormatInternal(arg11, parseResult.Alignment, format2, "arg11");
						break;
					case 11:
						AppendFormatInternal(arg12, parseResult.Alignment, format2, "arg12");
						break;
					case 12:
						AppendFormatInternal(arg13, parseResult.Alignment, format2, "arg13");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					case 10:
						AppendFormatInternal(arg11, parseResult.Alignment, format2, "arg11");
						break;
					case 11:
						AppendFormatInternal(arg12, parseResult.Alignment, format2, "arg12");
						break;
					case 12:
						AppendFormatInternal(arg13, parseResult.Alignment, format2, "arg13");
						break;
					case 13:
						AppendFormatInternal(arg14, parseResult.Alignment, format2, "arg14");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					case 10:
						AppendFormatInternal(arg11, parseResult.Alignment, format2, "arg11");
						break;
					case 11:
						AppendFormatInternal(arg12, parseResult.Alignment, format2, "arg12");
						break;
					case 12:
						AppendFormatInternal(arg13, parseResult.Alignment, format2, "arg13");
						break;
					case 13:
						AppendFormatInternal(arg14, parseResult.Alignment, format2, "arg14");
						break;
					case 14:
						AppendFormatInternal(arg15, parseResult.Alignment, format2, "arg15");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = 0;
			for (int i = 0; i < format.Length; i++)
			{
				switch (format[i])
				{
				case '{':
				{
					if (i == format.Length - 1)
					{
						throw new FormatException("invalid format");
					}
					if (i != format.Length && format[i + 1] == '{')
					{
						int count2 = i - num;
						Append(format, num, count2);
						i++;
						num = i;
						break;
					}
					int length = i - num;
					Append(format.AsSpan(num, length));
					FormatParser.ParseResult parseResult = FormatParser.Parse(format, i);
					num = parseResult.LastIndex;
					i = parseResult.LastIndex - 1;
					StandardFormat format2 = StandardFormat.Parse(parseResult.FormatString);
					switch (parseResult.Index)
					{
					case 0:
						AppendFormatInternal(arg1, parseResult.Alignment, format2, "arg1");
						break;
					case 1:
						AppendFormatInternal(arg2, parseResult.Alignment, format2, "arg2");
						break;
					case 2:
						AppendFormatInternal(arg3, parseResult.Alignment, format2, "arg3");
						break;
					case 3:
						AppendFormatInternal(arg4, parseResult.Alignment, format2, "arg4");
						break;
					case 4:
						AppendFormatInternal(arg5, parseResult.Alignment, format2, "arg5");
						break;
					case 5:
						AppendFormatInternal(arg6, parseResult.Alignment, format2, "arg6");
						break;
					case 6:
						AppendFormatInternal(arg7, parseResult.Alignment, format2, "arg7");
						break;
					case 7:
						AppendFormatInternal(arg8, parseResult.Alignment, format2, "arg8");
						break;
					case 8:
						AppendFormatInternal(arg9, parseResult.Alignment, format2, "arg9");
						break;
					case 9:
						AppendFormatInternal(arg10, parseResult.Alignment, format2, "arg10");
						break;
					case 10:
						AppendFormatInternal(arg11, parseResult.Alignment, format2, "arg11");
						break;
					case 11:
						AppendFormatInternal(arg12, parseResult.Alignment, format2, "arg12");
						break;
					case 12:
						AppendFormatInternal(arg13, parseResult.Alignment, format2, "arg13");
						break;
					case 13:
						AppendFormatInternal(arg14, parseResult.Alignment, format2, "arg14");
						break;
					case 14:
						AppendFormatInternal(arg15, parseResult.Alignment, format2, "arg15");
						break;
					case 15:
						AppendFormatInternal(arg16, parseResult.Alignment, format2, "arg16");
						break;
					default:
						ThrowFormatException();
						break;
					}
					break;
				}
				case '}':
					if (i + 1 < format.Length && format[i + 1] == '}')
					{
						int count = i - num;
						Append(format, num, count);
						i++;
						num = i;
					}
					else
					{
						ThrowFormatException();
					}
					break;
				}
			}
			int num2 = format.Length - num;
			if (num2 > 0)
			{
				Append(format, num, num2);
			}
		}

		private static object CreateFormatter(Type type)
		{
			if (type == typeof(byte))
			{
				return (TryFormat<byte>)delegate(byte x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(DateTime))
			{
				return (TryFormat<DateTime>)delegate(DateTime x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(DateTimeOffset))
			{
				return (TryFormat<DateTimeOffset>)delegate(DateTimeOffset x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(decimal))
			{
				return (TryFormat<decimal>)delegate(decimal x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(double))
			{
				return (TryFormat<double>)delegate(double x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(short))
			{
				return (TryFormat<short>)delegate(short x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(int))
			{
				return (TryFormat<int>)delegate(int x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(long))
			{
				return (TryFormat<long>)delegate(long x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(sbyte))
			{
				return (TryFormat<sbyte>)delegate(sbyte x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(float))
			{
				return (TryFormat<float>)delegate(float x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(TimeSpan))
			{
				return (TryFormat<TimeSpan>)delegate(TimeSpan x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(ushort))
			{
				return (TryFormat<ushort>)delegate(ushort x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(uint))
			{
				return (TryFormat<uint>)delegate(uint x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(ulong))
			{
				return (TryFormat<ulong>)delegate(ulong x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(Guid))
			{
				return (TryFormat<Guid>)delegate(Guid x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(bool))
			{
				return (TryFormat<bool>)delegate(bool x, Span<byte> dest, out int written, StandardFormat format)
				{
					return Utf8Formatter.TryFormat(x, dest, out written, format);
				};
			}
			if (type == typeof(byte?))
			{
				return CreateNullableFormatter<byte>();
			}
			if (type == typeof(DateTime?))
			{
				return CreateNullableFormatter<DateTime>();
			}
			if (type == typeof(DateTimeOffset?))
			{
				return CreateNullableFormatter<DateTimeOffset>();
			}
			if (type == typeof(decimal?))
			{
				return CreateNullableFormatter<decimal>();
			}
			if (type == typeof(double?))
			{
				return CreateNullableFormatter<double>();
			}
			if (type == typeof(short?))
			{
				return CreateNullableFormatter<short>();
			}
			if (type == typeof(int?))
			{
				return CreateNullableFormatter<int>();
			}
			if (type == typeof(long?))
			{
				return CreateNullableFormatter<long>();
			}
			if (type == typeof(sbyte?))
			{
				return CreateNullableFormatter<sbyte>();
			}
			if (type == typeof(float?))
			{
				return CreateNullableFormatter<float>();
			}
			if (type == typeof(TimeSpan?))
			{
				return CreateNullableFormatter<TimeSpan>();
			}
			if (type == typeof(ushort?))
			{
				return CreateNullableFormatter<ushort>();
			}
			if (type == typeof(uint?))
			{
				return CreateNullableFormatter<uint>();
			}
			if (type == typeof(ulong?))
			{
				return CreateNullableFormatter<ulong>();
			}
			if (type == typeof(Guid?))
			{
				return CreateNullableFormatter<Guid>();
			}
			if (type == typeof(bool?))
			{
				return CreateNullableFormatter<bool>();
			}
			if (type == typeof(IntPtr))
			{
				return (TryFormat<IntPtr>)delegate(IntPtr x, Span<byte> dest, out int written, StandardFormat _)
				{
					return (IntPtr.Size != 4) ? Utf8Formatter.TryFormat(x.ToInt64(), dest, out written) : Utf8Formatter.TryFormat(x.ToInt32(), dest, out written);
				};
			}
			if (type == typeof(UIntPtr))
			{
				return (TryFormat<UIntPtr>)delegate(UIntPtr x, Span<byte> dest, out int written, StandardFormat _)
				{
					return (UIntPtr.Size != 4) ? Utf8Formatter.TryFormat(x.ToUInt64(), dest, out written) : Utf8Formatter.TryFormat(x.ToUInt32(), dest, out written);
				};
			}
			return null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(byte value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(byte value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(byte value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(byte value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(DateTime value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(DateTime value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(DateTime value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(DateTime value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(DateTimeOffset value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(DateTimeOffset value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(DateTimeOffset value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(DateTimeOffset value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(decimal value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(decimal value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(decimal value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(decimal value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(double value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(double value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(double value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(double value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(short value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(short value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(short value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(short value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(int value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(int value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(int value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(int value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(long value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(long value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(long value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(long value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(sbyte value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(sbyte value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(sbyte value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(sbyte value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(float value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(float value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(float value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(float value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(TimeSpan value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(TimeSpan value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(TimeSpan value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(TimeSpan value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(ushort value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(ushort value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(ushort value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(ushort value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(uint value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(uint value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(uint value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(uint value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(ulong value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(ulong value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(ulong value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(ulong value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(Guid value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(Guid value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(Guid value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(Guid value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(bool value)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(bool value, StandardFormat format)
		{
			if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out var bytesWritten, format))
			{
				Grow(bytesWritten);
				if (!Utf8Formatter.TryFormat(value, buffer.AsSpan(index), out bytesWritten, format))
				{
					ThrowArgumentException("value");
				}
			}
			index += bytesWritten;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(bool value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(bool value, StandardFormat format)
		{
			Append(value, format);
			AppendLine();
		}

		static Utf8ValueStringBuilder()
		{
			UTF8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			byte[] bytes = UTF8NoBom.GetBytes(Environment.NewLine);
			if (bytes.Length == 1)
			{
				newLine1 = bytes[0];
				crlf = false;
			}
			else
			{
				newLine1 = bytes[0];
				newLine2 = bytes[1];
				crlf = true;
			}
		}

		public ReadOnlySpan<byte> AsSpan()
		{
			return buffer.AsSpan(0, index);
		}

		public ReadOnlyMemory<byte> AsMemory()
		{
			return buffer.AsMemory(0, index);
		}

		public ArraySegment<byte> AsArraySegment()
		{
			return new ArraySegment<byte>(buffer, 0, index);
		}

		[MethodImpl((MethodImplOptions)256)]
		public Utf8ValueStringBuilder(bool disposeImmediately)
		{
			if (disposeImmediately && scratchBufferUsed)
			{
				ThrowNestedException();
			}
			byte[] array;
			if (disposeImmediately)
			{
				array = scratchBuffer;
				if (array == null)
				{
					array = (scratchBuffer = new byte[64444]);
				}
				scratchBufferUsed = true;
			}
			else
			{
				array = ArrayPool<byte>.Shared.Rent(65536);
			}
			buffer = array;
			index = 0;
			this.disposeImmediately = disposeImmediately;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Dispose()
		{
			if (buffer != null)
			{
				if (buffer.Length != 64444)
				{
					ArrayPool<byte>.Shared.Return(buffer);
				}
				buffer = null;
				index = 0;
				if (disposeImmediately)
				{
					scratchBufferUsed = false;
				}
			}
		}

		public void Clear()
		{
			index = 0;
		}

		public void TryGrow(int sizeHint)
		{
			if (buffer.Length < index + sizeHint)
			{
				Grow(sizeHint);
			}
		}

		public void Grow(int sizeHint)
		{
			int num = buffer.Length * 2;
			if (sizeHint != 0)
			{
				num = Math.Max(num, index + sizeHint);
			}
			byte[] array = ArrayPool<byte>.Shared.Rent(num);
			buffer.CopyTo(array, 0);
			if (buffer.Length != 64444)
			{
				ArrayPool<byte>.Shared.Return(buffer);
			}
			buffer = array;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine()
		{
			if (crlf)
			{
				if (buffer.Length - index < 2)
				{
					Grow(2);
				}
				buffer[index] = newLine1;
				buffer[index + 1] = newLine2;
				index += 2;
			}
			else
			{
				if (buffer.Length - index < 1)
				{
					Grow(1);
				}
				buffer[index] = newLine1;
				index++;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public unsafe void Append(char value)
		{
			int maxByteCount = UTF8NoBom.GetMaxByteCount(1);
			if (buffer.Length - index < maxByteCount)
			{
				Grow(maxByteCount);
			}
			fixed (byte* bytes = &buffer[index])
			{
				index += UTF8NoBom.GetBytes(&value, 1, bytes, maxByteCount);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(char value, int repeatCount)
		{
			if (repeatCount < 0)
			{
				throw new ArgumentOutOfRangeException("repeatCount");
			}
			if (value <= '\u007f')
			{
				GetSpan(repeatCount).Fill((byte)value);
				Advance(repeatCount);
				return;
			}
			Span<byte> bytes = stackalloc byte[UTF8NoBom.GetMaxByteCount(1)];
			ReadOnlySpan<char> chars = stackalloc char[1] { value };
			int bytes2 = UTF8NoBom.GetBytes(chars, bytes);
			TryGrow(bytes2 * repeatCount);
			for (int i = 0; i < repeatCount; i++)
			{
				bytes.CopyTo(GetSpan(bytes2));
				Advance(bytes2);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(char value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(string value, int startIndex, int count)
		{
			if (value == null)
			{
				if (startIndex != 0 || count != 0)
				{
					throw new ArgumentNullException("value");
				}
				return;
			}
			int maxByteCount = UTF8NoBom.GetMaxByteCount(count);
			if (buffer.Length - index < maxByteCount)
			{
				Grow(count);
			}
			index += UTF8NoBom.GetBytes(value, startIndex, count, buffer, index);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(string value)
		{
			int maxByteCount = UTF8NoBom.GetMaxByteCount(value.Length);
			if (buffer.Length - index < maxByteCount)
			{
				Grow(maxByteCount);
			}
			index += UTF8NoBom.GetBytes(value, 0, value.Length, buffer, index);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(string value)
		{
			Append(value);
			AppendLine();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(ReadOnlySpan<char> value)
		{
			int maxByteCount = UTF8NoBom.GetMaxByteCount(value.Length);
			if (buffer.Length - index < maxByteCount)
			{
				Grow(maxByteCount);
			}
			index += UTF8NoBom.GetBytes(value, buffer.AsSpan(index));
		}

		[MethodImpl((MethodImplOptions)256)]
		public void AppendLine(ReadOnlySpan<char> value)
		{
			Append(value);
			AppendLine();
		}

		public void AppendLiteral(ReadOnlySpan<byte> value)
		{
			if (buffer.Length - index < value.Length)
			{
				Grow(value.Length);
			}
			value.CopyTo(buffer.AsSpan(index));
			index += value.Length;
		}

		public void Append<T>(T value)
		{
			if (!FormatterCache<T>.TryFormatDelegate(value, buffer.AsSpan(index), out var written, default))
			{
				Grow(written);
				if (!FormatterCache<T>.TryFormatDelegate(value, buffer.AsSpan(index), out written, default))
				{
					ThrowArgumentException("value");
				}
			}
			index += written;
		}

		public void AppendLine<T>(T value)
		{
			Append(value);
			AppendLine();
		}

		public void CopyTo(IBufferWriter<byte> bufferWriter)
		{
			Span<byte> span = bufferWriter.GetSpan(index);
			TryCopyTo(span, out var bytesWritten);
			bufferWriter.Advance(bytesWritten);
		}

		public bool TryCopyTo(Span<byte> destination, out int bytesWritten)
		{
			if (destination.Length < index)
			{
				bytesWritten = 0;
				return false;
			}
			bytesWritten = index;
			buffer.AsSpan(0, index).CopyTo(destination);
			return true;
		}

		public Task WriteToAsync(Stream stream)
		{
			return stream.WriteAsync(buffer, 0, index);
		}

		public Task WriteToAsync(Stream stream, CancellationToken cancellationToken)
		{
			return stream.WriteAsync(buffer, 0, index, cancellationToken);
		}

		public override string ToString()
		{
			if (index == 0)
			{
				return string.Empty;
			}
			return UTF8NoBom.GetString(buffer, 0, index);
		}

		public Memory<byte> GetMemory(int sizeHint)
		{
			if (buffer.Length - index < sizeHint)
			{
				Grow(sizeHint);
			}
			return buffer.AsMemory(index);
		}

		public Span<byte> GetSpan(int sizeHint)
		{
			if (buffer.Length - index < sizeHint)
			{
				Grow(sizeHint);
			}
			return buffer.AsSpan(index);
		}

		public void Advance(int count)
		{
			index += count;
		}

		void IResettableBufferWriter<byte>.Reset()
		{
			index = 0;
		}

		private void ThrowArgumentException(string paramName)
		{
			throw new ArgumentException("Can't format argument.", paramName);
		}

		private void ThrowFormatException()
		{
			throw new FormatException("Index (zero based) must be greater than or equal to zero and less than the size of the argument list.");
		}

		private static void ThrowNestedException()
		{
			throw new NestedStringBuilderCreationException("Utf16ValueStringBuilder");
		}

		private void AppendFormatInternal<T>(T arg, int width, StandardFormat format, string argName)
		{
			if (width <= 0)
			{
				width *= -1;
				if (!FormatterCache<T>.TryFormatDelegate(arg, buffer.AsSpan(index), out var written, format))
				{
					Grow(written);
					if (!FormatterCache<T>.TryFormatDelegate(arg, buffer.AsSpan(index), out written, format))
					{
						ThrowArgumentException(argName);
					}
				}
				index += written;
				int num = width - written;
				if (width > 0 && num > 0)
				{
					Append(' ', num);
				}
				return;
			}
			if (typeof(T) == typeof(string))
			{
				string text = Unsafe.As<string>(arg);
				int num2 = width - text.Length;
				if (num2 > 0)
				{
					Append(' ', num2);
				}
				Append(text);
				return;
			}
			Span<byte> destination = stackalloc byte[typeof(T).IsValueType ? (Unsafe.SizeOf<T>() * 8) : 1024];
			if (!FormatterCache<T>.TryFormatDelegate(arg, destination, out var written2, format))
			{
				destination = stackalloc byte[destination.Length * 2];
				if (!FormatterCache<T>.TryFormatDelegate(arg, destination, out written2, format))
				{
					ThrowArgumentException(argName);
				}
			}
			int num3 = width - written2;
			if (num3 > 0)
			{
				Append(' ', num3);
			}
			destination.CopyTo(GetSpan(written2));
			Advance(written2);
		}

		public static void RegisterTryFormat<T>(TryFormat<T> formatMethod)
		{
			FormatterCache<T>.TryFormatDelegate = formatMethod;
		}

		private static TryFormat<T?> CreateNullableFormatter<T>() where T : struct
		{
			return delegate(T? x, Span<byte> destination, out int written, StandardFormat format)
			{
				if (!x.HasValue)
				{
					written = 0;
					return true;
				}
				return FormatterCache<T>.TryFormatDelegate(x.Value, destination, out written, format);
			};
		}

		public static void EnableNullableFormat<T>() where T : struct
		{
			RegisterTryFormat(CreateNullableFormatter<T>());
		}
	}
}
