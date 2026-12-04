using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgPlayerParam
{
	public int Id { get; private set; }

	public int Value { get; private set; }

	private CfgPlayerParam(ByteBuf _buf, _TbCommonPlayerParam _commonData)
	{
		Id = _buf.ReadInt();
		Value = _buf.ReadInt();
	}

	internal static CfgPlayerParam DeserializeCfgPlayerParam(ByteBuf _buf, _TbCommonPlayerParam _commonData)
	{
		return new CfgPlayerParam(_buf, _commonData);
	}
}
