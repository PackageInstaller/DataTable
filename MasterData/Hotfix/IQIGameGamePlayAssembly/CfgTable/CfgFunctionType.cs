using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgFunctionType
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string LockNotice { get; private set; }

	public int PreFunctionType { get; private set; }

	public bool IsShow { get; private set; }

	private CfgFunctionType(ByteBuf _buf, _TbCommonFunctionType _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Name = _commonData._field0.get_Item(index);
		LockNotice = TableCenter.GetI18NText(_buf.ReadInt());
		PreFunctionType = _buf.ReadInt();
		IsShow = _buf.ReadBool();
	}

	internal static CfgFunctionType DeserializeCfgFunctionType(ByteBuf _buf, _TbCommonFunctionType _commonData)
	{
		return new CfgFunctionType(_buf, _commonData);
	}
}
