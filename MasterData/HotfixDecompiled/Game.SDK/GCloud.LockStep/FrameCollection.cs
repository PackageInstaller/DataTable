namespace GCloud.LockStep
{
	public class FrameCollection : ApolloBufferBase
	{
		public List<FrameInfo> Frames;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Frames);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Frames);
		}
	}
}
