namespace GCloud
{
	public class Token : ApolloBufferBase
	{
		public TokenType Type;

		public string Value;

		public long Expire;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Type);
			writer.Write(Value);
			writer.Write(Expire);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Type);
			reader.Read(ref Value);
			reader.Read(ref Expire);
		}
	}
}
