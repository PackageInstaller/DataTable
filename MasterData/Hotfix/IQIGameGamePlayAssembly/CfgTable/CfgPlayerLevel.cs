using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPlayerLevel
{
	public int Id { get; private set; }

	public int Level { get; private set; }

	public string Name { get; private set; }

	public string Image { get; private set; }

	public int Experience { get; private set; }

	public IReadOnlyList<int> ItemList { get; private set; }

	public int EnergyMax { get; private set; }

	public int EnergyRecovery { get; private set; }

	private CfgPlayerLevel(ByteBuf _buf, _TbCommonPlayerLevel _commonData)
	{
		Id = _buf.ReadInt();
		Level = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Image = _commonData._field0.get_Item(index);
		Experience = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		ItemList = _commonData._field1.get_Item(index2);
		EnergyMax = _buf.ReadInt();
		EnergyRecovery = _buf.ReadInt();
	}

	internal static CfgPlayerLevel DeserializeCfgPlayerLevel(ByteBuf _buf, _TbCommonPlayerLevel _commonData)
	{
		return new CfgPlayerLevel(_buf, _commonData);
	}
}
