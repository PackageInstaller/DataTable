namespace FrameSync.Network.General.Proto
{
	internal class ProfilerTestProto
	{
		public class ProtoCmd
		{
			public static uint LoginReq = 1u;

			public static uint LoginRsp = 2u;

			public static uint HeartBeatReq = 3u;

			public static uint HeartBeatRsp = 4u;
		}

		[ProtoContract]
		public class LoginReq
		{
			[ProtoMember(1)]
			public uint id;

			[ProtoMember(2)]
			public string name;
		}

		[ProtoContract]
		public class LoginRsp
		{
			[ProtoMember(1)]
			public int ret;

			[ProtoMember(2)]
			public string name;
		}

		[ProtoContract]
		public class HeartBeatReq
		{
			[ProtoMember(1)]
			public ushort ping;

			[ProtoMember(2)]
			public uint timestamp;
		}

		[ProtoContract]
		public class HeartBeatRsp
		{
			[ProtoMember(1)]
			public int ret;

			[ProtoMember(2)]
			public uint timestamp;
		}
	}
}
