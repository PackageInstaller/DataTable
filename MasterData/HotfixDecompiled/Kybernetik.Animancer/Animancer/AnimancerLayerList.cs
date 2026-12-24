namespace Animancer
{
	public abstract class AnimancerLayerList : IEnumerable<AnimancerLayer>, IEnumerable, IAnimationClipCollection
	{
		public readonly AnimancerGraph Graph;

		private AnimancerLayer[] _Layers;

		private int _Count;

		public Playable Playable { get; protected set; }

		public int Count
		{
			get
			{
				return _Count;
			}
			set
			{
				int i = _Count;
				if (value == i)
				{
					return;
				}
				for (; value > i; i++)
				{
					Add();
				}
				while (value < i--)
				{
					AnimancerLayer animancerLayer = _Layers[i];
					if (animancerLayer._Playable.IsValid())
					{
						Graph._PlayableGraph.DestroySubgraph(animancerLayer._Playable);
					}
					animancerLayer.DestroyStates();
				}
				Array.Clear(_Layers, value, _Count - value);
				_Count = value;
				Playable.SetInputCount(value);
			}
		}

		public static int DefaultCapacity { get; set; } = 4;

		public int Capacity
		{
			get
			{
				return _Layers.Length;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("Capacity", $"must be greater than 0 ({value} <= 0)");
				}
				if (_Count > value)
				{
					Count = value;
				}
				Array.Resize(ref _Layers, value);
			}
		}

		public AnimancerLayer this[int index]
		{
			get
			{
				SetMinCount(index + 1);
				return _Layers[index];
			}
		}

		public Vector3 AverageVelocity
		{
			get
			{
				Vector3 result = default;
				for (int i = 0; i < _Count; i++)
				{
					AnimancerLayer animancerLayer = _Layers[i];
					result += animancerLayer.AverageVelocity * animancerLayer.Weight;
				}
				return result;
			}
		}

		protected AnimancerLayerList(AnimancerGraph graph)
		{
			Graph = graph;
			_Layers = new AnimancerLayer[DefaultCapacity];
		}

		public void SetMinCount(int min)
		{
			if (Count < min)
			{
				Count = min;
			}
		}

		public static void SetMinDefaultCapacity(int min)
		{
			if (DefaultCapacity < min)
			{
				DefaultCapacity = min;
			}
		}

		public AnimancerLayer Add()
		{
			int count = _Count;
			if (count >= _Layers.Length)
			{
				Capacity *= 2;
			}
			AnimancerLayer animancerLayer = new AnimancerLayer(Graph, count);
			_Count = count + 1;
			Playable.SetInputCount(_Count);
			Graph._PlayableGraph.Connect(Playable, animancerLayer._Playable, count, 0f);
			_Layers[count] = animancerLayer;
			return animancerLayer;
		}

		public AnimancerLayer GetLayer(int index)
		{
			return _Layers[index];
		}

		public FastEnumerator<AnimancerLayer> GetEnumerator()
		{
			return new FastEnumerator<AnimancerLayer>(_Layers, _Count);
		}

		IEnumerator<AnimancerLayer> IEnumerable<AnimancerLayer>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			clips.GatherFromSource(_Layers);
		}

		public virtual bool IsAdditive(int index)
		{
			return false;
		}

		public virtual void SetAdditive(int index, bool value)
		{
		}

		public virtual void SetMask(int index, AvatarMask mask)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public void SetDebugName(int index, string name)
		{
		}
	}
}
