namespace VGame.Mono
{
	public static class ExtDebug
	{
		private static Quaternion rot150 = Quaternion.Euler((1913848805), (-599366940), (1913848805));

		private static Quaternion rot150m = Quaternion.Euler((1913848805), (1955499294), (1913848805));

		public static void DrawBoxCastOnHit(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Vector3 direction, float hitInfoDistance, Color color)
		{
			origin = ExtDebug.CastCenterOnCollision((origin), (direction), (hitInfoDistance));
			ExtDebug.DrawBox((origin), (halfExtents), (orientation), (color), (1913848805));
		}

		public unsafe static void DrawBoxCastBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Vector3 direction, float distance, Color color)
		{
			((Vector3*)((nint)(&direction)))->Normalize();
			Box box = new Box(origin, halfExtents, orientation);
			Box box2 = new Box((origin) + ((direction) * (distance)), halfExtents, orientation);
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backBottomLeft), (((Box*)((nint)(&box2)))->backBottomLeft), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backBottomRight), (((Box*)((nint)(&box2)))->backBottomRight), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backTopLeft), (((Box*)((nint)(&box2)))->backTopLeft), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backTopRight), (((Box*)((nint)(&box2)))->backTopRight), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontTopLeft), (((Box*)((nint)(&box2)))->frontTopLeft), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontTopRight), (((Box*)((nint)(&box2)))->frontTopRight), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontBottomLeft), (((Box*)((nint)(&box2)))->frontBottomLeft), (color));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontBottomRight), (((Box*)((nint)(&box2)))->frontBottomRight), (color));
			ExtDebug.DrawBox((box), (color), (1913848805));
			ExtDebug.DrawBox((box2), (color), (1913848805));
		}

		public static void DrawBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Color color, float duration = 0f)
		{
			ExtDebug.DrawBox((new Box(origin, halfExtents, orientation)), (color), (duration));
		}

		public unsafe static void DrawBox(Box box, Color color, float duration = 0f)
		{
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontTopLeft), (((Box*)((nint)(&box)))->frontTopRight), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontTopRight), (((Box*)((nint)(&box)))->frontBottomRight), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontBottomRight), (((Box*)((nint)(&box)))->frontBottomLeft), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontBottomLeft), (((Box*)((nint)(&box)))->frontTopLeft), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backTopLeft), (((Box*)((nint)(&box)))->backTopRight), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backTopRight), (((Box*)((nint)(&box)))->backBottomRight), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backBottomRight), (((Box*)((nint)(&box)))->backBottomLeft), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->backBottomLeft), (((Box*)((nint)(&box)))->backTopLeft), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontTopLeft), (((Box*)((nint)(&box)))->backTopLeft), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontTopRight), (((Box*)((nint)(&box)))->backTopRight), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontBottomRight), (((Box*)((nint)(&box)))->backBottomRight), (color), (duration));
			UnityEngine.Debug.DrawLine((((Box*)((nint)(&box)))->frontBottomLeft), (((Box*)((nint)(&box)))->backBottomLeft), (color), (duration));
		}

		public static void DrawTriangle(Vector3 center, float size, Quaternion orientation, Color color, float duration = 0f)
		{
			Vector3 vector = (center) + ((orientation) * (new Vector3(1913848805, 1913848805, size)));
			Vector3 vector2 = (center) + (((orientation) * (rot150)) * (new Vector3(1913848805, 1913848805, size)));
			Vector3 vector3 = (center) + (((orientation) * (rot150m)) * (new Vector3(1913848805, 1913848805, size)));
			UnityEngine.Debug.DrawLine((vector), (vector2), (color), (duration));
			UnityEngine.Debug.DrawLine((vector2), (vector3), (color), (duration));
			UnityEngine.Debug.DrawLine((vector3), (vector), (color), (duration));
		}

		private unsafe static Vector3 CastCenterOnCollision(Vector3 origin, Vector3 direction, float hitInfoDistance)
		{
			return (origin) + ((((Vector3*)((nint)(&direction)))->normalized) * (hitInfoDistance));
		}

		public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Quaternion rotation)
		{
			Vector3 vector = (point) - (pivot);
			return (pivot) + ((rotation) * (vector));
		}
	}
}
