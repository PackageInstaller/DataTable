using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoLevelPropertiesProvider : CommonPropertiesProvider
{
	private int _0024JW;

	private int _0024kW;

	public FaBaoLevelPropertiesProvider(int _1, int _1)
	{
		_0024JW = _1;
		_0024Tbb(_1);
	}

	public void _0024Tbb(int _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_0024JW);
		if (configDataFaBaoInfo == null)
		{
			return;
		}
		_0024kW = _1;
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(_0024kW);
		if (levelInfo == null)
		{
			return;
		}
		_0024Pbb();
		foreach (CommonPropertyInfo properties in levelInfo.PropertiesList)
		{
			_0024obb(properties);
		}
		_0024Nbb();
	}
}
