using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MediaPackPlayMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private string __pbn__effectKey;

	private int? __pbn__duration;

	private uint? __pbn__bindType;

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
	[DefaultValue("")]
	public string effectKey
	{
		get
		{
			return __pbn__effectKey ?? "";
		}
		set
		{
			__pbn__effectKey = value;
		}
	}

	[ProtoMember(3, Name = "duration")]
	public int duration
	{
		get
		{
			return __pbn__duration.GetValueOrDefault();
		}
		set
		{
			__pbn__duration = value;
		}
	}

	[ProtoMember(4)]
	public uint bindType
	{
		get
		{
			return __pbn__bindType.GetValueOrDefault();
		}
		set
		{
			__pbn__bindType = value;
		}
	}

	[ProtoMember(5, Name = "offset")]
	public Position offset { get; set; }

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

	public void SetEffectKey(string effectKey)
	{
		if (!ProtoPoolBase.CheckDefault(effectKey))
		{
			this.effectKey = effectKey;
		}
	}

	public bool ShouldSerializeEffectKey()
	{
		return __pbn__effectKey != null;
	}

	public void ResetEffectKey()
	{
		__pbn__effectKey = null;
	}

	public void SetDuration(int duration)
	{
		if (!ProtoPoolBase.CheckDefault(duration))
		{
			this.duration = duration;
		}
	}

	public bool ShouldSerializeDuration()
	{
		return __pbn__duration.HasValue;
	}

	public void ResetDuration()
	{
		__pbn__duration = null;
	}

	public void SetBindType(uint bindType)
	{
		if (!ProtoPoolBase.CheckDefault(bindType))
		{
			this.bindType = bindType;
		}
	}

	public bool ShouldSerializeBindType()
	{
		return __pbn__bindType.HasValue;
	}

	public void ResetBindType()
	{
		__pbn__bindType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetEffectKey();
		ResetDuration();
		ResetBindType();
		if (offset != null)
		{
			ProtoFactory.Recycle(offset);
			offset = null;
		}
	}
}
