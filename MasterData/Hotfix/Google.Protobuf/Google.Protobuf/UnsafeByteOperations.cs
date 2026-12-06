using System;
using System.Security;

namespace Google.Protobuf;

[SecuritySafeCritical]
public static class UnsafeByteOperations : Object
{
	public static ByteString UnsafeWrap(ReadOnlyMemory<byte> bytes)
	{
		return ByteString.AttachBytes(bytes);
	}
}
