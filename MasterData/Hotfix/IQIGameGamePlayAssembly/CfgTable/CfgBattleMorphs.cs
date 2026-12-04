using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgBattleMorphs
{
	public int Id { get; private set; }

	public int CurHeroSkin { get; private set; }

	public string DesEntityAsset { get; private set; }

	public string MorEntityAsset { get; private set; }

	private CfgBattleMorphs(ByteBuf _buf, _TbCommonBattleMorphs _commonData)
	{
		Id = _buf.ReadInt();
		CurHeroSkin = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		DesEntityAsset = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		MorEntityAsset = _commonData._field1.get_Item(index2);
	}

	internal static CfgBattleMorphs DeserializeCfgBattleMorphs(ByteBuf _buf, _TbCommonBattleMorphs _commonData)
	{
		return new CfgBattleMorphs(_buf, _commonData);
	}
}
