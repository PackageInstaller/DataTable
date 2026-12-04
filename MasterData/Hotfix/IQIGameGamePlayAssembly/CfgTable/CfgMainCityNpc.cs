using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMainCityNpc
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int EntityId { get; private set; }

	private CfgMainCityNpc(ByteBuf _buf, _TbCommonMainCityNpc _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		EntityId = _buf.ReadInt();
	}

	internal static CfgMainCityNpc DeserializeCfgMainCityNpc(ByteBuf _buf, _TbCommonMainCityNpc _commonData)
	{
		return new CfgMainCityNpc(_buf, _commonData);
	}
}
