namespace CSnap.Client;

public static class VersionHelper
{
	public static int ToInteger(string version)
	{
		try
		{
			string[] array = version.Split('.');
			if (array.Length > 3)
			{
				array = new string[3]
				{
					array[0],
					array[1],
					array[2]
				};
			}
			int num = ((array.Length != 0) ? int.Parse(array[0]) : 0);
			int num2 = ((array.Length > 1) ? int.Parse(array[1]) : 0);
			int num3 = ((array.Length > 2) ? int.Parse(array[2]) : 0);
			if (num > 255 || num2 > 255 || num3 > 255)
			{
				return 0;
			}
			return (num << 16) | (num2 << 8) | num3;
		}
		catch
		{
			return 0;
		}
	}
}
