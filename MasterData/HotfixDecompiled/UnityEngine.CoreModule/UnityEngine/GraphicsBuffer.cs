namespace UnityEngine
{
	[NativeHeader("Runtime/Shaders/GraphicsBuffer.h")]
	[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
	[UsedByNativeCode]
	public sealed class GraphicsBuffer : IDisposable
	{
		[Flags]
		public enum Target
		{
			Vertex = 1,
			Index = 2,
			CopySource = 4,
			CopyDestination = 8,
			Structured = 0x10,
			Raw = 0x20,
			Append = 0x40,
			Counter = 0x80,
			IndirectArguments = 0x100,
			Constant = 0x200
		}

		[Flags]
		public enum UsageFlags
		{
			None = 0,
			LockBufferForWrite = 1
		}

		internal IntPtr m_Ptr;

		public extern int count
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern int stride
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern Target target
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public string name
		{
			set
			{
				SetName(value);
			}
		}

		~GraphicsBuffer()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				DestroyBuffer(this);
			}
			else if (m_Ptr != IntPtr.Zero)
			{
				Debug.LogWarning("GarbageCollector disposing of GraphicsBuffer. Please use GraphicsBuffer.Release() or .Dispose() to manually release the buffer.");
			}
			m_Ptr = IntPtr.Zero;
		}

		private static bool RequiresCompute(Target target)
		{
			Target target2 = Target.Structured | Target.Raw | Target.Append | Target.Counter | Target.IndirectArguments;
			return (target & target2) != 0;
		}

		private static bool IsVertexIndexOrCopyOnly(Target target)
		{
			Target target2 = Target.Vertex | Target.Index | Target.CopySource | Target.CopyDestination;
			return (target & target2) == target;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("GraphicsBuffer_Bindings::InitBuffer")]
		private static extern IntPtr InitBuffer(Target target, UsageFlags usageFlags, int count, int stride);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("GraphicsBuffer_Bindings::DestroyBuffer")]
		private static extern void DestroyBuffer(GraphicsBuffer buf);

		public GraphicsBuffer(Target target, int count, int stride)
		{
			InternalInitialization(target, ((target & (Target.Vertex | Target.Index)) == target) ? UsageFlags.LockBufferForWrite : UsageFlags.None, count, stride);
		}

		private void InternalInitialization(Target target, UsageFlags usageFlags, int count, int stride)
		{
			if (RequiresCompute(target) && !SystemInfo.supportsComputeShaders)
			{
				throw new ArgumentException("Attempting to create a graphics buffer that requires compute shader support, but compute shaders are not supported on this platform. Target: " + target);
			}
			if (count <= 0)
			{
				throw new ArgumentException("Attempting to create a zero length graphics buffer", "count");
			}
			if (stride <= 0)
			{
				throw new ArgumentException("Attempting to create a graphics buffer with a negative or null stride", "stride");
			}
			if ((target & Target.Index) != 0 && stride != 2 && stride != 4)
			{
				throw new ArgumentException("Attempting to create an index buffer with an invalid stride: " + stride, "stride");
			}
			if (!IsVertexIndexOrCopyOnly(target) && stride % 4 != 0)
			{
				throw new ArgumentException("Stride must be a multiple of 4 unless the buffer is only used as a vertex buffer and/or index buffer ", "stride");
			}
			long num = (long)count * (long)stride;
			long maxGraphicsBufferSize = SystemInfo.maxGraphicsBufferSize;
			if (num > maxGraphicsBufferSize)
			{
				throw new ArgumentException($"The total size of the graphics buffer ({num} bytes) exceeds the maximum buffer size. Maximum supported buffer size: {maxGraphicsBufferSize} bytes.");
			}
			if ((usageFlags & UsageFlags.LockBufferForWrite) != 0 && (target & Target.CopyDestination) != 0)
			{
				throw new ArgumentException("Attempting to create a LockBufferForWrite capable buffer that can be copied into. LockBufferForWrite buffers are read-only on the GPU.");
			}
			m_Ptr = InitBuffer(target, usageFlags, count, stride);
		}

		public void Release()
		{
			Dispose();
		}

		public void SetData<T>(List<T> data) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (!UnsafeUtility.IsGenericListBlittable<T>())
			{
				throw new ArgumentException($"List<{typeof(T)}> passed to GraphicsBuffer.SetData(List<>) must be blittable.\n{UnsafeUtility.GetReasonForGenericListNonBlittable<T>()}");
			}
			InternalSetData(NoAllocHelpers.ExtractArrayFromList(data), 0, 0, NoAllocHelpers.SafeLength(data), Marshal.SizeOf(typeof(T)));
		}

		public unsafe void SetData<T>(NativeArray<T> data) where T : struct
		{
			InternalSetNativeData((IntPtr)data.GetUnsafeReadOnlyPtr(), 0, 0, data.Length, UnsafeUtility.SizeOf<T>());
		}

		public unsafe void SetData<T>(NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) where T : struct
		{
			if (nativeBufferStartIndex < 0 || graphicsBufferStartIndex < 0 || count < 0 || nativeBufferStartIndex + count > data.Length)
			{
				throw new ArgumentOutOfRangeException($"Bad indices/count arguments (nativeBufferStartIndex:{nativeBufferStartIndex} graphicsBufferStartIndex:{graphicsBufferStartIndex} count:{count})");
			}
			InternalSetNativeData((IntPtr)data.GetUnsafeReadOnlyPtr(), nativeBufferStartIndex, graphicsBufferStartIndex, count, UnsafeUtility.SizeOf<T>());
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "GraphicsBuffer_Bindings::InternalSetNativeData", HasExplicitThis = true, ThrowsException = true)]
		private extern void InternalSetNativeData(IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "GraphicsBuffer_Bindings::InternalSetData", HasExplicitThis = true, ThrowsException = true)]
		private extern void InternalSetData(Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "GraphicsBuffer_Bindings::SetName", HasExplicitThis = true)]
		private extern void SetName(string name);
	}
}
