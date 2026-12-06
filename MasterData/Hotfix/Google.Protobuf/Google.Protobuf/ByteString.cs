using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Protobuf;

[SecuritySafeCritical]
public sealed class ByteString : Object, IEnumerable<byte>, IEnumerable, IEquatable<ByteString>
{
	private static readonly ByteString empty = new ByteString((byte[])(object)new Byte[0]);

	private readonly ReadOnlyMemory<byte> bytes;

	public static ByteString Empty => empty;

	public int Length => bytes.Length;

	public bool IsEmpty => Length == 0;

	public ReadOnlySpan<byte> Span => bytes.Span;

	public ReadOnlyMemory<byte> Memory => bytes;

	public byte this[int index] => bytes.Span.get_Item(index);

	internal static ByteString AttachBytes(ReadOnlyMemory<byte> bytes)
	{
		return new ByteString(bytes);
	}

	internal static ByteString AttachBytes(byte[] bytes)
	{
		return AttachBytes(MemoryExtensions.AsMemory(bytes));
	}

	private ByteString(ReadOnlyMemory<byte> bytes)
	{
		this.bytes = bytes;
	}

	public byte[] ToByteArray()
	{
		return bytes.ToArray();
	}

	public string ToBase64()
	{
		ArraySegment<byte> val = default;
		if (MemoryMarshal.TryGetArray<byte>(bytes, ref val))
		{
			return Convert.ToBase64String(val.Array, val.Offset, val.Count);
		}
		return Convert.ToBase64String(bytes.ToArray());
	}

	public static ByteString FromBase64(string bytes)
	{
		if (!(bytes == ""))
		{
			return new ByteString(Convert.FromBase64String(bytes));
		}
		return Empty;
	}

	public static ByteString FromStream(Stream stream)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		ProtoPreconditions.CheckNotNull<Stream>(stream, "stream");
		MemoryStream val = new MemoryStream(stream.CanSeek ? checked((int)(stream.Length - stream.Position)) : 0);
		stream.CopyTo((Stream)(object)val);
		return AttachBytes(val.ToArray());
	}

	public static Task<ByteString> FromStreamAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ProtoPreconditions.CheckNotNull<Stream>(stream, "stream");
		return ByteStringAsync.FromStreamAsyncCore(stream, cancellationToken);
	}

	public static ByteString CopyFrom(params byte[] bytes)
	{
		return new ByteString((byte[])((Array)bytes).Clone());
	}

	public static ByteString CopyFrom(byte[] bytes, int offset, int count)
	{
		byte[] array = (byte[])(object)new Byte[count];
		ByteArray.Copy(bytes, offset, array, 0, count);
		return new ByteString(array);
	}

	public static ByteString CopyFrom(ReadOnlySpan<byte> bytes)
	{
		return new ByteString(bytes.ToArray());
	}

	public static ByteString CopyFrom(string text, Encoding encoding)
	{
		return new ByteString(encoding.GetBytes(text));
	}

	public static ByteString CopyFromUtf8(string text)
	{
		return CopyFrom(text, Encoding.UTF8);
	}

	public string ToString(Encoding encoding)
	{
		ArraySegment<byte> val = default;
		if (MemoryMarshal.TryGetArray<byte>(bytes, ref val))
		{
			return encoding.GetString(val.Array, val.Offset, val.Count);
		}
		byte[] array = bytes.ToArray();
		return encoding.GetString(array, 0, array.Length);
	}

	public string ToStringUtf8()
	{
		return ToString(Encoding.UTF8);
	}

	[SecuritySafeCritical]
	public IEnumerator<byte> GetEnumerator()
	{
		return MemoryMarshal.ToEnumerable<byte>(bytes).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return (IEnumerator)(object)GetEnumerator();
	}

	public CodedInputStream CreateCodedInput()
	{
		ArraySegment<byte> val = default;
		if (MemoryMarshal.TryGetArray<byte>(bytes, ref val) && val.Count == bytes.Length)
		{
			return new CodedInputStream(val.Array, val.Offset, val.Count);
		}
		return new CodedInputStream(bytes.ToArray());
	}

	public static bool operator ==(ByteString lhs, ByteString rhs)
	{
		if ((object)lhs == rhs)
		{
			return true;
		}
		if ((object)lhs == null || (object)rhs == null)
		{
			return false;
		}
		return lhs.bytes.Span.SequenceEqual(rhs.bytes.Span);
	}

	public static bool operator !=(ByteString lhs, ByteString rhs)
	{
		return !(lhs == rhs);
	}

	[SecuritySafeCritical]
	public override bool Equals(object obj)
	{
		return this == obj as ByteString;
	}

	[SecuritySafeCritical]
	public override int GetHashCode()
	{
		ReadOnlySpan<byte> span = bytes.Span;
		int num = 23;
		for (int i = 0; i < span.Length; i++)
		{
			num = num * 31 + span.get_Item(i);
		}
		return num;
	}

	public bool Equals(ByteString other)
	{
		return this == other;
	}

	public void CopyTo(byte[] array, int position)
	{
		bytes.CopyTo(MemoryExtensions.AsMemory(array, position));
	}

	public void WriteTo(Stream outputStream)
	{
		ArraySegment<byte> val = default;
		if (MemoryMarshal.TryGetArray<byte>(bytes, ref val))
		{
			outputStream.Write(val.Array, val.Offset, val.Count);
			return;
		}
		byte[] array = bytes.ToArray();
		outputStream.Write(array, 0, array.Length);
	}
}
