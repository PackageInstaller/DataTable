namespace UnityEngine
{
	[NativeHeader("Modules/Physics/CharacterController.h")]
	public class CharacterController : Collider
	{
		public Vector3 velocity
		{
			get
			{
				get_velocity_Injected(out var ret);
				return ret;
			}
		}

		public extern bool isGrounded
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("IsGrounded")]
			get;
		}

		public extern CollisionFlags collisionFlags
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern float radius
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float height
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public Vector3 center
		{
			get
			{
				get_center_Injected(out var ret);
				return ret;
			}
			set
			{
				set_center_Injected(ref value);
			}
		}

		public extern float slopeLimit
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float stepOffset
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float skinWidth
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float minMoveDistance
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool detectCollisions
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool enableOverlapRecovery
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public bool SimpleMove(Vector3 speed)
		{
			return SimpleMove_Injected(ref speed);
		}

		public CollisionFlags Move(Vector3 motion)
		{
			return Move_Injected(ref motion);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private extern bool SimpleMove_Injected(ref Vector3 speed);

		[MethodImpl((MethodImplOptions)4096)]
		private extern CollisionFlags Move_Injected(ref Vector3 motion);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_velocity_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_center_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_center_Injected(ref Vector3 value);
	}
}
