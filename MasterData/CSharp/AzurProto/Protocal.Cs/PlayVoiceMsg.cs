using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayVoiceMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private int? __pbn__voiceId;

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
	public int voiceId
	{
		get
		{
			return __pbn__voiceId.GetValueOrDefault();
		}
		set
		{
			__pbn__voiceId = value;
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

	public void SetVoiceId(int voiceId)
	{
		if (!ProtoPoolBase.CheckDefault(voiceId))
		{
			this.voiceId = voiceId;
		}
	}

	public bool ShouldSerializeVoiceId()
	{
		return __pbn__voiceId.HasValue;
	}

	public void ResetVoiceId()
	{
		__pbn__voiceId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetVoiceId();
	}
}
