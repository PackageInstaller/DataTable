using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgNonLevelServiceUnit
{
	public int Id { get; private set; }

	public int ExecCondition { get; private set; }

	public IReadOnlyList<int> MetExecution { get; private set; }

	public IReadOnlyList<int> UnmetExecution { get; private set; }

	private CfgNonLevelServiceUnit(ByteBuf _buf, _TbCommonNonLevelServiceUnit _commonData)
	{
		Id = _buf.ReadInt();
		ExecCondition = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		MetExecution = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		UnmetExecution = _commonData._field1.get_Item(index2);
	}

	internal static CfgNonLevelServiceUnit DeserializeCfgNonLevelServiceUnit(ByteBuf _buf, _TbCommonNonLevelServiceUnit _commonData)
	{
		return new CfgNonLevelServiceUnit(_buf, _commonData);
	}
}
