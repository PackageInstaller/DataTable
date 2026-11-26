using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSDestroyAreaLineReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	private string __pbn__fromGate;

	[ProtoMember(1, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(2, Name = "area_line")]
	public uint areaLine
	{
		get
		{
			return __pbn__areaLine.GetValueOrDefault();
		}
		set
		{
			__pbn__areaLine = value;
		}
	}

	[ProtoMember(3, Name = "from_gate")]
	[DefaultValue("")]
	public string fromGate
	{
		get
		{
			return __pbn__fromGate ?? "";
		}
		set
		{
			__pbn__fromGate = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetAreaLine(uint areaLine)
	{
		if (!ProtoPoolBase.CheckDefault(areaLine))
		{
			this.areaLine = areaLine;
		}
	}

	public bool ShouldSerializeAreaLine()
	{
		return __pbn__areaLine.HasValue;
	}

	public void ResetAreaLine()
	{
		__pbn__areaLine = null;
	}

	public void SetFromGate(string fromGate)
	{
		if (!ProtoPoolBase.CheckDefault(fromGate))
		{
			this.fromGate = fromGate;
		}
	}

	public bool ShouldSerializeFromGate()
	{
		return __pbn__fromGate != null;
	}

	public void ResetFromGate()
	{
		__pbn__fromGate = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAreaId();
		ResetAreaLine();
		ResetFromGate();
	}
}
