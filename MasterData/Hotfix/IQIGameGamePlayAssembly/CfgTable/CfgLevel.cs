using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgLevel
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public IReadOnlyList<int> Regions { get; private set; }

	public bool ResetOnLeave { get; private set; }

	private CfgLevel(ByteBuf _buf, _TbCommonLevel _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Regions = _commonData._field0.get_Item(index);
		ResetOnLeave = _buf.ReadBool();
	}

	internal static CfgLevel DeserializeCfgLevel(ByteBuf _buf, _TbCommonLevel _commonData)
	{
		return new CfgLevel(_buf, _commonData);
	}
}
