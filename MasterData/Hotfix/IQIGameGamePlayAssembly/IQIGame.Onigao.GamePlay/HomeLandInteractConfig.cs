using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandInteractConfig)]
public class HomeLandInteractConfig : ISerializeByteBuf
{
	public List<Vector3> InteractPos;

	public void Serialize(ByteBuf _buf)
	{
		InteractPos.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		InteractPos = null;
		InteractPos = InteractPos.DeserializeList(_buf);
	}
}
