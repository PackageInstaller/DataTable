using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCLevelSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curLevel;

	private uint? __pbn__freeSet;

	private uint? __pbn__setTime;

	[ProtoMember(1, Name = "cur_level")]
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

	[ProtoMember(2, Name = "free_set")]
	public uint freeSet
	{
		get
		{
			return __pbn__freeSet.GetValueOrDefault();
		}
		set
		{
			__pbn__freeSet = value;
		}
	}

	[ProtoMember(3, Name = "set_time")]
	public uint setTime
	{
		get
		{
			return __pbn__setTime.GetValueOrDefault();
		}
		set
		{
			__pbn__setTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetFreeSet(uint freeSet)
	{
		if (!ProtoPoolBase.CheckDefault(freeSet))
		{
			this.freeSet = freeSet;
		}
	}

	public bool ShouldSerializeFreeSet()
	{
		return __pbn__freeSet.HasValue;
	}

	public void ResetFreeSet()
	{
		__pbn__freeSet = null;
	}

	public void SetSetTime(uint setTime)
	{
		if (!ProtoPoolBase.CheckDefault(setTime))
		{
			this.setTime = setTime;
		}
	}

	public bool ShouldSerializeSetTime()
	{
		return __pbn__setTime.HasValue;
	}

	public void ResetSetTime()
	{
		__pbn__setTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurLevel();
		ResetFreeSet();
		ResetSetTime();
	}
}
