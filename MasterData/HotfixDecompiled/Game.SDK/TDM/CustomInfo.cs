namespace TDM
{
	public class CustomInfo : TBufferBase
	{
		public Dictionary<string, string> KVInfo;

		public CustomInfo(Dictionary<string, string> info)
		{
			KVInfo = new Dictionary<string, string>(info);
		}

		public override void WriteTo(TBufferWriter writer)
		{
			writer.Write(KVInfo);
		}

		public override void ReadFrom(TBufferReader reader)
		{
			reader.Read(ref KVInfo);
		}
	}
}
