using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Group : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private byte[] __pbn__groupName;

	private ulong? __pbn__control;

	private byte[] __pbn__petDuelGroupInfo;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "heros")]
	public List<GroupHeroPos> heros { get; } = new List<GroupHeroPos>();

	[ProtoMember(3, Name = "group_name")]
	public byte[] groupName
	{
		get
		{
			return __pbn__groupName;
		}
		set
		{
			__pbn__groupName = value;
		}
	}

	[ProtoMember(4, Name = "control")]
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

	[ProtoMember(5, Name = "pet_duel_group_info")]
	public byte[] petDuelGroupInfo
	{
		get
		{
			return __pbn__petDuelGroupInfo;
		}
		set
		{
			__pbn__petDuelGroupInfo = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetGroupName(byte[] groupName)
	{
		if (!ProtoPoolBase.CheckDefault(groupName))
		{
			this.groupName = groupName;
		}
	}

	public bool ShouldSerializeGroupName()
	{
		return __pbn__groupName != null;
	}

	public void ResetGroupName()
	{
		__pbn__groupName = null;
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

	public void SetPetDuelGroupInfo(byte[] petDuelGroupInfo)
	{
		if (!ProtoPoolBase.CheckDefault(petDuelGroupInfo))
		{
			this.petDuelGroupInfo = petDuelGroupInfo;
		}
	}

	public bool ShouldSerializePetDuelGroupInfo()
	{
		return __pbn__petDuelGroupInfo != null;
	}

	public void ResetPetDuelGroupInfo()
	{
		__pbn__petDuelGroupInfo = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		foreach (GroupHeroPos hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		ResetGroupName();
		ResetControl();
		ResetPetDuelGroupInfo();
	}
}
