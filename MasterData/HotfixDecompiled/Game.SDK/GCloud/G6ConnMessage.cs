namespace GCloud
{
	public class G6ConnMessage : ApolloBufferBase
	{
		public byte[] Msg;

		public int Len;

		public int MsgType;

		public int MsgFlag;

		public string ServiceName;

		public ulong ServiceID;

		public Dictionary<string, string> MD;

		public G6ConnMessage()
		{
			Len = 0;
			MsgType = 2;
			MsgFlag = 0;
			ServiceID = ulong.MaxValue;
		}

		public G6ConnMessage(int bufSize)
		{
			Msg = new byte[bufSize];
			Len = 0;
			MsgType = 2;
			MsgFlag = 0;
			ServiceID = ulong.MaxValue;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Len);
			writer.Write(MsgType);
			writer.Write(MsgFlag);
			writer.Write(ServiceName);
			writer.Write(ServiceID);
			writer.Write(MD);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Len);
			reader.Read(ref MsgType);
			reader.Read(ref MsgFlag);
			reader.Read(ref ServiceName);
			reader.Read(ref ServiceID);
			reader.Read(ref MD);
		}
	}
}
