using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening;

public static class DOTweenModulePhysics
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass0_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOMove_003Eb__0()
		{
			return target.position;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass1_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOMoveX_003Eb__0()
		{
			return target.position;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass2_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOMoveY_003Eb__0()
		{
			return target.position;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOMoveZ_003Eb__0()
		{
			return target.position;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass4_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Quaternion _003CDORotate_003Eb__0()
		{
			return target.rotation;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass5_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Quaternion _003CDOLookAt_003Eb__0()
		{
			return target.rotation;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public Rigidbody target;

		public float startPosY;

		public bool offsetYSet;

		public float offsetY;

		public Sequence s;

		public Vector3 endValue;

		public Tween yTween;

		public _003C_003Ec__DisplayClass6_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOJump_003Eb__0()
		{
			return target.position;
		}

		internal void _003CDOJump_003Eb__1()
		{
			startPosY = target.position.y;
		}

		internal Vector3 _003CDOJump_003Eb__2()
		{
			return target.position;
		}

		internal Vector3 _003CDOJump_003Eb__3()
		{
			return target.position;
		}

		internal void _003CDOJump_003Eb__4()
		{
			if (!offsetYSet)
			{
				offsetYSet = true;
				offsetY = (s.isRelative ? endValue.y : (endValue.y - startPosY));
			}
			Vector3 position = target.position;
			position.y += DOVirtual.EasedValue(0f, offsetY, yTween.ElapsedPercentage(), Ease.OutQuad);
			target.MovePosition(position);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass7_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOPath_003Eb__0()
		{
			return target.position;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public Transform trans;

		public Rigidbody target;

		public _003C_003Ec__DisplayClass8_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOLocalPath_003Eb__0()
		{
			return trans.localPosition;
		}

		internal void _003CDOLocalPath_003Eb__1(Vector3 x)
		{
			target.MovePosition((trans.parent == null) ? x : trans.parent.TransformPoint(x));
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Rigidbody target;

		public _003C_003Ec__DisplayClass9_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOPath_003Eb__0()
		{
			return target.position;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public Transform trans;

		public Rigidbody target;

		public _003C_003Ec__DisplayClass10_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOLocalPath_003Eb__0()
		{
			return trans.localPosition;
		}

		internal void _003CDOLocalPath_003Eb__1(Vector3 x)
		{
			target.MovePosition((trans.parent == null) ? x : trans.parent.TransformPoint(x));
		}
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOMove(this Rigidbody target, Vector3 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveX(this Rigidbody target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, new Vector3(endValue, 0f, 0f), duration);
		tweenerCore.SetOptions(AxisConstraint.X, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveY(this Rigidbody target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, new Vector3(0f, endValue, 0f), duration);
		tweenerCore.SetOptions(AxisConstraint.Y, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveZ(this Rigidbody target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, new Vector3(0f, 0f, endValue), duration);
		tweenerCore.SetOptions(AxisConstraint.Z, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DORotate(this Rigidbody target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.rotation, CS_0024_003C_003E8__locals4.target.MoveRotation, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		tweenerCore.plugOptions.rotateMode = mode;
		return tweenerCore;
	}

	public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DOLookAt(this Rigidbody target, Vector3 towards, float duration, AxisConstraint axisConstraint = AxisConstraint.None, Vector3? up = null)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.rotation, CS_0024_003C_003E8__locals4.target.MoveRotation, towards, duration).SetTarget(CS_0024_003C_003E8__locals4.target).SetSpecialStartupMode(SpecialStartupMode.SetLookAt);
		tweenerCore.plugOptions.axisConstraint = axisConstraint;
		tweenerCore.plugOptions.up = ((!up.HasValue) ? Vector3.up : up.Value);
		return tweenerCore;
	}

	public static Sequence DOJump(this Rigidbody target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals33 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals33.target = target;
		CS_0024_003C_003E8__locals33.endValue = endValue;
		if (numJumps < 1)
		{
			numJumps = 1;
		}
		CS_0024_003C_003E8__locals33.startPosY = 0f;
		CS_0024_003C_003E8__locals33.offsetY = -1f;
		CS_0024_003C_003E8__locals33.offsetYSet = false;
		CS_0024_003C_003E8__locals33.s = DOTween.Sequence();
		CS_0024_003C_003E8__locals33.yTween = DOTween.To(() => CS_0024_003C_003E8__locals33.target.position, CS_0024_003C_003E8__locals33.target.MovePosition, new Vector3(0f, jumpPower, 0f), duration / (float)(numJumps * 2)).SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad)
			.SetRelative()
			.SetLoops(numJumps * 2, LoopType.Yoyo)
			.OnStart(() =>
			{
				CS_0024_003C_003E8__locals33.startPosY = CS_0024_003C_003E8__locals33.target.position.y;
			});
		CS_0024_003C_003E8__locals33.s.Append(DOTween.To(() => CS_0024_003C_003E8__locals33.target.position, CS_0024_003C_003E8__locals33.target.MovePosition, new Vector3(CS_0024_003C_003E8__locals33.endValue.x, 0f, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear)).Join(DOTween.To(() => CS_0024_003C_003E8__locals33.target.position, CS_0024_003C_003E8__locals33.target.MovePosition, new Vector3(0f, 0f, CS_0024_003C_003E8__locals33.endValue.z), duration).SetOptions(AxisConstraint.Z, snapping).SetEase(Ease.Linear)).Join(CS_0024_003C_003E8__locals33.yTween)
			.SetTarget(CS_0024_003C_003E8__locals33.target)
			.SetEase(DOTween.defaultEaseType);
		CS_0024_003C_003E8__locals33.yTween.OnUpdate(() =>
		{
			if (!CS_0024_003C_003E8__locals33.offsetYSet)
			{
				CS_0024_003C_003E8__locals33.offsetYSet = true;
				CS_0024_003C_003E8__locals33.offsetY = (CS_0024_003C_003E8__locals33.s.isRelative ? CS_0024_003C_003E8__locals33.endValue.y : (CS_0024_003C_003E8__locals33.endValue.y - CS_0024_003C_003E8__locals33.startPosY));
			}
			Vector3 position = CS_0024_003C_003E8__locals33.target.position;
			position.y += DOVirtual.EasedValue(0f, CS_0024_003C_003E8__locals33.offsetY, CS_0024_003C_003E8__locals33.yTween.ElapsedPercentage(), Ease.OutQuad);
			CS_0024_003C_003E8__locals33.target.MovePosition(position);
		});
		return CS_0024_003C_003E8__locals33.s;
	}

	public static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = null)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals4.target = target;
		if (resolution < 1)
		{
			resolution = 1;
		}
		TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To(PathPlugin.Get(), () => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, new Path(pathType, path, resolution, gizmoColor), duration).SetTarget(CS_0024_003C_003E8__locals4.target).SetUpdate(UpdateType.Fixed);
		tweenerCore.plugOptions.isRigidbody = true;
		tweenerCore.plugOptions.mode = pathMode;
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = null)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals8.target = target;
		if (resolution < 1)
		{
			resolution = 1;
		}
		CS_0024_003C_003E8__locals8.trans = CS_0024_003C_003E8__locals8.target.transform;
		TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To(PathPlugin.Get(), () => CS_0024_003C_003E8__locals8.trans.localPosition, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals8.target.MovePosition((CS_0024_003C_003E8__locals8.trans.parent == null) ? x : CS_0024_003C_003E8__locals8.trans.parent.TransformPoint(x));
		}, new Path(pathType, path, resolution, gizmoColor), duration).SetTarget(CS_0024_003C_003E8__locals8.target).SetUpdate(UpdateType.Fixed);
		tweenerCore.plugOptions.isRigidbody = true;
		tweenerCore.plugOptions.mode = pathMode;
		tweenerCore.plugOptions.useLocalPosition = true;
		return tweenerCore;
	}

	internal static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To(PathPlugin.Get(), () => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, path, duration).SetTarget(CS_0024_003C_003E8__locals4.target);
		tweenerCore.plugOptions.isRigidbody = true;
		tweenerCore.plugOptions.mode = pathMode;
		return tweenerCore;
	}

	internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals8.target = target;
		CS_0024_003C_003E8__locals8.trans = CS_0024_003C_003E8__locals8.target.transform;
		TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To(PathPlugin.Get(), () => CS_0024_003C_003E8__locals8.trans.localPosition, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals8.target.MovePosition((CS_0024_003C_003E8__locals8.trans.parent == null) ? x : CS_0024_003C_003E8__locals8.trans.parent.TransformPoint(x));
		}, path, duration).SetTarget(CS_0024_003C_003E8__locals8.target);
		tweenerCore.plugOptions.isRigidbody = true;
		tweenerCore.plugOptions.mode = pathMode;
		tweenerCore.plugOptions.useLocalPosition = true;
		return tweenerCore;
	}
}
