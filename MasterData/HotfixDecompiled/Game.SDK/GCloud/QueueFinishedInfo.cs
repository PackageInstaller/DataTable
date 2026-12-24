namespace GCloud
{
	public class QueueFinishedInfo : ApolloBufferBase
	{
		public ErrorCode ErrCode;

		public string ErrMsg;

		public string Token;

		public string PassTime;

		public string JoinTime;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(ErrCode);
			writer.Write(ErrMsg);
			writer.Write(Token);
			writer.Write(PassTime);
			writer.Write(JoinTime);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref ErrCode);
			reader.Read(ref ErrMsg);
			reader.Read(ref Token);
			reader.Read(ref PassTime);
			reader.Read(ref JoinTime);
		}
	}
}
