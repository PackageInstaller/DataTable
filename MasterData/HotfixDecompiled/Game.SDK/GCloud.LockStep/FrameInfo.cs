namespace GCloud.LockStep
{
	public class FrameInfo : ApolloBufferBase
	{
		public int FrameId;

		public int RecvTickMS;

		public int ValidDataCount;

		public List<RelayData> DataCollection = new List<RelayData>();

		public void Clear()
		{
			FrameId = 0;
			RecvTickMS = 0;
			ValidDataCount = 0;
			DataCollection.Clear();
		}

		public FrameInfo Clone()
		{
			FrameInfo frameInfo = new FrameInfo();
			frameInfo.FrameId = FrameId;
			frameInfo.RecvTickMS = RecvTickMS;
			for (int i = 0; i < DataCollection.Count; i++)
			{
				RelayData relayData = DataCollection[i];
				if (relayData != null)
				{
					frameInfo.DataCollection.Add(relayData.Clone());
				}
			}
			frameInfo.ValidDataCount = ValidDataCount;
			return frameInfo;
		}

		public void CopyTo(FrameInfo dest)
		{
			if (dest != null)
			{
				dest.FrameId = FrameId;
				dest.RecvTickMS = RecvTickMS;
				dest.ValidDataCount = ValidDataCount;
				if (dest.DataCollection == null)
				{
					dest.DataCollection = new List<RelayData>();
				}
				while (ValidDataCount > dest.DataCollection.Count)
				{
					dest.DataCollection.Add(new RelayData());
				}
				for (int i = 0; i < ValidDataCount; i++)
				{
					DataCollection[i]?.CopyTo(dest.DataCollection[i]);
				}
			}
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(FrameId);
			writer.Write(RecvTickMS);
			writer.Write(DataCollection, ValidDataCount);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref FrameId);
			reader.Read(ref RecvTickMS);
			reader.Read(ref ValidDataCount);
			while (ValidDataCount > DataCollection.Count)
			{
				DataCollection.Add(new RelayData());
			}
			int num = reader.ReadList(DataCollection, ValidDataCount);
			ValidDataCount = ((num < ValidDataCount) ? num : ValidDataCount);
		}
	}
}
