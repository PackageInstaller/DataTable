namespace Spine
{
	public class DrawOrderTimeline : Timeline
	{
		internal static readonly ulong propertyID = 126100789566373888uL;

		internal new static readonly ulong[] propertyIds = new ulong[1] { propertyID };

		private readonly int[][] drawOrders;

		public override int FrameCount => frames.Length;

		public int[][] DrawOrders => drawOrders;

		public DrawOrderTimeline(int frameCount)
			: base(frameCount, propertyIds)
		{
			drawOrders = new int[frameCount][];
			instant = true;
		}

		public void SetFrame(int frame, float time, int[] drawOrder)
		{
			frames[frame] = time;
			drawOrders[frame] = drawOrder;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slot[] items = (appliedPose ? skeleton.drawOrder.appliedPose : skeleton.drawOrder.pose).Items;
			Slot[] items2 = skeleton.slots.Items;
			if (mixOut || time < frames[0])
			{
				if (from != MixFrom.Current)
				{
					Array.Copy(items2, 0, items, 0, skeleton.slots.Count);
				}
				return;
			}
			int[] array = drawOrders[Timeline.Search(frames, time)];
			if (array == null)
			{
				Array.Copy(items2, 0, items, 0, skeleton.slots.Count);
				return;
			}
			int i = 0;
			for (int num = array.Length; i < num; i++)
			{
				items[i] = items2[array[i]];
			}
		}
	}
}
