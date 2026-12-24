namespace UnityEngine
{
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
	public sealed class Rigidbody2D : Component
	{
		public Vector2 position
		{
			get
			{
				get_position_Injected(out var ret);
				return ret;
			}
			set
			{
				set_position_Injected(ref value);
			}
		}

		public extern float rotation
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public Vector2 velocity
		{
			get
			{
				get_velocity_Injected(out var ret);
				return ret;
			}
			set
			{
				set_velocity_Injected(ref value);
			}
		}

		public extern float mass
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern float gravityScale
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern RigidbodyType2D bodyType
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("SetBodyType_Binding")]
			set;
		}

		public bool isKinematic
		{
			set
			{
				bodyType = (value ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic);
			}
		}

		public void MovePosition(Vector2 position)
		{
			MovePosition_Injected(ref position);
		}

		public void MoveRotation(float angle)
		{
			MoveRotation_Angle(angle);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("MoveRotation")]
		private extern void MoveRotation_Angle(float angle);

		[MethodImpl((MethodImplOptions)4096)]
		internal extern void SetDragBehaviour(bool dragged);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_position_Injected(out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_position_Injected(ref Vector2 value);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void MovePosition_Injected(ref Vector2 position);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_velocity_Injected(out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_velocity_Injected(ref Vector2 value);
	}
}
