namespace Spine
{
	public class Animation
	{
		internal string name;

		internal float duration;

		internal ExposedList<Timeline> timelines;

		internal HashSet<ulong> timelineIds;

		internal ExposedList<int> bones;

		public ExposedList<Timeline> Timelines => timelines;

		public float Duration
		{
			get
			{
				return duration;
			}
			set
			{
				duration = value;
			}
		}

		public ExposedList<int> Bones => bones;

		public string Name => name;

		public Animation(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name", "name cannot be null.");
			}
			this.name = name;
		}

		public void SetTimelines(ExposedList<Timeline> timelines, ExposedList<int> bones)
		{
			if (timelines == null)
			{
				throw new ArgumentNullException("timelines", "timelines cannot be null.");
			}
			if (bones == null)
			{
				throw new ArgumentNullException("bones", "bones cannot be null.");
			}
			this.timelines = timelines;
			this.bones = bones;
			int count = timelines.Count;
			Timeline[] items = timelines.Items;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				num += items[i].propertyIds.Length;
			}
			ulong[] array = new ulong[num];
			int num2 = 0;
			for (int j = 0; j < count; j++)
			{
				_ = items[j];
				ulong[] propertyIds = items[j].propertyIds;
				int k = 0;
				for (int num3 = propertyIds.Length; k < num3; k++)
				{
					array[num2++] = propertyIds[k];
				}
			}
			timelineIds = new HashSet<ulong>(array);
		}

		public bool HasTimeline(ulong[] propertyIds)
		{
			foreach (ulong item in propertyIds)
			{
				if (timelineIds.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		public void Apply(Skeleton skeleton, float lastTime, float time, bool loop, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			if (loop && duration != 0f)
			{
				time %= duration;
				if (lastTime > 0f)
				{
					lastTime %= duration;
				}
			}
			Timeline[] items = timelines.Items;
			int i = 0;
			for (int count = timelines.Count; i < count; i++)
			{
				items[i].Apply(skeleton, lastTime, time, events, alpha, from, add, mixOut, appliedPose);
			}
		}

		public override string ToString()
		{
			return name;
		}
	}
}
