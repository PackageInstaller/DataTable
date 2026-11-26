using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjBattleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__hp;

	private uint? __pbn__sp;

	private uint? __pbn__reason;

	private uint? __pbn__aliveState;

	private uint? __pbn__rescueVal;

	private ulong? __pbn__finalBlowGuid;

	private string __pbn__debugInfo;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(3, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(4, Name = "sp")]
	public uint sp
	{
		get
		{
			return __pbn__sp.GetValueOrDefault();
		}
		set
		{
			__pbn__sp = value;
		}
	}

	[ProtoMember(5, Name = "reason")]
	public uint reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(6, Name = "alive_state")]
	public uint aliveState
	{
		get
		{
			return __pbn__aliveState.GetValueOrDefault();
		}
		set
		{
			__pbn__aliveState = value;
		}
	}

	[ProtoMember(7, Name = "rescue_val")]
	public uint rescueVal
	{
		get
		{
			return __pbn__rescueVal.GetValueOrDefault();
		}
		set
		{
			__pbn__rescueVal = value;
		}
	}

	[ProtoMember(8, Name = "final_blow_guid")]
	public ulong finalBlowGuid
	{
		get
		{
			return __pbn__finalBlowGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__finalBlowGuid = value;
		}
	}

	[ProtoMember(9, Name = "debug_info")]
	[DefaultValue("")]
	public string debugInfo
	{
		get
		{
			return __pbn__debugInfo ?? "";
		}
		set
		{
			__pbn__debugInfo = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
	}

	public void SetSp(uint sp)
	{
		if (!ProtoPoolBase.CheckDefault(sp))
		{
			this.sp = sp;
		}
	}

	public bool ShouldSerializeSp()
	{
		return __pbn__sp.HasValue;
	}

	public void ResetSp()
	{
		__pbn__sp = null;
	}

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public void SetAliveState(uint aliveState)
	{
		if (!ProtoPoolBase.CheckDefault(aliveState))
		{
			this.aliveState = aliveState;
		}
	}

	public bool ShouldSerializeAliveState()
	{
		return __pbn__aliveState.HasValue;
	}

	public void ResetAliveState()
	{
		__pbn__aliveState = null;
	}

	public void SetRescueVal(uint rescueVal)
	{
		if (!ProtoPoolBase.CheckDefault(rescueVal))
		{
			this.rescueVal = rescueVal;
		}
	}

	public bool ShouldSerializeRescueVal()
	{
		return __pbn__rescueVal.HasValue;
	}

	public void ResetRescueVal()
	{
		__pbn__rescueVal = null;
	}

	public void SetFinalBlowGuid(ulong finalBlowGuid)
	{
		if (!ProtoPoolBase.CheckDefault(finalBlowGuid))
		{
			this.finalBlowGuid = finalBlowGuid;
		}
	}

	public bool ShouldSerializeFinalBlowGuid()
	{
		return __pbn__finalBlowGuid.HasValue;
	}

	public void ResetFinalBlowGuid()
	{
		__pbn__finalBlowGuid = null;
	}

	public void SetDebugInfo(string debugInfo)
	{
		if (!ProtoPoolBase.CheckDefault(debugInfo))
		{
			this.debugInfo = debugInfo;
		}
	}

	public bool ShouldSerializeDebugInfo()
	{
		return __pbn__debugInfo != null;
	}

	public void ResetDebugInfo()
	{
		__pbn__debugInfo = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetHp();
		ResetSp();
		ResetReason();
		ResetAliveState();
		ResetRescueVal();
		ResetFinalBlowGuid();
		ResetDebugInfo();
	}
}
