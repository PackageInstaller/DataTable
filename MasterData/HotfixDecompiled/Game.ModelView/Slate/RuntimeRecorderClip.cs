namespace Slate
{
	[Attachable(new System.Type[] { typeof(RuntimeRecorderTrack) })]
	[Description("Use the runtime recorder clip to record transform animation (position, rotation, scale) of the actor and its children objects in runtime.\n\nIt is highly recomended to group multiple objects if they are related (like for example a character or chunks of a physics shatter) under an empty root gameobject and use that empty root gameobject as the actor of this group.")]
	public class RuntimeRecorderClip : ActionClip, ISubClipContainable, IDirectable
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		public AnimationClip dataClip;

		public float clipOffset;

		public bool armed;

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

		public override string info
		{
			get
			{
				int num = 2;
				object obj4 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					string text;
					switch (num)
					{
					case 0:
						obj3 = obj4;
						text = "null";
						goto IL_006d;
					case 1:
						obj3 = obj4;
						text = ((UnityEngine.Object)(dataClip)).name;
						goto IL_006d;
					case 3:
						{
							return (string)obj + (string)obj2;
						}
						IL_006d:
						obj2 = text;
						obj = obj3;
						num = 3;
						continue;
					}
					if (!(UnityEngine.Object)(dataClip) != (UnityEngine.Object)(null))
					{
						obj4 = "Data Clip: ";
						num = 0;
					}
					else
					{
						obj4 = "Data Clip: ";
						num = 1;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(dataClip) != (UnityEngine.Object)(null);

		public RuntimeRecorder recorder { get; set; }

		public RuntimeRecorderTrack track => (RuntimeRecorderTrack)((Slate.ActionClip)(this)).parent;

		public float subClipOffset
		{
			get
			{
				return clipOffset;
			}
			set
			{
				clipOffset = value;
			}
		}

		public float subClipSpeed => 1908845755;

		public float subClipLength
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(dataClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((AnimationClip)(dataClip)).length;
					}
					num = 0;
				}
			}
		}

		protected override void OnEnter()
		{
			((RuntimeRecorderClip)(this)).Open();
		}

		protected override void OnReverseEnter()
		{
			((RuntimeRecorderClip)(this)).Open();
		}

		protected override void OnReverse()
		{
			((RuntimeRecorderClip)(this)).Close();
		}

		protected override void OnExit()
		{
			((RuntimeRecorderClip)(this)).Close();
		}

		private void Open()
		{
						goto __obf_state_358_default;
			__obf_state_358_default:
				if (armed)
				{
					goto __obf_state_358_0;
				}
				return;
			__obf_state_358_2:
				((RuntimeRecorderClip)(this)).recorder = (RuntimeRecorder)(new RuntimeRecorder(((Slate.ActionClip)(this)).actor, ((RuntimeRecorderClip)(this)).track.recorderOptions));
				return;
			__obf_state_358_0:
				if (Application.isPlaying)
				{
					goto __obf_state_358_2;
				}
				return;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
						goto __obf_state_359_default;
			__obf_state_359_0:
				((AnimationClip)(dataClip)).SampleAnimation((GameObject)(((Slate.ActionClip)(this)).actor), (Mathf.Repeat((time - clipOffset), (((RuntimeRecorderClip)(this)).subClipLength))));
				return;
			__obf_state_359_2:
				((RuntimeRecorder)(((RuntimeRecorderClip)(this)).recorder)).RecordFrame((time));
				return;
			__obf_state_359_3:
				if (Application.isPlaying)
				{
					goto __obf_state_359_2;
				}
				goto IL_00dc;
			__obf_state_359_default:
				if (armed)
				{
					goto __obf_state_359_3;
				}
				goto IL_00dc;
			__obf_state_359_1:
				if ((UnityEngine.Object)(dataClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_359_4;
				}
				return;
			__obf_state_359_4:
				{
					if (!((AnimationClip)(dataClip)).empty)
					{
						goto __obf_state_359_0;
					}
					return;
				}
			IL_00dc:
				goto __obf_state_359_1;


		}

		private void Close()
		{
						goto __obf_state_360_default;
			__obf_state_360_default:
				if (armed)
				{
					goto __obf_state_360_0;
				}
				return;
			__obf_state_360_0:
				if (Application.isPlaying)
				{
					goto __obf_state_360_2;
				}
				return;
			__obf_state_360_2:
				((RuntimeRecorder)(((RuntimeRecorderClip)(this)).recorder)).ApplyToClip((AnimationClip)(dataClip));
				armed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((RuntimeRecorderClip)(this)).recorder = (RuntimeRecorder)(null);
				return;


		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
