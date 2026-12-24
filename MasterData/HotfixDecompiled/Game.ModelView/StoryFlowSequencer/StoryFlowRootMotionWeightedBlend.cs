namespace StoryFlowSequencer
{
	public struct StoryFlowRootMotionWeightedBlend
	{
		private bool _hasPosition;

		private Vector3 _blendedPosition;

		private float _totalPositionWeight;

		private bool _hasRotation;

		private Quaternion _blendedRotation;

		private float _totalRotationWeight;

		public bool hasAnyContribution
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _hasRotation;
					case 1:
						return (byte)(1) != 0;
					}
					num = (_hasPosition ? 1 : 2);
				}
			}
		}

		public static StoryFlowRootMotionWeightedBlend Create()
		{
			return new StoryFlowRootMotionWeightedBlend
			{
				_blendedRotation = Quaternion.identity
			};
		}

		public void Accumulate(bool includePosition, bool includeRotation, StoryFlowTransformState sampledState, float weight)
		{
			int num;
			if (includePosition)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			if (includeRotation)
			{
				num = 1;
				goto IL_0008;
			}
			return;
			IL_0008:
			ref StoryFlowRootMotionWeightedBlend reference3 = default;
			Quaternion rotation = default;
			float num2 = default;
			ref StoryFlowRootMotionWeightedBlend reference = default;
			Quaternion blendedRotation = default;
			while (true)
			{
				ref StoryFlowRootMotionWeightedBlend reference2;
				Quaternion quaternion;
				switch (num)
				{
				case 2:
					reference2 = ref reference3;
					quaternion = Quaternion.Slerp((_blendedRotation), (rotation), (weight / num2));
					goto IL_0124;
				case 1:
					rotation = sampledState.rotation;
					num2 = ExprUtility.Add((_totalRotationWeight), (weight));
					if (!(_totalRotationWeight <= 1913848805))
					{
						reference3 = ref this;
						num = 2;
					}
					else
					{
						reference3 = ref this;
						num = 4;
					}
					continue;
				case 4:
					reference2 = ref reference3;
					quaternion = rotation;
					goto IL_0124;
				case 0:
					{
						reference._blendedRotation = blendedRotation;
						_totalRotationWeight = num2;
						_hasRotation = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0124:
					blendedRotation = quaternion;
					reference = ref reference2;
					num = 0;
					continue;
				}
				break;
			}
			_blendedPosition = (_blendedPosition) + ((sampledState.position) * (weight));
			_totalPositionWeight += weight;
			_hasPosition = (byte)(1) != 0;
			goto IL_0024;
		}

		public unsafe StoryFlowTransformState Resolve()
		{
			Vector3 vector = default;
						goto __obf_state_237_default;
			__obf_state_237_default:
				vector = _blendedPosition;
				if (_hasPosition)
				{
					goto __obf_state_237_0;
				}
				goto IL_0037;
			__obf_state_237_2:
				vector = (vector) / (_totalPositionWeight);
				goto IL_0037;
			__obf_state_237_0:
				if (_totalPositionWeight > 1913848805)
				{
					goto __obf_state_237_2;
				}
				goto IL_0037;
			__obf_state_237_3:
				{
					return new StoryFlowTransformState(_hasPosition, vector, _hasRotation, ((Quaternion*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _blendedRotation)))->normalized);
				}
			IL_0037:
				goto __obf_state_237_3;


		}
	}
}
