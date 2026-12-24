namespace UnityEngine
{
	internal readonly struct RenderInstancedDataLayout
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly int <size>k__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private readonly int <offsetObjectToWorld>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly int <offsetPrevObjectToWorld>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly int <offsetRenderingLayerMask>k__BackingField;

		public RenderInstancedDataLayout(Type t)
		{
			<size>k__BackingField = Marshal.SizeOf(t);
			<offsetObjectToWorld>k__BackingField = ((!(t == typeof(Matrix4x4))) ? Marshal.OffsetOf(t, "objectToWorld").ToInt32() : 0);
			try
			{
				<offsetPrevObjectToWorld>k__BackingField = Marshal.OffsetOf(t, "prevObjectToWorld").ToInt32();
			}
			catch (ArgumentException)
			{
				<offsetPrevObjectToWorld>k__BackingField = -1;
			}
			try
			{
				<offsetRenderingLayerMask>k__BackingField = Marshal.OffsetOf(t, "renderingLayerMask").ToInt32();
			}
			catch (ArgumentException)
			{
				<offsetRenderingLayerMask>k__BackingField = -1;
			}
		}
	}
}
