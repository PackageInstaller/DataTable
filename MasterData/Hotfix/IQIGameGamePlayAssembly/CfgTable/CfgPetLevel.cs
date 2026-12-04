using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgPetLevel
{
	public int Id { get; private set; }

	public int NextEXP { get; private set; }

	public int ReturnEXP { get; private set; }

	public int attrPercentUp { get; private set; }

	private CfgPetLevel(ByteBuf _buf, _TbCommonPetLevel _commonData)
	{
		Id = _buf.ReadInt();
		NextEXP = _buf.ReadInt();
		ReturnEXP = _buf.ReadInt();
		attrPercentUp = _buf.ReadInt();
	}

	internal static CfgPetLevel DeserializeCfgPetLevel(ByteBuf _buf, _TbCommonPetLevel _commonData)
	{
		return new CfgPetLevel(_buf, _commonData);
	}
}
