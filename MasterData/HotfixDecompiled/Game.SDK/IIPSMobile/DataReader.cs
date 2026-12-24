namespace IIPSMobile
{
	public class DataReader : IIPSMobileDataReaderInterface
	{
		public IntPtr mDataReader = IntPtr.Zero;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte DataMgrRead(IntPtr dataReader, uint fileId, ulong offset, byte[] buff, ref uint readlength);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetLastReaderError(IntPtr reader);

		public DataReader(IntPtr Reader)
		{
			mDataReader = Reader;
		}

		public bool Read(uint fileId, ulong offset, byte[] buff, ref uint readlength)
		{
			if (mDataReader == IntPtr.Zero)
			{
				return false;
			}
			return DataMgrRead(mDataReader, fileId, offset, buff, ref readlength) > 0;
		}

		public uint GetLastReaderError()
		{
			if (mDataReader == IntPtr.Zero)
			{
				return 0u;
			}
			return GetLastReaderError(mDataReader);
		}
	}
}
