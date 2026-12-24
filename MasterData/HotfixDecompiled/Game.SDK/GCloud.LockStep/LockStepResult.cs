namespace GCloud.LockStep
{
	public class LockStepResult : ApolloBufferBase
	{
		public LockStepErrorCode Error;

		public string Reason;

		public int ExtCode;

		public int ExtCode2;

		public bool IsSuccess()
		{
			return Error == LockStepErrorCode.Success;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Error);
			writer.Write(Reason);
			writer.Write(ExtCode);
			writer.Write(ExtCode2);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Error);
			reader.Read(ref Reason);
			reader.Read(ref ExtCode);
			reader.Read(ref ExtCode2);
		}

		public override string ToString()
		{
			return Error.ToString() + ", " + ExtCode + ", " + ExtCode2 + ", " + Reason;
		}
	}
}
