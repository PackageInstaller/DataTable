namespace VGame.FunctionView
{
	public struct TagDefinition(bool enabled, ETagId tag)
	{
		public bool Enabled = enabled;

		public ETagId Tag = tag;

		public bool Satisfy(ETagId[] lst)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += 1;
					goto IL_00a3;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((num2 < lst.Length) ? 0 : 6);
					break;
				case 0:
					num = ((lst[num2] != Tag) ? 7 : 4);
					break;
				case 2:
					num2 = 0;
					goto IL_00a3;
				default:
					num = ((!Enabled) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00a3:
					num = 5;
					break;
				}
			}
		}
	}
}
