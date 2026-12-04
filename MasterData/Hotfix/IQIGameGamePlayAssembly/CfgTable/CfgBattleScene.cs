using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgBattleScene
{
	public int Id { get; private set; }

	public string BattleSceneFile { get; private set; }

	public int AudioID { get; private set; }

	public int ExciteAudioID { get; private set; }

	private CfgBattleScene(ByteBuf _buf, _TbCommonBattleScene _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		BattleSceneFile = _commonData._field0.get_Item(index);
		AudioID = _buf.ReadInt();
		ExciteAudioID = _buf.ReadInt();
	}

	internal static CfgBattleScene DeserializeCfgBattleScene(ByteBuf _buf, _TbCommonBattleScene _commonData)
	{
		return new CfgBattleScene(_buf, _commonData);
	}
}
