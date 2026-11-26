using System;
using System.IO;

namespace Lens.Gameplay.Managers.WorldScene;

public static class BinaryWriterExtensions
{
	public unsafe static void WriteStruct<T>(this BinaryWriter writer, in T value) where T : unmanaged
	{
		int num = sizeof(T);
		Span<byte> span = stackalloc byte[num];
		fixed (T* source = &value)
		{
			fixed (byte* destination = span)
			{
				Buffer.MemoryCopy(source, destination, num, num);
			}
		}
		writer.Write(span);
	}
}
