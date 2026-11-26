using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssGlobalView : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rotationId;

	private uint? __pbn__rotationModeEndTime;

	private uint? __pbn__curLevel;

	private uint? __pbn__totalStar;

	private bool? __pbn__inheritNotifyFlag;

	private AbyssModeType? __pbn__mode;

	[ProtoMember(1, Name = "rotation_id")]
	public uint rotationId
	{
		get
		{
			return __pbn__rotationId.GetValueOrDefault();
		}
		set
		{
			__pbn__rotationId = value;
		}
	}

	[ProtoMember(2, Name = "rotation_mode_end_time")]
	public uint rotationModeEndTime
	{
		get
		{
			return __pbn__rotationModeEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__rotationModeEndTime = value;
		}
	}

	[ProtoMember(3, Name = "cur_level")]
	public uint curLevel
	{
		get
		{
			return __pbn__curLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__curLevel = value;
		}
	}

	[ProtoMember(4, Name = "total_star")]
	public uint totalStar
	{
		get
		{
			return __pbn__totalStar.GetValueOrDefault();
		}
		set
		{
			__pbn__totalStar = value;
		}
	}

	[ProtoMember(5, Name = "inherit_notify_flag")]
	public bool inheritNotifyFlag
	{
		get
		{
			return __pbn__inheritNotifyFlag == true;
		}
		set
		{
			__pbn__inheritNotifyFlag = value;
		}
	}

	[ProtoMember(6, Name = "mode")]
	[DefaultValue(AbyssModeType.AbyssModeNull)]
	public AbyssModeType mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRotationId(uint rotationId)
	{
		if (!ProtoPoolBase.CheckDefault(rotationId))
		{
			this.rotationId = rotationId;
		}
	}

	public bool ShouldSerializeRotationId()
	{
		return __pbn__rotationId.HasValue;
	}

	public void ResetRotationId()
	{
		__pbn__rotationId = null;
	}

	public void SetRotationModeEndTime(uint rotationModeEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(rotationModeEndTime))
		{
			this.rotationModeEndTime = rotationModeEndTime;
		}
	}

	public bool ShouldSerializeRotationModeEndTime()
	{
		return __pbn__rotationModeEndTime.HasValue;
	}

	public void ResetRotationModeEndTime()
	{
		__pbn__rotationModeEndTime = null;
	}

	public void SetCurLevel(uint curLevel)
	{
		if (!ProtoPoolBase.CheckDefault(curLevel))
		{
			this.curLevel = curLevel;
		}
	}

	public bool ShouldSerializeCurLevel()
	{
		return __pbn__curLevel.HasValue;
	}

	public void ResetCurLevel()
	{
		__pbn__curLevel = null;
	}

	public void SetTotalStar(uint totalStar)
	{
		if (!ProtoPoolBase.CheckDefault(totalStar))
		{
			this.totalStar = totalStar;
		}
	}

	public bool ShouldSerializeTotalStar()
	{
		return __pbn__totalStar.HasValue;
	}

	public void ResetTotalStar()
	{
		__pbn__totalStar = null;
	}

	public void SetInheritNotifyFlag(bool inheritNotifyFlag)
	{
		if (!ProtoPoolBase.CheckDefault(inheritNotifyFlag))
		{
			this.inheritNotifyFlag = inheritNotifyFlag;
		}
	}

	public bool ShouldSerializeInheritNotifyFlag()
	{
		return __pbn__inheritNotifyFlag.HasValue;
	}

	public void ResetInheritNotifyFlag()
	{
		__pbn__inheritNotifyFlag = null;
	}

	public void SetMode(AbyssModeType mode)
	{
		if (!ProtoPoolBase.CheckDefault(in mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRotationId();
		ResetRotationModeEndTime();
		ResetCurLevel();
		ResetTotalStar();
		ResetInheritNotifyFlag();
		ResetMode();
	}
}
