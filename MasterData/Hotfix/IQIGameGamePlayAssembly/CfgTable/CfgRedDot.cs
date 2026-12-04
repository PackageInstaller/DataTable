using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgRedDot
{
	public int Id { get; private set; }

	public int Parent { get; private set; }

	public bool FunctionNode { get; private set; }

	private CfgRedDot(ByteBuf _buf, _TbCommonRedDot _commonData)
	{
		Id = _buf.ReadInt();
		Parent = _buf.ReadInt();
		FunctionNode = _buf.ReadBool();
	}

	internal static CfgRedDot DeserializeCfgRedDot(ByteBuf _buf, _TbCommonRedDot _commonData)
	{
		return new CfgRedDot(_buf, _commonData);
	}
}
