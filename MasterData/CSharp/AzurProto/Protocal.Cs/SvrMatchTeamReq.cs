using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SvrMatchTeamReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__optionId;

	private uint? __pbn__pid;

	private uint? __pbn__time;

	private bool? __pbn__ready;

	private uint? __pbn__transferMsgId;

	private string __pbn__transferData;

	[ProtoMember(1, Name = "option_id")]
	public uint optionId
	{
		get
		{
			return __pbn__optionId.GetValueOrDefault();
		}
		set
		{
			__pbn__optionId = value;
		}
	}

	[ProtoMember(2, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(3, Name = "invite")]
	public InviteData invite { get; set; }

	[ProtoMember(4, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(5, Name = "ready")]
	public bool ready
	{
		get
		{
			return __pbn__ready == true;
		}
		set
		{
			__pbn__ready = value;
		}
	}

	[ProtoMember(6, Name = "member_data")]
	public List<MatchTeamMemberData> memberDatas { get; } = new List<MatchTeamMemberData>();

	[ProtoMember(7, Name = "team_data")]
	public CSSyncMatchTeamData teamData { get; set; }

	[ProtoMember(8, Name = "transfer_msg_id")]
	public uint transferMsgId
	{
		get
		{
			return __pbn__transferMsgId.GetValueOrDefault();
		}
		set
		{
			__pbn__transferMsgId = value;
		}
	}

	[ProtoMember(9, Name = "transfer_data")]
	[DefaultValue("")]
	public string transferData
	{
		get
		{
			return __pbn__transferData ?? "";
		}
		set
		{
			__pbn__transferData = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOptionId(uint optionId)
	{
		if (!ProtoPoolBase.CheckDefault(optionId))
		{
			this.optionId = optionId;
		}
	}

	public bool ShouldSerializeOptionId()
	{
		return __pbn__optionId.HasValue;
	}

	public void ResetOptionId()
	{
		__pbn__optionId = null;
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetReady(bool ready)
	{
		if (!ProtoPoolBase.CheckDefault(ready))
		{
			this.ready = ready;
		}
	}

	public bool ShouldSerializeReady()
	{
		return __pbn__ready.HasValue;
	}

	public void ResetReady()
	{
		__pbn__ready = null;
	}

	public void SetTransferMsgId(uint transferMsgId)
	{
		if (!ProtoPoolBase.CheckDefault(transferMsgId))
		{
			this.transferMsgId = transferMsgId;
		}
	}

	public bool ShouldSerializeTransferMsgId()
	{
		return __pbn__transferMsgId.HasValue;
	}

	public void ResetTransferMsgId()
	{
		__pbn__transferMsgId = null;
	}

	public void SetTransferData(string transferData)
	{
		if (!ProtoPoolBase.CheckDefault(transferData))
		{
			this.transferData = transferData;
		}
	}

	public bool ShouldSerializeTransferData()
	{
		return __pbn__transferData != null;
	}

	public void ResetTransferData()
	{
		__pbn__transferData = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOptionId();
		ResetPid();
		if (invite != null)
		{
			ProtoFactory.Recycle(invite);
			invite = null;
		}
		ResetTime();
		ResetReady();
		foreach (MatchTeamMemberData memberData in memberDatas)
		{
			if (memberData != null)
			{
				ProtoFactory.Recycle(memberData);
			}
		}
		memberDatas.Clear();
		if (teamData != null)
		{
			ProtoFactory.Recycle(teamData);
			teamData = null;
		}
		ResetTransferMsgId();
		ResetTransferData();
	}
}
