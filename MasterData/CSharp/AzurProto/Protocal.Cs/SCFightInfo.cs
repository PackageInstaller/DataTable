using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFightInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__battleId;

	private uint? __pbn__fightStart;

	private uint? __pbn__aiPlayerId;

	[ProtoMember(1, Name = "battle_id")]
	public uint battleId
	{
		get
		{
			return __pbn__battleId.GetValueOrDefault();
		}
		set
		{
			__pbn__battleId = value;
		}
	}

	[ProtoMember(2, Name = "objs")]
	public List<FObjInfo> objs { get; } = new List<FObjInfo>();

	[ProtoMember(3, Name = "obj_keys")]
	public List<ObjKey> objKeys { get; } = new List<ObjKey>();

	[ProtoMember(4)]
	public uint fightStart
	{
		get
		{
			return __pbn__fightStart.GetValueOrDefault();
		}
		set
		{
			__pbn__fightStart = value;
		}
	}

	[ProtoMember(5, Name = "ai_player_id")]
	public uint aiPlayerId
	{
		get
		{
			return __pbn__aiPlayerId.GetValueOrDefault();
		}
		set
		{
			__pbn__aiPlayerId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBattleId(uint battleId)
	{
		if (!ProtoPoolBase.CheckDefault(battleId))
		{
			this.battleId = battleId;
		}
	}

	public bool ShouldSerializeBattleId()
	{
		return __pbn__battleId.HasValue;
	}

	public void ResetBattleId()
	{
		__pbn__battleId = null;
	}

	public void SetFightStart(uint fightStart)
	{
		if (!ProtoPoolBase.CheckDefault(fightStart))
		{
			this.fightStart = fightStart;
		}
	}

	public bool ShouldSerializeFightStart()
	{
		return __pbn__fightStart.HasValue;
	}

	public void ResetFightStart()
	{
		__pbn__fightStart = null;
	}

	public void SetAiPlayerId(uint aiPlayerId)
	{
		if (!ProtoPoolBase.CheckDefault(aiPlayerId))
		{
			this.aiPlayerId = aiPlayerId;
		}
	}

	public bool ShouldSerializeAiPlayerId()
	{
		return __pbn__aiPlayerId.HasValue;
	}

	public void ResetAiPlayerId()
	{
		__pbn__aiPlayerId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBattleId();
		foreach (FObjInfo obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		foreach (ObjKey objKey in objKeys)
		{
			if (objKey != null)
			{
				ProtoFactory.Recycle(objKey);
			}
		}
		objKeys.Clear();
		ResetFightStart();
		ResetAiPlayerId();
	}
}
