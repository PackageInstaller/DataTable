using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace GameLogic.UI;

public class FakeAtlas
{
	private string _path = "";

	public FakeAtlas(string in_path)
	{
		_path = in_path;
	}

	public Sprite GetSprite(string in_spriteName)
	{
		string path = _path + in_spriteName;
		return Singleton<AssetsManager>.Get().Load<Sprite>(path);
	}
}
