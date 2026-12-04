using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelDynamicKey
{
	public int Id { get; private set; }

	public string Key { get; private set; }

	private string Remark { get; set; }

	private CfgLevelDynamicKey(ByteBuf _buf, _TbCommonLevelDynamicKey _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Key = _commonData._field0.get_Item(index);
		Remark = _buf.ReadString();
	}

	internal static CfgLevelDynamicKey DeserializeCfgLevelDynamicKey(ByteBuf _buf, _TbCommonLevelDynamicKey _commonData)
	{
		return new CfgLevelDynamicKey(_buf, _commonData);
	}
}
