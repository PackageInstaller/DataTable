using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgEquipLevel
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Level { get; private set; }

	public int NextExp { get; private set; }

	public int PlayerLevel { get; private set; }

	public int QualityLimit { get; private set; }

	private CfgEquipLevel(ByteBuf _buf, _TbCommonEquipLevel _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Level = _buf.ReadInt();
		NextExp = _buf.ReadInt();
		PlayerLevel = _buf.ReadInt();
		QualityLimit = _buf.ReadInt();
	}

	internal static CfgEquipLevel DeserializeCfgEquipLevel(ByteBuf _buf, _TbCommonEquipLevel _commonData)
	{
		return new CfgEquipLevel(_buf, _commonData);
	}
}
