namespace Framework.Network;

internal class ArrayHelper
{
	public static bool Copy(byte[] source, uint sourceStartIndex, byte[] target, uint targetStartIndex, uint length)
	{
		if (source.Length < sourceStartIndex + length)
		{
			return false;
		}
		if (target.Length < targetStartIndex + length)
		{
			return false;
		}
		for (int i = 0; i < length; i++)
		{
			target[targetStartIndex + i] = source[sourceStartIndex + i];
		}
		return true;
	}
}
