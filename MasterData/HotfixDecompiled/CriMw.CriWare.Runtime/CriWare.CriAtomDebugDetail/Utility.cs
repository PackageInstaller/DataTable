namespace CriWare.CriAtomDebugDetail
{
	public class Utility
	{
		public static string PtrToStringAutoOrNull(IntPtr stringPtr)
		{
			if (!(stringPtr == IntPtr.Zero))
			{
				return Marshal.PtrToStringAuto(stringPtr);
			}
			return null;
		}
	}
}
