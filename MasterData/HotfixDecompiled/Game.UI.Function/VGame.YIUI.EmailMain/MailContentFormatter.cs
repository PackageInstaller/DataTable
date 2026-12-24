namespace VGame.YIUI.EmailMain
{
	internal static class MailContentFormatter
	{
		public static string Build(string content, IList<int> textIds)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Format((string)(content), (string)(Lang.GetText((textIds[0]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(Lang.GetText((textIds[1]), (((byte)(0))) != 0)), (string)(Lang.GetText((textIds[2]), (((byte)(0))) != 0)));
				case 0:
					return ZString.Format((string)(content), (string)(Lang.GetText((textIds[0]), (((byte)(0))) != 0)), (string)(Lang.GetText((textIds[1]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
				case 4:
					return ZString.Format((string)(content), (string)(Lang.GetText((textIds[ExprUtility.Multiply((-1691519837), (0))]), (((byte)(0))) != 0)));
				case 6:
				{
					int count = textIds.Count;
					num = (count - (1)) switch
					{
						2 => 1, 
						0 => 4, 
						1 => 0, 
						_ => 2, 
					};
					break;
				}
				case 3:
					if (textIds.Count != 0)
					{
						num = 6;
						break;
					}
					goto IL_016d;
				default:
					if (!string.IsNullOrEmpty(content) && textIds != null)
					{
						num = 3;
						break;
					}
					goto IL_016d;
				case 2:
					{
						return ZString.Format((string)(content), (string)(Lang.GetText((textIds[ExprUtility.Multiply((-1691519837), (0))]), (((byte)(0))) != 0)), (string)(Lang.GetText((textIds[ExprUtility.Xor((-2097817526), (-2097817525))]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(Lang.GetText((textIds[2]), (((byte)(0))) != 0)), (string)(Lang.GetText((textIds[3]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					}
					IL_016d:
					return content;
				}
			}
		}
	}
}
