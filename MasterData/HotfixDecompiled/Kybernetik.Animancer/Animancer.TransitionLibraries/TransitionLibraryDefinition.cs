namespace Animancer.TransitionLibraries
{
	[Serializable]
	public class TransitionLibraryDefinition : IAnimationClipSource, ICopyable<TransitionLibraryDefinition>, IEquatable<TransitionLibraryDefinition>, IHasDescription
	{
		[SerializeField]
		private TransitionAssetBase[] _Transitions = Array.Empty<TransitionAssetBase>();

		[SerializeField]
		private TransitionModifierDefinition[] _Modifiers = Array.Empty<TransitionModifierDefinition>();

		[SerializeField]
		private NamedIndex[] _Aliases = Array.Empty<NamedIndex>();

		[Tooltip("Should all Transitions automatically be registered using their name as an Alias?")]
		[SerializeField]
		private bool _AliasAllTransitions;

		public const string AliasAllTransitionsTooltip = "Should all Transitions automatically be registered using their name as an Alias?";

		public TransitionAssetBase[] Transitions
		{
			get
			{
				return _Transitions;
			}
			set
			{
				_Transitions = value.NullIsEmpty();
			}
		}

		public TransitionModifierDefinition[] Modifiers
		{
			get
			{
				return _Modifiers;
			}
			set
			{
				_Modifiers = value.NullIsEmpty();
			}
		}

		public NamedIndex[] Aliases
		{
			get
			{
				return _Aliases;
			}
			set
			{
				_Aliases = value.NullIsEmpty();
			}
		}

		public ref bool AliasAllTransitions => ref _AliasAllTransitions;

		public bool TryGetTransition(int index, out TransitionAssetBase transition)
		{
			if (_Transitions.TryGet(index, out transition))
			{
				return transition != null;
			}
			return false;
		}

		public void AddTransition(TransitionAssetBase transition)
		{
			AnimancerUtilities.InsertAt(ref _Transitions, _Transitions.Length, transition);
		}

		public void RemoveTransition(int index)
		{
			if ((uint)index >= _Transitions.Length)
			{
				return;
			}
			AnimancerUtilities.RemoveAt(ref _Transitions, index);
			for (int num = _Modifiers.Length - 1; num >= 0; num--)
			{
				TransitionModifierDefinition transitionModifierDefinition = _Modifiers[num];
				if (transitionModifierDefinition.FromIndex == index || transitionModifierDefinition.ToIndex == index)
				{
					AnimancerUtilities.RemoveAt(ref _Modifiers, num);
				}
				else
				{
					int num2 = transitionModifierDefinition.FromIndex;
					if (num2 > index)
					{
						num2--;
					}
					int num3 = transitionModifierDefinition.ToIndex;
					if (num3 > index)
					{
						num3--;
					}
					_Modifiers[num] = transitionModifierDefinition.WithIndices(num2, num3);
				}
			}
			for (int num4 = _Aliases.Length - 1; num4 >= 0; num4--)
			{
				NamedIndex namedIndex = _Aliases[num4];
				if (namedIndex.Index == index)
				{
					AnimancerUtilities.RemoveAt(ref _Aliases, num4);
				}
				else if (namedIndex.Index > index)
				{
					_Aliases[num4] = namedIndex.With(namedIndex.Index - 1);
				}
			}
		}

		public bool TryGetModifier(int fromIndex, int toIndex, out TransitionModifierDefinition modifier)
		{
			int num = IndexOfModifier(fromIndex, toIndex);
			if (num >= 0)
			{
				modifier = _Modifiers[num];
				return true;
			}
			float fadeDuration = (TryGetTransition(toIndex, out var transition) ? transition.TryGetFadeDuration() : float.NaN);
			modifier = new TransitionModifierDefinition(fromIndex, toIndex, fadeDuration);
			return false;
		}

		public int IndexOfModifier(int fromIndex, int toIndex)
		{
			for (int num = _Modifiers.Length - 1; num >= 0; num--)
			{
				TransitionModifierDefinition transitionModifierDefinition = _Modifiers[num];
				if (transitionModifierDefinition.FromIndex == fromIndex && transitionModifierDefinition.ToIndex == toIndex)
				{
					return num;
				}
			}
			return -1;
		}

		public void SetModifier(TransitionModifierDefinition modifier)
		{
			if (float.IsNaN(modifier.FadeDuration))
			{
				RemoveModifier(modifier);
				return;
			}
			if (modifier.FadeDuration < 0f)
			{
				modifier = modifier.WithFadeDuration(0f);
			}
			int num = IndexOfModifier(modifier.FromIndex, modifier.ToIndex);
			if (num >= 0)
			{
				_Modifiers[num] = modifier;
			}
			else
			{
				AnimancerUtilities.InsertAt(ref _Modifiers, _Modifiers.Length, modifier);
			}
		}

		public bool RemoveModifier(TransitionModifierDefinition modifier)
		{
			return RemoveModifier(modifier.FromIndex, modifier.ToIndex);
		}

		public bool RemoveModifier(int fromIndex, int toIndex)
		{
			int num = IndexOfModifier(fromIndex, toIndex);
			if (num < 0)
			{
				return false;
			}
			AnimancerUtilities.RemoveAt(ref _Modifiers, num);
			return true;
		}

		public int AddAlias(NamedIndex alias)
		{
			int i;
			for (i = 0; i < _Aliases.Length && alias.CompareTo(_Aliases[i]) > 0; i++)
			{
			}
			AnimancerUtilities.InsertAt(ref _Aliases, i, alias);
			return i;
		}

		public bool RemoveAlias(NamedIndex alias)
		{
			int num = Array.IndexOf(_Aliases, alias);
			if (num < 0)
			{
				return false;
			}
			RemoveAlias(num);
			return true;
		}

		public void RemoveAlias(int index)
		{
			AnimancerUtilities.RemoveAt(ref _Aliases, index);
		}

		public void SortAliases()
		{
			Array.Sort(_Aliases, (NamedIndex a, NamedIndex b) => a.CompareTo(b));
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as TransitionLibraryDefinition);
		}

		public bool Equals(TransitionLibraryDefinition other)
		{
			if (other != null && AnimancerUtilities.ContentsAreEqual(_Transitions, other._Transitions) && AnimancerUtilities.ContentsAreEqual(_Modifiers, other._Modifiers) && AnimancerUtilities.ContentsAreEqual(_Aliases, other._Aliases))
			{
				return _AliasAllTransitions == other._AliasAllTransitions;
			}
			return false;
		}

		public static bool operator ==(TransitionLibraryDefinition a, TransitionLibraryDefinition b)
		{
			return a?.Equals(b) ?? ((object)b == null);
		}

		public static bool operator !=(TransitionLibraryDefinition a, TransitionLibraryDefinition b)
		{
			return !(a == b);
		}

		public override int GetHashCode()
		{
			return AnimancerUtilities.Hash(-871379578, _Transitions.SafeGetHashCode(), _Modifiers.SafeGetHashCode(), _Aliases.SafeGetHashCode(), _AliasAllTransitions.SafeGetHashCode());
		}

		public void GetAnimationClips(List<AnimationClip> results)
		{
			results.GatherFromSource(_Transitions);
		}

		public void CopyFrom(TransitionLibraryDefinition copyFrom, CloneContext context)
		{
			AnimancerUtilities.CopyExactArray(copyFrom._Transitions, ref _Transitions);
			AnimancerUtilities.CopyExactArray(copyFrom._Modifiers, ref _Modifiers);
			AnimancerUtilities.CopyExactArray(copyFrom._Aliases, ref _Aliases);
			_AliasAllTransitions = copyFrom._AliasAllTransitions;
		}

		public void AppendDescription(StringBuilder text, string separator = "\n")
		{
			text.Append(GetType().Name);
			if (!separator.StartsWithNewLine())
			{
				separator = "\n" + separator;
			}
			string prefix = separator + "    ";
			text.AppendField(separator, "Transitions", Transitions.Length);
			for (int i = 0; i < Transitions.Length; i++)
			{
				text.AppendField(prefix, i.ToString(), Transitions[i]);
			}
			text.AppendField(separator, "Modifiers", Modifiers.Length);
			for (int j = 0; j < Modifiers.Length; j++)
			{
				text.AppendField(prefix, j.ToString(), Modifiers[j]);
			}
			text.AppendField(separator, "Aliases", Aliases.Length);
			for (int k = 0; k < Aliases.Length; k++)
			{
				text.AppendField(prefix, k.ToString(), Aliases[k]);
			}
		}
	}
}
