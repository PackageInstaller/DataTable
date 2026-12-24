namespace Animancer.TransitionLibraries
{
	public class TransitionLibrary : IAnimationClipSource, ICopyable<TransitionLibrary>
	{
		private readonly List<TransitionModifierGroup> TransitionModifiers = new List<TransitionModifierGroup>();

		private readonly Dictionary<object, TransitionModifierGroup> KeyedTransitionModifiers = new Dictionary<object, TransitionModifierGroup>();

		public int Count => TransitionModifiers.Count;

		public int AliasCount => KeyedTransitionModifiers.Count;

		public bool ContainsKey(object key)
		{
			return KeyedTransitionModifiers.ContainsKey(key);
		}

		public bool ContainsKey(IHasKey hasKey)
		{
			return ContainsKey(hasKey.Key);
		}

		public bool TryGetTransition(object key, out TransitionModifierGroup transition)
		{
			return KeyedTransitionModifiers.TryGetValue(key, out transition);
		}

		public bool TryGetTransition(IHasKey hasKey, out TransitionModifierGroup transition)
		{
			return TryGetTransition(hasKey.Key, out transition);
		}

		public bool TryGetTransition(int index, out TransitionModifierGroup transition)
		{
			if (TransitionModifiers.TryGet(index, out transition))
			{
				return transition != null;
			}
			return false;
		}

		public int IndexOf(object key)
		{
			if (!TryGetTransition(key, out var transition))
			{
				return -1;
			}
			return transition.Index;
		}

		public int IndexOf(IHasKey hasKey)
		{
			return IndexOf(hasKey.Key);
		}

		public float GetFadeDuration(object from, ITransition to)
		{
			if (from != null && TryGetTransition(to.Key, out var transition))
			{
				return transition.GetFadeDuration(from);
			}
			return to.FadeDuration;
		}

		public float GetFadeDuration(IHasKey from, ITransition to)
		{
			return GetFadeDuration(from?.Key, to);
		}

		public float GetFadeDuration(AnimancerLayer layer, ITransition transition)
		{
			return GetFadeDuration(layer.CurrentState?.Key, transition);
		}

		public float GetFadeDuration(AnimancerLayer layer, object key, float fadeDuration)
		{
			object obj = layer.CurrentState?.Key;
			if (obj != null && TryGetTransition(key, out var transition))
			{
				return transition.GetFadeDuration(obj);
			}
			return fadeDuration;
		}

		public void GetAnimationClips(List<AnimationClip> results)
		{
			for (int num = TransitionModifiers.Count - 1; num >= 0; num--)
			{
				results.GatherFromSource(TransitionModifiers[num].Transition);
			}
		}

		public void Initialize(TransitionLibraryDefinition definition)
		{
			Clear();
			if (definition == null)
			{
				return;
			}
			int num = definition.Transitions.Length;
			if (TransitionModifiers.Capacity < num)
			{
				int capacity = Math.Max(num, 16);
				TransitionModifiers.Capacity = capacity;
				KeyedTransitionModifiers.EnsureCapacity(capacity);
			}
			for (int i = 0; i < num; i++)
			{
				TransitionAssetBase transitionAssetBase = definition.Transitions[i];
				if (transitionAssetBase != null)
				{
					SetTransition(transitionAssetBase);
				}
			}
			for (int j = 0; j < definition.Modifiers.Length; j++)
			{
				SetFadeDuration(definition.Modifiers[j]);
			}
			if (definition.AliasAllTransitions)
			{
				for (int k = 0; k < num; k++)
				{
					TransitionAssetBase transitionAssetBase2 = definition.Transitions[k];
					TransitionModifierGroup value = TransitionModifiers[k];
					KeyedTransitionModifiers[StringReference.Get(transitionAssetBase2.name)] = value;
				}
			}
			for (int l = 0; l < definition.Aliases.Length; l++)
			{
				NamedIndex namedIndex = definition.Aliases[l];
				if (namedIndex.Name != null && TransitionModifiers.TryGet(namedIndex.Index, out var item))
				{
					KeyedTransitionModifiers[namedIndex.Name.Name] = item;
				}
			}
		}

		public TransitionModifierGroup AddTransition(object key, ITransition transition)
		{
			TransitionModifierGroup transitionModifierGroup = new TransitionModifierGroup(TransitionModifiers.Count, transition);
			KeyedTransitionModifiers.Add(key, transitionModifierGroup);
			TransitionModifiers.Add(transitionModifierGroup);
			return transitionModifierGroup;
		}

		public TransitionModifierGroup AddTransition(IHasKey hasKey, ITransition transition)
		{
			return AddTransition(hasKey.Key, transition);
		}

		public TransitionModifierGroup AddTransition(ITransition transition)
		{
			return AddTransition(transition, transition);
		}

		public TransitionModifierGroup SetTransition(object key, ITransition transition)
		{
			if (TryGetTransition(key, out var transition2))
			{
				transition2.Transition = transition;
				return transition2;
			}
			return AddTransition(key, transition);
		}

		public TransitionModifierGroup SetTransition(IHasKey hasKey, ITransition transition)
		{
			return SetTransition(hasKey.Key, transition);
		}

		public TransitionModifierGroup SetTransition(ITransition transition)
		{
			return SetTransition(transition, transition);
		}

		public void SetFadeDuration(object from, ITransition to, float fadeDuration)
		{
			SetTransition(to.Key, to).SetFadeDuration(from, fadeDuration);
		}

		public void SetFadeDuration(IHasKey from, ITransition to, float fadeDuration)
		{
			SetFadeDuration(from.Key, to, fadeDuration);
		}

		public bool SetFadeDuration(TransitionModifierDefinition modifier)
		{
			if (!TransitionModifiers.TryGet(modifier.FromIndex, out var item) || !TransitionModifiers.TryGet(modifier.ToIndex, out var item2))
			{
				return false;
			}
			item2.SetFadeDuration(item.Transition.Key, modifier.FadeDuration);
			return true;
		}

		public void AddAlias(object key, TransitionModifierGroup group)
		{
			KeyedTransitionModifiers.Add(key, group);
		}

		public TransitionModifierGroup AddAlias(object key, ITransition transition)
		{
			TransitionModifierGroup transitionModifierGroup = SetTransition(transition);
			AddAlias(key, transitionModifierGroup);
			return transitionModifierGroup;
		}

		public void AddLibrary(TransitionLibrary library, CloneContext context)
		{
			if (library == null)
			{
				return;
			}
			for (int i = 0; i < TransitionModifiers.Count; i++)
			{
				TransitionModifierGroup transitionModifierGroup = TransitionModifiers[i];
				context[transitionModifierGroup.Transition] = transitionModifierGroup;
			}
			foreach (KeyValuePair<object, TransitionModifierGroup> keyedTransitionModifier in library.KeyedTransitionModifiers)
			{
				ITransition transition = keyedTransitionModifier.Value.Transition;
				if (context.TryGetClone(transition, out var clone) && clone is TransitionModifierGroup value)
				{
					KeyedTransitionModifiers[keyedTransitionModifier.Key] = value;
					continue;
				}
				TransitionModifierGroup transitionModifierGroup2 = SetTransition(keyedTransitionModifier.Key, keyedTransitionModifier.Value.Transition);
				transitionModifierGroup2.CopyFrom(keyedTransitionModifier.Value);
				context[transition] = transitionModifierGroup2;
			}
		}

		public void AddLibrary(TransitionLibrary library)
		{
			CloneContext cloneContext = CloneContext.Pool.Instance.Acquire();
			AddLibrary(library, cloneContext);
			CloneContext.Pool.Instance.Release(cloneContext);
		}

		public void CopyFrom(TransitionLibrary copyFrom, CloneContext context)
		{
			Clear();
			if (copyFrom == null)
			{
				return;
			}
			int count = copyFrom.TransitionModifiers.Count;
			for (int i = 0; i < count; i++)
			{
				TransitionModifiers.Add(copyFrom.TransitionModifiers[i].Clone(context));
			}
			foreach (KeyValuePair<object, TransitionModifierGroup> keyedTransitionModifier in copyFrom.KeyedTransitionModifiers)
			{
				TransitionModifierGroup value = TransitionModifiers[keyedTransitionModifier.Value.Index];
				KeyedTransitionModifiers.Add(keyedTransitionModifier.Key, value);
			}
		}

		public bool RemoveTransition(object key)
		{
			return KeyedTransitionModifiers.Remove(key);
		}

		public bool RemoveTransition(IHasKey hasKey)
		{
			return RemoveTransition(hasKey.Key);
		}

		public bool RemoveFadeDuration(object from, object to)
		{
			if (TryGetTransition(to, out var transition) && transition.FromKeyToFadeDuration != null)
			{
				return transition.FromKeyToFadeDuration.Remove(from);
			}
			return false;
		}

		public bool RemoveFadeDuration(IHasKey from, IHasKey to)
		{
			return RemoveFadeDuration(from.Key, to.Key);
		}

		public void Clear()
		{
			TransitionModifiers.Clear();
			KeyedTransitionModifiers.Clear();
		}

		public AnimancerState Play(AnimancerLayer layer, ITransition transition)
		{
			return layer.Play(transition, GetFadeDuration(layer, transition), transition.FadeMode);
		}

		public AnimancerState Play(AnimancerLayer layer, TransitionModifierGroup transition)
		{
			object obj = layer.CurrentState?.Key;
			ITransition transition2 = transition.Transition;
			float fadeDuration = ((obj != null) ? transition.GetFadeDuration(obj) : transition2.FadeDuration);
			return layer.Play(transition2, fadeDuration, transition2.FadeMode);
		}

		public AnimancerState TryPlay(AnimancerLayer layer, object key)
		{
			if (!TryGetTransition(key, out var transition))
			{
				return null;
			}
			return Play(layer, transition);
		}

		[Conditional("UNITY_ASSERTIONS")]
		private void AssertStringReference(object key)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		[HideInCallstack]
		internal void AssertGroup(TransitionModifierGroup group)
		{
		}
	}
}
