namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldInstanceKey(GameObject prefab, string anchorName, Vector3 positionOffset, Vector3 rotationOffset, Vector3 localScale) : IEquatable<StoryFlowHandheldInstanceKey>
	{
		private readonly GameObject _prefab = prefab;

		private readonly string _anchorName = anchorName;

		private readonly int _positionX = StoryFlowQuantizeUtility.ToThousandths((positionOffset.x));

		private readonly int _positionY = StoryFlowQuantizeUtility.ToThousandths((positionOffset.y));

		private readonly int _positionZ = StoryFlowQuantizeUtility.ToThousandths((positionOffset.z));

		private readonly int _rotationX = StoryFlowQuantizeUtility.ToThousandths((rotationOffset.x));

		private readonly int _rotationY = StoryFlowQuantizeUtility.ToThousandths((rotationOffset.y));

		private readonly int _rotationZ = StoryFlowQuantizeUtility.ToThousandths((rotationOffset.z));

		private readonly int _scaleX = StoryFlowQuantizeUtility.ToThousandths((localScale.x));

		private readonly int _scaleY = StoryFlowQuantizeUtility.ToThousandths((localScale.y));

		private readonly int _scaleZ = StoryFlowQuantizeUtility.ToThousandths((localScale.z));

		public bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (string.IsNullOrEmpty(_anchorName) ? 1 : 0) == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(_prefab) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		public bool Equals(StoryFlowHandheldInstanceKey other)
		{
						goto __obf_state_217_default;
			__obf_state_217_7:
				if (_scaleY == other._scaleY)
				{
					goto __obf_state_217_1;
				}
				goto IL_0067;
			__obf_state_217_6:
				if (_positionX == other._positionX)
				{
					goto __obf_state_217_4;
				}
				goto IL_0067;
			__obf_state_217_3:
				if (string.Equals(_anchorName, other._anchorName, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_217_6;
				}
				goto IL_0067;
			__obf_state_217_5:
				if (_rotationX == other._rotationX)
				{
					goto __obf_state_217_9;
				}
				goto IL_0067;
			__obf_state_217_9:
				if (_rotationY == other._rotationY)
				{
					goto __obf_state_217_8;
				}
				goto IL_0067;
			__obf_state_217_4:
				if (_positionY == other._positionY)
				{
					goto __obf_state_217_0;
				}
				goto IL_0067;
			__obf_state_217_default:
				if ((object)_prefab == other._prefab)
				{
					goto __obf_state_217_3;
				}
				goto IL_0067;
			__obf_state_217_11:
				if (_scaleX == other._scaleX)
				{
					goto __obf_state_217_7;
				}
				goto IL_0067;
			__obf_state_217_8:
				if (_rotationZ == other._rotationZ)
				{
					goto __obf_state_217_11;
				}
				goto IL_0067;
			__obf_state_217_0:
				if (_positionZ == other._positionZ)
				{
					goto __obf_state_217_5;
				}
				goto IL_0067;
			__obf_state_217_1:
				return _scaleZ == other._scaleZ;
			__obf_state_217_10:
				{
					return (byte)(0) != 0;
				}
			IL_0067:
				goto __obf_state_217_10;


		}

		public unsafe override bool Equals(object obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(obj is StoryFlowHandheldInstanceKey)) ? 2 : 0);
					break;
				case 0:
				{
					StoryFlowHandheldInstanceKey storyFlowHandheldInstanceKey = (StoryFlowHandheldInstanceKey)obj;
					return ((StoryFlowHandheldInstanceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowHandheldInstanceKey));
				}
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			HashCode hashCode = default;
			hashCode.Add(_prefab);
			hashCode.Add(_anchorName);
			hashCode.Add(_positionX);
			hashCode.Add(_positionY);
			hashCode.Add(_positionZ);
			hashCode.Add(_rotationX);
			hashCode.Add(_rotationY);
			hashCode.Add(_rotationZ);
			hashCode.Add(_scaleX);
			hashCode.Add(_scaleY);
			hashCode.Add(_scaleZ);
			return hashCode.ToHashCode();
		}

		public unsafe static bool operator ==(StoryFlowHandheldInstanceKey left, StoryFlowHandheldInstanceKey right)
		{
			return ((StoryFlowHandheldInstanceKey*)((nint)(&left)))->Equals((right));
		}

		public unsafe static bool operator !=(StoryFlowHandheldInstanceKey left, StoryFlowHandheldInstanceKey right)
		{
			return (((StoryFlowHandheldInstanceKey*)((nint)(&left)))->Equals((right)) ? 1 : 0) == 0;
		}

		public override string ToString()
		{
			int num = 0;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_prefab) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					text = "<无prefab>";
					goto IL_0058;
				case 1:
					text = ((UnityEngine.Object)(_prefab)).name;
					goto IL_0058;
				case 2:
					{
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)("@"), (string)(_anchorName), (string)("["), (_positionX), (string)(","), (_positionY), (string)(","), (_positionZ), (string)("]"));
					}
					IL_0058:
					obj = text;
					num = 2;
					break;
				}
			}
		}
	}
}
