namespace UnityEngine.Rendering
{
	[NativeType(Header = "Runtime/2D/Sorting/SortingGroup.h")]
	[RequireComponent(typeof(Transform))]
	public sealed class SortingGroup : Behaviour
	{
		[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
		internal static extern int invalidSortingGroupID
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern int sortingLayerID
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int sortingOrder
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
		internal static extern SortingGroup GetSortingGroupByIndex(int index);
	}
}
