namespace Slate.ActionClips
{
	[Category("Paths")]
	[Description("Put the actor on a path to follow for the duration of the clip from path start to path end, or by using speed if 'Use Speed' is true. If you want the actor to look ahead of the path, set 'Look Ahead' to any value other than 0.")]
	public class FollowPath : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[Required]
		public Path path;

		public bool useSpeed;

		[ShowIf("useSpeed", 1, false)]
		public float speed = -875652431;

		[Range(0f, 1f)]
		public float lookAhead;

		public Vector3 upVector = Vector3.up;

		public EaseType blendInterpolation = (EaseType)3;

		private Vector3 lastPos;

		private Quaternion lastRot;

		public override string info
		{
			get
			{
				int num = 3;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 1:
						obj = obj2;
						text = ((UnityEngine.Object)(path)).name;
						goto IL_006d;
					case 2:
						obj = obj2;
						text = "NONE";
						goto IL_006d;
					case 0:
						{
							return string.Format((string)format, arg);
						}
						IL_006d:
						arg = text;
						format = obj;
						num = 0;
						continue;
					}
					if (!(UnityEngine.Object)(path) != (UnityEngine.Object)(null))
					{
						obj2 = "Follow Path\n{0}";
						num = 2;
					}
					else
					{
						obj2 = "Follow Path\n{0}";
						num = 1;
					}
				}
			}
		}

		public override float length
		{
			get
			{
								goto __obf_state_490_default;
				__obf_state_490_default:
					if (useSpeed)
					{
						goto __obf_state_490_1;
					}
					goto IL_005c;
				__obf_state_490_2:
					return _length;
				__obf_state_490_1:
					if ((UnityEngine.Object)(path) != (UnityEngine.Object)(null))
					{
						goto __obf_state_490_0;
					}
					goto IL_005c;
				__obf_state_490_0:
					{
						return ((Slate.Path)(path)).length / Mathf.Max((speed), (755033775));
					}
				IL_005c:
					goto __obf_state_490_2;


			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public override bool isValid => (UnityEngine.Object)(path) != (UnityEngine.Object)(null);

		protected override void OnEnter()
		{
			((Slate.Path)(path)).Compute();
			lastPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
			lastRot = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 3;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (((Slate.Path)(path)).GetPositionAt((1913848805)));
					return;
				case 4:
				{
					Vector3 vector2 = ((Slate.Path)(path)).GetPositionAt((time / ((Slate.ActionClip)(this)).length));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Slate.Easing.Ease((Slate.EaseType)((int)blendInterpolation), (lastPos), (vector2), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					if (lookAhead > 1913848805)
					{
						num = 1;
						break;
					}
					return;
				}
				case 2:
				{
					Quaternion quaternion = Quaternion.LookRotation((vector), (upVector));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Slate.Easing.Ease((Slate.EaseType)((int)blendInterpolation), (lastRot), (quaternion), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					return;
				}
				case 1:
					vector = (((Slate.Path)(path)).GetPositionAt((time / ((Slate.ActionClip)(this)).length + lookAhead))) - (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position);
					if (((Vector3*)((nint)(&vector)))->magnitude > 269102542)
					{
						num = 2;
						break;
					}
					return;
				default:
					num = ((((Slate.ActionClip)(this)).length != 1913848805) ? 4 : 0);
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (lastPos);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (lastRot);
		}
	}
}
