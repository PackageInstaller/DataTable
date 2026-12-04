using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgNonLevelExecution
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public IReadOnlyList<int> ChildParams { get; private set; }

	public IReadOnlyList<int> Params { get; private set; }

	public IReadOnlyList<int> ExtraParams { get; private set; }

	private CfgNonLevelExecution(ByteBuf _buf, _TbCommonNonLevelExecution _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		ChildParams = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Params = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		ExtraParams = _commonData._field2.get_Item(index3);
	}

	internal static CfgNonLevelExecution DeserializeCfgNonLevelExecution(ByteBuf _buf, _TbCommonNonLevelExecution _commonData)
	{
		return new CfgNonLevelExecution(_buf, _commonData);
	}
}
