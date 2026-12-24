namespace COSXML.Transfer
{
	public sealed class TransferConfig
	{
		private long divisionForCopy = 5242880L;

		private long sliceSizeForCopy = 2097152L;

		private long divisionForUpload = 5242880L;

		private long sliceSizeForUpload = 1048576L;

		private long divisionForDownload = 20971520L;

		private long sliceSizeForDownload = 10485760L;

		private bool byNewFunc;

		private bool downloadRe;

		public bool ByNewFunc
		{
			get
			{
				return byNewFunc;
			}
			set
			{
				byNewFunc = value;
			}
		}

		public long DdivisionForCopy
		{
			get
			{
				return divisionForCopy;
			}
			set
			{
				divisionForCopy = value;
			}
		}

		public long DivisionForUpload
		{
			get
			{
				return divisionForUpload;
			}
			set
			{
				divisionForUpload = value;
			}
		}

		public long SliceSizeForCopy
		{
			get
			{
				return sliceSizeForCopy;
			}
			set
			{
				sliceSizeForCopy = value;
			}
		}

		public long SliceSizeForUpload
		{
			get
			{
				return sliceSizeForUpload;
			}
			set
			{
				sliceSizeForUpload = value;
			}
		}

		public long DivisionForDownload
		{
			get
			{
				return divisionForDownload;
			}
			set
			{
				divisionForDownload = value;
			}
		}

		public long SliceSizeForDownload
		{
			get
			{
				return sliceSizeForDownload;
			}
			set
			{
				sliceSizeForDownload = value;
			}
		}
	}
}
