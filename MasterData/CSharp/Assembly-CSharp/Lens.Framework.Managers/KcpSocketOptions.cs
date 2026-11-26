using System;

namespace Lens.Framework.Managers;

[Serializable]
public sealed class KcpSocketOptions
{
	public const uint MinInterval = 10u;

	public const uint MaxInterval = 5000u;

	public bool EnableBatching = true;

	public uint Interval = 10u;

	public uint Mtu = 1200u;

	public uint SendWindowSize = 128u;

	public uint ReceiveWindowSize = 256u;

	public static KcpSocketOptions Default => new KcpSocketOptions();

	public KcpSocketOptions Clone()
	{
		return new KcpSocketOptions
		{
			EnableBatching = EnableBatching,
			Interval = Interval,
			Mtu = Mtu,
			SendWindowSize = SendWindowSize,
			ReceiveWindowSize = ReceiveWindowSize
		};
	}

	public KcpSocketOptions Sanitize()
	{
		KcpSocketOptions kcpSocketOptions = Clone();
		if (kcpSocketOptions.Interval == 0)
		{
			kcpSocketOptions.Interval = Default.Interval;
		}
		if (kcpSocketOptions.Interval < 10)
		{
			kcpSocketOptions.Interval = 10u;
		}
		else if (kcpSocketOptions.Interval > 5000)
		{
			kcpSocketOptions.Interval = 5000u;
		}
		if (kcpSocketOptions.Mtu < 50)
		{
			kcpSocketOptions.Mtu = Default.Mtu;
		}
		if (kcpSocketOptions.SendWindowSize < 2)
		{
			kcpSocketOptions.SendWindowSize = Default.SendWindowSize;
		}
		if (kcpSocketOptions.ReceiveWindowSize < 2)
		{
			kcpSocketOptions.ReceiveWindowSize = Default.ReceiveWindowSize;
		}
		return kcpSocketOptions;
	}
}
