using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoLevelPropertiesProvider : CommonPropertiesProvider
{
	private int _0024MW;

	private int _0024nW;

	public FaBaoLevelPropertiesProvider(int _1, int _1)
	{
		_0024MW = _1;
		_0024vbb(_1);
	}

	public void _0024vbb(int _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_0024MW);
		if (configDataFaBaoInfo == null)
		{
			return;
		}
		_0024nW = _1;
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(_0024nW);
		if (levelInfo == null)
		{
			return;
		}
		_0024rbb();
		foreach (CommonPropertyInfo properties in levelInfo.PropertiesList)
		{
			_0024Pbb(properties);
		}
		_0024pbb();
	}
}
