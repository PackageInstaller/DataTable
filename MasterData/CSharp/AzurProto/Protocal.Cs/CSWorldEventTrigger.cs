using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldEventTrigger : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cfgId;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCfgId();
	}
}
