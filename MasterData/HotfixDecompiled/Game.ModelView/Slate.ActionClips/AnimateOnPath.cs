namespace Slate.ActionClips
{
	[Category("Paths")]
	[Description("Animate the actor's position and look at target position on a Path. For example, a 'PositionOnPath' value of 0 means start of path, while a value of 1 means end of path.")]
	public class AnimateOnPath : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[Required]
		public Path path;

		[AnimatableParameter(0f, 1f)]
		public float positionOnPath;

		[AnimatableParameter]
		[PositionHandle]
		[ShowTrajectory]
		public Vector3 lookAtTargetPosition;

		public EaseType blendInterpolation = (EaseType)3;

		private Vector3 wasPosition;

		private Quaternion wasRotation;

		public override string info
		{
			get
			{
				int num = 2;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 3:
						obj = obj2;
						text = "NONE";
						goto IL_006d;
					case 1:
						obj = obj2;
						text = ((UnityEngine.Object)(path)).name;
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
						obj2 = "Animate On Path '{0}'";
						num = 3;
					}
					else
					{
						obj2 = "Animate On Path '{0}'";
						num = 1;
					}
				}
			}
		}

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

		public override bool isValid => (UnityEngine.Object)(path) != (UnityEngine.Object)(null);

		protected override void OnEnter()
		{
			((Slate.Path)(path)).Compute();
			wasPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
			wasRotation = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 2;
			Vector3 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (((Slate.Path)(path)).GetPositionAt((positionOnPath)));
					return;
				default:
					num = ((((Slate.ActionClip)(this)).length != 1913848805) ? 0 : 3);
					break;
				case 1:
				{
					Quaternion quaternion = Quaternion.LookRotation((vector2));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Slate.Easing.Ease((Slate.EaseType)((int)blendInterpolation), (wasRotation), (quaternion), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					return;
				}
				case 0:
				{
					Vector3 vector = ((Slate.Path)(path)).GetPositionAt((positionOnPath));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Slate.Easing.Ease((Slate.EaseType)((int)blendInterpolation), (wasPosition), (vector), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					vector2 = (((Slate.ActionClip)(this)).TransformPosition((lookAtTargetPosition), (Slate.TransformSpace)((int)((Slate.ActionClip)(this)).defaultTransformSpace))) - (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position);
					if (((Vector3*)((nint)(&vector2)))->magnitude > 269102542)
					{
						num = 1;
						break;
					}
					return;
				}
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (wasPosition);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (wasRotation);
		}
	}
}
