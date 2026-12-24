namespace VGame.ModelView
{
	[Serializable]
	public class IntervalColumn
	{
		public int rangeID;

		public Vector2Int range;

		public unsafe string RangeLabel => $"{((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref range)))->x}-{((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref range)))->y}";
	}
}
