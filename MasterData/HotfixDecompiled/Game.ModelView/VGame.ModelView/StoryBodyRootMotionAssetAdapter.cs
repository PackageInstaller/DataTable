namespace VGame.ModelView
{
	public sealed class StoryBodyRootMotionAssetAdapter : IStoryBodyRootMotionSource
	{
		private static readonly StoryBodyRootMotionAssetAdapter[] Cache = new StoryBodyRootMotionAssetAdapter[64];

		private static readonly StoryFlowRootMotionAsset[] CacheAsset = new StoryFlowRootMotionAsset[64];

		private static int _cacheCount;

		private readonly StoryFlowRootMotionAsset _asset;

		public float Duration
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(_asset) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((StoryFlowRootMotionAsset)(_asset)).curveDuration;
					}
					num = 1;
				}
			}
		}

		public Vector3 StartPosition
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Vector3.zero;
					case 1:
						return _asset.startPosition;
					}
					num = ((!(UnityEngine.Object)(_asset) != (UnityEngine.Object)(null)) ? 2 : 1);
				}
			}
		}

		public Quaternion StartRotation
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return Quaternion.identity;
					case 1:
						return _asset.startRotation;
					}
					num = ((UnityEngine.Object)(_asset) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		private StoryBodyRootMotionAssetAdapter(StoryFlowRootMotionAsset asset)
		{
			_asset = asset;
		}

		public static StoryBodyRootMotionAssetAdapter Get(StoryFlowRootMotionAsset asset)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_cacheCount >= Cache.Length)
					{
						num = 8;
						break;
					}
					goto IL_0035;
				case 0:
					num = ((!(UnityEngine.Object)(CacheAsset[num2]) == (UnityEngine.Object)(asset)) ? 6 : 4);
					break;
				case 1:
					num = ((num2 >= _cacheCount) ? 5 : 0);
					break;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cf;
				case 8:
					_cacheCount = 0;
					goto IL_0035;
				case 4:
					return Cache[num2];
				case 6:
					num2 += 1;
					goto IL_00cf;
				default:
					if ((UnityEngine.Object)(asset) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 3;
					break;
				case 7:
					{
						StoryBodyRootMotionAssetAdapter storyBodyRootMotionAssetAdapter = new StoryBodyRootMotionAssetAdapter(asset);
						CacheAsset[_cacheCount] = asset;
						Cache[_cacheCount] = storyBodyRootMotionAssetAdapter;
						_cacheCount = ExprUtility.Add((_cacheCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
						return storyBodyRootMotionAssetAdapter;
					}
					IL_0035:
					num = 7;
					break;
					IL_00cf:
					num = 1;
					break;
				}
			}
		}

		public bool TrySamplePosition(float time, out Vector3 position)
		{
						goto __obf_state_1073_default;
			__obf_state_1073_1:
				if (((StoryFlowRootMotionAsset)(_asset)).hasPositionCurves)
				{
					goto __obf_state_1073_2;
				}
				goto IL_007b;
			__obf_state_1073_default:
				position = Vector3.zero;
				if (!(UnityEngine.Object)(_asset) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1073_1;
				}
				goto IL_007b;
			__obf_state_1073_0:
				return (byte)(0) != 0;
			__obf_state_1073_2:
				{
					position = ((StoryFlowRootMotionAsset)(_asset)).SamplePosition((time));
					return (byte)(1) != 0;
				}
			IL_007b:
				goto __obf_state_1073_0;


		}

		public bool TrySampleRotation(float time, out Quaternion rotation)
		{
						goto __obf_state_1074_default;
			__obf_state_1074_3:
				if (!((StoryFlowRootMotionAsset)(_asset)).hasRotationCurves)
				{
					goto IL_006f;
				}
				goto __obf_state_1074_0;
			__obf_state_1074_default:
				rotation = Quaternion.identity;
				if (!(UnityEngine.Object)(_asset) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1074_3;
				}
				goto IL_006f;
			__obf_state_1074_1:
				return (byte)(0) != 0;
			__obf_state_1074_0:
				{
					rotation = ((StoryFlowRootMotionAsset)(_asset)).SampleRotation((time));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_006f:
				goto __obf_state_1074_1;


		}
	}
}
