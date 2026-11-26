using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Cache;
using Hashing;
using Logging;
using P4;
using Runner;

namespace AzurEngine.AssetsManager.Baker.BakeSystem.Runner;

public static class AssetRunner
{
	private static JobFuncs<string> JobFuncs()
	{
		return new JobFuncs<string>
		{
			FilePaths = (string p) => new string[1] { p },
			BuildInputs = (string p) => new BaseHashInfo[1]
			{
				new FileHashInfo
				{
					TargetPath = p
				}
			},
			BuildOutputs = (string p) => new string[1] { p + ".baked" },
			Key = (string p) => p
		};
	}

	public static void ProcessDirectory(string rootDir, IAssetFilter filter, int chunkSize, bool recursive, P4StateService p4Svc, HashCache cache, IOperationModule<string> op, JobFuncs<string> job = null, IStructuredLogger log = null)
	{
		IEnumerable<string> items = EnumerateFilteredFilesFromDirs(new string[1] { rootDir }, recursive, filter);
		if (job == null)
		{
			job = JobFuncs();
		}
		Process(items, job, chunkSize, p4Svc, cache, op, log);
	}

	public static void ProcessPaths(IEnumerable<string> inputPaths, IAssetFilter filter, int chunkSize, P4StateService p4Svc, HashCache cache, IOperationModule<string> op, JobFuncs<string> job = null, IStructuredLogger log = null)
	{
		IEnumerable<string> items = NormalizeAndFilter(inputPaths, filter);
		if (job == null)
		{
			job = JobFuncs();
		}
		Process(items, job, chunkSize, p4Svc, cache, op, log);
	}

	public static void Process<T>(IEnumerable<T> items, JobFuncs<T> job, int chunkSize, P4StateService p4Svc, HashCache cache, IOperationModule<T> op, IStructuredLogger log = null)
	{
		if (log == null)
		{
			log = new JsonConsoleLogger();
		}
		cache.AttachP4Provider(p4Svc);
		List<T> list = new List<T>(chunkSize);
		int num = 0;
		foreach (T item in items ?? Enumerable.Empty<T>())
		{
			if (job.Filter(item))
			{
				list.Add(item);
				if (list.Count >= chunkSize)
				{
					RunBatch(++num, list, job, p4Svc, cache, op, log);
					list.Clear();
				}
			}
		}
		if (list.Count > 0)
		{
			RunBatch(++num, list, job, p4Svc, cache, op, log);
		}
	}

	private static void RunBatch<T>(int no, List<T> batch, JobFuncs<T> job, P4StateService p4Svc, HashCache cache, IOperationModule<T> op, IStructuredLogger log)
	{
		string batchId = $"b-{no}";
		Stopwatch stopwatch = Stopwatch.StartNew();
		Dictionary<string, object> extras = new Dictionary<string, object> { ["size"] = batch.Count };
		log.Log(LogLvl.Info, "BATCH_START", null, batchId, null, null, extras);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (job.FilePaths != null)
		{
			foreach (T item in batch)
			{
				foreach (string item2 in job.FilePaths(item) ?? Array.Empty<string>())
				{
					string text = NormalizeFilePath(item2);
					if (text != null)
					{
						hashSet.Add(text);
					}
				}
			}
		}
		if (hashSet.Count > 0)
		{
			p4Svc.WarmUp(hashSet.ToList());
		}
		if (cache.Hasher is CachedHasher cachedHasher && job.MemoryPrefetch != null)
		{
			List<CachedHasher.MemoryJob> list = new List<CachedHasher.MemoryJob>(batch.Count);
			foreach (T item3 in batch)
			{
				IEnumerable<CachedHasher.MemoryJob> enumerable = job.MemoryPrefetch(item3);
				if (enumerable != null)
				{
					list.AddRange(enumerable);
				}
			}
			if (list.Count > 0)
			{
				cachedHasher.PrefetchMemory(list);
			}
		}
		if (cache.Hasher is CachedHasher cachedHasher2 && hashSet.Count > 0)
		{
			Dictionary<string, string> states = p4Svc.GetStates(hashSet, TimeSpan.FromMilliseconds(1.0));
			List<string> list2 = new List<string>(hashSet.Count);
			foreach (string item4 in hashSet)
			{
				states.TryGetValue(item4, out var value);
				if (value == "LOCAL" || value == "NEW" || value == null)
				{
					list2.Add(item4);
					continue;
				}
				try
				{
					FileInfo fileInfo = new FileInfo(item4);
					if (fileInfo.Exists && fileInfo.Length >= 67108864)
					{
						list2.Add(item4);
					}
				}
				catch
				{
				}
			}
			if (list2.Count > 0)
			{
				cachedHasher2.PrefetchPaths(list2);
			}
		}
		OperationContext ctx = new OperationContext
		{
			Cache = cache,
			P4 = p4Svc
		};
		foreach (T item5 in batch)
		{
			List<BaseHashInfo> list3 = (job.BuildInputs?.Invoke(item5) ?? Array.Empty<BaseHashInfo>()).ToList();
			List<string> list4 = (job.BuildOutputs?.Invoke(item5) ?? Array.Empty<string>()).ToList();
			string key = job.Key(item5);
			if (cache.Hasher is CachedHasher cachedHasher3 && job.ResolveMemoryJob != null)
			{
				foreach (MemoryHashInfo item6 in list3.OfType<MemoryHashInfo>())
				{
					if (string.IsNullOrEmpty(item6.Hash))
					{
						CachedHasher.MemoryJob? memoryJob = job.ResolveMemoryJob(item5, item6);
						if (memoryJob.HasValue)
						{
							item6.Hash = cachedHasher3.GetOrComputeMemory(memoryJob.Value);
						}
						else
						{
							item6.Hash = cache.Hasher.HashString(item6.TargetPath ?? string.Empty);
						}
					}
				}
			}
			if (!cache.TryGetValid(key, list3, list4).Hit)
			{
				op.ProcessOne(ctx, item5);
				cache.Upsert(key, list3, list4);
			}
		}
		stopwatch.Stop();
		log.Log(LogLvl.Info, "BATCH_END", null, batchId, null, stopwatch.ElapsedMilliseconds, new Dictionary<string, object> { ["size"] = batch.Count });
	}

	private static IEnumerable<string> EnumerateFilteredFilesFromDirs(IEnumerable<string> roots, bool recursive, IAssetFilter filter)
	{
		SearchOption opt = (recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in roots ?? Enumerable.Empty<string>())
		{
			if (string.IsNullOrWhiteSpace(item) || !Directory.Exists(item))
			{
				continue;
			}
			foreach (string item2 in Directory.EnumerateFiles(item, "*", opt))
			{
				string text = NormalizeFilePath(item2);
				if (text != null && (filter == null || filter.Match(text)) && seen.Add(text))
				{
					yield return text;
				}
			}
		}
	}

	private static IEnumerable<string> NormalizeAndFilter(IEnumerable<string> paths, IAssetFilter filter)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in paths ?? Enumerable.Empty<string>())
		{
			string text = NormalizeFilePath(item);
			if (text != null && (filter == null || filter.Match(text)))
			{
				hashSet.Add(text);
			}
		}
		return hashSet;
	}

	private static string NormalizeFilePath(string p)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(p))
			{
				return null;
			}
			string fullPath = Path.GetFullPath(p);
			if (!File.Exists(fullPath))
			{
				return null;
			}
			return fullPath.Replace('\\', '/');
		}
		catch
		{
			return null;
		}
	}
}
