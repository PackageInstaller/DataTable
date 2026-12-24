namespace UnityEngine.Rendering
{
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	[NativeClass("BatchMeshID")]
	public struct BatchMeshID : IEquatable<BatchMeshID>
	{
		public static readonly BatchMeshID Null = new BatchMeshID
		{
			value = 0u
		};

		public uint value;

		public override int GetHashCode()
		{
			return value.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is BatchMeshID)
			{
				return Equals((BatchMeshID)obj);
			}
			return false;
		}

		public bool Equals(BatchMeshID other)
		{
			return value == other.value;
		}
	}
}
