using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DissolveEntityMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private int? __pbn__time;

	private bool? __pbn__isShow;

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

	[ProtoMember(2, Name = "time")]
	public int time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(3)]
	public bool isShow
	{
		get
		{
			return __pbn__isShow == true;
		}
		set
		{
			__pbn__isShow = value;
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

	public void SetTime(int time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetIsShow(bool isShow)
	{
		if (!ProtoPoolBase.CheckDefault(isShow))
		{
			this.isShow = isShow;
		}
	}

	public bool ShouldSerializeIsShow()
	{
		return __pbn__isShow.HasValue;
	}

	public void ResetIsShow()
	{
		__pbn__isShow = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetTime();
		ResetIsShow();
	}
}
