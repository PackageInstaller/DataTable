using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgMainCityFoodBuff
{
	private string _AnimRes_fullPath;

	public int Id { get; private set; }

	public int MallId { get; private set; }

	public string AnimRes { get; private set; }

	public int Sound { get; private set; }

	public string AnimRes_fullPath => _AnimRes_fullPath ?? (_AnimRes_fullPath = "Res/03_Prefabs/Effect/food_effect/" + AnimRes + ".prefab");

	private CfgMainCityFoodBuff(ByteBuf _buf, _TbCommonMainCityFoodBuff _commonData)
	{
		Id = _buf.ReadInt();
		MallId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AnimRes = _commonData._field0.get_Item(index);
		Sound = _buf.ReadInt();
	}

	internal static CfgMainCityFoodBuff DeserializeCfgMainCityFoodBuff(ByteBuf _buf, _TbCommonMainCityFoodBuff _commonData)
	{
		return new CfgMainCityFoodBuff(_buf, _commonData);
	}
}
