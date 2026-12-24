namespace AceSdk
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public class AceSdkAccount
	{
		public const int ACE_SDK_MAX_ACCOUNT_LEN = 65;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 65)]
		public StringBuilder account_;

		[MarshalAs(UnmanagedType.U4)]
		public AceSdkAccountType account_type_;

		[MarshalAs(UnmanagedType.U4)]
		public AceSdkAccountPlatID plat_id_;

		[MarshalAs(UnmanagedType.U4)]
		public uint game_id_;

		[MarshalAs(UnmanagedType.U4)]
		public uint world_id_;
	}
}
