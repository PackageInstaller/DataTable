using System;
using System.Collections.Generic;
using System.IO;

namespace IQIGame.Onigao.HotUpdate;

[Serializable]
public class PatchFileInfo
{
	public const int DefaultTag = 2;

	public string filePath;

	public long fileSize;

	public string fileMd5;

	public List<int> tags = new List<int>(2);

	public static void ValidateTags(IList<int> tags, string source)
	{
		if (tags == null)
		{
			return;
		}
		for (int i = 0; i < tags.Count; i++)
		{
			if (tags.get_Item(i) <= 0)
			{
				throw new InvalidDataException($"非法资源tag {tags.get_Item(i)}，必须为正整数（0不再使用）。来源: {source}");
			}
		}
	}
}
