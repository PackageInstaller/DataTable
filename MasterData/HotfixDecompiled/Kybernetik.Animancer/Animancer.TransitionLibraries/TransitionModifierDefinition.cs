namespace Animancer.TransitionLibraries
{
	[Serializable]
	public struct TransitionModifierDefinition : IEquatable<TransitionModifierDefinition>
	{
		[SerializeField]
		private int _From;

		[SerializeField]
		private int _To;

		[SerializeField]
		private float _Fade;

		public readonly int FromIndex => _From;

		public readonly int ToIndex => _To;

		public readonly float FadeDuration => _Fade;

		public TransitionModifierDefinition(int fromIndex, int toIndex, float fadeDuration)
		{
			_From = fromIndex;
			_To = toIndex;
			_Fade = fadeDuration;
		}

		public readonly TransitionModifierDefinition WithFadeDuration(float fadeDuration)
		{
			return new TransitionModifierDefinition(_From, _To, fadeDuration);
		}

		public readonly TransitionModifierDefinition WithIndices(int fromIndex, int toIndex)
		{
			return new TransitionModifierDefinition(fromIndex, toIndex, _Fade);
		}

		public override readonly string ToString()
		{
			return string.Format("{0}({1}->{2}={3})", "TransitionModifierDefinition", _From, _To, _Fade);
		}

		public override readonly bool Equals(object obj)
		{
			if (obj is TransitionModifierDefinition other)
			{
				return Equals(other);
			}
			return false;
		}

		public readonly bool Equals(TransitionModifierDefinition other)
		{
			if (_From == other._From && _To == other._To)
			{
				return _Fade.IsEqualOrBothNaN(other._Fade);
			}
			return false;
		}

		public static bool operator ==(TransitionModifierDefinition a, TransitionModifierDefinition b)
		{
			return a.Equals(b);
		}

		public static bool operator !=(TransitionModifierDefinition a, TransitionModifierDefinition b)
		{
			return !(a == b);
		}

		public override readonly int GetHashCode()
		{
			return AnimancerUtilities.Hash(-871379578, _From.SafeGetHashCode(), _To.SafeGetHashCode(), _Fade.SafeGetHashCode());
		}
	}
}
