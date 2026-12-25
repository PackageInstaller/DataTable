using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoLevelPropertiesProvider : CommonPropertiesProvider
{
	private int _0024dx;

	private int _0024Dx;

	public FaBaoLevelPropertiesProvider(int p1, int p2)
	{
		_0024dx = p1;
		_0024acb(p2);
	}

	public void _0024acb(int p1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_0024dx);
		if (configDataFaBaoInfo == null)
		{
			return;
		}
		_0024Dx = p1;
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(_0024Dx);
		if (levelInfo == null)
		{
			return;
		}
		_0024wBb();
		foreach (CommonPropertyInfo properties in levelInfo.PropertiesList)
		{
			_0024UBb(properties);
		}
		_0024uBb();
	}
}
