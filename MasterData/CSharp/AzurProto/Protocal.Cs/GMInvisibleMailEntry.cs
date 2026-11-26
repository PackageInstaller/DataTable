using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GMInvisibleMailEntry : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailId;

	private byte[] __pbn__title;

	private uint? __pbn__templateId;

	private ulong? __pbn__latestReceivableAt;

	private byte[] __pbn__rewardList;

	[ProtoMember(1, Name = "mail_id")]
	public ulong mailId
	{
		get
		{
			return __pbn__mailId.GetValueOrDefault();
		}
		set
		{
			__pbn__mailId = value;
		}
	}

	[ProtoMember(2, Name = "title")]
	public byte[] title
	{
		get
		{
			return __pbn__title;
		}
		set
		{
			__pbn__title = value;
		}
	}

	[ProtoMember(3, Name = "template_id")]
	public uint templateId
	{
		get
		{
			return __pbn__templateId.GetValueOrDefault();
		}
		set
		{
			__pbn__templateId = value;
		}
	}

	[ProtoMember(4, Name = "arguments")]
	public List<GMInvisibleMailArgument> arguments { get; } = new List<GMInvisibleMailArgument>();

	[ProtoMember(5, Name = "latest_receivable_at")]
	public ulong latestReceivableAt
	{
		get
		{
			return __pbn__latestReceivableAt.GetValueOrDefault();
		}
		set
		{
			__pbn__latestReceivableAt = value;
		}
	}

	[ProtoMember(6, Name = "reward_list")]
	public byte[] rewardList
	{
		get
		{
			return __pbn__rewardList;
		}
		set
		{
			__pbn__rewardList = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailId(ulong mailId)
	{
		if (!ProtoPoolBase.CheckDefault(mailId))
		{
			this.mailId = mailId;
		}
	}

	public bool ShouldSerializeMailId()
	{
		return __pbn__mailId.HasValue;
	}

	public void ResetMailId()
	{
		__pbn__mailId = null;
	}

	public void SetTitle(byte[] title)
	{
		if (!ProtoPoolBase.CheckDefault(title))
		{
			this.title = title;
		}
	}

	public bool ShouldSerializeTitle()
	{
		return __pbn__title != null;
	}

	public void ResetTitle()
	{
		__pbn__title = null;
	}

	public void SetTemplateId(uint templateId)
	{
		if (!ProtoPoolBase.CheckDefault(templateId))
		{
			this.templateId = templateId;
		}
	}

	public bool ShouldSerializeTemplateId()
	{
		return __pbn__templateId.HasValue;
	}

	public void ResetTemplateId()
	{
		__pbn__templateId = null;
	}

	public void SetLatestReceivableAt(ulong latestReceivableAt)
	{
		if (!ProtoPoolBase.CheckDefault(latestReceivableAt))
		{
			this.latestReceivableAt = latestReceivableAt;
		}
	}

	public bool ShouldSerializeLatestReceivableAt()
	{
		return __pbn__latestReceivableAt.HasValue;
	}

	public void ResetLatestReceivableAt()
	{
		__pbn__latestReceivableAt = null;
	}

	public void SetRewardList(byte[] rewardList)
	{
		if (!ProtoPoolBase.CheckDefault(rewardList))
		{
			this.rewardList = rewardList;
		}
	}

	public bool ShouldSerializeRewardList()
	{
		return __pbn__rewardList != null;
	}

	public void ResetRewardList()
	{
		__pbn__rewardList = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetTitle();
		ResetTemplateId();
		foreach (GMInvisibleMailArgument argument in arguments)
		{
			if (argument != null)
			{
				ProtoFactory.Recycle(argument);
			}
		}
		arguments.Clear();
		ResetLatestReceivableAt();
		ResetRewardList();
	}
}
