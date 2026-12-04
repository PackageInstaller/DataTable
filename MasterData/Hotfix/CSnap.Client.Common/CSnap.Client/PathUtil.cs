using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace CSnap.Client;

public static class PathUtil
{
	public enum EStandaloneType
	{
		Mobile,
		PC
	}

	public const string GameResPCFolderName = "Assets/GameRes/GameResPC";

	public const string GameResMobileFolderName = "Assets/GameRes/GameResMobile";

	public static string GetGameResPath()
	{
		return "Assets/GameRes/GameResMobile";
	}

	public static string GetGameResPath(EStandaloneType standaloneType)
	{
		if (standaloneType != EStandaloneType.PC)
		{
			return "Assets/GameRes/GameResMobile";
		}
		return "Assets/GameRes/GameResPC";
	}

	public static string GetExtension(string path)
	{
		int num = path.IndexOf('.');
		if (num < 0)
		{
			return string.Empty;
		}
		return path.Substring(num + 1);
	}

	public static string GetFilePathWithoutExtension(string path)
	{
		int num = path.IndexOf('.');
		if (num < 0)
		{
			return path;
		}
		return path.Substring(0, num);
	}

	public static string GetFileName(string path)
	{
		return Path.GetFileName(path);
	}

	public static string GetFileNameWithoutExtension(string path)
	{
		return Path.GetFileNameWithoutExtension(path);
	}

	public static string GetPlatformName()
	{
		return "Android";
	}

	public static void FixFileSlashes(ref string path)
	{
		char directorySeparatorChar = Path.DirectorySeparatorChar;
		char badChar = ((directorySeparatorChar == '\\') ? '/' : '\\');
		FixFileSlashes(ref path, directorySeparatorChar, badChar, addTrailingSlash: true);
	}

	public static void FixFileSlashes(ref string path, char separatorChar, char badChar, bool addTrailingSlash)
	{
		if (!string.IsNullOrEmpty(path))
		{
			path = path.Trim().Replace(badChar, separatorChar).TrimStart('\\');
			if (addTrailingSlash && !path.EndsWith(separatorChar.ToString()))
			{
				path += separatorChar;
			}
		}
	}

	public static string PathCombine(string path, params string[] args)
	{
		if (string.IsNullOrEmpty(path) || args.Length == 0)
		{
			return null;
		}
		if (args.Length == 1)
		{
			if (path.get_Chars(path.Length - 1) != '/')
			{
				return $"{path}/{args[0]}";
			}
			return $"{path}{args[0]}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(path);
		foreach (string value in args)
		{
			if (stringBuilder.get_Chars(stringBuilder.Length - 1) != '/')
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	public static string PathCombineWithEx(string path, string suffix, params string[] args)
	{
		if (string.IsNullOrEmpty(path) || args.Length == 0)
		{
			return null;
		}
		if (args.Length == 1)
		{
			return $"{path}/{args[0]}{suffix}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(path);
		foreach (string value in args)
		{
			if (stringBuilder.get_Chars(stringBuilder.Length - 1) != '/')
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(value);
		}
		stringBuilder.Append(suffix);
		return stringBuilder.ToString();
	}

	public static string PathAddEx(string path, string suffix)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(path);
		stringBuilder.Append(suffix);
		return stringBuilder.ToString();
	}

	public static string UniformPath(string path)
	{
		return path.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
	}

	public static string GetDirectoryName(string path)
	{
		return UniformPath(Path.GetDirectoryName(path));
	}

	public static void CreateDirectory(string dir)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(dir);
		if (!directoryInfo.Exists)
		{
			if (!directoryInfo.Parent.Exists)
			{
				CreateDirectory(directoryInfo.Parent.FullName);
			}
			directoryInfo.Create();
		}
	}

	public static void ClearDirectory(string dir)
	{
		if (Directory.Exists(dir))
		{
			Directory.Delete(dir, recursive: true);
		}
		Directory.CreateDirectory(dir);
	}

	public static async Task<byte[]> LoadFromStreamingAssets(string path)
	{
		string uri = path;
		if (Application.platform != RuntimePlatform.Android)
		{
			uri = "file:///" + path;
		}
		UnityWebRequest request = UnityWebRequest.Get(uri);
		request.timeout = 3000;
		UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = request.SendWebRequest();
		bool isDone = false;
		unityWebRequestAsyncOperation.completed += (AsyncOperation obj) =>
		{
			isDone = true;
		};
		await Task.Run(() =>
		{
			while (!isDone)
			{
				Thread.Sleep(100);
			}
		});
		if (request.result == UnityWebRequest.Result.Success)
		{
			return request.downloadHandler.data;
		}
		return null;
	}
}
