namespace VGame.Battle.Model
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct CompareVector2Int : IComparer<Vector2_Int>
	{
		public int Compare(Vector2_Int a, Vector2_Int b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = a.x.CompareTo(b.x);
					if (num2 != 0)
					{
						return num2;
					}
					break;
				}
				case 0:
					return a.y.CompareTo(b.y);
				}
				num = 0;
			}
		}
	}
}
