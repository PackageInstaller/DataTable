using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SetPerformActionMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__actionType;

	private string __pbn__animName;

	private int? __pbn__crossfadeTime;

	private int? __pbn__waitTime;

	private bool? __pbn__hideHud;

	private bool? __pbn__needAutoStop;

	private int? __pbn__performID;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2)]
	public uint actionType
	{
		get
		{
			return __pbn__actionType.GetValueOrDefault();
		}
		set
		{
			__pbn__actionType = value;
		}
	}

	[ProtoMember(3)]
	[DefaultValue("")]
	public string animName
	{
		get
		{
			return __pbn__animName ?? "";
		}
		set
		{
			__pbn__animName = value;
		}
	}

	[ProtoMember(4)]
	public int crossfadeTime
	{
		get
		{
			return __pbn__crossfadeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__crossfadeTime = value;
		}
	}

	[ProtoMember(5)]
	public int waitTime
	{
		get
		{
			return __pbn__waitTime.GetValueOrDefault();
		}
		set
		{
			__pbn__waitTime = value;
		}
	}

	[ProtoMember(6)]
	public bool hideHud
	{
		get
		{
			return __pbn__hideHud == true;
		}
		set
		{
			__pbn__hideHud = value;
		}
	}

	[ProtoMember(7)]
	public bool needAutoStop
	{
		get
		{
			return __pbn__needAutoStop == true;
		}
		set
		{
			__pbn__needAutoStop = value;
		}
	}

	[ProtoMember(8)]
	public int performID
	{
		get
		{
			return __pbn__performID.GetValueOrDefault();
		}
		set
		{
			__pbn__performID = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetActionType(uint actionType)
	{
		if (!ProtoPoolBase.CheckDefault(actionType))
		{
			this.actionType = actionType;
		}
	}

	public bool ShouldSerializeActionType()
	{
		return __pbn__actionType.HasValue;
	}

	public void ResetActionType()
	{
		__pbn__actionType = null;
	}

	public void SetAnimName(string animName)
	{
		if (!ProtoPoolBase.CheckDefault(animName))
		{
			this.animName = animName;
		}
	}

	public bool ShouldSerializeAnimName()
	{
		return __pbn__animName != null;
	}

	public void ResetAnimName()
	{
		__pbn__animName = null;
	}

	public void SetCrossfadeTime(int crossfadeTime)
	{
		if (!ProtoPoolBase.CheckDefault(crossfadeTime))
		{
			this.crossfadeTime = crossfadeTime;
		}
	}

	public bool ShouldSerializeCrossfadeTime()
	{
		return __pbn__crossfadeTime.HasValue;
	}

	public void ResetCrossfadeTime()
	{
		__pbn__crossfadeTime = null;
	}

	public void SetWaitTime(int waitTime)
	{
		if (!ProtoPoolBase.CheckDefault(waitTime))
		{
			this.waitTime = waitTime;
		}
	}

	public bool ShouldSerializeWaitTime()
	{
		return __pbn__waitTime.HasValue;
	}

	public void ResetWaitTime()
	{
		__pbn__waitTime = null;
	}

	public void SetHideHud(bool hideHud)
	{
		if (!ProtoPoolBase.CheckDefault(hideHud))
		{
			this.hideHud = hideHud;
		}
	}

	public bool ShouldSerializeHideHud()
	{
		return __pbn__hideHud.HasValue;
	}

	public void ResetHideHud()
	{
		__pbn__hideHud = null;
	}

	public void SetNeedAutoStop(bool needAutoStop)
	{
		if (!ProtoPoolBase.CheckDefault(needAutoStop))
		{
			this.needAutoStop = needAutoStop;
		}
	}

	public bool ShouldSerializeNeedAutoStop()
	{
		return __pbn__needAutoStop.HasValue;
	}

	public void ResetNeedAutoStop()
	{
		__pbn__needAutoStop = null;
	}

	public void SetPerformID(int performID)
	{
		if (!ProtoPoolBase.CheckDefault(performID))
		{
			this.performID = performID;
		}
	}

	public bool ShouldSerializePerformID()
	{
		return __pbn__performID.HasValue;
	}

	public void ResetPerformID()
	{
		__pbn__performID = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetActionType();
		ResetAnimName();
		ResetCrossfadeTime();
		ResetWaitTime();
		ResetHideHud();
		ResetNeedAutoStop();
		ResetPerformID();
	}
}
