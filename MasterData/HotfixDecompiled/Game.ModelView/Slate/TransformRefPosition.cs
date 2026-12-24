namespace Slate
{
	[Serializable]
	public struct TransformRefPosition : ITransformRefParameter
	{
		[SerializeField]
		[ActorGroupPopup]
		private CutsceneGroup _group;

		[SerializeField]
		[FormerlySerializedAs("transform")]
		private Transform _transform;

		[SerializeField]
		[FormerlySerializedAs("vector")]
		private Vector3 _vector;

		[SerializeField]
		private TransformSpace _space;

		public bool useAnimation
		{
			get
			{
								goto __obf_state_370_default;
				__obf_state_370_default:
					if (!(UnityEngine.Object)(_group) == (UnityEngine.Object)(null))
					{
						goto __obf_state_370_2;
					}
					goto IL_0033;
				__obf_state_370_2:
					if (!(UnityEngine.Object)(((CutsceneGroup)(_group)).actor) == (UnityEngine.Object)(null))
					{
						goto __obf_state_370_1;
					}
					goto IL_0033;
				__obf_state_370_3:
					return (UnityEngine.Object)(_transform) == (UnityEngine.Object)(null);
				__obf_state_370_1:
					{
						return (byte)(0) != 0;
					}
				IL_0033:
					goto __obf_state_370_3;


			}
		}

		public CutsceneGroup group
		{
			get
			{
				return _group;
			}
			set
			{
				_group = value;
			}
		}

		public unsafe Transform transform
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(((CutsceneGroup)(((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->group)).actor) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return null;
					default:
						num = ((!(UnityEngine.Object)(((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->group) != (UnityEngine.Object)(null)) ? 2 : 3);
						break;
					case 1:
						return ((GameObject)(((CutsceneGroup)(((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->group)).actor)).transform;
					case 2:
						return _transform;
					}
				}
			}
			set
			{
				_transform = value;
			}
		}

		public unsafe Vector3 value
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _vector;
					case 1:
						return ((Transform)(((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).position;
					}
					num = (((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->useAnimation ? 0 : 1);
				}
			}
			set
			{
				_vector = value;
			}
		}

		public unsafe TransformSpace space
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->useAnimation)
						{
							break;
						}
						return (TransformSpace)2;
					case 0:
						return _space;
					}
					num = 0;
				}
			}
			private set
			{
				_space = value;
			}
		}

		public unsafe override string ToString()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return _vector.ToString();
				case 1:
					return ((UnityEngine.Object)(((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).name;
				}
				num = ((UnityEngine.Object)(((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform) != (UnityEngine.Object)(null) ? 1 : 2);
			}
		}
	}
}
