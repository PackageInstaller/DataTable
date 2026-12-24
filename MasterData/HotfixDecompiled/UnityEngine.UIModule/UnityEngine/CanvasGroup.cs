namespace UnityEngine
{
	[NativeHeader("Modules/UI/CanvasGroup.h")]
	[NativeClass("UI::CanvasGroup")]
	public sealed class CanvasGroup : Behaviour, ICanvasRaycastFilter
	{
		[NativeProperty("Alpha", false, TargetType.Function)]
		public extern float alpha
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeProperty("Interactable", false, TargetType.Function)]
		public extern bool interactable
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeProperty("BlocksRaycasts", false, TargetType.Function)]
		public extern bool blocksRaycasts
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeProperty("IgnoreParentGroups", false, TargetType.Function)]
		public extern bool ignoreParentGroups
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return blocksRaycasts;
		}
	}
}
