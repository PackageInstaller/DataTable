namespace VGame.Model.Network
{
	public class PathUtils
	{
		public static void SplitUrl(string url, out string proto, out string host, out string port, out string path)
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = url.IndexOf("://");
					num = ((num2 >= 0) ? 1 : 8);
					break;
				case 2:
					port = "";
					goto IL_003e;
				case 9:
					host = url;
					path = "";
					goto IL_0091;
				case 8:
					proto = "";
					goto IL_00f2;
				case 6:
					port = host.Substring(ExprUtility.Add((num2), (1)));
					host = host.Substring(ExprUtility.Multiply((-1691519837), (0)), num2);
					goto IL_003e;
				case 1:
					proto = url.Substring(0, num2 + 3);
					url = url.Substring(ExprUtility.Add((num2), (3)));
					goto IL_00f2;
				case 3:
					host = url.Substring(0, num2);
					path = url.Substring(num2);
					goto IL_0091;
				case 4:
					num2 = url.IndexOf("/");
					num = ((num2 < 0) ? 9 : 3);
					break;
				case 0:
					num2 = host.LastIndexOf(":");
					num = ((num2 >= 0) ? 6 : 2);
					break;
				case 5:
					{
						UnityEngine.Debug.Log((ZString.Concat((string)("PathUtils.SplitUrl() head="), (string)(proto), (string)(", host="), (string)(host), (string)(", port="), (string)(port), (string)(", path="), (string)(path))));
						return;
					}
					IL_0091:
					num = 0;
					break;
					IL_003e:
					num = 5;
					break;
					IL_00f2:
					num = 4;
					break;
				}
			}
		}

		public static string SafeReplaceUrlHeadIgnoreCase(string url, string str, string replace)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					url = ZString.Concat((string)(replace), (string)(url.Substring(str.Length)));
					break;
				default:
					if (url.StartsWith(str, (StringComparison)5))
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return url;
		}
	}
}
