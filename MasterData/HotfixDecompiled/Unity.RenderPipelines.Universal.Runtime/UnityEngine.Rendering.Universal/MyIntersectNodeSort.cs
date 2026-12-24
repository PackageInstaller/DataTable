namespace UnityEngine.Rendering.Universal
{
	internal class MyIntersectNodeSort : IComparer<IntersectNode>
	{
		public int Compare(IntersectNode node1, IntersectNode node2)
		{
			if (WrappersManagerImpl.IsPatched(300))
			{
				return WrappersManagerImpl.GetPatch(300).__Gen_Wrap_103(this, node1, node2);
			}
			long num = node2.Pt.Y - node1.Pt.Y;
			if (num > 0)
			{
				return 1;
			}
			if (num < 0)
			{
				return -1;
			}
			return 0;
		}
	}
}
