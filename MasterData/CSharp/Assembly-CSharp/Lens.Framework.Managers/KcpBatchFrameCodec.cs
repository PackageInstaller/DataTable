namespace Lens.Framework.Managers;

public static class KcpBatchFrameCodec
{
	public const int LengthFieldBytes = 4;

	public static bool TryValidateFrames(byte[] data, int offset, int length, int minFrameLength, int maxFrameLength, out int frameCount, out int invalidOffset)
	{
		frameCount = 0;
		invalidOffset = offset;
		if (data == null || offset < 0 || length <= 0 || offset > data.Length - length)
		{
			return false;
		}
		int num = offset + length;
		int num2 = offset;
		while (num2 < num)
		{
			if (!TryReadFrameLength(data, num2, num - num2, minFrameLength, maxFrameLength, out var frameLength))
			{
				invalidOffset = num2;
				return false;
			}
			num2 += frameLength;
			frameCount++;
		}
		invalidOffset = num2;
		if (num2 == num)
		{
			return frameCount > 0;
		}
		return false;
	}

	public static bool TryReadFrameLength(byte[] data, int offset, int remaining, int minFrameLength, int maxFrameLength, out int frameLength)
	{
		frameLength = 0;
		if (data == null || offset < 0 || remaining < 4 || offset > data.Length - remaining)
		{
			return false;
		}
		frameLength = (data[offset] << 24) | (data[offset + 1] << 16) | (data[offset + 2] << 8) | data[offset + 3];
		if (frameLength >= minFrameLength && frameLength <= maxFrameLength)
		{
			return frameLength <= remaining;
		}
		return false;
	}
}
