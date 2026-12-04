using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class GamePlay_EntityShowConditionData_Extend
{
	public static void Serialize(this EntityShowConditionData v, ByteBuf _buf)
	{
		_buf.WriteBool(v != null);
		if (v != null)
		{
			_buf.WriteInt(v.questCid);
			_buf.WriteInt((int)v.questState);
		}
	}

	public static EntityShowConditionData Deserialize(this EntityShowConditionData _, ByteBuf _buf)
	{
		if (!_buf.ReadBool())
		{
			return null;
		}
		return new EntityShowConditionData
		{
			questCid = _buf.ReadInt(),
			questState = (EntityShowCondQuestState)_buf.ReadInt()
		};
	}

	public static void SerializeList(this IReadOnlyList<EntityShowConditionData> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<EntityShowConditionData> DeserializeList(this IReadOnlyList<EntityShowConditionData> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<EntityShowConditionData> list = new List<EntityShowConditionData>(num);
		for (int i = 0; i < num; i++)
		{
			EntityShowConditionData _2 = null;
			list.Add(_2.Deserialize(buf));
		}
		return list;
	}

	public static EntityShowConditionData[] DeserializeArray(this EntityShowConditionData[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		EntityShowConditionData[] array = new EntityShowConditionData[num];
		for (int i = 0; i < num; i++)
		{
			EntityShowConditionData _2 = null;
			array[i] = _2.Deserialize(buf);
		}
		return array;
	}
}
