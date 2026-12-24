namespace COSXML.Utils
{
	public sealed class StringUtils
	{
		public static int Compare(string strA, string strB, bool ignoreCase)
		{
			if (strA == null || strB == null)
			{
				throw new CosClientException(10000, "strA = null or strA = null");
			}
			if (ignoreCase)
			{
				strA = strA.ToLower();
				strB = strB.ToLower();
			}
			int length = strA.Length;
			int length2 = strB.Length;
			int i = 0;
			for (int num = ((length > length2) ? length2 : length); i < num; i++)
			{
				int num2 = strA[i];
				int num3 = strB[i];
				if (num2 > num3)
				{
					return 1;
				}
				if (num2 < num3)
				{
					return -1;
				}
			}
			if (length > length2)
			{
				return 1;
			}
			if (length < length2)
			{
				return -1;
			}
			return 0;
		}

		public static string MergePath(string path)
		{
			string[] array = path.Split('/');
			IList<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if ("..".Equals(text))
				{
					if (list.Count > 0)
					{
						list.RemoveAt(list.Count - 1);
					}
				}
				else if (text.Length > 0 && !".".Equals(text))
				{
					list.Add(text);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (list.Count == 0)
			{
				stringBuilder.Append('/');
			}
			else
			{
				foreach (string item in list)
				{
					stringBuilder.Append('/');
					stringBuilder.Append(item);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
