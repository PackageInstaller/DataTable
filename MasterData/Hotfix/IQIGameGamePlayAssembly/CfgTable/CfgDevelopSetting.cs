using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgDevelopSetting
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Type { get; private set; }

	public bool Default { get; private set; }

	private CfgDevelopSetting(ByteBuf _buf, _TbCommonDevelopSetting _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Name = _commonData._field0.get_Item(index);
		Type = _buf.ReadInt();
		Default = _buf.ReadBool();
	}

	internal static CfgDevelopSetting DeserializeCfgDevelopSetting(ByteBuf _buf, _TbCommonDevelopSetting _commonData)
	{
		return new CfgDevelopSetting(_buf, _commonData);
	}
}
