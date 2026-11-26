using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailView : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailId;

	private uint? __pbn__createTime;

	private byte[] __pbn__senderId;

	private uint? __pbn__templateId;

	private byte[] __pbn__title;

	private byte[] __pbn__content;

	private uint? __pbn__visibleTime;

	private uint? __pbn__expireTime;

	private bool? __pbn__read;

	private bool? __pbn__claimed;

	private bool? __pbn__favorite;

	private MailCategory? __pbn__category;

	private ulong? __pbn__gmId;

	private uint? __pbn__businessEventTime;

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

	[ProtoMember(2, Name = "create_time")]
	public uint createTime
	{
		get
		{
			return __pbn__createTime.GetValueOrDefault();
		}
		set
		{
			__pbn__createTime = value;
		}
	}

	[ProtoMember(3, Name = "sender_id")]
	public byte[] senderId
	{
		get
		{
			return __pbn__senderId;
		}
		set
		{
			__pbn__senderId = value;
		}
	}

	[ProtoMember(4, Name = "template_id")]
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

	[ProtoMember(5, Name = "args")]
	public List<ExtraInfo> args { get; } = new List<ExtraInfo>();

	[ProtoMember(6, Name = "title")]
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

	[ProtoMember(7, Name = "content")]
	public byte[] content
	{
		get
		{
			return __pbn__content;
		}
		set
		{
			__pbn__content = value;
		}
	}

	[ProtoMember(8, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(9, Name = "visible_time")]
	public uint visibleTime
	{
		get
		{
			return __pbn__visibleTime.GetValueOrDefault();
		}
		set
		{
			__pbn__visibleTime = value;
		}
	}

	[ProtoMember(10, Name = "expire_time")]
	public uint expireTime
	{
		get
		{
			return __pbn__expireTime.GetValueOrDefault();
		}
		set
		{
			__pbn__expireTime = value;
		}
	}

	[ProtoMember(11, Name = "read")]
	public bool read
	{
		get
		{
			return __pbn__read == true;
		}
		set
		{
			__pbn__read = value;
		}
	}

	[ProtoMember(12, Name = "claimed")]
	public bool claimed
	{
		get
		{
			return __pbn__claimed == true;
		}
		set
		{
			__pbn__claimed = value;
		}
	}

	[ProtoMember(13, Name = "favorite")]
	public bool favorite
	{
		get
		{
			return __pbn__favorite == true;
		}
		set
		{
			__pbn__favorite = value;
		}
	}

	[ProtoMember(14, Name = "category")]
	[DefaultValue(MailCategory.MailCategoryUnspecified)]
	public MailCategory category
	{
		get
		{
			return __pbn__category.GetValueOrDefault();
		}
		set
		{
			__pbn__category = value;
		}
	}

	[ProtoMember(15, Name = "gm_id")]
	public ulong gmId
	{
		get
		{
			return __pbn__gmId.GetValueOrDefault();
		}
		set
		{
			__pbn__gmId = value;
		}
	}

	[ProtoMember(16, Name = "business_event_time")]
	public uint businessEventTime
	{
		get
		{
			return __pbn__businessEventTime.GetValueOrDefault();
		}
		set
		{
			__pbn__businessEventTime = value;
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

	public void SetCreateTime(uint createTime)
	{
		if (!ProtoPoolBase.CheckDefault(createTime))
		{
			this.createTime = createTime;
		}
	}

	public bool ShouldSerializeCreateTime()
	{
		return __pbn__createTime.HasValue;
	}

	public void ResetCreateTime()
	{
		__pbn__createTime = null;
	}

	public void SetSenderId(byte[] senderId)
	{
		if (!ProtoPoolBase.CheckDefault(senderId))
		{
			this.senderId = senderId;
		}
	}

	public bool ShouldSerializeSenderId()
	{
		return __pbn__senderId != null;
	}

	public void ResetSenderId()
	{
		__pbn__senderId = null;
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

	public void SetContent(byte[] content)
	{
		if (!ProtoPoolBase.CheckDefault(content))
		{
			this.content = content;
		}
	}

	public bool ShouldSerializeContent()
	{
		return __pbn__content != null;
	}

	public void ResetContent()
	{
		__pbn__content = null;
	}

	public void SetVisibleTime(uint visibleTime)
	{
		if (!ProtoPoolBase.CheckDefault(visibleTime))
		{
			this.visibleTime = visibleTime;
		}
	}

	public bool ShouldSerializeVisibleTime()
	{
		return __pbn__visibleTime.HasValue;
	}

	public void ResetVisibleTime()
	{
		__pbn__visibleTime = null;
	}

	public void SetExpireTime(uint expireTime)
	{
		if (!ProtoPoolBase.CheckDefault(expireTime))
		{
			this.expireTime = expireTime;
		}
	}

	public bool ShouldSerializeExpireTime()
	{
		return __pbn__expireTime.HasValue;
	}

	public void ResetExpireTime()
	{
		__pbn__expireTime = null;
	}

	public void SetRead(bool read)
	{
		if (!ProtoPoolBase.CheckDefault(read))
		{
			this.read = read;
		}
	}

	public bool ShouldSerializeRead()
	{
		return __pbn__read.HasValue;
	}

	public void ResetRead()
	{
		__pbn__read = null;
	}

	public void SetClaimed(bool claimed)
	{
		if (!ProtoPoolBase.CheckDefault(claimed))
		{
			this.claimed = claimed;
		}
	}

	public bool ShouldSerializeClaimed()
	{
		return __pbn__claimed.HasValue;
	}

	public void ResetClaimed()
	{
		__pbn__claimed = null;
	}

	public void SetFavorite(bool favorite)
	{
		if (!ProtoPoolBase.CheckDefault(favorite))
		{
			this.favorite = favorite;
		}
	}

	public bool ShouldSerializeFavorite()
	{
		return __pbn__favorite.HasValue;
	}

	public void ResetFavorite()
	{
		__pbn__favorite = null;
	}

	public void SetCategory(MailCategory category)
	{
		if (!ProtoPoolBase.CheckDefault(in category))
		{
			this.category = category;
		}
	}

	public bool ShouldSerializeCategory()
	{
		return __pbn__category.HasValue;
	}

	public void ResetCategory()
	{
		__pbn__category = null;
	}

	public void SetGmId(ulong gmId)
	{
		if (!ProtoPoolBase.CheckDefault(gmId))
		{
			this.gmId = gmId;
		}
	}

	public bool ShouldSerializeGmId()
	{
		return __pbn__gmId.HasValue;
	}

	public void ResetGmId()
	{
		__pbn__gmId = null;
	}

	public void SetBusinessEventTime(uint businessEventTime)
	{
		if (!ProtoPoolBase.CheckDefault(businessEventTime))
		{
			this.businessEventTime = businessEventTime;
		}
	}

	public bool ShouldSerializeBusinessEventTime()
	{
		return __pbn__businessEventTime.HasValue;
	}

	public void ResetBusinessEventTime()
	{
		__pbn__businessEventTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetCreateTime();
		ResetSenderId();
		ResetTemplateId();
		foreach (ExtraInfo arg in args)
		{
			if (arg != null)
			{
				ProtoFactory.Recycle(arg);
			}
		}
		args.Clear();
		ResetTitle();
		ResetContent();
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		ResetVisibleTime();
		ResetExpireTime();
		ResetRead();
		ResetClaimed();
		ResetFavorite();
		ResetCategory();
		ResetGmId();
		ResetBusinessEventTime();
	}
}
