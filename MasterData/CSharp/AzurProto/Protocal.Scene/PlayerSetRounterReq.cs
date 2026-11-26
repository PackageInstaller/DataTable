using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class PlayerSetRounterReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__gateId;

	private string __pbn__gsId;

	private uint? __pbn__statue;

	[ProtoMember(1)]
	[DefaultValue("")]
	public string gateId
	{
		get
		{
			return __pbn__gateId ?? "";
		}
		set
		{
			__pbn__gateId = value;
		}
	}

	[ProtoMember(2)]
	[DefaultValue("")]
	public string gsId
	{
		get
		{
			return __pbn__gsId ?? "";
		}
		set
		{
			__pbn__gsId = value;
		}
	}

	[ProtoMember(3, Name = "statue")]
	public uint statue
	{
		get
		{
			return __pbn__statue.GetValueOrDefault();
		}
		set
		{
			__pbn__statue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGateId(string gateId)
	{
		if (!ProtoPoolBase.CheckDefault(gateId))
		{
			this.gateId = gateId;
		}
	}

	public bool ShouldSerializeGateId()
	{
		return __pbn__gateId != null;
	}

	public void ResetGateId()
	{
		__pbn__gateId = null;
	}

	public void SetGsId(string gsId)
	{
		if (!ProtoPoolBase.CheckDefault(gsId))
		{
			this.gsId = gsId;
		}
	}

	public bool ShouldSerializeGsId()
	{
		return __pbn__gsId != null;
	}

	public void ResetGsId()
	{
		__pbn__gsId = null;
	}

	public void SetStatue(uint statue)
	{
		if (!ProtoPoolBase.CheckDefault(statue))
		{
			this.statue = statue;
		}
	}

	public bool ShouldSerializeStatue()
	{
		return __pbn__statue.HasValue;
	}

	public void ResetStatue()
	{
		__pbn__statue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGateId();
		ResetGsId();
		ResetStatue();
	}
}
