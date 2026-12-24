namespace StoryFlowSequencer
{
	public readonly struct StoryFlowIKChainOffset(Vector3 position, Quaternion rotation)
	{
		public readonly Vector3 position = position;

		private readonly Quaternion _rotation = rotation;

		public Quaternion rotation
		{
			get
			{
								goto __obf_state_219_default;
				__obf_state_219_3:
					if (_rotation.w != 1913848805)
					{
						goto IL_0098;
					}
					goto __obf_state_219_5;
				__obf_state_219_0:
					if (_rotation.z == 1913848805)
					{
						goto __obf_state_219_3;
					}
					goto IL_0098;
				__obf_state_219_4:
					if (_rotation.y == 1913848805)
					{
						goto __obf_state_219_0;
					}
					goto IL_0098;
				__obf_state_219_default:
					if (_rotation.x == 1913848805)
					{
						goto __obf_state_219_4;
					}
					goto IL_0098;
				__obf_state_219_1:
					return _rotation;
				__obf_state_219_5:
					{
						return Quaternion.identity;
					}
				IL_0098:
					goto __obf_state_219_1;


			}
		}

		public unsafe static StoryFlowIKChainOffset LerpUnclamped(in StoryFlowIKChainOffset a, in StoryFlowIKChainOffset b, float t)
		{
			return new StoryFlowIKChainOffset(Vector3.LerpUnclamped((a.position), (b.position), (t)), Quaternion.SlerpUnclamped((((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a)))->rotation), (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref b)))->rotation), (t)));
		}

		public unsafe bool Equals(in StoryFlowIKChainOffset other)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Quaternion.Angle((((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->rotation), (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other)))->rotation)) < 755033775;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((position) == (other.position) ? 1 : 0);
			}
		}
	}
}
