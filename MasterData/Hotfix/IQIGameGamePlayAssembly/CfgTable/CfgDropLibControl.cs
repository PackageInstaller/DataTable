using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgDropLibControl
{
	public int Id { get; private set; }

	public int DropLibId { get; private set; }

	public string ActivityStartTime { get; private set; }

	public string ActivityEndTime { get; private set; }

	public IReadOnlyList<int> ConditionId { get; private set; }

	public IReadOnlyList<int> ControlType { get; private set; }

	public IReadOnlyList<int> ExDropLibId { get; private set; }

	private CfgDropLibControl(ByteBuf _buf, _TbCommonDropLibControl _commonData)
	{
		Id = _buf.ReadInt();
		DropLibId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		ActivityStartTime = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		ActivityEndTime = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		ConditionId = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		ControlType = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		ExDropLibId = _commonData._field4.get_Item(index5);
	}

	internal static CfgDropLibControl DeserializeCfgDropLibControl(ByteBuf _buf, _TbCommonDropLibControl _commonData)
	{
		return new CfgDropLibControl(_buf, _commonData);
	}
}
