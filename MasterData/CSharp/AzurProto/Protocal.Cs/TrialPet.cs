using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TrialPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private bool? __pbn__isTrial;

	private ulong? __pbn__id;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "is_trial")]
	public bool isTrial
	{
		get
		{
			return __pbn__isTrial == true;
		}
		set
		{
			__pbn__isTrial = value;
		}
	}

	[ProtoMember(3, Name = "id")]
	public ulong id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetIsTrial(bool isTrial)
	{
		if (!ProtoPoolBase.CheckDefault(isTrial))
		{
			this.isTrial = isTrial;
		}
	}

	public bool ShouldSerializeIsTrial()
	{
		return __pbn__isTrial.HasValue;
	}

	public void ResetIsTrial()
	{
		__pbn__isTrial = null;
	}

	public void SetId(ulong id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetIsTrial();
		ResetId();
	}
}
