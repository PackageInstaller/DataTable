namespace Animancer
{
	public class CloneContext : Dictionary<object, object>
	{
		public class Pool : ObjectPool<CloneContext>
		{
			public static Pool Instance = new Pool();

			protected override CloneContext New()
			{
				return new CloneContext();
			}

			public override CloneContext Acquire()
			{
				return base.Acquire();
			}

			public override void Release(CloneContext context)
			{
				context.Clear();
				base.Release(context);
			}
		}

		public bool WillCloneUpdatables { get; set; }

		public T GetOrCreateClone<T>(ICloneable<T> original)
		{
			if (original == null)
			{
				return default;
			}
			if (TryGetValue(original, out var value))
			{
				return (T)value;
			}
			return Clone(original);
		}

		public T GetOrCreateCloneOrOriginal<T>(T original)
		{
			TryGetOrCreateCloneOrOriginal(original, out original);
			return original;
		}

		public bool TryGetOrCreateCloneOrOriginal<T>(T original, out T clone)
		{
			if (original == null)
			{
				clone = default;
				return true;
			}
			if (TryGetValue(original, out var value))
			{
				clone = (T)value;
				return true;
			}
			if (original is ICloneable<T> original2)
			{
				clone = Clone(original2);
				return true;
			}
			clone = original;
			return false;
		}

		public T Clone<T>(ICloneable<T> original)
		{
			T val = original.Clone(this);
			if (val != null)
			{
				Add(original, val);
			}
			return val;
		}

		public T GetClone<T>(T original)
		{
			return (T)base[original];
		}

		public T GetCloneOrOriginal<T>(T original)
		{
			if (original == null || !TryGetValue(original, out var value))
			{
				return original;
			}
			return (T)value;
		}

		public bool TryGetClone<T>(ref T item)
		{
			if (item == null)
			{
				return false;
			}
			if (!TryGetValue(item, out var value) || !(value is T val))
			{
				item = default;
				return false;
			}
			item = val;
			return true;
		}

		public bool TryGetClone<T>(T original, out T clone)
		{
			clone = original;
			return TryGetClone(ref clone);
		}
	}
}
