using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelParam
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public PlayEventParamRecordMode RecordMode { get; private set; }

	public int DefaultValue { get; private set; }

	private CfgLevelParam(ByteBuf _buf, _TbCommonLevelParam _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		RecordMode = (PlayEventParamRecordMode)_buf.ReadInt();
		DefaultValue = _buf.ReadInt();
	}

	internal static CfgLevelParam DeserializeCfgLevelParam(ByteBuf _buf, _TbCommonLevelParam _commonData)
	{
		return new CfgLevelParam(_buf, _commonData);
	}
}
