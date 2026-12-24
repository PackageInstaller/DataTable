namespace StoryFlowSequencer
{
	public struct StoryFlowTransformStateWeightedBlend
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _hasRotation;
					case 2:
						return (byte)(1) != 0;
					}
					num = ((!_hasPosition) ? 0 : 2);
				}
			}
		}

		public static StoryFlowTransformStateWeightedBlend Create()
		{
			return new StoryFlowTransformStateWeightedBlend
			{
				_blendedRotation = Quaternion.identity
			};
		}

		public void Accumulate(StoryFlowTransformState state, float weight)
		{
			int num = 1;
			ref StoryFlowTransformStateWeightedBlend reference = default;
			float num2 = default;
			ref StoryFlowTransformStateWeightedBlend reference2 = default;
			Quaternion blendedRotation = default;
			while (true)
			{
				ref StoryFlowTransformStateWeightedBlend reference3;
				Quaternion quaternion;
				switch (num)
				{
				case 3:
					reference3 = ref reference;
					quaternion = Quaternion.Slerp((_blendedRotation), (state.rotation), (ExprUtility.Divide((weight), (num2))));
					goto IL_016c;
				default:
					if (!state.isValid)
					{
						return;
					}
					num = 6;
					break;
				case 4:
					_blendedPosition = (_blendedPosition) + ((state.position) * (weight));
					_totalPositionWeight += weight;
					_hasPosition = (byte)(1) != 0;
					goto IL_0063;
				case 7:
					reference3 = ref reference;
					quaternion = state.rotation;
					goto IL_016c;
				case 6:
					if (weight <= 1913848805)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (state.hasPosition)
					{
						num = 4;
						break;
					}
					goto IL_0063;
				case 5:
					if (state.hasRotation)
					{
						num = 8;
						break;
					}
					return;
				case 0:
					reference2._blendedRotation = blendedRotation;
					_totalRotationWeight = num2;
					_hasRotation = (byte)(1) != 0;
					return;
				case 8:
					{
						num2 = _totalRotationWeight + weight;
						if (!(_totalRotationWeight <= 1913848805))
						{
							reference = ref this;
							num = 3;
						}
						else
						{
							reference = ref this;
							num = 7;
						}
						break;
					}
					IL_0063:
					num = 5;
					break;
					IL_016c:
					blendedRotation = quaternion;
					reference2 = ref reference3;
					num = 0;
					break;
				}
			}
		}

		public unsafe StoryFlowTransformState Resolve()
		{
			Vector3 vector = default;
						goto __obf_state_247_default;
			__obf_state_247_3:
				vector = (vector) / (_totalPositionWeight);
				goto IL_0026;
			__obf_state_247_default:
				vector = _blendedPosition;
				if (_hasPosition)
				{
					goto __obf_state_247_2;
				}
				goto IL_0026;
			__obf_state_247_2:
				if (_totalPositionWeight > 1913848805)
				{
					goto __obf_state_247_3;
				}
				goto IL_0026;
			__obf_state_247_1:
				{
					return new StoryFlowTransformState(_hasPosition, vector, _hasRotation, ((Quaternion*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _blendedRotation)))->normalized);
				}
			IL_0026:
				goto __obf_state_247_1;


		}
	}
}
