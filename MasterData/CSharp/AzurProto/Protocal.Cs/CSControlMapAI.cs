using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSControlMapAI : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum ControlObjType
	{
		[ProtoEnum(Name = "ALL")]
		All,
		[ProtoEnum(Name = "NPC")]
		Npc,
		[ProtoEnum(Name = "KIBO")]
		Kibo
	}

	private IExtension __pbn__extensionData;

	private ControlObjType? __pbn__controlType;

	private uint? __pbn__status;

	[ProtoMember(1, Name = "control_type")]
	[DefaultValue(ControlObjType.All)]
	public ControlObjType controlType
	{
		get
		{
			return __pbn__controlType.GetValueOrDefault();
		}
		set
		{
			__pbn__controlType = value;
		}
	}

	[ProtoMember(2, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetControlType(ControlObjType controlType)
	{
		if (!ProtoPoolBase.CheckDefault(in controlType))
		{
			this.controlType = controlType;
		}
	}

	public bool ShouldSerializeControlType()
	{
		return __pbn__controlType.HasValue;
	}

	public void ResetControlType()
	{
		__pbn__controlType = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetControlType();
		ResetStatus();
	}
}
