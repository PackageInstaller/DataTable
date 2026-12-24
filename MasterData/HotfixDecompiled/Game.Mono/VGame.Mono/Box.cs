namespace VGame.Mono
{
	public struct Box
	{
		public Vector3 _halfExtents;

		public Quaternion _rotation;

		public Transform _transform;

		public Vector3 localFrontTopLeft { get; private set; }

		public Vector3 localFrontTopRight { get; private set; }

		public Vector3 localFrontBottomLeft { get; private set; }

		public Vector3 localFrontBottomRight { get; private set; }

		public unsafe Vector3 localBackTopLeft => -(((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomRight);

		public unsafe Vector3 localBackTopRight => -(((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomLeft);

		public unsafe Vector3 localBackBottomLeft => -(((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopRight);

		public unsafe Vector3 localBackBottomRight => -(((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopLeft);

		public unsafe Vector3 frontTopLeft => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopLeft) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 frontTopRight => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopRight) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 frontBottomLeft => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomLeft) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 frontBottomRight => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomRight) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 backTopLeft => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localBackTopLeft) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 backTopRight => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localBackTopRight) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 backBottomLeft => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localBackBottomLeft) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public unsafe Vector3 backBottomRight => (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localBackBottomRight) + (((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin);

		public Vector3 origin { get; private set; }

		public unsafe Box(Vector3 origin, Vector3 halfExtents, Quaternion orientation)
			: this(origin, halfExtents)
		{
			_rotation = orientation;
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Rotate((orientation));
		}

		public unsafe Box(Vector3 origin, Vector3 halfExtents)
		{
			_halfExtents = halfExtents;
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopLeft = (new Vector3(ExprUtility.Negate((halfExtents.x)), halfExtents.y, ExprUtility.Negate((halfExtents.z))));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopRight = (new Vector3(halfExtents.x, halfExtents.y, 0f - halfExtents.z));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomLeft = (new Vector3(ExprUtility.Negate((halfExtents.x)), ExprUtility.Negate((halfExtents.y)), ExprUtility.Negate((halfExtents.z))));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomRight = (new Vector3(halfExtents.x, 0f - halfExtents.y, ExprUtility.Negate((halfExtents.z))));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->origin = (origin);
			_rotation = Quaternion.identity;
			_transform = null;
		}

		public unsafe void Rotate(Quaternion orientation)
		{
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopLeft = (ExtDebug.RotatePointAroundPivot((((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopLeft), (Vector3.zero), (orientation)));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopRight = (ExtDebug.RotatePointAroundPivot((((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontTopRight), (Vector3.zero), (orientation)));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomLeft = (ExtDebug.RotatePointAroundPivot((((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomLeft), (Vector3.zero), (orientation)));
			((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomRight = (ExtDebug.RotatePointAroundPivot((((Box*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->localFrontBottomRight), (Vector3.zero), (orientation)));
		}
	}
}
