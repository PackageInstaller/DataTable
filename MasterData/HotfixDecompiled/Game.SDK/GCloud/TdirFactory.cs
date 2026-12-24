namespace GCloud
{
	public class TdirFactory
	{
		public static ITdir CreateInstance()
		{
			return Tdir.Instance;
		}
	}
}
