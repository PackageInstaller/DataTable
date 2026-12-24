namespace VGame.YIUI.Dorm
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct NavigationItemComparer : IComparer<NavigationItem>
	{
		public int Compare(NavigationItem x, NavigationItem y)
		{
			return x.Sequence.CompareTo(y.Sequence);
		}
	}
}
