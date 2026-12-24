namespace YIUIFramework
{
	public class MultiScrollItem
	{
		public LoopScrollRect LoopScrollRect;

		public ScrollOrientation Direction;

		public bool HasScroll
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1497))
				{
					return WrappersManagerImpl.GetPatch(1497).__Gen_Wrap_21(this);
				}
				return LoopScrollRect != null;
			}
		}
	}
}
