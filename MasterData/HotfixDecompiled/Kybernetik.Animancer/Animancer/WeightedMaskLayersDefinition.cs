namespace Animancer
{
	[Serializable]
	public class WeightedMaskLayersDefinition : ICopyable<WeightedMaskLayersDefinition>, IEquatable<WeightedMaskLayersDefinition>
	{
		public const string TransformsField = "_Transforms";

		[SerializeField]
		private Transform[] _Transforms;

		public const string WeightsField = "_Weights";

		[SerializeField]
		private float[] _Weights;

		public ref Transform[] Transforms => ref _Transforms;

		public ref float[] Weights => ref _Weights;

		public int GroupCount
		{
			get
			{
				if (_Transforms != null && _Transforms.Length != 0 && _Weights != null)
				{
					return _Weights.Length / _Transforms.Length;
				}
				return 0;
			}
			set
			{
				if (_Transforms != null && value > 0)
				{
					Array.Resize(ref _Weights, _Transforms.Length * value);
				}
				else
				{
					_Weights = Array.Empty<float>();
				}
			}
		}

		public bool IsValid
		{
			get
			{
				if (!_Transforms.IsNullOrEmpty() && _Weights != null)
				{
					return _Weights.Length > _Transforms.Length;
				}
				return false;
			}
		}

		[Conditional("UNITY_ASSERTIONS")]
		public void AssertGroupIndex(int groupIndex)
		{
			if ((uint)groupIndex >= (uint)GroupCount)
			{
				throw new ArgumentOutOfRangeException("groupIndex", groupIndex, string.Format("Must be 0 <= {0} < Group Count ({1})", "groupIndex", GroupCount));
			}
		}

		public int[] CalculateIndices(WeightedMaskLayerList layers)
		{
			int[] array = new int[_Transforms.Length];
			for (int i = 0; i < _Transforms.Length; i++)
			{
				array[i] = layers.IndexOf(_Transforms[i]);
			}
			return array;
		}

		public void AddTransform(Transform transform)
		{
			int i = _Transforms.Length;
			AnimancerUtilities.InsertAt(ref _Transforms, i, transform);
			if (_Transforms.Length == 1 && _Weights.IsNullOrEmpty())
			{
				_Weights = new float[1];
				return;
			}
			for (; i <= _Weights.Length; i += _Transforms.Length)
			{
				AnimancerUtilities.InsertAt(ref _Weights, i, 0f);
			}
		}

		public void RemoveTransform(int index)
		{
			AnimancerUtilities.RemoveAt(ref _Transforms, index);
			while (index < _Weights.Length)
			{
				AnimancerUtilities.RemoveAt(ref _Weights, index);
				index += _Transforms.Length;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public int IndexOfGroup(int groupIndex)
		{
			return groupIndex * _Transforms.Length;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int IndexOf(int groupIndex, int transformIndex)
		{
			return groupIndex * _Transforms.Length + transformIndex;
		}

		public float GetWeight(int groupIndex, int transformIndex)
		{
			if (Weights == null)
			{
				return float.NaN;
			}
			int num = IndexOf(groupIndex, transformIndex);
			if ((uint)num >= (uint)Weights.Length)
			{
				return float.NaN;
			}
			return Weights[num];
		}

		public bool SetWeight(int groupIndex, int transformIndex, float value)
		{
			if (Weights == null)
			{
				return false;
			}
			int num = IndexOf(groupIndex, transformIndex);
			if ((uint)num < (uint)Weights.Length)
			{
				Weights[num] = value;
				return true;
			}
			return false;
		}

		public void CopyFrom(WeightedMaskLayersDefinition copyFrom, CloneContext context)
		{
			AnimancerUtilities.CopyExactArray(copyFrom._Transforms, ref _Transforms);
			AnimancerUtilities.CopyExactArray(copyFrom._Weights, ref _Weights);
		}

		public bool OnValidate()
		{
			if (!ValidateArraySizes())
			{
				return RemoveMissingAndDuplicate();
			}
			return true;
		}

		public bool ValidateArraySizes()
		{
			if (_Transforms.IsNullOrEmpty())
			{
				_Transforms = Array.Empty<Transform>();
				_Weights = Array.Empty<float>();
				return true;
			}
			if (_Weights == null || _Weights.Length < _Transforms.Length)
			{
				AnimancerUtilities.SetLength(ref _Weights, _Transforms.Length);
				return true;
			}
			int num = (int)Math.Ceiling((double)_Weights.Length / (double)_Transforms.Length);
			num *= _Transforms.Length;
			return AnimancerUtilities.SetLength(ref _Weights, num);
		}

		public bool RemoveMissingAndDuplicate()
		{
			bool result = false;
			for (int i = 0; i < _Transforms.Length; i++)
			{
				Transform transform = _Transforms[i];
				if (transform == null)
				{
					RemoveTransform(i);
					result = true;
					continue;
				}
				int num = i + 1;
				while (true)
				{
					num = Array.IndexOf(_Transforms, transform, num);
					if (num <= i)
					{
						break;
					}
					RemoveTransform(num);
					result = true;
				}
			}
			return result;
		}

		public override string ToString()
		{
			return "WeightedMaskLayersDefinition(" + string.Format("{0}={1}, ", "Transforms", (Transforms != null) ? Transforms.Length : 0) + string.Format("{0}={1})", "Weights", (Weights != null) ? Weights.Length : 0);
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as WeightedMaskLayersDefinition);
		}

		public bool Equals(WeightedMaskLayersDefinition other)
		{
			if (other != null && AnimancerUtilities.ContentsAreEqual(_Transforms, other._Transforms))
			{
				return AnimancerUtilities.ContentsAreEqual(_Weights, other._Weights);
			}
			return false;
		}

		public static bool operator ==(WeightedMaskLayersDefinition a, WeightedMaskLayersDefinition b)
		{
			return a?.Equals(b) ?? ((object)b == null);
		}

		public static bool operator !=(WeightedMaskLayersDefinition a, WeightedMaskLayersDefinition b)
		{
			return !(a == b);
		}

		public override int GetHashCode()
		{
			return AnimancerUtilities.Hash(-871379578, _Transforms.SafeGetHashCode(), _Weights.SafeGetHashCode());
		}
	}
}
