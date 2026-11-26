using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelSkillPauseSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private bool? __pbn__pause;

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

	[ProtoMember(2, Name = "pause")]
	public bool pause
	{
		get
		{
			return __pbn__pause == true;
		}
		set
		{
			__pbn__pause = value;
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

	public void SetPause(bool pause)
	{
		if (!ProtoPoolBase.CheckDefault(pause))
		{
			this.pause = pause;
		}
	}

	public bool ShouldSerializePause()
	{
		return __pbn__pause.HasValue;
	}

	public void ResetPause()
	{
		__pbn__pause = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetPause();
	}
}
