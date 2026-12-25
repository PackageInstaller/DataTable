using System;
using System.IO;
using System.Text;

namespace BlackJack.ProjectU.Misc;

public class FileUtility
{
	public static string ReadText(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return string.Empty;
		}
		try
		{
			string text = File.ReadAllText(p1, Encoding.UTF8);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.ReadText Error: " + ex);
		}
		return string.Empty;
	}

	public static bool WriteText(string p1, string p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		try
		{
			File.WriteAllText(p1, p2, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteText Error: " + ex);
		}
		return false;
	}

	public static bool AppendText(string p1, string p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		try
		{
			File.AppendAllText(p1, p2, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteText Error: " + ex);
		}
		return false;
	}

	public static byte[] ReadBytes(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		try
		{
			return File.ReadAllBytes(p1);
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.ReadBytes Error: " + ex);
		}
		return null;
	}

	public static bool WriteBytes(string p1, byte[] p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		if (p2 == null || p2.Length == 0)
		{
			return false;
		}
		try
		{
			File.WriteAllBytes(p1, p2);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteBytes Error: " + ex);
		}
		return false;
	}

	public static bool WriteLines(string p1, string[] p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		if (p2 == null || p2.Length == 0)
		{
			return false;
		}
		try
		{
			File.WriteAllLines(p1, p2, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteBytes Error: " + ex);
		}
		return false;
	}

	public static bool DeleteFile(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		try
		{
			File.Delete(p1);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.DeleteFile Error: " + ex);
		}
		return false;
	}

	public static bool IsFileExist(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		try
		{
			return new FileInfo(p1).Exists;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.IsFileExist Error: " + ex);
		}
		return false;
	}
}
