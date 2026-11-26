namespace kcp2k;

public enum ErrorCode : byte
{
	DnsResolve,
	Timeout,
	Congestion,
	InvalidReceive,
	InvalidSend,
	ConnectionClosed,
	Unexpected
}
