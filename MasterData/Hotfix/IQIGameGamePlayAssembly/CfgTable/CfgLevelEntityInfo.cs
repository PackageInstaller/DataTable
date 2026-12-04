using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgLevelEntityInfo
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	private CfgLevelEntityInfo(ByteBuf _buf, _TbCommonLevelEntityInfo _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgLevelEntityInfo DeserializeCfgLevelEntityInfo(ByteBuf _buf, _TbCommonLevelEntityInfo _commonData)
	{
		return new CfgLevelEntityInfo(_buf, _commonData);
	}
}
