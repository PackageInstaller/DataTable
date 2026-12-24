namespace System
{
	[Serializable]
	public sealed class WeakReference<T> : ISerializable where T : class
	{
		private GCHandle handle;

		private bool trackResurrection;

		public WeakReference(T target)
			: this(target, false)
		{
		}

		public WeakReference(T target, bool trackResurrection)
		{
			this.trackResurrection = trackResurrection;
			handle = GCHandle.Alloc(target, trackResurrection ? GCHandleType.WeakTrackResurrection : GCHandleType.Weak);
		}

		private WeakReference(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			trackResurrection = info.GetBoolean("TrackResurrection");
			object value = info.GetValue("TrackedObject", typeof(T));
			handle = GCHandle.Alloc(value, trackResurrection ? GCHandleType.WeakTrackResurrection : GCHandleType.Weak);
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("TrackResurrection", trackResurrection);
			if (handle.IsAllocated)
			{
				info.AddValue("TrackedObject", handle.Target);
			}
			else
			{
				info.AddValue("TrackedObject", null);
			}
		}

		public void SetTarget(T target)
		{
			handle.Target = target;
		}

		public bool TryGetTarget(out T target)
		{
			if (!handle.IsAllocated)
			{
				target = null;
				return false;
			}
			target = (T)handle.Target;
			return target != null;
		}

		~WeakReference()
		{
			handle.Free();
		}
	}
}
