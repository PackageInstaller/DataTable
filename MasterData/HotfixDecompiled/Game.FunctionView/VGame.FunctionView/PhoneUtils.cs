namespace VGame.FunctionView
{
	public static class PhoneUtils
	{
		public static bool IsDirectoryGroup(int directoryId)
		{
			int num = 1;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)(1);
				}
				phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
				num = ((phoneDirectory == null) ? 0 : 2);
			}
		}
	}
}
