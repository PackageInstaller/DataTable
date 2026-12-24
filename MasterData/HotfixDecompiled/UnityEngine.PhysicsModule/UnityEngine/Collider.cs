namespace UnityEngine
{
	[RequiredByNativeCode]
	[NativeHeader("Modules/Physics/Collider.h")]
	[RequireComponent(typeof(Transform))]
	public class Collider : Component
	{
		public extern bool enabled
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Rigidbody attachedRigidbody
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("GetRigidbody")]
			get;
		}

		public extern ArticulationBody attachedArticulationBody
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("GetArticulationBody")]
			get;
		}

		public extern bool isTrigger
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float contactOffset
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public Bounds bounds
		{
			get
			{
				get_bounds_Injected(out var ret);
				return ret;
			}
		}

		public extern bool hasModifiableContacts
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool providesContacts
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int layerOverridePriority
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public LayerMask excludeLayers
		{
			get
			{
				get_excludeLayers_Injected(out var ret);
				return ret;
			}
			set
			{
				set_excludeLayers_Injected(ref value);
			}
		}

		public LayerMask includeLayers
		{
			get
			{
				get_includeLayers_Injected(out var ret);
				return ret;
			}
			set
			{
				set_includeLayers_Injected(ref value);
			}
		}

		[NativeMethod("Material")]
		public extern PhysicMaterial sharedMaterial
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern PhysicMaterial material
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("GetClonedMaterial")]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("SetMaterial")]
			set;
		}

		public Vector3 ClosestPoint(Vector3 position)
		{
			ClosestPoint_Injected(ref position, out var ret);
			return ret;
		}

		private RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit)
		{
			Raycast_Injected(ref ray, maxDistance, ref hasHit, out var ret);
			return ret;
		}

		public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance)
		{
			bool hasHit = false;
			hitInfo = Raycast(ray, maxDistance, ref hasHit);
			return hasHit;
		}

		[NativeName("ClosestPointOnBounds")]
		private void Internal_ClosestPointOnBounds(Vector3 point, ref Vector3 outPos, ref float distance)
		{
			Internal_ClosestPointOnBounds_Injected(ref point, ref outPos, ref distance);
		}

		public Vector3 ClosestPointOnBounds(Vector3 position)
		{
			float distance = 0f;
			Vector3 outPos = Vector3.zero;
			Internal_ClosestPointOnBounds(position, ref outPos, ref distance);
			return outPos;
		}

		[MethodImpl((MethodImplOptions)4096)]
		private extern void ClosestPoint_Injected(ref Vector3 position, out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_bounds_Injected(out Bounds ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_excludeLayers_Injected(out LayerMask ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_excludeLayers_Injected(ref LayerMask value);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_includeLayers_Injected(out LayerMask ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_includeLayers_Injected(ref LayerMask value);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void Raycast_Injected(ref Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void Internal_ClosestPointOnBounds_Injected(ref Vector3 point, ref Vector3 outPos, ref float distance);
	}
}
