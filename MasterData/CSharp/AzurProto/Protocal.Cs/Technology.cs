using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Technology : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__subType;

	private uint? __pbn__subLevel;

	private uint? __pbn__lastTime;

	private uint? __pbn__maxSubLevel;

	private bool? __pbn__isOpened;

	[ProtoMember(1)]
	public uint subType
	{
		get
		{
			return __pbn__subType.GetValueOrDefault();
		}
		set
		{
			__pbn__subType = value;
		}
	}

	[ProtoMember(2)]
	public uint subLevel
	{
		get
		{
			return __pbn__subLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__subLevel = value;
		}
	}

	[ProtoMember(3)]
	public uint lastTime
	{
		get
		{
			return __pbn__lastTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastTime = value;
		}
	}

	[ProtoMember(4)]
	public uint maxSubLevel
	{
		get
		{
			return __pbn__maxSubLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__maxSubLevel = value;
		}
	}

	[ProtoMember(5)]
	public bool isOpened
	{
		get
		{
			return __pbn__isOpened == true;
		}
		set
		{
			__pbn__isOpened = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSubType(uint subType)
	{
		if (!ProtoPoolBase.CheckDefault(subType))
		{
			this.subType = subType;
		}
	}

	public bool ShouldSerializeSubType()
	{
		return __pbn__subType.HasValue;
	}

	public void ResetSubType()
	{
		__pbn__subType = null;
	}

	public void SetSubLevel(uint subLevel)
	{
		if (!ProtoPoolBase.CheckDefault(subLevel))
		{
			this.subLevel = subLevel;
		}
	}

	public bool ShouldSerializeSubLevel()
	{
		return __pbn__subLevel.HasValue;
	}

	public void ResetSubLevel()
	{
		__pbn__subLevel = null;
	}

	public void SetLastTime(uint lastTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastTime))
		{
			this.lastTime = lastTime;
		}
	}

	public bool ShouldSerializeLastTime()
	{
		return __pbn__lastTime.HasValue;
	}

	public void ResetLastTime()
	{
		__pbn__lastTime = null;
	}

	public void SetMaxSubLevel(uint maxSubLevel)
	{
		if (!ProtoPoolBase.CheckDefault(maxSubLevel))
		{
			this.maxSubLevel = maxSubLevel;
		}
	}

	public bool ShouldSerializeMaxSubLevel()
	{
		return __pbn__maxSubLevel.HasValue;
	}

	public void ResetMaxSubLevel()
	{
		__pbn__maxSubLevel = null;
	}

	public void SetIsOpened(bool isOpened)
	{
		if (!ProtoPoolBase.CheckDefault(isOpened))
		{
			this.isOpened = isOpened;
		}
	}

	public bool ShouldSerializeIsOpened()
	{
		return __pbn__isOpened.HasValue;
	}

	public void ResetIsOpened()
	{
		__pbn__isOpened = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSubType();
		ResetSubLevel();
		ResetLastTime();
		ResetMaxSubLevel();
		ResetIsOpened();
	}
}
