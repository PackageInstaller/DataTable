namespace GCloud.LockStep
{
	public class RelayData : ApolloBufferBase
	{
		public int PlayerId;

		public RelayDataFlag Flag;

		public int DelayMS;

		private byte[] data = new byte[1024];

		private int dataLength;

		public int SequenceId;

		public RelayData Clone()
		{
			RelayData relayData = new RelayData();
			relayData.PlayerId = PlayerId;
			relayData.Flag = Flag;
			relayData.DelayMS = DelayMS;
			relayData.dataLength = dataLength;
			Array.Copy(data, relayData.data, dataLength);
			relayData.SequenceId = SequenceId;
			return relayData;
		}

		public void CopyTo(RelayData dest)
		{
			dest.PlayerId = PlayerId;
			dest.Flag = Flag;
			dest.DelayMS = DelayMS;
			dest.dataLength = dataLength;
			Array.Copy(data, dest.data, dataLength);
			dest.SequenceId = SequenceId;
		}

		public int PeekData(ref byte[] buffer)
		{
			if (buffer == null)
			{
				return 0;
			}
			if (dataLength > 0)
			{
				Array.Copy(data, buffer, dataLength);
			}
			return dataLength;
		}

		public bool IsPlayerOnline()
		{
			return (Flag & RelayDataFlag.PlayerStatus) == RelayDataFlag.PlayerStatus;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(PlayerId);
			writer.Write((int)Flag);
			writer.Write(DelayMS);
			if (dataLength == 0)
			{
				writer.Write(null, 0);
			}
			else
			{
				writer.Write(data, dataLength);
			}
			writer.Write(SequenceId);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref PlayerId);
			int v = 0;
			reader.Read(ref v);
			Flag = (RelayDataFlag)v;
			reader.Read(ref DelayMS);
			dataLength = reader.ReadArray(data);
			reader.Read(ref SequenceId);
		}
	}
}
