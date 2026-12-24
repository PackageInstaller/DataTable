namespace FrameSync.Network.FSP.Data
{
	[ProtoContract]
	public class FSPParam
	{
		[ProtoMember(1)]
		public string host;

		[ProtoMember(2)]
		public int port;

		[ProtoMember(3)]
		public uint sid;

		[ProtoMember(4)]
		public int serverFrameInterval = 66;

		[ProtoMember(5)]
		public int clientFrameRateMultiple = 2;

		[ProtoMember(6)]
		public bool enableSpeedUp = true;

		[ProtoMember(7)]
		public int defaultSpeed = 1;

		[ProtoMember(8)]
		public int frameBufferSize = 0;

		[ProtoMember(9)]
		public bool enableAutoBuffer = true;

		[ProtoMember(10)]
		public int maxFrameId = int.MaxValue;

		[ProtoMember(11)]
		public bool useLocalSimu = false;

		[ProtoMember(12)]
		public int authId = 0;

		[ProtoMember(13)]
		public int randSeed = 0;

		public FSPParam Clone()
		{
			byte[] buffer = PBSerializer.NSerialize(this);
			return (FSPParam)PBSerializer.NDeserialize(buffer, typeof(FSPParam));
		}

		public override string ToString()
		{
			return $"host:{host}:{port}, sid:{sid}, serverFrameInterval:{serverFrameInterval}, authId:{authId}, randSeed:{randSeed}";
		}
	}
}
