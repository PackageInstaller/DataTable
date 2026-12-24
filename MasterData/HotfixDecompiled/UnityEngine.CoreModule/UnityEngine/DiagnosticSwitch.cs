namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[NativeClass("DiagnosticSwitch", "struct DiagnosticSwitch;")]
	[NativeAsStruct]
	[NativeHeader("Runtime/Utilities/DiagnosticSwitch.h")]
	internal class DiagnosticSwitch
	{
		private IntPtr m_Ptr;

		public extern string name
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		private DiagnosticSwitch()
		{
		}
	}
}
