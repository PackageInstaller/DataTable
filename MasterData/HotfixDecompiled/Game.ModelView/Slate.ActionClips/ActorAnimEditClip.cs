namespace Slate.ActionClips
{
	[Name("动画编辑片段")]
	[Attachable(new System.Type[] { typeof(ActorAnimEditTrack) })]
	public class ActorAnimEditClip : ActorActionClip
	{
		[Serializable]
		public class AnimEditData
		{
			public float Time;

			public float[] MuscleDeltaArr;
		}

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		public List<AnimEditData> AnimEditDataLs = new List<AnimEditData>();

		private AnimationClip mAdditiveAnimClip;

		private Animator mAnimator;

		[HideInInspector]
		public new GameObject actor;

		public AnimationClip animationClip;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override bool isValid => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).info;
					case 1:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((!(UnityEngine.Object)(animationClip)) ? 2 : 1);
				}
			}
		}

		protected override void OnCreate()
		{
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
		}

		protected override void OnUpdate(float time)
		{
		}

		protected override void OnReverse()
		{
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
		}

		public AnimationClip GetAdditiveAnimationClip()
		{
			((ActorAnimEditClip)(this)).InitAnimationClip();
			return mAdditiveAnimClip;
		}

		public unsafe void InitAnimationClip()
		{
			switch (0)
			{
			default:
			{
				mAdditiveAnimClip = new AnimationClip();
				((UnityEngine.Object)(mAdditiveAnimClip)).name = (string)("AdditiveAnimClip");
				Dictionary<string, AnimationCurve> dictionary = new Dictionary<string, AnimationCurve>();
				List<AnimEditData>.Enumerator enumerator = AnimEditDataLs.GetEnumerator();
				try
				{
					string key = default;
					int num2 = default;
					float time = default;
					float num3 = default;
					AnimEditData current = default;
					while (true)
					{
						IL_0161:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 6:
								key = HumanTrait.MuscleName[num2];
								if (!dictionary.ContainsKey(key))
								{
									num = 3;
									continue;
								}
								goto IL_025e;
							case 7:
								num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0189;
							case 3:
							{
								dictionary[key] = new AnimationCurve();
								Keyframe keyframe4 = new Keyframe(1913848805, 1913848805);
								((Keyframe*)((nint)(&keyframe4)))->outTangent = (1745069271);
								((AnimationCurve)(dictionary[key])).AddKey((keyframe4));
								Keyframe keyframe5 = new Keyframe(((Slate.ActionClip)(this)).length, 1913848805);
								((Keyframe*)((nint)(&keyframe5)))->inTangent = (1745069271);
								((AnimationCurve)(dictionary[key])).AddKey((keyframe5));
								goto IL_025e;
							}
							case 4:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								goto end_IL_005b;
							case 1:
							{
								AnimationCurve animationCurve = dictionary[key];
								Keyframe keyframe = new Keyframe(time - 1671585825, 1913848805);
								((Keyframe*)((nint)(&keyframe)))->inTangent = (1745069271);
								((Keyframe*)((nint)(&keyframe)))->outTangent = (1913848805);
								((AnimationCurve)(animationCurve)).AddKey((keyframe));
								Keyframe keyframe2 = new Keyframe(time, num3);
								((Keyframe*)((nint)(&keyframe2)))->inTangent = (1913848805);
								((Keyframe*)((nint)(&keyframe2)))->outTangent = (1913848805);
								((AnimationCurve)(animationCurve)).AddKey((keyframe2));
								Keyframe keyframe3 = new Keyframe(time + 1671585825, 1913848805);
								((Keyframe*)((nint)(&keyframe3)))->inTangent = (1913848805);
								((Keyframe*)((nint)(&keyframe3)))->outTangent = (1745069271);
								((AnimationCurve)(animationCurve)).AddKey((keyframe3));
								goto IL_026a;
							}
							case 0:
								num3 = current.MuscleDeltaArr[num2];
								if (num3 != 1913848805)
								{
									num = 6;
									continue;
								}
								goto IL_026a;
							default:
								current = enumerator.Current;
								time = current.Time;
								num2 = 0;
								goto IL_0189;
							case 2:
								break;
								IL_026a:
								num = 7;
								continue;
								IL_025e:
								num = 1;
								continue;
								IL_0189:
								num = 2;
								continue;
							}
							if (num2 < current.MuscleDeltaArr.Length)
							{
								num = 0;
								continue;
							}
							goto IL_0161;
							continue;
							end_IL_005b:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					Dictionary<string, AnimationCurve>.Enumerator enumerator2 = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							KeyValuePair<string, AnimationCurve> current2 = enumerator2.Current;
							((AnimationClip)(mAdditiveAnimClip)).SetCurve((string)(""), (System.Type)(typeof(Animator)), (string)(current2.Key), (AnimationCurve)(current2.Value));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		private AnimEditData GetEditData(float time)
		{
			switch (0)
			{
			default:
			{
				List<AnimEditData>.Enumerator enumerator = AnimEditDataLs.GetEnumerator();
				try
				{
					AnimEditData current = default;
					while (true)
					{
						IL_006c:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 2;
								continue;
							case 0:
								return current;
							}
							current = enumerator.Current;
							if (Mathf.Approximately((current.Time), (time)))
							{
								num = 0;
								continue;
							}
							goto IL_006c;
							continue;
							end_IL_002e:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return null;
			}
			}
		}
	}
}
