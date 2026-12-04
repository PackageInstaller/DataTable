using CSnap.Core;

namespace Net;

public class GameNetProcesser : IProcesser
{
	private static ConcurrentObjectPool<NetPackage> _packConcurrentPool;

	private static int m_lenMax;

	public void Marshal(DoubleEndStream stream, object obj)
	{
		NetPackage netPackage = (NetPackage)obj;
		stream.Write(netPackage.bytes, 0, netPackage.bytes.Length);
		stream.WriteInt(0, isLittleEnd: false);
		stream.WriteInt(netPackage.id, isLittleEnd: false);
	}

	private NetPackage NewPack()
	{
		return new NetPackage();
	}

	private void ReturnPack(NetPackage pack)
	{
		pack.Dispose();
	}

	public object Unmarshal(DoubleEndStream stream)
	{
		if (_packConcurrentPool == null)
		{
			_packConcurrentPool = new ConcurrentObjectPool<NetPackage>(NewPack, null, ReturnPack);
		}
		NetPackage netPackage = _packConcurrentPool.Get();
		netPackage.id = stream.ReadInt(isLittleEnd: false);
		stream.ReadInt(isLittleEnd: false);
		int num = (int)(stream.Length - stream.Position);
		if (num > m_lenMax)
		{
			m_lenMax = num;
		}
		netPackage.bytes = FixedArrPool<byte>.New(num);
		stream.Read(netPackage.bytes, 0, netPackage.bytes.Length);
		return netPackage;
	}

	public static void ReleasePack(NetPackage pack)
	{
		if (_packConcurrentPool != null)
		{
			_packConcurrentPool.Release(pack);
		}
	}
}
