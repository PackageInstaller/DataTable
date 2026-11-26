using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public static class FileUtils
{
	public static string staticFullPath;

	public static string staticRelativePath;

	public static string ReadAllText(string path)
	{
		using StreamReader streamReader = new StreamReader(path);
		return streamReader.ReadToEnd();
	}

	public static void WriteAllText(string path, string content)
	{
		File.WriteAllText(path, content);
	}

	public static void WriteAllBytes(string path, byte[] content)
	{
		File.WriteAllBytes(path, content);
	}

	public static void EnsurePath(string path)
	{
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
	}

	public static string GetInternalDataStoreFolder(bool fullPath = false, bool editorOnly = true)
	{
		string text = "";
		if (string.IsNullOrEmpty(staticFullPath))
		{
			string path = Path.Combine(Application.dataPath, Path.Combine("UMA", "InternalDataStore"));
			if (Directory.Exists(path))
			{
				staticFullPath = path;
			}
			else
			{
				string[] directories = Directory.GetDirectories(Application.dataPath, "InternalDataStore", SearchOption.AllDirectories);
				if (directories.Length == 1)
				{
					staticFullPath = directories[0];
				}
				else
				{
					Debug.LogError("Unable to find internal data store path or duplicate folders exist!!!");
				}
			}
			staticRelativePath = Path.Combine("Assets", staticFullPath.Substring(Application.dataPath.Length + 1));
		}
		text = ((!fullPath) ? staticRelativePath : staticFullPath);
		text = ((!editorOnly) ? Path.Combine(text, Path.Combine("InGame", "Resources")) : Path.Combine(text, "InEditor"));
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		if (fullPath)
		{
			text = Path.GetFullPath(text);
		}
		return text;
	}
}
