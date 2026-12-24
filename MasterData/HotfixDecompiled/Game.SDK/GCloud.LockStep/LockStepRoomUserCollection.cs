namespace GCloud.LockStep
{
	public class LockStepRoomUserCollection : ApolloBufferBase
	{
		public List<string> RoomUserCollection;

		public void Clear()
		{
			RoomUserCollection.Clear();
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(RoomUserCollection);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref RoomUserCollection);
		}
	}
}
