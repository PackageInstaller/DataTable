namespace GCloud
{
	public abstract class GCloudPropertyInfo : ApolloBufferBase
	{
		protected uint PropertyType;

		protected GCloudPropertyInfo(uint type)
		{
			PropertyType = type;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(PropertyType);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref PropertyType);
		}
	}
}
