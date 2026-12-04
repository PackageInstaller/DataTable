using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgSceneGround
{
	private string _FootPrint_fullPath;

	public int Id { get; private set; }

	public string FootSteps { get; private set; }

	public string FootPrint { get; private set; }

	public int MoveDust { get; private set; }

	public string FootPrint_fullPath => _FootPrint_fullPath ?? (_FootPrint_fullPath = "Res/03_Prefabs/Common/FootPrint/" + FootPrint + ".prefab");

	private CfgSceneGround(ByteBuf _buf, _TbCommonSceneGround _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		FootSteps = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		FootPrint = _commonData._field1.get_Item(index2);
		MoveDust = _buf.ReadInt();
	}

	internal static CfgSceneGround DeserializeCfgSceneGround(ByteBuf _buf, _TbCommonSceneGround _commonData)
	{
		return new CfgSceneGround(_buf, _commonData);
	}
}
