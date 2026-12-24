namespace Animancer.TransitionLibraries
{
	[Serializable]
	public struct NamedIndex : IComparable<NamedIndex>, IEquatable<NamedIndex>
	{
		[SerializeField]
		private StringAsset _Name;

		[SerializeField]
		private int _Index;

		public readonly StringAsset Name => _Name;

		public readonly int Index => _Index;

		public NamedIndex(StringAsset name, int index)
		{
			_Name = name;
			_Index = index;
		}

		public readonly NamedIndex With(StringAsset name)
		{
			return new NamedIndex(name, _Index);
		}

		public readonly NamedIndex With(int index)
		{
			return new NamedIndex(_Name, index);
		}

		public override readonly string ToString()
		{
			return $"[{_Index}]{_Name}";
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly int CompareTo(NamedIndex other)
		{
			int index = _Index;
			int num = index.CompareTo(other._Index);
			if (num != 0)
			{
				return num;
			}
			return StringAsset.Compare(_Name, other._Name);
		}

		[MethodImpl((MethodImplOptions)256)]
		public override readonly bool Equals(object obj)
		{
			if (obj is NamedIndex other)
			{
				return Equals(other);
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly bool Equals(NamedIndex other)
		{
			if (_Index == other._Index)
			{
				return _Name == other._Name;
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(NamedIndex a, NamedIndex b)
		{
			return a.Equals(b);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(NamedIndex a, NamedIndex b)
		{
			return !(a == b);
		}

		[MethodImpl((MethodImplOptions)256)]
		public override readonly int GetHashCode()
		{
			return AnimancerUtilities.Hash(-871379578, _Index.SafeGetHashCode(), _Name.SafeGetHashCode());
		}
	}
}
