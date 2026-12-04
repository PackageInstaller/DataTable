using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AvatarTrailingEffect : BeanBase
{
	public readonly int Id;

	public readonly List<string> EffectSocket;

	public readonly List<int> EffectId;

	public readonly Dictionary<int, List<int>> SimulationDirection;

	public readonly int NormalEffectId;

	public readonly string SpeedyEffectSocket;

	public readonly int SpeedyEffectId;

	public readonly int BasicSequence;

	public readonly int ListIcon;

	public readonly int Name;

	public readonly int? Explain;

	public readonly int Quality;

	public readonly int ObtainId;

	public const int __ID__ = 2136282825;

	public AvatarTrailingEffect(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectSocket = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			EffectSocket.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectId = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EffectId.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		SimulationDirection = new Dictionary<int, List<int>>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key = _buf.ReadInt();
			int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num4);
			for (int l = 0; l < num4; l++)
			{
				int item3 = _buf.ReadInt();
				list.Add(item3);
			}
			SimulationDirection.Add(key, list);
		}
		NormalEffectId = _buf.ReadInt();
		SpeedyEffectSocket = _buf.ReadString();
		SpeedyEffectId = _buf.ReadInt();
		BasicSequence = _buf.ReadInt();
		ListIcon = _buf.ReadInt();
		Name = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		Quality = _buf.ReadInt();
		ObtainId = _buf.ReadInt();
	}

	public static AvatarTrailingEffect DeserializeAvatarTrailingEffect(ByteBuf _buf)
	{
		return new AvatarTrailingEffect(_buf);
	}

	public override int GetTypeId()
	{
		return 2136282825;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",EffectSocket:" + StringUtil.CollectionToString(EffectSocket) + ",EffectId:" + StringUtil.CollectionToString(EffectId) + ",SimulationDirection:" + StringUtil.CollectionToString(SimulationDirection) + ",NormalEffectId:" + NormalEffectId + ",SpeedyEffectSocket:" + SpeedyEffectSocket + ",SpeedyEffectId:" + SpeedyEffectId + ",BasicSequence:" + BasicSequence + ",ListIcon:" + ListIcon + ",name:" + Name + ",explain:" + Explain + ",quality:" + Quality + ",ObtainId:" + ObtainId + ",}";
	}
}
