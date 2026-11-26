using System;
using System.Diagnostics;
using System.Threading;

namespace Lens.Framework.Managers;

[Obsolete("当前KCP协议首包固定conv=1，KcpConvGenerator已停用。")]
public static class KcpConvGenerator
{
	private const uint FNV32_OFFSET_BASIS = 2166136261u;

	private const uint FNV32_PRIME = 16777619u;

	private static readonly uint s_ProcessSalt = BuildProcessSalt();

	private static int s_ConnectSerial;

	[Obsolete("当前KCP协议首包固定conv=1，KcpConvGenerator.Generate已停用。")]
	public static uint Generate(string openId, string ipOrHost, int port)
	{
		uint hash = 2166136261u;
		HashString(ref hash, openId);
		HashString(ref hash, ipOrHost);
		HashUInt(ref hash, (uint)port);
		HashUInt(ref hash, (uint)Interlocked.Increment(ref s_ConnectSerial));
		HashUInt(ref hash, s_ProcessSalt);
		long ticks = DateTime.UtcNow.Ticks;
		HashUInt(ref hash, (uint)ticks);
		HashUInt(ref hash, (uint)(ticks >> 32));
		if (hash != 0)
		{
			return hash;
		}
		return 1u;
	}

	private static uint BuildProcessSalt()
	{
		uint hash = 2166136261u;
		try
		{
			int id = Process.GetCurrentProcess().Id;
			HashUInt(ref hash, (uint)id);
		}
		catch
		{
		}
		HashUInt(ref hash, (uint)Environment.TickCount);
		HashUInt(ref hash, (uint)Thread.CurrentThread.ManagedThreadId);
		HashString(ref hash, Guid.NewGuid().ToString("N"));
		if (hash != 0)
		{
			return hash;
		}
		return 1u;
	}

	private static void HashString(ref uint hash, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			HashUInt(ref hash, 0u);
			return;
		}
		for (int i = 0; i < value.Length; i++)
		{
			HashUInt(ref hash, value.get_Chars(i));
		}
	}

	private static void HashUInt(ref uint hash, uint value)
	{
		hash ^= value & 0xFF;
		hash *= 16777619u;
		hash ^= (value >> 8) & 0xFF;
		hash *= 16777619u;
		hash ^= (value >> 16) & 0xFF;
		hash *= 16777619u;
		hash ^= (value >> 24) & 0xFF;
		hash *= 16777619u;
	}
}
