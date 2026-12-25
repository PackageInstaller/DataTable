using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using behaviac;

namespace ProjectU.BT;

public class CacheFileManager : FileManager
{
	private Dictionary<string, byte[]> _0024kf = new Dictionary<string, byte[]>();

	public override byte[] _0024Ezc(string p1, string p2)
	{
		if (p2 == ".bson")
		{
			p2 += ".bytes";
		}
		p1 += p2;
		if (!_0024kf.TryGetValue(p1, out var value))
		{
			DebugUtility._0024WDb("CacheFileManager::FileOpen Failed filePath:{0}", p1);
		}
		return value;
	}

	public override bool _0024gzc(string p1, string p2)
	{
		return _0024kf.ContainsKey(p1);
	}

	public void _0024lg(string p1, byte[] p2)
	{
		p1 = p1.Replace('\\', '/');
		_0024kf.Add(p1, p2);
	}

	public void _0024Lg()
	{
		_0024kf.Clear();
	}
}
