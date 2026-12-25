using System;
using System.IO;

namespace BlackJack.CrossProjectTools.Extensions;

public static class StreamExtensions
{
	private const int BUFFER_SIZE = 81920;

	public static void CopyTo(this Stream p1, Stream p2)
	{
		if (p2 == null)
		{
			throw new ArgumentNullException("destination");
		}
		byte[] array = new byte[81920];
		int count;
		while ((count = p1.Read(array, 0, array.Length)) > 0)
		{
			p2.Write(array, 0, count);
		}
	}
}
