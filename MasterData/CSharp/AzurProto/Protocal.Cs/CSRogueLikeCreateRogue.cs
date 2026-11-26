using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeCreateRogue : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rogueId;

	private ulong? __pbn__control;

	private bool? __pbn__force;

	[ProtoMember(1, Name = "rogue_id")]
	public uint rogueId
	{
		get
		{
			return __pbn__rogueId.GetValueOrDefault();
		}
		set
		{
			__pbn__rogueId = value;
		}
	}

	[ProtoMember(2, Name = "control")]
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

	[ProtoMember(3, Name = "heros")]
	public List<CSWearPet> heros { get; } = new List<CSWearPet>();

	[ProtoMember(4, Name = "force")]
	public bool force
	{
		get
		{
			return __pbn__force == true;
		}
		set
		{
			__pbn__force = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRogueId(uint rogueId)
	{
		if (!ProtoPoolBase.CheckDefault(rogueId))
		{
			this.rogueId = rogueId;
		}
	}

	public bool ShouldSerializeRogueId()
	{
		return __pbn__rogueId.HasValue;
	}

	public void ResetRogueId()
	{
		__pbn__rogueId = null;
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

	public void SetForce(bool force)
	{
		if (!ProtoPoolBase.CheckDefault(force))
		{
			this.force = force;
		}
	}

	public bool ShouldSerializeForce()
	{
		return __pbn__force.HasValue;
	}

	public void ResetForce()
	{
		__pbn__force = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRogueId();
		ResetControl();
		foreach (CSWearPet hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		ResetForce();
	}
}
