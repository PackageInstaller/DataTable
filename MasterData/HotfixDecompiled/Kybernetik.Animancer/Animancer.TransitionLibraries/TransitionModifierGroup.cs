namespace Animancer.TransitionLibraries
{
	public class TransitionModifierGroup : ICloneable<TransitionModifierGroup>, ICopyable<TransitionModifierGroup>
	{
		public readonly int Index;

		private ITransition _Transition;

		public ITransition Transition
		{
			get
			{
				return _Transition;
			}
			set
			{
				_Transition = value;
			}
		}

		public Dictionary<object, float> FromKeyToFadeDuration { get; set; }

		public TransitionModifierGroup(int index, ITransition transition)
		{
			Index = index;
			Transition = transition;
		}

		public void SetFadeDuration(object from, float fadeDuration)
		{
			if (FromKeyToFadeDuration == null)
			{
				Dictionary<object, float> dictionary = (FromKeyToFadeDuration = new Dictionary<object, float>());
			}
			FromKeyToFadeDuration[from] = fadeDuration;
		}

		public void ResetFadeDuration(object from)
		{
			FromKeyToFadeDuration?.Remove(from);
		}

		public float GetFadeDuration(object from)
		{
			if (FromKeyToFadeDuration == null || !FromKeyToFadeDuration.TryGetValue(AnimancerUtilities.GetRootKey(from), out var value))
			{
				return Transition.FadeDuration;
			}
			return value;
		}

		public TransitionModifierGroup Clone(CloneContext context)
		{
			TransitionModifierGroup transitionModifierGroup = new TransitionModifierGroup(Index, null);
			transitionModifierGroup.CopyFrom(this);
			return transitionModifierGroup;
		}

		public void CopyFrom(TransitionModifierGroup copyFrom, CloneContext context)
		{
			Transition = copyFrom.Transition;
			if (copyFrom.FromKeyToFadeDuration == null)
			{
				FromKeyToFadeDuration?.Clear();
				return;
			}
			if (FromKeyToFadeDuration == null)
			{
				Dictionary<object, float> dictionary = (FromKeyToFadeDuration = new Dictionary<object, float>());
			}
			foreach (KeyValuePair<object, float> item in copyFrom.FromKeyToFadeDuration)
			{
				FromKeyToFadeDuration[item.Key] = item.Value;
			}
		}

		public override string ToString()
		{
			return string.Format("{0}([{1}] {2})", "TransitionModifierGroup", Index, AnimancerUtilities.ToStringOrNull(Transition));
		}
	}
}
