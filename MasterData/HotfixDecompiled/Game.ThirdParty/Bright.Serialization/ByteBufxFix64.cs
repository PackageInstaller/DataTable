namespace Bright.Serialization
{
	public static class ByteBufxFix64
	{
		public static FP ReadFP64(this ByteBuf bb)
		{
			return FP.FromRaw(bb.ReadFlong());
		}

		public static void WriteFP64(this ByteBuf bb, FP fp)
		{
			bb.WriteFlong(fp._serializedValue);
		}
	}
}
