namespace FrameSync.Network.General.Proto
{
	[ProtoContract]
	public class NetErrorMessage
	{
		[ProtoMember(1)]
		public int code;

		[ProtoMember(2)]
		public string info;
	}
}
