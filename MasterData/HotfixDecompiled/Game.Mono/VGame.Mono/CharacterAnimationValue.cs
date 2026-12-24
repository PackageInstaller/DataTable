namespace VGame.Mono
{
	public class CharacterAnimationValue : MonoBehaviour
	{
		private static ProfilerMarker k_Marker = new ProfilerMarker("IsAnimationControl");

		private Animator _animator;

		[Range(0f, 1f)]
		public float WalkOrRun;

		public float NormalMove;

		public Vector3 RootVelocity;

		public float RootAngleVelocity;

		private AnimationValueMap _map;

		private static List<AnimatorClipInfo> _clipInfos = new List<AnimatorClipInfo>();

		private static Dictionary<int, string> _clipNames = new Dictionary<int, string>();

		public Animator Animator
		{
			get
			{
								goto __obf_state_73_default;
				__obf_state_73_default:
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						goto __obf_state_73_2;
					}
					goto IL_0052;
				__obf_state_73_2:
					_animator = ((UnityEngine.Component)(this)).GetComponentInChildren<Animator>();
					goto IL_0052;
				__obf_state_73_1:
					{
						return _animator;
					}
				IL_0052:
					goto __obf_state_73_1;


			}
		}

		public float? CorrectWalkOrRun
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return WalkOrRun;
					case 2:
						return null;
					}
					num = ((!((CharacterAnimationValue)(this)).IsAnimationControl((string)("WalkOrRun"))) ? 2 : 0);
				}
			}
		}

		public float? CorrectNormalMove
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return NormalMove;
					case 0:
						return null;
					}
					num = ((!((CharacterAnimationValue)(this)).IsAnimationControl((string)("NormalMove"))) ? 0 : 1);
				}
			}
		}

		public Vector3? CorrectRootVelocity
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return RootVelocity;
					case 2:
						return null;
					}
					num = (((CharacterAnimationValue)(this)).IsAnimationControl((string)("RootVelocity")) ? 0 : 2);
				}
			}
		}

		public float? CorrectRootAngleVelocity
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return RootAngleVelocity;
					case 2:
						return null;
					}
					num = (((CharacterAnimationValue)(this)).IsAnimationControl((string)("RootAngleVelocity")) ? 1 : 2);
				}
			}
		}

		private unsafe void Awake()
		{
			AsyncOperationHandle<AnimationValueMap> asyncOperationHandle = Addressables.LoadAssetAsync<AnimationValueMap>(("GamePlay/AnimationValueMap"));
			_map = ((AsyncOperationHandle<AnimationValueMap>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
		}

		private void OnDestroy()
		{
			_map = null;
		}

		private unsafe bool IsAnimationControl(string propertyName)
		{
			switch (0)
			{
			default:
			{
				ProfilerMarker.AutoScope autoScope = ((ProfilerMarker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref k_Marker)))->Auto();
				try
				{
					int num = 2;
					int num4 = default;
					int num5 = default;
					int num3 = default;
					int num2 = default;
					string value = default;
					string value2 = default;
					AnimatorClipInfo animatorClipInfo2 = default;
					AnimatorClipInfo animatorClipInfo = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (_map.Infos[num4].PropertyName.Contains(propertyName))
							{
								num = 16;
								continue;
							}
							goto IL_0192;
						case 20:
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_046a;
						case 22:
							num3 = 0;
							goto IL_01bd;
						case 18:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_03fb;
						case 5:
							num = ((num2 >= _clipInfos.Count) ? 4 : 0);
							continue;
						case 17:
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_03fb;
						case 16:
							return (byte)(1) != 0;
						case 19:
							num = ((num4 < _map.Infos.Length) ? 14 : 20);
							continue;
						case 12:
							num = ((num3 < _map.Infos.Length) ? 8 : 9);
							continue;
						default:
							_clipInfos.Clear();
							((Animator)(((CharacterAnimationValue)(this)).Animator)).GetCurrentAnimatorClipInfo((ExprUtility.Multiply((-1691519837), (0))), (List<AnimatorClipInfo>)(_clipInfos));
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0482;
						case 8:
							if (_map.Infos[num3].AnimationClipName == value)
							{
								num = 11;
								continue;
							}
							goto IL_0476;
						case 11:
							if (_map.Infos[num3].PropertyName.Contains(propertyName))
							{
								num = 3;
								continue;
							}
							goto IL_0476;
						case 15:
							value2 = ((UnityEngine.Object)(((AnimatorClipInfo*)((nint)(&animatorClipInfo2)))->clip)).name;
							_clipNames[((AnimatorClipInfo*)((nint)(&animatorClipInfo2)))->clip.GetHashCode()] = value2;
							goto IL_02a9;
						case 9:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0482;
						case 13:
							num = ((num5 >= _clipInfos.Count) ? 7 : 21);
							continue;
						case 4:
							_clipInfos.Clear();
							((Animator)(((CharacterAnimationValue)(this)).Animator)).GetNextAnimatorClipInfo((0), (List<AnimatorClipInfo>)(_clipInfos));
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_046a;
						case 21:
							animatorClipInfo2 = _clipInfos[num5];
							if (!_clipNames.TryGetValue(((AnimatorClipInfo*)((nint)(&animatorClipInfo2)))->clip.GetHashCode(), out value2))
							{
								num = 15;
								continue;
							}
							goto IL_02a9;
						case 14:
							if (_map.Infos[num4].AnimationClipName == value2)
							{
								num = 1;
								continue;
							}
							goto IL_0192;
						case 6:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01bd;
						case 3:
							return (byte)(1) != 0;
						case 0:
							animatorClipInfo = _clipInfos[num2];
							if (!_clipNames.TryGetValue(((AnimatorClipInfo*)((nint)(&animatorClipInfo)))->clip.GetHashCode(), out value))
							{
								num = 10;
								continue;
							}
							goto IL_0186;
						case 10:
							value = ((UnityEngine.Object)(((AnimatorClipInfo*)((nint)(&animatorClipInfo)))->clip)).name;
							_clipNames[((AnimatorClipInfo*)((nint)(&animatorClipInfo)))->clip.GetHashCode()] = value;
							goto IL_0186;
						case 7:
							{
								_clipInfos.Clear();
								break;
							}
							IL_0186:
							num = 22;
							continue;
							IL_0192:
							num = 17;
							continue;
							IL_02a9:
							num = 18;
							continue;
							IL_03fb:
							num = 19;
							continue;
							IL_0476:
							num = 6;
							continue;
							IL_0482:
							num = 5;
							continue;
							IL_01bd:
							num = 12;
							continue;
							IL_046a:
							num = 13;
							continue;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)autoScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}
	}
}
