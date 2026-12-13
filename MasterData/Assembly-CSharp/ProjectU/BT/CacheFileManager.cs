using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using behaviac;

namespace ProjectU.BT;

public class CacheFileManager : FileManager
{
	private Dictionary<string, byte[]> _0024kf = new Dictionary<string, byte[]>();

	public override byte[] _0024NTc(string _1, string _1)
	{
		if (_1 == ".bson")
		{
			_1 += ".bytes";
		}
		_1 += _1;
		if (!_0024kf.TryGetValue(_1, out var value))
		{
			DebugUtility._0024Pdb("CacheFileManager::FileOpen Failed filePath:{0}", _1);
		}
		return value;
	}

	public override bool _0024pTc(string _1, string _1)
	{
		return _0024kf.ContainsKey(_1);
	}

	public void _0024Kg(string _1, byte[] _1)
	{
		_1 = _1.Replace('\\', '/');
		_0024kf.Add(_1, _1);
	}

	public void _0024lg()
	{
		_0024kf.Clear();
	}
}
