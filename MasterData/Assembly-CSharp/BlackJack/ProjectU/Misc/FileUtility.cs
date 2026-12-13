using System;
using System.IO;
using System.Text;

namespace BlackJack.ProjectU.Misc;

public class FileUtility
{
	public static string ReadText(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Empty;
		}
		try
		{
			string text = File.ReadAllText(_1, Encoding.UTF8);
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

	public static bool WriteText(string _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		try
		{
			File.WriteAllText(_1, _1, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteText Error: " + ex);
		}
		return false;
	}

	public static bool AppendText(string _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		try
		{
			File.AppendAllText(_1, _1, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteText Error: " + ex);
		}
		return false;
	}

	public static byte[] ReadBytes(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		try
		{
			return File.ReadAllBytes(_1);
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.ReadBytes Error: " + ex);
		}
		return null;
	}

	public static bool WriteBytes(string _1, byte[] _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		if (_1 == null || _1.Length == 0)
		{
			return false;
		}
		try
		{
			File.WriteAllBytes(_1, _1);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteBytes Error: " + ex);
		}
		return false;
	}

	public static bool WriteLines(string _1, string[] _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		if (_1 == null || _1.Length == 0)
		{
			return false;
		}
		try
		{
			File.WriteAllLines(_1, _1, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.WriteBytes Error: " + ex);
		}
		return false;
	}

	public static bool DeleteFile(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		try
		{
			File.Delete(_1);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.DeleteFile Error: " + ex);
		}
		return false;
	}

	public static bool IsFileExist(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		try
		{
			return new FileInfo(_1).Exists;
		}
		catch (Exception ex)
		{
			Debug.LogError("FileUtility.IsFileExist Error: " + ex);
		}
		return false;
	}
}
