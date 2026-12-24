namespace Animancer
{
	public class AnimancerStateDictionary : IAnimationClipCollection, IEnumerable<AnimancerState>, IEnumerable
	{
		private readonly AnimancerGraph Graph;

		private readonly Dictionary<object, AnimancerState> States = new Dictionary<object, AnimancerState>();

		public int Count => States.Count;

		public AnimancerState Current => Graph.Layers[0].CurrentState;

		public AnimancerState this[AnimationClip clip] => States[Graph.GetKey(clip)];

		public AnimancerState this[IHasKey hasKey] => States[hasKey.Key];

		public AnimancerState this[object key] => States[key];

		internal AnimancerStateDictionary(AnimancerGraph graph)
		{
			Graph = graph;
		}

		public void AppendDescriptionOrOrphans(StringBuilder text, string separator = "\n")
		{
			string text2 = null;
			foreach (AnimancerState value in States.Values)
			{
				if (value.Parent == null)
				{
					if (text2 == null)
					{
						text.Append(separator).Append("Orphan States:");
						separator += "    ";
						text2 = separator + "    ";
					}
					text.Append(separator);
					value.AppendDescription(text, text2);
				}
			}
		}

		public ClipState Create(AnimationClip clip)
		{
			return Create(Graph.GetKey(clip), clip);
		}

		public ClipState Create(object key, AnimationClip clip)
		{
			ClipState clipState = new ClipState(clip);
			clipState.SetGraph(Graph);
			clipState._Key = key;
			Register(clipState);
			return clipState;
		}

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1)
		{
			GetOrCreate(clip0);
			GetOrCreate(clip1);
		}

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2)
		{
			GetOrCreate(clip0);
			GetOrCreate(clip1);
			GetOrCreate(clip2);
		}

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2, AnimationClip clip3)
		{
			GetOrCreate(clip0);
			GetOrCreate(clip1);
			GetOrCreate(clip2);
			GetOrCreate(clip3);
		}

		public void CreateIfNew(params AnimationClip[] clips)
		{
			if (clips == null)
			{
				return;
			}
			int num = clips.Length;
			for (int i = 0; i < num; i++)
			{
				AnimationClip animationClip = clips[i];
				if (animationClip != null)
				{
					GetOrCreate(animationClip);
				}
			}
		}

		public bool TryGet(AnimationClip clip, out AnimancerState state)
		{
			if (clip == null)
			{
				state = null;
				return false;
			}
			return TryGet(Graph.GetKey(clip), out state);
		}

		public bool TryGet(IHasKey hasKey, out AnimancerState state)
		{
			if (hasKey == null)
			{
				state = null;
				return false;
			}
			return TryGet(hasKey.Key, out state);
		}

		public bool TryGet(object key, out AnimancerState state)
		{
			if (key == null)
			{
				state = null;
				return false;
			}
			return States.TryGetValue(key, out state);
		}

		public AnimancerState GetOrCreate(AnimationClip clip, bool allowSetClip = false)
		{
			return GetOrCreate(Graph.GetKey(clip), clip, allowSetClip);
		}

		public AnimancerState GetOrCreate(ITransition transition)
		{
			object key = transition.Key;
			if (!TryGet(key, out var state))
			{
				state = transition.CreateState();
				state._Key = key;
				state.SetGraph(Graph);
			}
			return state;
		}

		public AnimancerState GetOrCreate(object key, AnimationClip clip, bool allowSetClip = false)
		{
			if (TryGet(key, out var state))
			{
				if ((object)state.Clip != clip)
				{
					if (!allowSetClip)
					{
						throw new ArgumentException(GetClipMismatchError(key, state.Clip, clip));
					}
					state.Clip = clip;
				}
				return state;
			}
			return Create(key, clip);
		}

		public static string GetClipMismatchError(object key, AnimationClip oldClip, AnimationClip newClip)
		{
			return "A state already exists using the specified 'key', but has a different AnimationClip:" + $"\n• Key: {key}" + $"\n• Old Clip: {oldClip}" + $"\n• New Clip: {newClip}";
		}

		internal void Register(AnimancerState state)
		{
			object key = state._Key;
			if (key != null)
			{
				States.Add(key, state);
			}
		}

		internal void Unregister(AnimancerState state)
		{
			object key = state._Key;
			if (key != null)
			{
				States.Remove(key);
			}
		}

		public Dictionary<object, AnimancerState>.ValueCollection.Enumerator GetEnumerator()
		{
			return States.Values.GetEnumerator();
		}

		IEnumerator<AnimancerState> IEnumerable<AnimancerState>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			foreach (AnimancerState value in States.Values)
			{
				clips.GatherFromSource(value);
			}
		}

		public bool Destroy(AnimationClip clip)
		{
			if (clip == null)
			{
				return false;
			}
			return Destroy(Graph.GetKey(clip));
		}

		public bool Destroy(IHasKey hasKey)
		{
			if (hasKey == null)
			{
				return false;
			}
			return Destroy(hasKey.Key);
		}

		public bool Destroy(object key)
		{
			if (!TryGet(key, out var state))
			{
				return false;
			}
			state.Destroy();
			return true;
		}

		public void DestroyAll(IList<AnimationClip> clips)
		{
			if (clips != null)
			{
				for (int num = clips.Count - 1; num >= 0; num--)
				{
					Destroy(clips[num]);
				}
			}
		}

		public void DestroyAll(IEnumerable<AnimationClip> clips)
		{
			if (clips == null)
			{
				return;
			}
			foreach (AnimationClip clip in clips)
			{
				Destroy(clip);
			}
		}

		public void DestroyAll(IAnimationClipSource source)
		{
			if (source != null)
			{
				List<AnimationClip> list = ListPool.Acquire<AnimationClip>();
				source.GetAnimationClips(list);
				DestroyAll(list);
				ListPool.Release(list);
			}
		}

		public void DestroyAll(IAnimationClipCollection source)
		{
			if (source != null)
			{
				HashSet<AnimationClip> hashSet = SetPool.Acquire<AnimationClip>();
				source.GatherAnimationClips(hashSet);
				DestroyAll(hashSet);
				SetPool.Release(hashSet);
			}
		}
	}
}
