using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NovicePackInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private bool? __pbn__bought;

	private uint? __pbn__loginDays;

	private uint? __pbn__groupId;

	private NovicePackStatus? __pbn__status;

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

	[ProtoMember(2, Name = "bought")]
	public bool bought
	{
		get
		{
			return __pbn__bought == true;
		}
		set
		{
			__pbn__bought = value;
		}
	}

	[ProtoMember(3, Name = "login_days")]
	public uint loginDays
	{
		get
		{
			return __pbn__loginDays.GetValueOrDefault();
		}
		set
		{
			__pbn__loginDays = value;
		}
	}

	[ProtoMember(4, Name = "already_fetched")]
	public uint[] alreadyFetcheds { get; set; }

	[ProtoMember(5, Name = "group_id")]
	public uint groupId
	{
		get
		{
			return __pbn__groupId.GetValueOrDefault();
		}
		set
		{
			__pbn__groupId = value;
		}
	}

	[ProtoMember(6, Name = "status")]
	[DefaultValue(NovicePackStatus.NpsUnbought)]
	public NovicePackStatus status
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

	public void SetBought(bool bought)
	{
		if (!ProtoPoolBase.CheckDefault(bought))
		{
			this.bought = bought;
		}
	}

	public bool ShouldSerializeBought()
	{
		return __pbn__bought.HasValue;
	}

	public void ResetBought()
	{
		__pbn__bought = null;
	}

	public void SetLoginDays(uint loginDays)
	{
		if (!ProtoPoolBase.CheckDefault(loginDays))
		{
			this.loginDays = loginDays;
		}
	}

	public bool ShouldSerializeLoginDays()
	{
		return __pbn__loginDays.HasValue;
	}

	public void ResetLoginDays()
	{
		__pbn__loginDays = null;
	}

	public void SetGroupId(uint groupId)
	{
		if (!ProtoPoolBase.CheckDefault(groupId))
		{
			this.groupId = groupId;
		}
	}

	public bool ShouldSerializeGroupId()
	{
		return __pbn__groupId.HasValue;
	}

	public void ResetGroupId()
	{
		__pbn__groupId = null;
	}

	public void SetStatus(NovicePackStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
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
		ResetId();
		ResetBought();
		ResetLoginDays();
		alreadyFetcheds = null;
		ResetGroupId();
		ResetStatus();
	}
}
