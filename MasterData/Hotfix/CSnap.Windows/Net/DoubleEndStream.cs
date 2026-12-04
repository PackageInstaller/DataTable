using System;
using System.IO;

namespace Net;

public class DoubleEndStream : Stream
{
	private long _length;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => true;

	public override long Length => _length;

	public override long Position { get; set; }

	public bool isReverse { get; private set; }

	public byte[] buffer { get; }

	public long capacity { get; }

	public DoubleEndStream(long capacity, bool isReverse)
	{
		this.capacity = capacity;
		buffer = new byte[this.capacity];
		Reset(isReverse);
	}

	public void Reset(bool isReverse)
	{
		SetLength(0L);
		this.isReverse = isReverse;
		Position = (isReverse ? (capacity - 1) : 0);
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long num = ((count > Length) ? Length : count);
		long num2 = (isReverse ? (Position + 1) : Position);
		for (int i = 0; i < num; i++)
		{
			buffer[offset + i] = this.buffer[num2 + i];
		}
		return (int)num;
	}

	public int ReadInt(bool isLittleEnd = true)
	{
		int num = 4;
		int num2 = 0;
		long num3 = (isReverse ? (Position + 1) : Position);
		for (int i = 0; i < num; i++)
		{
			num2 = ((!isLittleEnd) ? (num2 | (buffer[num3 + i] << (num - i - 1) * 8)) : (num2 | (buffer[num3 + i] << i * 8)));
		}
		Position += num;
		return num2;
	}

	public long ReadLong(bool isLittleEnd = true)
	{
		int num = 8;
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			num2 = ((!isLittleEnd) ? (num2 | (buffer[Position + i] << (num - i - 1) * 8)) : (num2 | (buffer[Position + i] << i * 8)));
		}
		Position += num;
		return num2;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
		{
			bool num3;
			if (!isReverse)
			{
				if (offset < 0)
				{
					goto IL_0039;
				}
				num3 = offset > capacity;
			}
			else
			{
				num3 = offset < -1;
			}
			if (!num3)
			{
				Position = offset;
				break;
			}
			goto IL_0039;
		}
		case SeekOrigin.Current:
		{
			long num2 = Position + offset;
			if ((isReverse ? (num2 < -1) : (num2 < 0)) || num2 > capacity)
			{
				throw new IndexOutOfRangeException("out of range");
			}
			Position = num2;
			break;
		}
		case SeekOrigin.End:
		{
			long num = capacity + offset;
			if ((isReverse ? (num < -1) : (num < 0)) || num > capacity)
			{
				throw new IndexOutOfRangeException("out of range");
			}
			Position = num;
			break;
		}
		default:
			{
				throw new ArgumentException("invalid origin");
			}
			IL_0039:
			throw new IndexOutOfRangeException("out of range");
		}
		return Position;
	}

	public override void SetLength(long value)
	{
		if (value < 0 || value > capacity)
		{
			throw new ArgumentOutOfRangeException("length out of range");
		}
		_length = value;
		if (isReverse)
		{
			Position = capacity - 1 - value;
		}
		else if (Position > Length)
		{
			Position = Length;
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (isReverse ? (Position - count < -1) : (Position + count > capacity))
		{
			throw new IOException("data too long");
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer can't be null");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset can't be negative number");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count can't be negative number");
		}
		if (buffer.Length - offset < count)
		{
			throw new ArgumentException("invalid args");
		}
		long num = (isReverse ? (Position - count + 1) : Position);
		for (int i = 0; i < count; i++)
		{
			this.buffer[num + i] = buffer[i + offset];
		}
		_length += count;
		Position = (isReverse ? (Position - count) : (Position + count));
	}

	public void WriteInt(int value, bool isLittleEnd = true)
	{
		int num = 4;
		if (isReverse ? (Position - num < -1) : (Position + num > capacity))
		{
			throw new IOException("data too long");
		}
		long num2 = (isReverse ? (Position - num + 1) : Position);
		for (int i = 0; i < num; i++)
		{
			buffer[num2 + i] = (isLittleEnd ? ((byte)((value >> i * 8) & 0xFF)) : ((byte)((value >> (num - i - 1) * 8) & 0xFF)));
		}
		_length += num;
		Position = (isReverse ? (Position - num) : (Position + num));
	}

	public void WriteLong(int value, bool isLittleEnd = true)
	{
		int num = 8;
		if (isReverse ? (Position - num < -1) : (Position + num > capacity))
		{
			throw new IOException("data too long");
		}
		long num2 = (isReverse ? (Position - num + 1) : Position);
		for (int i = 0; i < num; i++)
		{
			buffer[num2 + i] = (isLittleEnd ? ((byte)((value >> i * 8) & 0xFF)) : ((byte)((value >> (num - i - 1) * 8) & 0xFF)));
		}
		_length += num;
		Position = (isReverse ? (Position - num) : (Position + num));
	}
}
