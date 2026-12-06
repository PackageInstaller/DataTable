using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins;
using UnityEngine;

namespace DG.Tweening;

public static class DOTweenProShortcuts
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Transform target;

		public _003C_003Ec__DisplayClass1_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOSpiral_003Eb__0()
		{
			return target.localPosition;
		}

		internal void _003CDOSpiral_003Eb__1(Vector3 x)
		{
			target.localPosition = x;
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

		internal Vector3 _003CDOSpiral_003Eb__0()
		{
			return target.position;
		}
	}

	static DOTweenProShortcuts()
	{
		new SpiralPlugin();
	}

	public static Tweener DOSpiral(this Transform target, float duration, Vector3? axis = null, SpiralMode mode = SpiralMode.Expand, float speed = 1f, float frequency = 10f, float depth = 0f, bool snapping = false)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.target = target;
		if (Mathf.Approximately(speed, 0f))
		{
			speed = 1f;
		}
		if (!axis.HasValue || axis == Vector3.zero)
		{
			axis = Vector3.forward;
		}
		TweenerCore<Vector3, Vector3, SpiralOptions> tweenerCore = DOTween.To(SpiralPlugin.Get(), () => CS_0024_003C_003E8__locals4.target.localPosition, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.localPosition = x;
		}, axis.Value, duration).SetTarget(CS_0024_003C_003E8__locals4.target);
		tweenerCore.plugOptions.mode = mode;
		tweenerCore.plugOptions.speed = speed;
		tweenerCore.plugOptions.frequency = frequency;
		tweenerCore.plugOptions.depth = depth;
		tweenerCore.plugOptions.snapping = snapping;
		return tweenerCore;
	}

	public static Tweener DOSpiral(this Rigidbody target, float duration, Vector3? axis = null, SpiralMode mode = SpiralMode.Expand, float speed = 1f, float frequency = 10f, float depth = 0f, bool snapping = false)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals4.target = target;
		if (Mathf.Approximately(speed, 0f))
		{
			speed = 1f;
		}
		if (!axis.HasValue || axis == Vector3.zero)
		{
			axis = Vector3.forward;
		}
		TweenerCore<Vector3, Vector3, SpiralOptions> tweenerCore = DOTween.To(SpiralPlugin.Get(), () => CS_0024_003C_003E8__locals4.target.position, CS_0024_003C_003E8__locals4.target.MovePosition, axis.Value, duration).SetTarget(CS_0024_003C_003E8__locals4.target);
		tweenerCore.plugOptions.mode = mode;
		tweenerCore.plugOptions.speed = speed;
		tweenerCore.plugOptions.frequency = frequency;
		tweenerCore.plugOptions.depth = depth;
		tweenerCore.plugOptions.snapping = snapping;
		return tweenerCore;
	}
}
