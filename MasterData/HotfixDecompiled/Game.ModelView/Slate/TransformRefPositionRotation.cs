namespace Slate
{
	[Serializable]
	public struct TransformRefPositionRotation : ITransformRefParameter
	{
		[SerializeField]
		[ActorGroupPopup]
		private CutsceneGroup _group;

		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private Vector3 _position;

		[SerializeField]
		private Vector3 _rotation;

		[SerializeField]
		private TransformSpace _space;

		public bool useAnimation
		{
			get
			{
								goto __obf_state_371_default;
				__obf_state_371_0:
					return (UnityEngine.Object)(_transform) == (UnityEngine.Object)(null);
				__obf_state_371_default:
					if (!(UnityEngine.Object)(_group) == (UnityEngine.Object)(null))
					{
						goto __obf_state_371_1;
					}
					goto IL_0048;
				__obf_state_371_1:
					if (!(UnityEngine.Object)(((CutsceneGroup)(_group)).actor) == (UnityEngine.Object)(null))
					{
						goto __obf_state_371_2;
					}
					goto IL_0048;
				__obf_state_371_2:
					{
						return (byte)(0) != 0;
					}
				IL_0048:
					goto __obf_state_371_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->group) != (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 1:
						if (!(UnityEngine.Object)(((CutsceneGroup)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->group)).actor) != (UnityEngine.Object)(null))
						{
							return null;
						}
						num = 0;
						break;
					case 0:
						return ((GameObject)(((CutsceneGroup)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->group)).actor)).transform;
					case 3:
						return _transform;
					}
				}
			}
			set
			{
				_transform = value;
			}
		}

		public unsafe Vector3 position
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _position;
					case 1:
						return ((Transform)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).position;
					}
					num = (((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->useAnimation ? 0 : 1);
				}
			}
			set
			{
				_position = value;
			}
		}

		public unsafe Vector3 rotation
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _rotation;
					case 1:
						return ((Transform)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).eulerAngles;
					}
					num = (((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->useAnimation ? 2 : 1);
				}
			}
			set
			{
				_rotation = value;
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
						if (((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->useAnimation)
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return $"{_position.ToString()}\n{_rotation.ToString()}";
				case 0:
					return ((UnityEngine.Object)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).name;
				}
				num = ((!(UnityEngine.Object)(((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform) != (UnityEngine.Object)(null)) ? 1 : 0);
			}
		}
	}
}
