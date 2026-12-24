namespace Spine
{
	public class EventTimeline : Timeline
	{
		private new static readonly ulong[] propertyIds = new ulong[1] { 13uL };

		private readonly Event[] events;

		public override int FrameCount => frames.Length;

		public Event[] Events => events;

		public EventTimeline(int frameCount)
			: base(frameCount, propertyIds)
		{
			events = new Event[frameCount];
			instant = true;
		}

		public void SetFrame(int frame, Event e)
		{
			frames[frame] = e.time;
			events[frame] = e;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			if (firedEvents == null)
			{
				return;
			}
			float[] array = frames;
			int num = array.Length;
			if (lastTime > time)
			{
				Apply(null, lastTime, 2.1474836E+09f, firedEvents, 0f, MixFrom.Current, add: false, mixOut: false, appliedPose: false);
				lastTime = -1f;
			}
			else if (lastTime >= array[num - 1])
			{
				return;
			}
			if (time < array[0])
			{
				return;
			}
			int i;
			if (lastTime < array[0])
			{
				i = 0;
			}
			else
			{
				i = Timeline.Search(array, lastTime) + 1;
				float num2 = array[i];
				while (i > 0 && array[i - 1] == num2)
				{
					i--;
				}
			}
			for (; i < num && time >= array[i]; i++)
			{
				firedEvents.Add(events[i]);
			}
		}
	}
}
