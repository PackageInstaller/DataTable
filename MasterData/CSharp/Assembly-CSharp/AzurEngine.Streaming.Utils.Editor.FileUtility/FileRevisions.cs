using System;
using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streaming.Utils.Editor.FileUtility;

public class FileRevisions : ScriptableObject
{
	public enum BakeType
	{
		Brg,
		Collier,
		Plant
	}

	[Serializable]
	public class FileRevisionCache
	{
		public string filePath;

		public int revision;
	}

	public string p4Branch;

	public BakeType bakeType;

	public string platform;

	public bool newCache;

	public List<FileRevisionCache> fileRevisionsCache;

	public Dictionary<string, FileRevisionCache> revisionsCacheDict;

	public void OnEnable()
	{
		revisionsCacheDict = new Dictionary<string, FileRevisionCache>();
		if (fileRevisionsCache == null)
		{
			fileRevisionsCache = new List<FileRevisionCache>();
		}
		foreach (FileRevisionCache item in fileRevisionsCache)
		{
			revisionsCacheDict.set_Item(item.filePath, item);
		}
	}

	public void UpdateFileRevisions(string filePath, int revision)
	{
		revisionsCacheDict.get_Item(filePath).revision = revision;
	}
}
