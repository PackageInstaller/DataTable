namespace YIUIFramework
{
	[Serializable]
	public class CanvasSortingData : SortingDataBase
	{
		public Canvas Canvas;

		public override bool Apply(int baseOrder)
		{
			if (WrappersManagerImpl.IsPatched(1476))
			{
				return WrappersManagerImpl.GetPatch(1476).__Gen_Wrap_223(this, baseOrder);
			}
			if (Canvas == null)
			{
				return false;
			}
			Canvas.sortingOrder = baseOrder + Offset;
			return true;
		}
	}
}
