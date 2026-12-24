namespace YIUIFramework
{
	[Serializable]
	public class SortingGroupSortingData : SortingDataBase
	{
		public SortingGroup SortingGroup;

		public override bool Apply(int baseOrder)
		{
			if (WrappersManagerImpl.IsPatched(1478))
			{
				return WrappersManagerImpl.GetPatch(1478).__Gen_Wrap_223(this, baseOrder);
			}
			if (SortingGroup == null)
			{
				return false;
			}
			SortingGroup.sortingLayerID = 0;
			SortingGroup.sortingOrder = baseOrder + Offset;
			return true;
		}
	}
}
