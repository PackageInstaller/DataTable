using System;
using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streaming.Baker.Editor;

[Serializable]
public class ResourceAssetGenerateRecord : ScriptableObject
{
	public enum AssetType
	{
		Mesh,
		Material
	}

	[Serializable]
	public class AssetRecord
	{
		public AssetType assetType;

		public string sourcePath;

		public Hash128 hash128;

		public long localID;

		public string generatePath;

		public int GetHash()
		{
			Hash128 hash = hash128;
			hash.Append(sourcePath);
			hash.Append(localID);
			return hash.GetHashCode();
		}

		public static int GetHash(Hash128 localHash128, long localId, string localSourcePath)
		{
			Hash128 hash = localHash128;
			hash.Append(localSourcePath);
			hash.Append(localId);
			return hash.GetHashCode();
		}
	}

	public List<AssetRecord> assetRecords = new List<AssetRecord>();
}
