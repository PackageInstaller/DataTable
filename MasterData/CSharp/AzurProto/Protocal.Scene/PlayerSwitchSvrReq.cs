using System.ComponentModel;
using ProtoBuf;
using Protocal.Cs;

namespace Protocal.Scene;

[ProtoContract]
public class PlayerSwitchSvrReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__oldGs;

	private string __pbn__gsId;

	[ProtoMember(1)]
	[DefaultValue("")]
	public string oldGs
	{
		get
		{
			return __pbn__oldGs ?? "";
		}
		set
		{
			__pbn__oldGs = value;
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

	[ProtoMember(3, Name = "switch_info")]
	public SwitchSvrInfo switchInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOldGs(string oldGs)
	{
		if (!ProtoPoolBase.CheckDefault(oldGs))
		{
			this.oldGs = oldGs;
		}
	}

	public bool ShouldSerializeOldGs()
	{
		return __pbn__oldGs != null;
	}

	public void ResetOldGs()
	{
		__pbn__oldGs = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOldGs();
		ResetGsId();
		if (switchInfo != null)
		{
			ProtoFactory.Recycle(switchInfo);
			switchInfo = null;
		}
	}
}
