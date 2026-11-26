using System;
using System.Collections.Generic;
using Cache;
using Hashing;

namespace AzurEngine.AssetsManager.Baker.BakeSystem.Runner;

public sealed class JobFuncs<T>
{
	public Func<T, IEnumerable<string>> FilePaths { get; set; }

	public Func<T, IEnumerable<BaseHashInfo>> BuildInputs { get; set; }

	public Func<T, IEnumerable<string>> BuildOutputs { get; set; }

	public Func<T, string> Key { get; set; }

	public Predicate<T> Filter { get; set; } = (T _) => true;

	public Func<T, IEnumerable<CachedHasher.MemoryJob>> MemoryPrefetch { get; set; }

	public Func<T, MemoryHashInfo, CachedHasher.MemoryJob?> ResolveMemoryJob { get; set; }
}
