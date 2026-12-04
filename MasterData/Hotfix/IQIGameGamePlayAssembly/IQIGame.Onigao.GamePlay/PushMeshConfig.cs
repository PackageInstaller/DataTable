using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.PushMeshConfig)]
public class PushMeshConfig : SerializeCustomConfig
{
	public float Height;

	public Vector2 Offset;

	public List<PushMeshPointConfig> Points;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteFloat(Height);
		Offset.Serialize(_buf);
		_buf.SerializeList(Points);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		Height = _buf.ReadFloat();
		Offset = default;
		Offset = Offset.Deserialize(_buf);
		Points = _buf.DeSerializeList<PushMeshPointConfig>();
		OnDeSerialize(_buf);
	}
}
