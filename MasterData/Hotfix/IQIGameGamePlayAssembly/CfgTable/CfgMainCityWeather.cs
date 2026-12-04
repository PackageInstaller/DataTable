using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMainCityWeather
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Icon { get; private set; }

	public IReadOnlyList<int> Weight { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> Time { get; private set; }

	public IReadOnlyList<int> Performance { get; private set; }

	private CfgMainCityWeather(ByteBuf _buf, _TbCommonMainCityWeather _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Weight = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Time = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Performance = _commonData._field3.get_Item(index4);
	}

	internal static CfgMainCityWeather DeserializeCfgMainCityWeather(ByteBuf _buf, _TbCommonMainCityWeather _commonData)
	{
		return new CfgMainCityWeather(_buf, _commonData);
	}
}
