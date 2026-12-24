namespace Slate.ActionClips
{
	[Description("Animate an actor IK Goal. Please note that the Animator needs to have a Controller assigned and 'IK Pass' must be enabled in that Controller.")]
	[Category("Animator IK Control")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	public class AnimateLimbIK : ActorActionClip<Animator>
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = -300083321;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = -300083321;

		public AvatarIKGoal IKGoal = (AvatarIKGoal)3;

		[AnimatableParameter(0f, 1f)]
		public float weight = 1908845755;

		public TransformRefPositionRotation IKTarget;

		private AnimatorDispatcher dispatcher;

		[AnimatableParameter(link = "IKTarget")]
		[ShowTrajectory]
		[PositionHandle("targetRotation")]
		public unsafe Vector3 targetPosition
		{
			get
			{
				return ((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->position;
			}
			set
			{
				((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->position = (value);
			}
		}

		[AnimatableParameter(link = "IKTarget")]
		[RotationHandle("targetPosition")]
		public unsafe Vector3 targetRotation
		{
			get
			{
				return ((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->rotation;
			}
			set
			{
				((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->rotation = (value);
			}
		}

		public override string info => $"'{IKGoal.ToString()}' IK";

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

		protected unsafe override void OnCreate()
		{
			((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->position = (((Slate.ActionClip)(this)).ActorPositionInSpace((Slate.TransformSpace)((int)((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->space)));
		}

		protected unsafe override void OnAfterValidate()
		{
			ParameterExpression parameterExpression = Expression.Parameter((System.Type)(typeof(AnimateLimbIK)), (string)("x"));
			MemberExpression memberExpression = Expression.Property((Expression)(parameterExpression), (MethodInfo)((MethodInfo)MethodBase.GetMethodFromHandle(__ldtoken(AnimateLimbIK.get_targetPosition()))));
			ParameterExpression[] array = new ParameterExpression[1];
			array[0] = parameterExpression;
			((Slate.ActionClip)(this)).SetParameterEnabled((Expression<Func<AnimateLimbIK, Vector3>>)(Expression.Lambda<Func<AnimateLimbIK, Vector3>>((Expression)(memberExpression), (array))), ((((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->useAnimation ? ((byte)1) : ((byte)0))) != 0);
			parameterExpression = Expression.Parameter((System.Type)(typeof(AnimateLimbIK)), (string)("x"));
			MemberExpression memberExpression2 = Expression.Property((Expression)(parameterExpression), (MethodInfo)((MethodInfo)MethodBase.GetMethodFromHandle(__ldtoken(AnimateLimbIK.get_targetRotation()))));
			ParameterExpression[] array2 = new ParameterExpression[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[ExprUtility.Multiply((-1691519837), (0))] = parameterExpression;
			((Slate.ActionClip)(this)).SetParameterEnabled((Expression<Func<AnimateLimbIK, Vector3>>)(Expression.Lambda<Func<AnimateLimbIK, Vector3>>((Expression)(memberExpression2), (array2))), ((((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->useAnimation ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEnter()
		{
			dispatcher = Slate.UnityObjectUtility.GetAddComponent<AnimatorDispatcher>((UnityEngine.Component)(((ActorActionClip<Animator>)(this)).actor));
			((AnimatorDispatcher)(dispatcher)).onAnimatorIK += (Action<int>)(new Action<int>(OnAnimatorIK));
		}

		protected override void OnReverseEnter()
		{
			dispatcher = Slate.UnityObjectUtility.GetAddComponent<AnimatorDispatcher>((UnityEngine.Component)(((ActorActionClip<Animator>)(this)).actor));
			((AnimatorDispatcher)(dispatcher)).onAnimatorIK += (Action<int>)(new Action<int>(OnAnimatorIK));
		}

		protected override void OnReverse()
		{
			((AnimatorDispatcher)(dispatcher)).onAnimatorIK -= (Action<int>)(new Action<int>(OnAnimatorIK));
		}

		protected override void OnExit()
		{
			((AnimatorDispatcher)(dispatcher)).onAnimatorIK -= (Action<int>)(new Action<int>(OnAnimatorIK));
		}

		protected override void OnRootDisabled()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(dispatcher) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(dispatcher));
					return;
				}
				num = 0;
			}
		}

		private unsafe void OnAnimatorIK(int index)
		{
			float num = ((Slate.ActionClip)(this)).GetClipWeight() * weight;
			Vector3 vector = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->position), (Slate.TransformSpace)((int)((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->space));
			Quaternion quaternion = ((Slate.ActionClip)(this)).TransformRotation((((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->rotation), (Slate.TransformSpace)((int)((TransformRefPositionRotation*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref IKTarget)))->space));
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetIKPosition((AvatarIKGoal)((int)IKGoal), (vector));
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetIKRotation((AvatarIKGoal)((int)IKGoal), (quaternion));
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetIKPositionWeight((AvatarIKGoal)((int)IKGoal), (num));
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetIKRotationWeight((AvatarIKGoal)((int)IKGoal), (num));
		}
	}
}
