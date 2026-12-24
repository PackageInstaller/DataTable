namespace ShaderVariantCollector
{
	public static class StringUtils
	{
		private delegate bool CharEqualFunc(char l, char r);

		private static CharEqualFunc Char_Equal_Func = _Char_Equal;

		private static CharEqualFunc Char_Equal_IgnoreCase_Func = _Char_Equal_IgnoreCase;

		private static bool _Char_Equal(char l, char r)
		{
			if (WrappersManagerImpl.IsPatched(129))
			{
				return WrappersManagerImpl.GetPatch(129).__Gen_Wrap_59(l, r);
			}
			return l == r;
		}

		private static bool _Char_Equal_IgnoreCase(char l, char r)
		{
			if (WrappersManagerImpl.IsPatched(130))
			{
				return WrappersManagerImpl.GetPatch(130).__Gen_Wrap_59(l, r);
			}
			return char.ToLower(l) == char.ToLower(r);
		}

		private static bool _MatchWildcard(string src, string wildcard, int srcOfs = 0, int wcOfs = 0, bool ignoreCase = false)
		{
			if (WrappersManagerImpl.IsPatched(131))
			{
				return WrappersManagerImpl.GetPatch(131).__Gen_Wrap_60(src, wildcard, srcOfs, wcOfs, ignoreCase);
			}
			int i = srcOfs;
			int j = wcOfs;
			CharEqualFunc charEqualFunc = (ignoreCase ? Char_Equal_IgnoreCase_Func : Char_Equal_Func);
			while (i < src.Length && j < wildcard.Length && wildcard[j] != '\0' && wildcard[j] != '*' && wildcard[j] != '?')
			{
				if (!charEqualFunc(src[i], wildcard[j]))
				{
					return false;
				}
				i++;
				j++;
			}
			if (i >= src.Length || src[i] == '\0')
			{
				for (; j < wildcard.Length && wildcard[j] != '\0'; j++)
				{
					if (wildcard[j] != '*' && wildcard[j] != '?')
					{
						return false;
					}
				}
				return true;
			}
			if (j >= wildcard.Length)
			{
				return false;
			}
			switch (wildcard[j])
			{
			case '\0':
				return false;
			case '*':
				for (; j < wildcard.Length && (wildcard[j] == '*' || wildcard[j] == '?'); j++)
				{
				}
				if (j >= wildcard.Length || wildcard[j] == '\0')
				{
					return true;
				}
				for (; i < src.Length && src[i] != '\0'; i++)
				{
					if (_MatchWildcard(src, wildcard, i, j, ignoreCase))
					{
						return true;
					}
				}
				return false;
			case '?':
				if (!_MatchWildcard(src, wildcard, i + 1, j + 1, ignoreCase))
				{
					return _MatchWildcard(src, wildcard, i, j + 1, ignoreCase);
				}
				return true;
			default:
				return false;
			}
		}

		public static bool MatchWildcard(string src, string wildcard, bool ingoreCase = false)
		{
			if (WrappersManagerImpl.IsPatched(132))
			{
				return WrappersManagerImpl.GetPatch(132).__Gen_Wrap_61(src, wildcard, ingoreCase);
			}
			return _MatchWildcard(src, wildcard, 0, 0, ingoreCase);
		}

		public static string StandardisePath(string init)
		{
			if (WrappersManagerImpl.IsPatched(133))
			{
				return WrappersManagerImpl.GetPatch(133).__Gen_Wrap_29(init);
			}
			string text = init.Replace('\\', '/');
			if (text.Length > 0 && text[text.Length - 1] != '/')
			{
				text += "/";
			}
			return text;
		}
	}
}
