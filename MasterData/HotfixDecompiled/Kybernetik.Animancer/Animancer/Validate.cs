namespace Animancer
{
	public static class Validate
	{
		public enum Value
		{
			Any,
			ZeroToOne,
			IsNotNegative,
			IsFinite,
			IsFiniteOrNaN
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void Disable(this OptionalWarning type)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void Enable(this OptionalWarning type)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void SetEnabled(this OptionalWarning type, bool enable)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		[HideInCallstack]
		public static void Log(this OptionalWarning type, string message, object context = null)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertAnimationClip(AnimationClip clip, bool throwIfNull, string operation)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertGraph(AnimancerNode node, AnimancerGraph graph)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertPlayable(AnimancerNode node)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertCanRemoveChild(AnimancerState state, IList<AnimancerState> childStates, int childCount)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertSetWeight(AnimancerNode node, float weight)
		{
		}

		public static void ValueRule(ref float value, Value rule)
		{
			switch (rule)
			{
			case Value.ZeroToOne:
				if (!(value >= 0f))
				{
					value = 0f;
				}
				else if (value > 1f)
				{
					value = 1f;
				}
				break;
			case Value.IsNotNegative:
				if (!(value >= 0f))
				{
					value = 0f;
				}
				break;
			case Value.IsFinite:
				if (float.IsNaN(value))
				{
					value = 0f;
				}
				else if (float.IsPositiveInfinity(value))
				{
					value = float.MaxValue;
				}
				else if (float.IsNegativeInfinity(value))
				{
					value = float.MinValue;
				}
				break;
			case Value.IsFiniteOrNaN:
				if (float.IsPositiveInfinity(value))
				{
					value = float.MaxValue;
				}
				else if (float.IsNegativeInfinity(value))
				{
					value = float.MinValue;
				}
				break;
			}
		}
	}
}
