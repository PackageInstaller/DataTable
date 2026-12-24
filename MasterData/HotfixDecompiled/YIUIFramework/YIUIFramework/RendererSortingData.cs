namespace YIUIFramework
{
	[Serializable]
	public class RendererSortingData : SortingDataBase
	{
		public Renderer Renderer;

		public override bool Apply(int baseOrder)
		{
			if (WrappersManagerImpl.IsPatched(1477))
			{
				return WrappersManagerImpl.GetPatch(1477).__Gen_Wrap_223(this, baseOrder);
			}
			if (Renderer == null)
			{
				return false;
			}
			Renderer.sortingOrder = baseOrder + Offset;
			return true;
		}
	}
}
