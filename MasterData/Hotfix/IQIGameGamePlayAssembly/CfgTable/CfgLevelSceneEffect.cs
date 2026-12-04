using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelSceneEffect
{
	private string _EffectRes_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string EffectRes { get; private set; }

	public IReadOnlyList<int> Position { get; private set; }

	public string EffectRes_fullPath => _EffectRes_fullPath ?? (_EffectRes_fullPath = "Res/03_Prefabs/Effect/Scenes_Effect/" + EffectRes + ".prefab");

	private CfgLevelSceneEffect(ByteBuf _buf, _TbCommonLevelSceneEffect _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		EffectRes = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Position = _commonData._field1.get_Item(index2);
	}

	internal static CfgLevelSceneEffect DeserializeCfgLevelSceneEffect(ByteBuf _buf, _TbCommonLevelSceneEffect _commonData)
	{
		return new CfgLevelSceneEffect(_buf, _commonData);
	}
}
