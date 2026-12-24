namespace Spine
{
	public abstract class Timeline
	{
		internal readonly ulong[] propertyIds;

		internal readonly float[] frames;

		internal bool additive;

		internal bool instant;

		public ulong[] PropertyIds => propertyIds;

		public float[] Frames => frames;

		public virtual int FrameEntries => 1;

		public virtual int FrameCount => frames.Length / FrameEntries;

		public float Duration => frames[frames.Length - FrameEntries];

		public bool Additive => additive;

		public bool Instant => instant;

		public Timeline(int frameCount, params ulong[] propertyIds)
		{
			if (propertyIds == null)
			{
				throw new ArgumentNullException("propertyIds", "propertyIds cannot be null.");
			}
			this.propertyIds = propertyIds;
			frames = new float[frameCount * FrameEntries];
		}

		public abstract void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose);

		internal static int Search(float[] frames, float time)
		{
			int num = frames.Length;
			for (int i = 1; i < num; i++)
			{
				if (frames[i] > time)
				{
					return i - 1;
				}
			}
			return num - 1;
		}

		internal static int Search(float[] frames, float time, int step)
		{
			int num = frames.Length;
			for (int i = step; i < num; i += step)
			{
				if (frames[i] > time)
				{
					return i - step;
				}
			}
			return num - step;
		}
	}
}
