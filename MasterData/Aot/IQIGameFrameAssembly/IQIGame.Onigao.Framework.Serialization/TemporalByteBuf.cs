using System;

namespace IQIGame.Onigao.Framework.Serialization;

public readonly struct TemporalByteBuf : IDisposable
{
	public ByteBuf Buf { get; }

	public TemporalByteBuf(ByteBuf buf)
	{
		Buf = buf;
	}

	public void Dispose()
	{
		ThreadLocalTemporalByteBufPool.Free(Buf);
	}
}
