using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueTeam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__control;

	[ProtoMember(1, Name = "control")]
	public ulong control
	{
		get
		{
			return __pbn__control.GetValueOrDefault();
		}
		set
		{
			__pbn__control = value;
		}
	}

	[ProtoMember(2, Name = "members")]
	public List<CSWearPet> members { get; } = new List<CSWearPet>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetControl(ulong control)
	{
		if (!ProtoPoolBase.CheckDefault(control))
		{
			this.control = control;
		}
	}

	public bool ShouldSerializeControl()
	{
		return __pbn__control.HasValue;
	}

	public void ResetControl()
	{
		__pbn__control = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetControl();
		foreach (CSWearPet member in members)
		{
			if (member != null)
			{
				ProtoFactory.Recycle(member);
			}
		}
		members.Clear();
	}
}
