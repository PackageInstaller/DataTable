namespace Google.Protobuf
{
	public static class UnsafeByteOperations
	{
		public static ByteString UnsafeWrap(ReadOnlyMemory<byte> bytes)
		{
			return ByteString.AttachBytes(bytes);
		}
	}
}
