using System.Diagnostics;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay;

public static class DebugTool
{
	private struct DebugBox
	{
		public Vector3 localFrontTopLeft { get; private set; }

		public Vector3 localFrontTopRight { get; private set; }

		public Vector3 localFrontBottomLeft { get; private set; }

		public Vector3 localFrontBottomRight { get; private set; }

		public Vector3 localBackTopLeft => -localFrontBottomRight;

		public Vector3 localBackTopRight => -localFrontBottomLeft;

		public Vector3 localBackBottomLeft => -localFrontTopRight;

		public Vector3 localBackBottomRight => -localFrontTopLeft;

		public Vector3 frontTopLeft => localFrontTopLeft + origin;

		public Vector3 frontTopRight => localFrontTopRight + origin;

		public Vector3 frontBottomLeft => localFrontBottomLeft + origin;

		public Vector3 frontBottomRight => localFrontBottomRight + origin;

		public Vector3 backTopLeft => localBackTopLeft + origin;

		public Vector3 backTopRight => localBackTopRight + origin;

		public Vector3 backBottomLeft => localBackBottomLeft + origin;

		public Vector3 backBottomRight => localBackBottomRight + origin;

		public Vector3 origin { get; private set; }

		public DebugBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation)
			: this(origin, halfExtents)
		{
			Rotate(orientation);
		}

		public DebugBox(Vector3 origin, Vector3 halfExtents)
		{
			localFrontTopLeft = new Vector3(0f - halfExtents.x, halfExtents.y, 0f - halfExtents.z);
			localFrontTopRight = new Vector3(halfExtents.x, halfExtents.y, 0f - halfExtents.z);
			localFrontBottomLeft = new Vector3(0f - halfExtents.x, 0f - halfExtents.y, 0f - halfExtents.z);
			localFrontBottomRight = new Vector3(halfExtents.x, 0f - halfExtents.y, 0f - halfExtents.z);
			this.origin = origin;
		}

		private Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Quaternion rotation)
		{
			Vector3 vector = point - pivot;
			return pivot + rotation * vector;
		}

		public void Rotate(Quaternion orientation)
		{
			localFrontTopLeft = RotatePointAroundPivot(localFrontTopLeft, Vector3.zero, orientation);
			localFrontTopRight = RotatePointAroundPivot(localFrontTopRight, Vector3.zero, orientation);
			localFrontBottomLeft = RotatePointAroundPivot(localFrontBottomLeft, Vector3.zero, orientation);
			localFrontBottomRight = RotatePointAroundPivot(localFrontBottomRight, Vector3.zero, orientation);
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawLine(Vector3 start, Vector3 end, DebugColor color, float duration = 0f, bool depthTest = true)
	{
		Color color2 = TransferColor(color);
		UnityEngine.Debug.DrawLine(start, end, color2, duration, depthTest);
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration = 0f, bool depthTest = true)
	{
		UnityEngine.Debug.DrawLine(start, end, color, duration, depthTest);
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration = 0f, bool depthTest = true)
	{
		UnityEngine.Debug.DrawRay(start, dir, color, duration, depthTest);
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawCapsule(Vector3 start, Vector3 end, float radius, Color color, float duration = 0f, bool depthTest = true)
	{
		Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, end - start);
		for (float num = 0f; num < 360f; num += 30f)
		{
			Vector3 vector = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Vector3.right * radius;
			Vector3 vector2 = quaternion2 * Quaternion.AngleAxis(num + 30f, Vector3.down) * Vector3.right * radius;
			UnityEngine.Debug.DrawLine(start + vector, end + vector, color, duration, depthTest);
			UnityEngine.Debug.DrawLine(start + vector, start + vector2, color, duration, depthTest);
			UnityEngine.Debug.DrawLine(end + vector, end + vector2, color, duration, depthTest);
			for (float num2 = 0f; num2 < 90f; num2 += 15f)
			{
				Vector3 vector3 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(num2, Vector3.back) * Vector3.right * radius;
				Vector3 vector4 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(num2 + 15f, Vector3.back) * Vector3.right * radius;
				UnityEngine.Debug.DrawLine(start + vector3, start + vector4, color, duration, depthTest);
				Vector3 vector5 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(0f - num2, Vector3.back) * Vector3.right * radius;
				Vector3 vector6 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(0f - num2 - 15f, Vector3.back) * Vector3.right * radius;
				UnityEngine.Debug.DrawLine(end + vector5, end + vector6, color, duration, depthTest);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawGizmosCapsule(Vector3 start, Vector3 end, float radius)
	{
		Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, end - start);
		for (float num = 0f; num < 360f; num += 30f)
		{
			Vector3 vector = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Vector3.right * radius;
			Vector3 vector2 = quaternion2 * Quaternion.AngleAxis(num + 30f, Vector3.down) * Vector3.right * radius;
			Gizmos.DrawLine(start + vector, end + vector);
			Gizmos.DrawLine(start + vector, start + vector2);
			Gizmos.DrawLine(end + vector, end + vector2);
			for (float num2 = 0f; num2 < 90f; num2 += 15f)
			{
				Vector3 vector3 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(num2, Vector3.back) * Vector3.right * radius;
				Vector3 vector4 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(num2 + 15f, Vector3.back) * Vector3.right * radius;
				Gizmos.DrawLine(start + vector3, start + vector4);
				Vector3 vector5 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(0f - num2, Vector3.back) * Vector3.right * radius;
				Vector3 vector6 = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Quaternion.AngleAxis(0f - num2 - 15f, Vector3.back) * Vector3.right * radius;
				Gizmos.DrawLine(end + vector5, end + vector6);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawCircle(Vector3 startPos, Vector3 endPos, float radius, Color color, float duration, bool depthTest = true)
	{
		Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, endPos - startPos);
		Vector3 zero = Vector3.zero;
		Vector3 start = Vector3.zero;
		for (float num = 0f; num < 360f; num += 10f)
		{
			Vector3 vector = quaternion2 * Quaternion.AngleAxis(num, Vector3.down) * Vector3.right * radius;
			if (num == 0f)
			{
				start = endPos + vector;
				continue;
			}
			zero = endPos + vector;
			UnityEngine.Debug.DrawLine(start, zero, color, duration, depthTest);
			start = zero;
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Color color, float duration = -1f)
	{
		DebugBox debugBox = new DebugBox(origin, halfExtents, orientation);
		UnityEngine.Debug.DrawLine(debugBox.frontTopLeft, debugBox.frontTopRight, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontTopRight, debugBox.frontBottomRight, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontBottomRight, debugBox.frontBottomLeft, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontBottomLeft, debugBox.frontTopLeft, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.backTopLeft, debugBox.backTopRight, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.backTopRight, debugBox.backBottomRight, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.backBottomRight, debugBox.backBottomLeft, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.backBottomLeft, debugBox.backTopLeft, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontTopLeft, debugBox.backTopLeft, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontTopRight, debugBox.backTopRight, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontBottomRight, debugBox.backBottomRight, color, duration);
		UnityEngine.Debug.DrawLine(debugBox.frontBottomLeft, debugBox.backBottomLeft, color, duration);
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawGizmosSphere(Vector3 center, float radius, Color color, float lifetimer)
	{
		MonoSingleton<DrawGizmos>.Instance.DrawSphereGizmos(center.ToFloat3(), radius, color, lifetimer);
	}

	public static Color TransferColor(DebugColor color)
	{
		return color switch
		{
			DebugColor.kColorcyan => Color.cyan, 
			DebugColor.kColorGrey => Color.grey, 
			DebugColor.kColorGray => Color.gray, 
			DebugColor.kColorMagenta => Color.magenta, 
			DebugColor.kColorRed => Color.red, 
			DebugColor.kColorYellow => Color.yellow, 
			DebugColor.kColorBlack => Color.black, 
			DebugColor.kColorWhite => Color.white, 
			DebugColor.kColorGreen => Color.green, 
			DebugColor.kColorBlue => Color.blue, 
			_ => Color.blue, 
		};
	}
}
