namespace Game.Base.UniScript.TL
{
	public class TimelineHelper
	{
		public static int NewIntGuid()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				byte[] array = new byte[4];
				using (RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider())
				{
					switch (0)
					{
					default:
						rNGCryptoServiceProvider.GetBytes(array);
						break;
					}
				}
				return 0 switch
				{
					_ => BitConverter.ToInt32(array), 
				};
			}
			}
			TraceRt.E0((ExprUtility.Add((-310097099), (713014253))));
			goto IL_0049;
		}
	}
}
