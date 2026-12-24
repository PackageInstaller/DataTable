namespace GCloud
{
	public class QueueStatusInfo : ApolloBufferBase
	{
		public QueueStatusType Type;

		public ErrorCode ErrCode;

		public string ErrMsg;

		public int CurPosition;

		public int TotalCount;

		public int EstimatedTime;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Type);
			writer.Write(ErrCode);
			writer.Write(ErrMsg);
			writer.Write(CurPosition);
			writer.Write(TotalCount);
			writer.Write(EstimatedTime);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Type);
			reader.Read(ref ErrCode);
			reader.Read(ref ErrMsg);
			reader.Read(ref CurPosition);
			reader.Read(ref TotalCount);
			reader.Read(ref EstimatedTime);
		}
	}
}
