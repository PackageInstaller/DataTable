namespace Spine
{
	public class DrawOrderFolderTimeline : Timeline
	{
		internal static readonly ulong propertyID = 135107988821114880uL;

		private readonly int[] slots;

		private readonly bool[] inFolder;

		private readonly int[][] drawOrders;

		public override int FrameCount => frames.Length;

		public int[] Slots => slots;

		public int[][] DrawOrders => drawOrders;

		public DrawOrderFolderTimeline(int frameCount, int[] slots, int slotCount)
			: base(frameCount, PropertyIdsFromSlots(slots))
		{
			this.slots = slots;
			drawOrders = new int[frameCount][];
			inFolder = new bool[slotCount];
			foreach (int num in slots)
			{
				inFolder[num] = true;
			}
			instant = true;
		}

		private static ulong[] PropertyIdsFromSlots(int[] slots)
		{
			int num = slots.Length;
			ulong[] array = new ulong[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = propertyID | (uint)slots[i];
			}
			return array;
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
					Setup(items, items2);
				}
				return;
			}
			int[] array = drawOrders[Timeline.Search(frames, time)];
			if (array == null)
			{
				Setup(items, items2);
				return;
			}
			bool[] array2 = inFolder;
			int[] array3 = slots;
			int num = 0;
			int num2 = 0;
			int num3 = array3.Length;
			while (true)
			{
				if (array2[items[num].data.index])
				{
					items[num] = items2[array3[array[num2]]];
					if (++num2 == num3)
					{
						break;
					}
				}
				num++;
			}
		}

		private void Setup(Slot[] pose, Slot[] setup)
		{
			bool[] array = inFolder;
			int[] array2 = slots;
			int num = 0;
			int num2 = 0;
			int num3 = array2.Length;
			while (true)
			{
				if (array[pose[num].data.index])
				{
					pose[num] = setup[array2[num2]];
					if (++num2 == num3)
					{
						break;
					}
				}
				num++;
			}
		}
	}
}
