namespace GCloud
{
	public class ConnectorInitInfo : ApolloBufferBase
	{
		public uint MaxSendMessageSize;

		public uint MaxRecvMessageSize;

		public uint MaxSendPerLoop;

		public uint MaxRecvPerLoop;

		public EncryptMethod EncMethod;

		public KeyMaking KeyMakingMethod;

		public string DH;

		public uint Timeout;

		public uint LoopInterval;

		public bool ClearBufferWhenReconnect;

		protected uint InfoType;

		public ConnectorInitInfo()
		{
			Timeout = 10u;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(MaxSendMessageSize);
			writer.Write(MaxRecvMessageSize);
			writer.Write(MaxSendPerLoop);
			writer.Write(MaxRecvPerLoop);
			writer.Write(EncMethod);
			writer.Write(KeyMakingMethod);
			writer.Write(DH);
			writer.Write(Timeout);
			writer.Write(LoopInterval);
			writer.Write(ClearBufferWhenReconnect);
			writer.Write(InfoType);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref MaxSendMessageSize);
			reader.Read(ref MaxRecvMessageSize);
			reader.Read(ref MaxSendPerLoop);
			reader.Read(ref MaxRecvPerLoop);
			reader.Read(ref EncMethod);
			reader.Read(ref KeyMakingMethod);
			reader.Read(ref DH);
			reader.Read(ref Timeout);
			reader.Read(ref LoopInterval);
			reader.Read(ref ClearBufferWhenReconnect);
			reader.Read(ref InfoType);
		}
	}
}
