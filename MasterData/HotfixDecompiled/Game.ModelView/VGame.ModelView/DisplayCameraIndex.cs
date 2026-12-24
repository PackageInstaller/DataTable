namespace VGame.ModelView
{
	public static class DisplayCameraIndex
	{
		public const int Main = -1;

		public const int Show0 = -2;

		public const int Show0Second = -3;

		public static bool IsShow0(int cameraIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return cameraIndex == -3;
				case 0:
					return (byte)(1) != 0;
				}
				num = ((cameraIndex == -2) ? 0 : 2);
			}
		}
	}
}
