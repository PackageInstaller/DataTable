using System;

namespace Azur.Gameplay.Core.Pool;

public interface ICacheCollection : IDisposable
{
	string name { get; }

	CacheGCOccludeMask cacheGCOccludeMask { get; }

	int count { get; }

	CacheHealth health { get; }

	int weakRefCount { get; }

	void GC(CacheGCDeep deep);

	void Clear();

	void SetWeakReference(bool traceForever);
}
