namespace Spine
{
	public class AnimationState
	{
		public delegate void TrackEntryDelegate(TrackEntry trackEntry);

		public delegate void TrackEntryEventDelegate(TrackEntry trackEntry, Event e);

		internal static readonly Animation EmptyAnimation = CreateEmptyAnimation();

		internal const int Current = 0;

		internal const int Setup = 1;

		internal const int First = 2;

		internal const int Mode = 3;

		internal const int Hold = 4;

		internal const int AttachSetup = 1;

		internal const int AttachRetain = 2;

		protected AnimationStateData data;

		private readonly ExposedList<TrackEntry> tracks = new ExposedList<TrackEntry>();

		private readonly ExposedList<Event> events = new ExposedList<Event>();

		private readonly EventQueue queue;

		private readonly Dictionary<ulong, TrackEntry> propertyIds = new Dictionary<ulong, TrackEntry>();

		private bool animationsChanged;

		private float timeScale = 1f;

		private int unkeyedState;

		private readonly Pool<TrackEntry> trackEntryPool = new Pool<TrackEntry>();

		public float TimeScale
		{
			get
			{
				return timeScale;
			}
			set
			{
				timeScale = value;
			}
		}

		public AnimationStateData Data
		{
			get
			{
				return data;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("data", "data cannot be null.");
				}
				data = value;
			}
		}

		public ExposedList<TrackEntry> Tracks => tracks;

		public event TrackEntryDelegate Start;

		public event TrackEntryDelegate Interrupt;

		public event TrackEntryDelegate End;

		public event TrackEntryDelegate Dispose;

		public event TrackEntryDelegate Complete;

		public event TrackEntryEventDelegate Event;

		internal static Animation CreateEmptyAnimation()
		{
			Animation animation = new Animation("<empty>");
			animation.SetTimelines(new ExposedList<Timeline>(), new ExposedList<int>());
			return animation;
		}

		internal void OnStart(TrackEntry entry)
		{
			if (Start != null)
			{
				Start(entry);
			}
		}

		internal void OnInterrupt(TrackEntry entry)
		{
			if (Interrupt != null)
			{
				Interrupt(entry);
			}
		}

		internal void OnEnd(TrackEntry entry)
		{
			if (End != null)
			{
				End(entry);
			}
		}

		internal void OnDispose(TrackEntry entry)
		{
			if (Dispose != null)
			{
				Dispose(entry);
			}
		}

		internal void OnComplete(TrackEntry entry)
		{
			if (Complete != null)
			{
				Complete(entry);
			}
		}

		internal void OnEvent(TrackEntry entry, Event e)
		{
			if (Event != null)
			{
				Event(entry, e);
			}
		}

		public void AssignEventSubscribersFrom(AnimationState src)
		{
			Event = src.Event;
			Start = src.Start;
			Interrupt = src.Interrupt;
			End = src.End;
			Dispose = src.Dispose;
			Complete = src.Complete;
		}

		public void AddEventSubscribersFrom(AnimationState src)
		{
			Event += src.Event;
			Start += src.Start;
			Interrupt += src.Interrupt;
			End += src.End;
			Dispose += src.Dispose;
			Complete += src.Complete;
		}

		public AnimationState(AnimationStateData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data", "data cannot be null.");
			}
			this.data = data;
			queue = new EventQueue(this, () =>
			{
				animationsChanged = true;
			}, trackEntryPool);
		}

		public void Update(float delta)
		{
			delta *= timeScale;
			TrackEntry[] items = tracks.Items;
			int i = 0;
			for (int count = tracks.Count; i < count; i++)
			{
				TrackEntry trackEntry = items[i];
				if (trackEntry == null)
				{
					continue;
				}
				trackEntry.animationLast = trackEntry.nextAnimationLast;
				trackEntry.trackLast = trackEntry.nextTrackLast;
				float num = delta * trackEntry.timeScale;
				if (trackEntry.delay > 0f)
				{
					trackEntry.delay -= num;
					if (trackEntry.delay > 0f)
					{
						continue;
					}
					num = 0f - trackEntry.delay;
					trackEntry.delay = 0f;
				}
				TrackEntry trackEntry2 = trackEntry.next;
				if (trackEntry2 != null)
				{
					float num2 = trackEntry.trackLast - trackEntry2.delay;
					if (num2 >= 0f)
					{
						trackEntry2.delay = 0f;
						trackEntry2.trackTime += ((trackEntry.timeScale == 0f) ? 0f : ((num2 / trackEntry.timeScale + delta) * trackEntry2.timeScale));
						trackEntry.trackTime += num;
						SetTrack(i, trackEntry2, interrupt: true);
						while (trackEntry2.mixingFrom != null)
						{
							trackEntry2.mixTime += delta;
							trackEntry2 = trackEntry2.mixingFrom;
						}
						continue;
					}
				}
				else if (trackEntry.trackLast >= trackEntry.trackEnd && trackEntry.mixingFrom == null)
				{
					items[i] = null;
					queue.End(trackEntry);
					ClearNext(trackEntry);
					continue;
				}
				if (trackEntry.mixingFrom != null && UpdateMixingFrom(trackEntry, delta))
				{
					TrackEntry mixingFrom = trackEntry.mixingFrom;
					trackEntry.mixingFrom = null;
					if (mixingFrom != null)
					{
						mixingFrom.mixingTo = null;
					}
					while (mixingFrom != null)
					{
						queue.End(mixingFrom);
						mixingFrom = mixingFrom.mixingFrom;
					}
				}
				trackEntry.trackTime += num;
			}
			queue.Drain();
		}

		private bool UpdateMixingFrom(TrackEntry to, float delta)
		{
			TrackEntry mixingFrom = to.mixingFrom;
			if (mixingFrom == null)
			{
				return true;
			}
			bool result = UpdateMixingFrom(mixingFrom, delta);
			mixingFrom.animationLast = mixingFrom.nextAnimationLast;
			mixingFrom.trackLast = mixingFrom.nextTrackLast;
			if (to.nextTrackLast != -1f && to.mixTime >= to.mixDuration)
			{
				if (mixingFrom.totalAlpha == 0f || to.mixDuration == 0f)
				{
					to.mixingFrom = mixingFrom.mixingFrom;
					if (mixingFrom.mixingFrom != null)
					{
						mixingFrom.mixingFrom.mixingTo = to;
					}
					if (mixingFrom.totalAlpha == 0f)
					{
						TrackEntry trackEntry = to;
						while (trackEntry.mixingTo != null)
						{
							trackEntry.keepHold = true;
							trackEntry = trackEntry.mixingTo;
						}
					}
					queue.End(mixingFrom);
				}
				return result;
			}
			mixingFrom.trackTime += delta * mixingFrom.timeScale;
			to.mixTime += delta;
			return false;
		}

		public bool Apply(Skeleton skeleton)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			if (animationsChanged)
			{
				AnimationsChanged();
			}
			ExposedList<Event> exposedList = events;
			bool result = false;
			TrackEntry[] items = tracks.Items;
			int i = 0;
			for (int count = tracks.Count; i < count; i++)
			{
				TrackEntry trackEntry = items[i];
				if (trackEntry == null || trackEntry.delay > 0f)
				{
					continue;
				}
				result = true;
				float num = trackEntry.alpha;
				if (trackEntry.mixingFrom != null)
				{
					num *= ApplyMixingFrom(trackEntry, skeleton);
				}
				else if (trackEntry.trackTime >= trackEntry.trackEnd && trackEntry.next == null)
				{
					num = 0f;
				}
				float animationLast = trackEntry.animationLast;
				float animationTime = trackEntry.AnimationTime;
				float num2 = animationTime;
				ExposedList<Event> exposedList2 = exposedList;
				if (trackEntry.reverse)
				{
					num2 = trackEntry.animation.duration - num2;
					exposedList2 = null;
				}
				int count2 = trackEntry.animation.timelines.Count;
				Timeline[] items2 = trackEntry.animation.timelines.Items;
				if (i == 0 && num == 1f)
				{
					for (int j = 0; j < count2; j++)
					{
						Timeline timeline = items2[j];
						if (timeline is AttachmentTimeline)
						{
							ApplyAttachmentTimeline((AttachmentTimeline)timeline, skeleton, num2, MixFrom.Setup, retain: true);
						}
						else
						{
							timeline.Apply(skeleton, animationLast, num2, exposedList2, num, MixFrom.Setup, add: false, mixOut: false, appliedPose: false);
						}
					}
				}
				else
				{
					int[] items3 = trackEntry.timelineMode.Items;
					bool retain = num >= trackEntry.alphaAttachmentThreshold;
					bool additive = trackEntry.additive;
					bool flag = additive || trackEntry.shortestRotation;
					bool flag2 = !flag && trackEntry.timelinesRotation.Count != count2 << 1;
					if (flag2)
					{
						trackEntry.timelinesRotation.EnsureSize(count2 << 1);
					}
					float[] items4 = trackEntry.timelinesRotation.Items;
					for (int k = 0; k < count2; k++)
					{
						Timeline timeline2 = items2[k];
						MixFrom mixFrom = (MixFrom)(items3[k] & 3);
						RotateTimeline rotateTimeline = timeline2 as RotateTimeline;
						if (!flag && rotateTimeline != null)
						{
							ApplyRotateTimeline(rotateTimeline, skeleton, num2, num, mixFrom, items4, k << 1, flag2);
						}
						else if (timeline2 is AttachmentTimeline)
						{
							ApplyAttachmentTimeline((AttachmentTimeline)timeline2, skeleton, num2, mixFrom, retain);
						}
						else
						{
							timeline2.Apply(skeleton, animationLast, num2, exposedList2, num, mixFrom, additive, mixOut: false, appliedPose: false);
						}
					}
				}
				if (trackEntry.reverse)
				{
					EventsReverse(trackEntry, animationLast, animationTime);
				}
				QueueEvents(trackEntry, animationTime);
				exposedList.Clear(clearArray: false);
				trackEntry.nextAnimationLast = animationTime;
				trackEntry.nextTrackLast = trackEntry.trackTime;
			}
			int num3 = unkeyedState + 1;
			Slot[] items5 = skeleton.slots.Items;
			int l = 0;
			for (int count3 = skeleton.slots.Count; l < count3; l++)
			{
				Slot slot = items5[l];
				if (slot.attachmentState == num3)
				{
					string attachmentName = slot.data.attachmentName;
					slot.pose.Attachment = ((attachmentName == null) ? null : skeleton.GetAttachment(slot.data.index, attachmentName));
				}
			}
			unkeyedState += 2;
			queue.Drain();
			return result;
		}

		public bool ApplyEventTimelinesOnly(Skeleton skeleton, bool issueEvents = true)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			ExposedList<Event> exposedList = events;
			bool result = false;
			TrackEntry[] items = tracks.Items;
			int i = 0;
			for (int count = tracks.Count; i < count; i++)
			{
				TrackEntry trackEntry = items[i];
				if (trackEntry == null || trackEntry.delay > 0f)
				{
					continue;
				}
				result = true;
				if (trackEntry.mixingFrom != null)
				{
					ApplyMixingFromEventTimelinesOnly(trackEntry, skeleton, issueEvents);
				}
				float animationLast = trackEntry.animationLast;
				float animationTime = trackEntry.AnimationTime;
				float num = animationTime;
				ExposedList<Event> exposedList2 = exposedList;
				if (trackEntry.reverse)
				{
					num = trackEntry.animation.duration - num;
					exposedList2 = null;
				}
				if (issueEvents)
				{
					int count2 = trackEntry.animation.timelines.Count;
					Timeline[] items2 = trackEntry.animation.timelines.Items;
					for (int j = 0; j < count2; j++)
					{
						Timeline timeline = items2[j];
						if (timeline is EventTimeline)
						{
							timeline.Apply(skeleton, animationLast, num, exposedList2, 1f, MixFrom.Current, add: false, mixOut: false, appliedPose: false);
						}
					}
					if (trackEntry.reverse)
					{
						EventsReverse(trackEntry, animationLast, animationTime);
					}
					QueueEvents(trackEntry, animationTime);
					exposedList.Clear(clearArray: false);
				}
				trackEntry.nextAnimationLast = animationTime;
				trackEntry.nextTrackLast = trackEntry.trackTime;
			}
			if (issueEvents)
			{
				queue.Drain();
			}
			return result;
		}

		private float ApplyMixingFrom(TrackEntry to, Skeleton skeleton)
		{
			TrackEntry mixingFrom = to.mixingFrom;
			float num = ((mixingFrom.mixingFrom != null) ? ApplyMixingFrom(mixingFrom, skeleton) : 1f);
			float num2 = to.Mix();
			float num3 = mixingFrom.alpha * num;
			float num4 = 1f - num2 * to.alpha;
			float num5 = num3 * (1f - num2);
			float num6 = ((num4 > 0f) ? (num5 / num4) : num3);
			int count = mixingFrom.animation.timelines.Count;
			Timeline[] items = mixingFrom.animation.timelines.Items;
			int[] items2 = mixingFrom.timelineMode.Items;
			TrackEntry[] items3 = mixingFrom.timelineHoldMix.Items;
			bool flag = num2 < mixingFrom.mixAttachmentThreshold;
			bool flag2 = num2 < mixingFrom.mixDrawOrderThreshold;
			bool additive = mixingFrom.additive;
			bool flag3 = additive || mixingFrom.shortestRotation;
			bool flag4 = !flag3 && mixingFrom.timelinesRotation.Count != count << 1;
			if (flag4)
			{
				mixingFrom.timelinesRotation.EnsureSize(count << 1);
			}
			float[] items4 = mixingFrom.timelinesRotation.Items;
			float animationLast = mixingFrom.animationLast;
			float animationTime = mixingFrom.AnimationTime;
			float num7 = animationTime;
			ExposedList<Event> exposedList = null;
			if (mixingFrom.reverse)
			{
				num7 = mixingFrom.animation.duration - num7;
			}
			else if (num2 < mixingFrom.eventThreshold)
			{
				exposedList = events;
			}
			mixingFrom.totalAlpha = 0f;
			for (int i = 0; i < count; i++)
			{
				Timeline timeline = items[i];
				int num8 = items2[i];
				MixFrom mixFrom = (MixFrom)(num8 & 3);
				float num9;
				if ((num8 & 4) != 0)
				{
					TrackEntry trackEntry = items3[i];
					num9 = ((trackEntry == null) ? num6 : (num6 * (1f - trackEntry.Mix())));
				}
				else
				{
					if (!flag2 && timeline is DrawOrderTimeline && mixFrom == MixFrom.Current)
					{
						continue;
					}
					num9 = num5;
				}
				mixingFrom.totalAlpha += num9;
				RotateTimeline rotateTimeline = timeline as RotateTimeline;
				if (!flag3 && rotateTimeline != null)
				{
					ApplyRotateTimeline(rotateTimeline, skeleton, num7, num9, mixFrom, items4, i << 1, flag4);
					continue;
				}
				if (timeline is AttachmentTimeline)
				{
					ApplyAttachmentTimeline((AttachmentTimeline)timeline, skeleton, num7, mixFrom, flag && num9 >= mixingFrom.alphaAttachmentThreshold);
					continue;
				}
				bool mixOut = !flag2 || !(timeline is DrawOrderTimeline) || mixFrom == MixFrom.Current;
				timeline.Apply(skeleton, animationLast, num7, exposedList, num9, mixFrom, additive, mixOut, appliedPose: false);
			}
			if (mixingFrom.reverse && num2 < mixingFrom.eventThreshold)
			{
				EventsReverse(mixingFrom, animationLast, animationTime);
			}
			if (to.mixDuration > 0f)
			{
				QueueEvents(mixingFrom, animationTime);
			}
			events.Clear(clearArray: false);
			mixingFrom.nextAnimationLast = animationTime;
			mixingFrom.nextTrackLast = mixingFrom.trackTime;
			return num2;
		}

		private float ApplyMixingFromEventTimelinesOnly(TrackEntry to, Skeleton skeleton, bool issueEvents)
		{
			TrackEntry mixingFrom = to.mixingFrom;
			if (mixingFrom.mixingFrom != null)
			{
				ApplyMixingFromEventTimelinesOnly(mixingFrom, skeleton, issueEvents);
			}
			float num = to.Mix();
			float animationLast = mixingFrom.animationLast;
			float animationTime = mixingFrom.AnimationTime;
			float num2 = animationTime;
			ExposedList<Event> exposedList = events;
			if (mixingFrom.reverse)
			{
				num2 = mixingFrom.animation.duration - num2;
				exposedList = null;
			}
			if (issueEvents)
			{
				if (num < mixingFrom.eventThreshold)
				{
					int count = mixingFrom.animation.timelines.Count;
					Timeline[] items = mixingFrom.animation.timelines.Items;
					for (int i = 0; i < count; i++)
					{
						Timeline timeline = items[i];
						if (timeline is EventTimeline)
						{
							timeline.Apply(skeleton, animationLast, num2, exposedList, 0f, MixFrom.Current, add: false, mixOut: true, appliedPose: false);
						}
					}
					if (mixingFrom.reverse)
					{
						EventsReverse(mixingFrom, animationLast, animationTime);
					}
				}
				if (to.mixDuration > 0f)
				{
					QueueEvents(mixingFrom, animationTime);
				}
				events.Clear(clearArray: false);
			}
			mixingFrom.nextAnimationLast = animationTime;
			mixingFrom.nextTrackLast = mixingFrom.trackTime;
			return num;
		}

		private void ApplyAttachmentTimeline(AttachmentTimeline timeline, Skeleton skeleton, float time, MixFrom from, bool retain)
		{
			Slot slot = skeleton.slots.Items[timeline.SlotIndex];
			if (!slot.bone.active || (!retain && slot.attachmentState == unkeyedState + 2))
			{
				return;
			}
			bool flag = time < timeline.frames[0];
			string text = null;
			if (!flag)
			{
				text = timeline.AttachmentNames[Timeline.Search(timeline.frames, time)];
				flag = !retain && text == null;
			}
			if (flag)
			{
				if (from == MixFrom.Current)
				{
					return;
				}
				text = slot.data.attachmentName;
			}
			slot.pose.Attachment = ((text == null) ? null : skeleton.GetAttachment(slot.data.index, text));
			if (retain)
			{
				slot.attachmentState = unkeyedState + 2;
			}
			else if (!flag)
			{
				slot.attachmentState = unkeyedState + 1;
			}
		}

		private static void ApplyRotateTimeline(RotateTimeline timeline, Skeleton skeleton, float time, float alpha, MixFrom from, float[] timelinesRotation, int i, bool firstFrame)
		{
			if (firstFrame)
			{
				timelinesRotation[i] = 0f;
			}
			if (alpha == 1f)
			{
				timeline.Apply(skeleton, 0f, time, null, 1f, from, add: false, mixOut: false, appliedPose: false);
				return;
			}
			Bone bone = skeleton.bones.Items[timeline.BoneIndex];
			if (!bone.active)
			{
				return;
			}
			BonePose pose = bone.pose;
			BonePose setupPose = bone.data.setupPose;
			float[] frames = timeline.frames;
			float num;
			float num2;
			if (time < frames[0])
			{
				switch (from)
				{
				case MixFrom.Setup:
					pose.rotation = setupPose.rotation;
					return;
				case MixFrom.Current:
					return;
				}
				num = pose.rotation;
				num2 = setupPose.rotation;
			}
			else
			{
				num = ((from == MixFrom.Setup) ? setupPose.rotation : pose.rotation);
				num2 = setupPose.rotation + timeline.GetCurveValue(time);
			}
			float num3 = num2 - num;
			num3 -= (float)Math.Ceiling(num3 / 360f - 0.5f) * 360f;
			float num4;
			if (num3 == 0f)
			{
				num4 = timelinesRotation[i];
			}
			else
			{
				float num5;
				float value;
				if (firstFrame)
				{
					num5 = 0f;
					value = num3;
				}
				else
				{
					num5 = timelinesRotation[i];
					value = timelinesRotation[i + 1];
				}
				float num6 = num5 - num5 % 360f;
				num4 = num3 + num6;
				bool flag = num3 >= 0f;
				bool flag2 = num5 >= 0f;
				if (Math.Abs(value) <= 90f && Math.Sign(value) != Math.Sign(num3))
				{
					if (Math.Abs(num5 - num6) > 180f)
					{
						num4 += (float)(360 * Math.Sign(num5));
						flag2 = flag;
					}
					else if (num6 != 0f)
					{
						num4 -= (float)(360 * Math.Sign(num5));
					}
					else
					{
						flag2 = flag;
					}
				}
				if (flag2 != flag)
				{
					num4 += (float)(360 * Math.Sign(num5));
				}
				timelinesRotation[i] = num4;
			}
			timelinesRotation[i + 1] = num3;
			pose.rotation = num + num4 * alpha;
		}

		private void QueueEvents(TrackEntry entry, float animationTime)
		{
			float animationStart = entry.animationStart;
			float animationEnd = entry.animationEnd;
			float num = animationEnd - animationStart;
			bool reverse = entry.reverse;
			float num2 = entry.trackLast % num;
			if (reverse)
			{
				num2 = num - num2;
			}
			Event[] items = events.Items;
			int i = 0;
			int count;
			for (count = events.Count; i < count; i++)
			{
				Event obj = items[i];
				if ((obj.time < num2) ^ reverse)
				{
					break;
				}
				if (obj.time >= animationStart && obj.time <= animationEnd)
				{
					queue.Event(entry, obj);
				}
			}
			bool flag = false;
			if (entry.loop)
			{
				if (num == 0f)
				{
					flag = true;
				}
				else
				{
					int num3 = (int)(entry.trackTime / num);
					flag = num3 > 0 && num3 > (int)(entry.trackLast / num);
				}
			}
			else
			{
				flag = animationTime >= animationEnd && entry.animationLast < animationEnd;
			}
			if (flag)
			{
				queue.Complete(entry);
			}
			for (; i < count; i++)
			{
				Event obj2 = items[i];
				if (obj2.time >= animationStart && obj2.time <= animationEnd)
				{
					queue.Event(entry, obj2);
				}
			}
		}

		private void EventsReverse(TrackEntry entry, float animationLast, float animationTime)
		{
			float duration = entry.animation.duration;
			float num = duration - animationLast;
			float num2 = duration - animationTime;
			Timeline[] items = entry.animation.timelines.Items;
			int i = 0;
			for (int count = entry.animation.timelines.Count; i < count; i++)
			{
				if (!(items[i] is EventTimeline { Events: var array, frames: var frames }))
				{
					continue;
				}
				int num3 = frames.Length;
				if (num >= num2)
				{
					for (int j = 0; j < num3; j++)
					{
						if (!(frames[j] < num2))
						{
							if (frames[j] >= num)
							{
								break;
							}
							events.Add(array[j]);
						}
					}
				}
				else
				{
					int k;
					for (k = 0; k < num3 && !(frames[k] >= num); k++)
					{
						events.Add(array[k]);
					}
					for (k = 0; k < num3 && !(frames[k] >= num2); k++)
					{
					}
					for (; k < num3; k++)
					{
						events.Add(array[k]);
					}
				}
			}
		}

		public void ClearTracks()
		{
			bool drainDisabled = queue.drainDisabled;
			queue.drainDisabled = true;
			int i = 0;
			for (int count = tracks.Count; i < count; i++)
			{
				ClearTrack(i);
			}
			tracks.Clear();
			queue.drainDisabled = drainDisabled;
			queue.Drain();
		}

		public void ClearTrack(int trackIndex)
		{
			if (trackIndex < 0)
			{
				throw new ArgumentException("trackIndex must be >= 0.", "trackIndex");
			}
			if (trackIndex >= tracks.Count)
			{
				return;
			}
			TrackEntry trackEntry = tracks.Items[trackIndex];
			if (trackEntry == null)
			{
				return;
			}
			queue.End(trackEntry);
			ClearNext(trackEntry);
			TrackEntry trackEntry2 = trackEntry;
			while (true)
			{
				TrackEntry mixingFrom = trackEntry2.mixingFrom;
				if (mixingFrom == null)
				{
					break;
				}
				queue.End(mixingFrom);
				trackEntry2.mixingFrom = null;
				trackEntry2.mixingTo = null;
				trackEntry2 = mixingFrom;
			}
			tracks.Items[trackEntry.trackIndex] = null;
			queue.Drain();
		}

		private void SetTrack(int index, TrackEntry current, bool interrupt)
		{
			TrackEntry trackEntry = ExpandToIndex(index);
			tracks.Items[index] = current;
			current.previous = null;
			if (trackEntry != null)
			{
				trackEntry.next = null;
				if (interrupt)
				{
					queue.Interrupt(trackEntry);
				}
				current.mixingFrom = trackEntry;
				trackEntry.mixingTo = current;
				current.mixTime = 0f;
				trackEntry.timelinesRotation.Clear();
			}
			queue.Start(current);
		}

		public TrackEntry SetAnimation(int trackIndex, string animationName, bool loop)
		{
			Animation animation = data.skeletonData.FindAnimation(animationName);
			if (animation == null)
			{
				throw new ArgumentException("Animation not found: " + animationName, "animationName");
			}
			return SetAnimation(trackIndex, animation, loop);
		}

		public TrackEntry SetAnimation(int trackIndex, Animation animation, bool loop)
		{
			if (trackIndex < 0)
			{
				throw new ArgumentException("trackIndex must be >= 0.", "trackIndex");
			}
			if (animation == null)
			{
				throw new ArgumentNullException("animation", "animation cannot be null.");
			}
			bool interrupt = true;
			TrackEntry trackEntry = ExpandToIndex(trackIndex);
			if (trackEntry != null)
			{
				if (trackEntry.nextTrackLast == -1f && trackEntry.animation == animation)
				{
					tracks.Items[trackIndex] = trackEntry.mixingFrom;
					queue.Interrupt(trackEntry);
					queue.End(trackEntry);
					ClearNext(trackEntry);
					trackEntry = trackEntry.mixingFrom;
					interrupt = false;
				}
				else
				{
					ClearNext(trackEntry);
				}
			}
			TrackEntry trackEntry2 = NewTrackEntry(trackIndex, animation, loop, trackEntry);
			SetTrack(trackIndex, trackEntry2, interrupt);
			queue.Drain();
			return trackEntry2;
		}

		public TrackEntry AddAnimation(int trackIndex, string animationName, bool loop, float delay)
		{
			Animation animation = data.skeletonData.FindAnimation(animationName);
			if (animation == null)
			{
				throw new ArgumentException("Animation not found: " + animationName, "animationName");
			}
			return AddAnimation(trackIndex, animation, loop, delay);
		}

		public TrackEntry AddAnimation(int trackIndex, Animation animation, bool loop, float delay)
		{
			if (trackIndex < 0)
			{
				throw new ArgumentException("trackIndex must be >= 0.", "trackIndex");
			}
			if (animation == null)
			{
				throw new ArgumentNullException("animation", "animation cannot be null.");
			}
			TrackEntry trackEntry = ExpandToIndex(trackIndex);
			if (trackEntry != null)
			{
				while (trackEntry.next != null)
				{
					trackEntry = trackEntry.next;
				}
			}
			TrackEntry trackEntry2 = NewTrackEntry(trackIndex, animation, loop, trackEntry);
			if (trackEntry == null)
			{
				SetTrack(trackIndex, trackEntry2, interrupt: true);
				queue.Drain();
				if (delay < 0f)
				{
					delay = 0f;
				}
			}
			else
			{
				trackEntry.next = trackEntry2;
				trackEntry2.previous = trackEntry;
				if (delay <= 0f)
				{
					delay = Math.Max(delay + trackEntry.TrackComplete - trackEntry2.mixDuration, 0f);
				}
			}
			trackEntry2.delay = delay;
			return trackEntry2;
		}

		public TrackEntry SetEmptyAnimation(int trackIndex, float mixDuration)
		{
			TrackEntry trackEntry = SetAnimation(trackIndex, EmptyAnimation, loop: false);
			trackEntry.mixDuration = mixDuration;
			trackEntry.trackEnd = mixDuration;
			return trackEntry;
		}

		public TrackEntry AddEmptyAnimation(int trackIndex, float mixDuration, float delay)
		{
			TrackEntry trackEntry = AddAnimation(trackIndex, EmptyAnimation, loop: false, delay);
			if (delay <= 0f)
			{
				trackEntry.delay = Math.Max(trackEntry.delay + trackEntry.mixDuration - mixDuration, 0f);
			}
			trackEntry.mixDuration = mixDuration;
			trackEntry.trackEnd = mixDuration;
			return trackEntry;
		}

		public void SetEmptyAnimations(float mixDuration)
		{
			bool drainDisabled = queue.drainDisabled;
			queue.drainDisabled = true;
			TrackEntry[] items = tracks.Items;
			int i = 0;
			for (int count = tracks.Count; i < count; i++)
			{
				TrackEntry trackEntry = items[i];
				if (trackEntry != null)
				{
					SetEmptyAnimation(trackEntry.trackIndex, mixDuration);
				}
			}
			queue.drainDisabled = drainDisabled;
			queue.Drain();
		}

		private TrackEntry ExpandToIndex(int index)
		{
			if (index < tracks.Count)
			{
				return tracks.Items[index];
			}
			tracks.EnsureSize(index + 1);
			return null;
		}

		private TrackEntry NewTrackEntry(int trackIndex, Animation animation, bool loop, TrackEntry last)
		{
			TrackEntry trackEntry = trackEntryPool.Obtain();
			trackEntry.trackIndex = trackIndex;
			trackEntry.animation = animation;
			trackEntry.loop = loop;
			trackEntry.additive = false;
			trackEntry.reverse = false;
			trackEntry.shortestRotation = false;
			trackEntry.eventThreshold = 0f;
			trackEntry.alphaAttachmentThreshold = 0f;
			trackEntry.mixAttachmentThreshold = 0f;
			trackEntry.mixDrawOrderThreshold = 0f;
			trackEntry.animationStart = 0f;
			trackEntry.animationEnd = animation.Duration;
			trackEntry.animationLast = -1f;
			trackEntry.nextAnimationLast = -1f;
			trackEntry.delay = 0f;
			trackEntry.trackTime = 0f;
			trackEntry.trackLast = -1f;
			trackEntry.nextTrackLast = -1f;
			trackEntry.trackEnd = float.MaxValue;
			trackEntry.timeScale = 1f;
			trackEntry.alpha = 1f;
			trackEntry.mixTime = 0f;
			trackEntry.mixDuration = ((last == null) ? 0f : data.GetMix(last.animation, animation));
			trackEntry.mixInterpolation = Interpolation.Linear;
			trackEntry.totalAlpha = 0f;
			trackEntry.keepHold = false;
			return trackEntry;
		}

		public void ClearNext(TrackEntry entry)
		{
			for (TrackEntry next = entry.next; next != null; next = next.next)
			{
				queue.Dispose(next);
			}
			entry.next = null;
		}

		private void AnimationsChanged()
		{
			animationsChanged = false;
			int count = tracks.Count;
			TrackEntry[] items = tracks.Items;
			for (int i = 0; i < count; i++)
			{
				TrackEntry trackEntry = items[i];
				if (trackEntry != null)
				{
					TrackEntry trackEntry2 = trackEntry;
					while (trackEntry2.mixingFrom != null)
					{
						trackEntry2 = trackEntry2.mixingFrom;
					}
					do
					{
						ComputeHold(trackEntry2, trackEntry);
						trackEntry2 = trackEntry2.mixingTo;
					}
					while (trackEntry2 != null);
				}
			}
			propertyIds.Clear();
		}

		private void ComputeHold(TrackEntry entry, TrackEntry track)
		{
			Timeline[] items = entry.animation.timelines.Items;
			int count = entry.animation.timelines.Count;
			int[] items2 = entry.timelineMode.EnsureSize(count).Items;
			entry.timelineHoldMix.Clear();
			TrackEntry[] items3 = entry.timelineHoldMix.Resize(count).Items;
			bool additive = entry.additive;
			bool keepHold = entry.keepHold;
			TrackEntry mixingTo = entry.mixingTo;
			for (int i = 0; i < count; i++)
			{
				Timeline timeline = items[i];
				ulong[] ids = timeline.propertyIds;
				int num = From(track, timeline, ids);
				if (additive && timeline.additive)
				{
					items2[i] = num;
					continue;
				}
				int num2;
				if (mixingTo == null || timeline.instant || (mixingTo.additive && timeline.additive) || !mixingTo.animation.HasTimeline(ids))
				{
					num2 = num;
				}
				else
				{
					num2 = num | 4;
					for (TrackEntry mixingTo2 = mixingTo.mixingTo; mixingTo2 != null; mixingTo2 = mixingTo2.mixingTo)
					{
						if ((mixingTo2.additive && timeline.additive) || !mixingTo2.animation.HasTimeline(ids))
						{
							if (mixingTo2.mixDuration > 0f)
							{
								items3[i] = mixingTo2;
							}
							break;
						}
					}
				}
				if (keepHold)
				{
					num2 = (num2 & -5) | (items2[i] & 4);
				}
				items2[i] = num2;
			}
		}

		private int From(TrackEntry track, Timeline timeline, ulong[] ids)
		{
			Dictionary<ulong, TrackEntry> dictionary = propertyIds;
			int result = 1;
			int i = 0;
			for (int num = ids.Length; i < num; i++)
			{
				TrackEntry trackEntry = PutMissing(dictionary, ids[i], track);
				if (trackEntry == null)
				{
					continue;
				}
				if (trackEntry != track)
				{
					while (++i < num)
					{
						PutMissing(dictionary, ids[i], track);
					}
					return 0;
				}
				result = 2;
			}
			if (timeline is DrawOrderFolderTimeline && dictionary.TryGetValue(DrawOrderTimeline.propertyID, out var value))
			{
				if (value == track)
				{
					return 2;
				}
				return 0;
			}
			return result;
		}

		private static TValue PutMissing<TKey, TValue>(Dictionary<TKey, TValue> map, TKey key, TValue value)
		{
			if (!map.TryGetValue(key, out var value2))
			{
				map.Add(key, value);
				return default;
			}
			return value2;
		}

		public TrackEntry GetTrack(int trackIndex)
		{
			if (trackIndex < 0)
			{
				throw new ArgumentException("trackIndex must be >= 0.", "trackIndex");
			}
			if (trackIndex >= tracks.Count)
			{
				return null;
			}
			return tracks.Items[trackIndex];
		}

		public void ClearListenerNotifications()
		{
			queue.Clear();
		}

		public void DelayListenerNotifications()
		{
			queue.drainDisabled = true;
		}

		public void IssueDelayedListenerNotifications()
		{
			queue.drainDisabled = false;
			queue.Drain();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			TrackEntry[] items = tracks.Items;
			int i = 0;
			for (int count = tracks.Count; i < count; i++)
			{
				TrackEntry trackEntry = items[i];
				if (trackEntry != null)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(trackEntry.ToString());
				}
			}
			if (stringBuilder.Length == 0)
			{
				return "<none>";
			}
			return stringBuilder.ToString();
		}
	}
}
