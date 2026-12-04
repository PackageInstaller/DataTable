using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgRoleRandomName
{
	public int Id { get; private set; }

	public string Name1 { get; private set; }

	public string Name2 { get; private set; }

	public string Name3 { get; private set; }

	private CfgRoleRandomName(ByteBuf _buf, _TbCommonRoleRandomName _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Name1 = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Name2 = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Name3 = _commonData._field2.get_Item(index3);
	}

	internal static CfgRoleRandomName DeserializeCfgRoleRandomName(ByteBuf _buf, _TbCommonRoleRandomName _commonData)
	{
		return new CfgRoleRandomName(_buf, _commonData);
	}
}
