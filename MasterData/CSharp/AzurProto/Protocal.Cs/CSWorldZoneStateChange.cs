using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldZoneStateChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cfgId;

	private bool? __pbn__state;

	[ProtoMember(1, Name = "cfg_id")]
	public uint cfgId
	{
		get
		{
			return __pbn__cfgId.GetValueOrDefault();
		}
		set
		{
			__pbn__cfgId = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	public bool state
	{
		get
		{
			return __pbn__state == true;
		}
		set
		{
			__pbn__state = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCfgId(uint cfgId)
	{
		if (!ProtoPoolBase.CheckDefault(cfgId))
		{
			this.cfgId = cfgId;
		}
	}

	public bool ShouldSerializeCfgId()
	{
		return __pbn__cfgId.HasValue;
	}

	public void ResetCfgId()
	{
		__pbn__cfgId = null;
	}

	public void SetState(bool state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCfgId();
		ResetState();
	}
}
