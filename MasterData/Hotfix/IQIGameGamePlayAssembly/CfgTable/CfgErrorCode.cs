using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgErrorCode
{
	public int Id { get; private set; }

	public string Describe { get; private set; }

	private CfgErrorCode(ByteBuf _buf, _TbCommonErrorCode _commonData)
	{
		Id = _buf.ReadInt();
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgErrorCode DeserializeCfgErrorCode(ByteBuf _buf, _TbCommonErrorCode _commonData)
	{
		return new CfgErrorCode(_buf, _commonData);
	}
}
