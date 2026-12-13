using System;
using System.IO;

namespace BlackJack.CrossProjectTools.Extensions;

public static class StreamExtensions
{
	private const int BUFFER_SIZE = 81920;

	public static void CopyTo(this Stream _1, Stream _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("destination");
		}
		byte[] array = new byte[81920];
		int count;
		while ((count = _1.Read(array, 0, array.Length)) > 0)
		{
			_1.Write(array, 0, count);
		}
	}
}
