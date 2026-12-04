using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelCustomTriggerKey
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	private CfgLevelCustomTriggerKey(ByteBuf _buf, _TbCommonLevelCustomTriggerKey _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
	}

	internal static CfgLevelCustomTriggerKey DeserializeCfgLevelCustomTriggerKey(ByteBuf _buf, _TbCommonLevelCustomTriggerKey _commonData)
	{
		return new CfgLevelCustomTriggerKey(_buf, _commonData);
	}
}
