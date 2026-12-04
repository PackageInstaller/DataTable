using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgPetIncubateRandomPool
{
	public int Id { get; private set; }

	public int Cost { get; private set; }

	public int Time { get; private set; }

	public int FatigueValue { get; private set; }

	private CfgPetIncubateRandomPool(ByteBuf _buf, _TbCommonPetIncubateRandomPool _commonData)
	{
		Id = _buf.ReadInt();
		Cost = _buf.ReadInt();
		Time = _buf.ReadInt();
		FatigueValue = _buf.ReadInt();
	}

	internal static CfgPetIncubateRandomPool DeserializeCfgPetIncubateRandomPool(ByteBuf _buf, _TbCommonPetIncubateRandomPool _commonData)
	{
		return new CfgPetIncubateRandomPool(_buf, _commonData);
	}
}
