using System;

public class GFVersion : IEquatable<GFVersion>
{
	private int _Major = -1;

	private int _Minor = -1;

	private int _Client = -1;

	private int _Res = -1;

	private int _Code = -1;

	private string _Binary = "";

	public int Major => _Major;

	public int Minor => _Minor;

	public int Res => _Res;

	public int Code => _Code;

	public int Client => _Client;

	public string Binary => _Binary;

	public GFVersion(int major, int minor, int res)
	{
		_Major = major;
		_Minor = minor;
		_Res = res;
		_Code = -1;
		_Client = -1;
	}

	public GFVersion(int major, int minor, int client, int code, int res)
	{
		_Major = major;
		_Minor = minor;
		_Client = client;
		_Res = res;
		_Code = code;
		_Binary = string.Empty;
	}

	public GFVersion(int major, int minor, int client, string binary)
	{
		_Major = major;
		_Minor = minor;
		_Client = client;
		_Res = -1;
		_Code = -1;
		_Binary = binary;
	}

	public static GFVersion Parse(string input)
	{
		if (TryParse(input, out var result))
		{
			return result;
		}
		return null;
	}

	public static bool TryParse(string input, out GFVersion result)
	{
		result = null;
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		string[] array = input.Split(FOLNGIKNDAM.NPALCHGPCEG);
		if (array.Length < 3)
		{
			return false;
		}
		if (!int.TryParse(array[0], out var result2))
		{
			return false;
		}
		if (!int.TryParse(array[1], out var result3))
		{
			return false;
		}
		if (!int.TryParse(array[2], out var result4))
		{
			return false;
		}
		if (array.Length == 3)
		{
			int res = result4;
			result = new GFVersion(result2, result3, res);
			return true;
		}
		if (array.Length == 4)
		{
			string binary = array[3];
			result = new GFVersion(result2, result3, result4, binary);
		}
		else if (array.Length == 5)
		{
			if (!int.TryParse(array[3], out var result5))
			{
				return false;
			}
			if (!int.TryParse(array[4], out var result6))
			{
				return false;
			}
			result = new GFVersion(result2, result3, result4, result5, result6);
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		GFVersion gFVersion = obj as GFVersion;
		if (!(gFVersion == null) && _Major == gFVersion._Major && _Minor == gFVersion._Minor && _Res == gFVersion._Res && _Code == gFVersion._Code && _Client == gFVersion._Client)
		{
			return _Binary == gFVersion._Binary;
		}
		return false;
	}

	public bool Equals(GFVersion obj)
	{
		if (!(obj == null) && _Major == obj._Major && _Minor == obj._Minor && _Res == obj._Res && _Code == obj._Code && _Client == obj._Client)
		{
			return _Binary == obj._Binary;
		}
		return false;
	}

	public override string ToString()
	{
		if (_Code == -1)
		{
			if (string.IsNullOrEmpty(_Binary))
			{
				return $"{_Major}.{_Minor}.{_Res}";
			}
			return $"{_Major}.{_Minor}.{_Client}.{_Binary}";
		}
		return $"{_Major}.{_Minor}.{_Client}.{_Code}.{_Res}";
	}

	public static bool operator ==(GFVersion v1, GFVersion v2)
	{
		return v1?.Equals(v2) ?? ((object)v2 == null);
	}

	public static bool operator !=(GFVersion v1, GFVersion v2)
	{
		return !(v1 == v2);
	}
}
