namespace RemoteFileExplorer
{
	internal class UniqueSeq
	{
		private static uint m_Seq;

		public static uint Get()
		{
			return ++m_Seq;
		}
	}
}
