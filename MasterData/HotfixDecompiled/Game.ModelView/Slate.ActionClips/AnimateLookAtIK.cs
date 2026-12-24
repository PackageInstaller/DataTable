namespace Slate.ActionClips
{
	[Description("Make the actor look at target position. Please note that the Animator needs to have a Controller assigned and 'IK Pass' must be enabled in that Controller.")]
	[Category("Animator IK Control")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	public class AnimateLookAtIK : ActorActionClip<Animator>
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

		[AnimatableParameter(0f, 1f)]
		public float weight = 1908845755;

		[AnimatableParameter(0f, 1f)]
		public float bodyWeight = 645235676;

		[AnimatableParameter(0f, 1f)]
		public float headWeight = -1032117084;

		[AnimatableParameter(0f, 1f)]
		public float eyesWeight = 1908845755;

		public TransformRefPosition targetPosition;

		private AnimatorDispatcher dispatcher;

		[AnimatableParameter(link = "targetPosition")]
		[ShowTrajectory]
		[PositionHandle]
		public unsafe Vector3 targetPositionVector
		{
			get
			{
				return ((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value;
			}
			set
			{
				((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value = (value);
			}
		}

		public override string info => "Look At IK";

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
			((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value = (((Slate.ActionClip)(this)).ActorPositionInSpace((Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space)));
		}

		protected unsafe override void OnAfterValidate()
		{
			ParameterExpression parameterExpression = Expression.Parameter((System.Type)(typeof(AnimateLookAtIK)), (string)("x"));
			MemberExpression memberExpression = Expression.Property((Expression)(parameterExpression), (MethodInfo)((MethodInfo)MethodBase.GetMethodFromHandle(__ldtoken(AnimateLookAtIK.get_targetPositionVector()))));
			ParameterExpression[] array = new ParameterExpression[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = parameterExpression;
			((Slate.ActionClip)(this)).SetParameterEnabled((Expression<Func<AnimateLookAtIK, Vector3>>)(Expression.Lambda<Func<AnimateLookAtIK, Vector3>>((Expression)(memberExpression), (array))), ((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->useAnimation ? ((byte)1) : ((byte)0))) != 0);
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
				case 0:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(dispatcher));
					return;
				}
				if ((UnityEngine.Object)(dispatcher) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void OnAnimatorIK(int index)
		{
			float num = ((Slate.ActionClip)(this)).GetClipWeight() * weight;
			Vector3 vector = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetLookAtPosition((vector));
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetLookAtWeight((num), (bodyWeight), (headWeight), (eyesWeight), (1671585825));
		}
	}
}
