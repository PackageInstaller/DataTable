namespace Animancer
{
	public interface IUpdatable
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public readonly struct Indexer : IIndexer<IUpdatable>
		{
			[MethodImpl((MethodImplOptions)256)]
			public int GetIndex(IUpdatable item)
			{
				return item.UpdatableIndex;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void SetIndex(IUpdatable item, int index)
			{
				item.UpdatableIndex = index;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void ClearIndex(IUpdatable item)
			{
				item.UpdatableIndex = -1;
			}
		}

		public class List : IndexedList<IUpdatable, Indexer>
		{
			public new static int DefaultCapacity { get; set; } = 4;

			public List()
				: base(DefaultCapacity, default(Indexer))
			{
			}

			public void UpdateAll()
			{
				BeginEnumeraton();
				while (true)
				{
					try
					{
						while (TryEnumerateNext())
						{
							Current.Update();
						}
						break;
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception, AnimancerGraph.Current?.Component as UnityEngine.Object);
					}
				}
			}

			public void CloneFrom(List copyFrom, CloneContext context)
			{
				int count = copyFrom.Count;
				for (int i = 0; i < count; i++)
				{
					if (copyFrom[i] is ICloneable<object> original && context.GetOrCreateClone(original) is IUpdatable item)
					{
						Add(item);
					}
				}
			}
		}

		int UpdatableIndex { get; set; }

		void Update();
	}
}
