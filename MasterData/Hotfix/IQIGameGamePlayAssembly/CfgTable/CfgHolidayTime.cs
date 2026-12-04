using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgHolidayTime
{
	public int Id { get; private set; }

	public string HolidayStartTime { get; private set; }

	public string HolidayEndTime { get; private set; }

	public int HolidayTag { get; private set; }

	private CfgHolidayTime(ByteBuf _buf, _TbCommonHolidayTime _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		HolidayStartTime = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		HolidayEndTime = _commonData._field1.get_Item(index2);
		HolidayTag = _buf.ReadInt();
	}

	internal static CfgHolidayTime DeserializeCfgHolidayTime(ByteBuf _buf, _TbCommonHolidayTime _commonData)
	{
		return new CfgHolidayTime(_buf, _commonData);
	}
}
