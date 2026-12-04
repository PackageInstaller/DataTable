using System.Collections.Generic;

namespace Net;

public interface ITransporter
{
	int maxSendSize { get; }

	void Send(DoubleEndStream stream);

	bool Receive(Queue<DoubleEndStream> streamQueue);

	void Destroy();
}
