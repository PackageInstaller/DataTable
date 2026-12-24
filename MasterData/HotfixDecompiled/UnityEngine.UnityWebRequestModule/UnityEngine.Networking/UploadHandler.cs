namespace UnityEngine.Networking
{
	[StructLayout(LayoutKind.Sequential)]
	[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandler.h")]
	public class UploadHandler : IDisposable
	{
		[NonSerialized]
		internal IntPtr m_Ptr;

		public byte[] data => GetData();

		public string contentType
		{
			get
			{
				return GetContentType();
			}
			set
			{
				SetContentType(value);
			}
		}

		public float progress => GetProgress();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(IsThreadSafe = true)]
		private extern void Release();

		internal UploadHandler()
		{
		}

		~UploadHandler()
		{
			Dispose();
		}

		public virtual void Dispose()
		{
			if (m_Ptr != IntPtr.Zero)
			{
				Release();
				m_Ptr = IntPtr.Zero;
			}
		}

		internal virtual byte[] GetData()
		{
			return null;
		}

		internal virtual string GetContentType()
		{
			return InternalGetContentType();
		}

		internal virtual void SetContentType(string newContentType)
		{
			InternalSetContentType(newContentType);
		}

		internal virtual float GetProgress()
		{
			return InternalGetProgress();
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetContentType")]
		private extern string InternalGetContentType();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("SetContentType")]
		private extern void InternalSetContentType(string newContentType);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetProgress")]
		private extern float InternalGetProgress();
	}
}
