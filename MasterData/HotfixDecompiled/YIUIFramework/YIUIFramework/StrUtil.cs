namespace YIUIFramework
{
	public static class StrUtil
	{
		private enum ReadChunkState
		{
			ReadText,
			ReadyReadKey,
			ReadKey,
			ReadIndex,
			Escape
		}

		private static readonly List<StrChunk> g_cacheStrChunkList = new List<StrChunk>();

		[IDTag(0)]
		public static string Concat(string str1, string str2)
		{
			if (WrappersManagerImpl.IsPatched(2546))
			{
				return WrappersManagerImpl.GetPatch(2546).__Gen_Wrap_273(str1, str2);
			}
			StringBuilder stringBuilder = SbPool.Get();
			stringBuilder.Append(str1).Append(str2);
			return SbPool.PutAndToStr(stringBuilder);
		}

		[IDTag(1)]
		public static string Concat(string str1, string str2, string str3)
		{
			if (WrappersManagerImpl.IsPatched(2547))
			{
				return WrappersManagerImpl.GetPatch(2547).__Gen_Wrap_504(str1, str2, str3);
			}
			StringBuilder stringBuilder = SbPool.Get();
			stringBuilder.Append(str1).Append(str2).Append(str3);
			return SbPool.PutAndToStr(stringBuilder);
		}

		[IDTag(2)]
		public static string Concat(params string[] param)
		{
			if (WrappersManagerImpl.IsPatched(2548))
			{
				return WrappersManagerImpl.GetPatch(2548).__Gen_Wrap_229(param);
			}
			StringBuilder stringBuilder = SbPool.Get();
			for (int i = 0; i < param.Length; i++)
			{
				stringBuilder.Append(param[i]);
			}
			return SbPool.PutAndToStr(stringBuilder);
		}

		[IDTag(3)]
		public static string Concat(params object[] param)
		{
			if (WrappersManagerImpl.IsPatched(2549))
			{
				return WrappersManagerImpl.GetPatch(2549).__Gen_Wrap_229(param);
			}
			StringBuilder stringBuilder = SbPool.Get();
			for (int i = 0; i < param.Length; i++)
			{
				stringBuilder.Append(param[i]);
			}
			return SbPool.PutAndToStr(stringBuilder);
		}

		public static string FormatName(string name)
		{
			if (WrappersManagerImpl.IsPatched(2550))
			{
				return WrappersManagerImpl.GetPatch(2550).__Gen_Wrap_229(name);
			}
			if (string.IsNullOrEmpty(name))
			{
				return "";
			}
			StringWriter stringWriter = new StringWriter();
			bool flag = true;
			for (int i = 0; i < name.Length; i++)
			{
				char c = name[i];
				if (c == '_')
				{
					flag = true;
					continue;
				}
				if (flag)
				{
					if (c >= 'a' && c <= 'z')
					{
						c = char.ToUpper(c);
					}
					flag = false;
				}
				stringWriter.Write(c);
			}
			stringWriter.Close();
			return stringWriter.ToString();
		}

		public static string ReplacePathExtension(string path, string newExtension)
		{
			if (WrappersManagerImpl.IsPatched(2551))
			{
				return WrappersManagerImpl.GetPatch(2551).__Gen_Wrap_273(path, newExtension);
			}
			int num = path.LastIndexOf('.');
			if (num > -1)
			{
				path = path.Substring(0, num);
			}
			if (newExtension[0] == '.')
			{
				return path + newExtension;
			}
			return path + "." + newExtension;
		}

		public static string ReplaceKeyToValue(string template, string keyName, params string[] values)
		{
			if (WrappersManagerImpl.IsPatched(2552))
			{
				return WrappersManagerImpl.GetPatch(2552).__Gen_Wrap_504(template, keyName, values);
			}
			StringBuilder stringBuilder = SbPool.Get();
			StrChunk[] strChunk = GetStrChunk(template);
			for (int i = 0; i < strChunk.Length; i++)
			{
				StrChunk strChunk2 = strChunk[i];
				if (strChunk2.KeyIndex == 0)
				{
					stringBuilder.Append(strChunk2.TextOrKey);
				}
				else if (strChunk2.TextOrKey != keyName || strChunk2.KeyIndex > values.Length)
				{
					stringBuilder.Append('{').Append(strChunk2.TextOrKey).Append(strChunk2.KeyIndex)
						.Append('}');
				}
				else
				{
					stringBuilder.Append(values[strChunk2.KeyIndex - 1]);
				}
			}
			return SbPool.PutAndToStr(stringBuilder);
		}

		public static string ReplaceText(string text, params string[] param)
		{
			if (WrappersManagerImpl.IsPatched(2554))
			{
				return WrappersManagerImpl.GetPatch(2554).__Gen_Wrap_273(text, param);
			}
			return ReplaceKeyToValue(text, "text", param);
		}

		public static string ToLower(string s)
		{
			if (WrappersManagerImpl.IsPatched(2555))
			{
				return WrappersManagerImpl.GetPatch(2555).__Gen_Wrap_229(s);
			}
			if (string.IsNullOrEmpty(s))
			{
				return "";
			}
			int length = s.Length;
			bool flag = false;
			StringBuilder stringBuilder = SbPool.Get();
			for (int i = 0; i < length; i++)
			{
				char c = s[i];
				if (c >= 'A' && c <= 'Z')
				{
					flag = true;
					stringBuilder.Append(char.ToLower(c));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			if (flag)
			{
				return SbPool.PutAndToStr(stringBuilder);
			}
			SbPool.Put(stringBuilder);
			return s;
		}

		public static StrChunk[] GetStrChunk(string value, bool throwError = false)
		{
			if (WrappersManagerImpl.IsPatched(2553))
			{
				return WrappersManagerImpl.GetPatch(2553).__Gen_Wrap_505(value, throwError);
			}
			if (string.IsNullOrEmpty(value))
			{
				return Array.Empty<StrChunk>();
			}
			List<StrChunk> list = g_cacheStrChunkList;
			StringBuilder stringBuilder = SbPool.Get();
			StringBuilder stringBuilder2 = SbPool.Get();
			StringBuilder stringBuilder3 = SbPool.Get();
			int num = -1;
			char c = '\uffff';
			ReadChunkState readChunkState = ReadChunkState.ReadText;
			int length = value.Length;
			for (int i = 0; i < length; i++)
			{
				char c2 = value[i];
				switch (readChunkState)
				{
				case ReadChunkState.ReadText:
					switch (c2)
					{
					case '{':
						readChunkState = ReadChunkState.ReadyReadKey;
						break;
					case '}':
						readChunkState = ReadChunkState.Escape;
						break;
					default:
						stringBuilder.Append(c2);
						break;
					}
					break;
				case ReadChunkState.ReadyReadKey:
					switch (c2)
					{
					case '{':
						stringBuilder.Append('{');
						readChunkState = ReadChunkState.ReadText;
						break;
					default:
						num = 1;
						stringBuilder.Append('{').Append(c2);
						readChunkState = ReadChunkState.ReadText;
						break;
					case 'a':
					case 'b':
					case 'c':
					case 'd':
					case 'e':
					case 'f':
					case 'g':
					case 'h':
					case 'i':
					case 'j':
					case 'k':
					case 'l':
					case 'm':
					case 'n':
					case 'o':
					case 'p':
					case 'q':
					case 'r':
					case 's':
					case 't':
					case 'u':
					case 'v':
					case 'w':
					case 'x':
					case 'y':
					case 'z':
						stringBuilder2.Append(c2);
						readChunkState = ReadChunkState.ReadKey;
						break;
					}
					break;
				case ReadChunkState.ReadKey:
					if (c2 >= 'a' && c2 <= 'z')
					{
						stringBuilder2.Append(c2);
						break;
					}
					if (c2 >= '1' && c2 <= '9')
					{
						stringBuilder3.Append(c2);
						readChunkState = ReadChunkState.ReadIndex;
						break;
					}
					num = 2;
					stringBuilder.Append('{').Append(stringBuilder2.ToString()).Append(c2);
					stringBuilder2.Clear();
					readChunkState = ReadChunkState.ReadText;
					break;
				case ReadChunkState.ReadIndex:
					if (c2 >= '0' && c2 <= '9')
					{
						stringBuilder3.Append(c2);
						break;
					}
					if (c2 == '}')
					{
						list.Add(new StrChunk
						{
							TextOrKey = stringBuilder.ToString()
						});
						list.Add(new StrChunk
						{
							KeyIndex = byte.Parse(stringBuilder3.ToString()),
							TextOrKey = stringBuilder2.ToString()
						});
						stringBuilder.Clear();
					}
					else
					{
						num = 3;
						stringBuilder.Append('{').Append(stringBuilder2.ToString()).Append(stringBuilder3.ToString())
							.Append(c2);
					}
					stringBuilder2.Clear();
					stringBuilder3.Clear();
					readChunkState = ReadChunkState.ReadText;
					break;
				case ReadChunkState.Escape:
					if (c2 == c)
					{
						stringBuilder.Append(c2);
					}
					else
					{
						num = 0;
						stringBuilder.Append(c).Append(c2);
					}
					readChunkState = ReadChunkState.ReadText;
					break;
				}
				if (throwError)
				{
					switch (num)
					{
					case 0:
						throw new Exception(string.Format("text={3}, index={0}, chr='{1}'：此处只能出现'{2}'", i, c2, c, value));
					case 1:
						throw new Exception(string.Format("text={2}, index={0}, chr='{1}', 此处只能出现小写英文字符", i, c2, value));
					case 2:
						throw new Exception(string.Format("text={2}, index={0}, chr='{1}', 此处只能出现小写英文或1-9的数字", i, c2, value));
					case 3:
						throw new Exception(string.Format("text={2}, index={0}, chr='{1}', 0-9的数字或'}}'", i, c2, value));
					}
				}
				c = c2;
			}
			if (readChunkState != ReadChunkState.ReadText)
			{
				if (throwError)
				{
					throw new Exception("没有正确结束, state=" + readChunkState);
				}
				stringBuilder.Append(stringBuilder2.ToString()).Append(stringBuilder3.ToString());
			}
			if (stringBuilder.Length > 0)
			{
				list.Add(new StrChunk
				{
					TextOrKey = stringBuilder.ToString()
				});
			}
			SbPool.Put(stringBuilder);
			SbPool.Put(stringBuilder2);
			SbPool.Put(stringBuilder3);
			StrChunk[] result = list.ToArray();
			list.Clear();
			return result;
		}
	}
}
