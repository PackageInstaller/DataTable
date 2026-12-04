using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BattleSceneConfig)]
public class BattleSceneConfig : SerializeCustomConfig
{
	public string sceneName;

	public List<BattleSceneVector2Config> redPos = new List<BattleSceneVector2Config>();

	public List<BattleSceneVector2Config> bluePos = new List<BattleSceneVector2Config>();

	public long radius;

	public BattleSceneVector2Config redForward = new BattleSceneVector2Config(1, 0);

	public BattleSceneVector2Config blueForward = new BattleSceneVector2Config(-1, 0);

	public List<BattleSceneMapCol> map = new List<BattleSceneMapCol>();

	public List<BattleSceneObstruct> obstruct = new List<BattleSceneObstruct>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(sceneName);
		_buf.SerializeList(redPos);
		_buf.SerializeList(bluePos);
		_buf.WriteLong(radius);
		_buf.SerializeObject(redForward);
		_buf.SerializeObject(blueForward);
		_buf.SerializeList(map);
		_buf.SerializeList(obstruct);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		sceneName = _buf.ReadString();
		redPos = _buf.DeSerializeList<BattleSceneVector2Config>();
		bluePos = _buf.DeSerializeList<BattleSceneVector2Config>();
		radius = _buf.ReadLong();
		redForward = _buf.DeSerializeObject<BattleSceneVector2Config>();
		blueForward = _buf.DeSerializeObject<BattleSceneVector2Config>();
		map = _buf.DeSerializeList<BattleSceneMapCol>();
		obstruct = _buf.DeSerializeList<BattleSceneObstruct>();
		OnDeSerialize(_buf);
	}
}
