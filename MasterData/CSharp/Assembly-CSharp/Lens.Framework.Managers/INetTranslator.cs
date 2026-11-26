using System.IO;
using Azur.Gameplay.Core.Net;

namespace Lens.Framework.Managers;

public interface INetTranslator
{
	Stream ReceiveStream { get; }

	void Init(int sendBuffLen = 262144, int receiveBuffLen = 1048576);

	void Reset();

	void Dispose();

	void Pack(INetMsg realMsg, out int len, out byte[] data);

	NetPacketReadResult UnPackHeader(out INetMsg msg, out MessageFlag flag, out int packetLength);

	bool UnPackPacket(INetMsg msg, MessageFlag flag);

	void SetEncryptKey(byte[] key, uint crytype = 0u);

	void SetSignature(ulong signature);
}
