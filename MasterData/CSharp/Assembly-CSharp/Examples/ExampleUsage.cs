using System;
using System.Collections.Generic;
using AzurEngine.AssetsManager.Baker.BakeSystem.Runner;
using Cache;
using Hashing;
using Logging;
using Metrics;
using P4;
using Runner;

namespace Examples;

public static class ExampleUsage
{
	private sealed class PrefabBakeModule : IOperationModule<string>
	{
		public void ProcessOne(OperationContext ctx, string path)
		{
			Console.WriteLine("[Bake] " + path);
		}
	}

	public static Dictionary<string, string> PrefabP4FileInfos(List<string> localPaths)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string localPath in localPaths)
		{
			dictionary.set_Item(localPath, "#123");
		}
		return dictionary;
	}

	public static void RunDirectoryExample(string rootDir)
	{
		JsonConsoleLogger jsonConsoleLogger = new JsonConsoleLogger();
		P4StateService p4StateService = new P4StateService(PrefabP4FileInfos, jsonConsoleLogger);
		HashCache hashCache = new HashCache(jsonConsoleLogger);
		hashCache.SetHasher(new CachedHasher(new Sha256Hasher()));
		hashCache.AttachP4Provider(p4StateService);
		GlobAssetFilter filter = new GlobAssetFilter("*.prefab");
		AssetRunner.ProcessDirectory(rootDir, filter, 512, recursive: true, p4StateService, hashCache, new PrefabBakeModule(), null, jsonConsoleLogger);
	}

	private static void RunCase(string rootDir)
	{
		JsonConsoleLogger logger = new JsonConsoleLogger();
		new NoopMetrics();
		P4StateService p4StateService = new P4StateService(PrefabP4FileInfos, logger);
		CachedHasher hasher = new CachedHasher(new Sha256Hasher(), Math.Max(1, Environment.ProcessorCount / 2));
		HashCache hashCache = new HashCache(logger);
		hashCache.SetHasher(hasher);
		hashCache.AttachP4Provider(p4StateService);
		GlobAssetFilter filter = new GlobAssetFilter("*.prefab");
		AssetRunner.ProcessDirectory(rootDir, filter, 512, recursive: true, p4StateService, hashCache, new PrefabBakeModule());
	}
}
