using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__createtm;

	private byte[] __pbn__senderId;

	private uint? __pbn__templateId;

	private byte[] __pbn__title;

	private byte[] __pbn__content;

	private ulong? __pbn__guid;

	private bool? __pbn__fetch;

	private uint? __pbn__effecttm;

	private bool? __pbn__read;

	private bool? __pbn__collect;

	private bool? __pbn__isAuto;

	private uint? __pbn__conditionType;

	private uint? __pbn__type;

	private bool? __pbn__open;

	private uint? __pbn__status;

	private bool? __pbn__isGlobal;

	private bool? __pbn__isUnique;

	private bool? __pbn__isDelete;

	private uint? __pbn__deleteReason;

	private ulong? __pbn__globalId;

	private ulong? __pbn__gmId;

	private uint? __pbn__effectStartTime;

	private uint? __pbn__effectEndTime;

	private bool? __pbn__isMall;

	[ProtoMember(2, Name = "createtm")]
	public uint createtm
	{
		get
		{
			return __pbn__createtm.GetValueOrDefault();
		}
		set
		{
			__pbn__createtm = value;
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

	[ProtoMember(9, Name = "limit")]
	public List<Condition> limits { get; } = new List<Condition>();

	[ProtoMember(10, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(11, Name = "fetch")]
	public bool fetch
	{
		get
		{
			return __pbn__fetch == true;
		}
		set
		{
			__pbn__fetch = value;
		}
	}

	[ProtoMember(12, Name = "effecttm")]
	public uint effecttm
	{
		get
		{
			return __pbn__effecttm.GetValueOrDefault();
		}
		set
		{
			__pbn__effecttm = value;
		}
	}

	[ProtoMember(13, Name = "read")]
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

	[ProtoMember(14, Name = "collect")]
	public bool collect
	{
		get
		{
			return __pbn__collect == true;
		}
		set
		{
			__pbn__collect = value;
		}
	}

	[ProtoMember(15, Name = "is_auto")]
	public bool isAuto
	{
		get
		{
			return __pbn__isAuto == true;
		}
		set
		{
			__pbn__isAuto = value;
		}
	}

	[ProtoMember(16, Name = "condition_type")]
	public uint conditionType
	{
		get
		{
			return __pbn__conditionType.GetValueOrDefault();
		}
		set
		{
			__pbn__conditionType = value;
		}
	}

	[ProtoMember(17, Name = "black_pids")]
	public ulong[] blackPids { get; set; }

	[ProtoMember(18, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(19, Name = "open")]
	public bool open
	{
		get
		{
			return __pbn__open == true;
		}
		set
		{
			__pbn__open = value;
		}
	}

	[ProtoMember(20, Name = "status")]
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

	[ProtoMember(21, Name = "is_global")]
	public bool isGlobal
	{
		get
		{
			return __pbn__isGlobal == true;
		}
		set
		{
			__pbn__isGlobal = value;
		}
	}

	[ProtoMember(22, Name = "is_unique")]
	public bool isUnique
	{
		get
		{
			return __pbn__isUnique == true;
		}
		set
		{
			__pbn__isUnique = value;
		}
	}

	[ProtoMember(23, Name = "is_delete")]
	public bool isDelete
	{
		get
		{
			return __pbn__isDelete == true;
		}
		set
		{
			__pbn__isDelete = value;
		}
	}

	[ProtoMember(24, Name = "delete_reason")]
	public uint deleteReason
	{
		get
		{
			return __pbn__deleteReason.GetValueOrDefault();
		}
		set
		{
			__pbn__deleteReason = value;
		}
	}

	[ProtoMember(25, Name = "global_id")]
	public ulong globalId
	{
		get
		{
			return __pbn__globalId.GetValueOrDefault();
		}
		set
		{
			__pbn__globalId = value;
		}
	}

	[ProtoMember(26, Name = "gm_id")]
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

	[ProtoMember(27, Name = "effect_start_time")]
	public uint effectStartTime
	{
		get
		{
			return __pbn__effectStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__effectStartTime = value;
		}
	}

	[ProtoMember(28, Name = "effect_end_time")]
	public uint effectEndTime
	{
		get
		{
			return __pbn__effectEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__effectEndTime = value;
		}
	}

	[ProtoMember(29, Name = "is_mall")]
	public bool isMall
	{
		get
		{
			return __pbn__isMall == true;
		}
		set
		{
			__pbn__isMall = value;
		}
	}

	[ProtoMember(32, Name = "channel_limit")]
	public List<Channel> channelLimits { get; } = new List<Channel>();

	[ProtoMember(33, Name = "custom_pet")]
	public CustomPetParam customPet { get; set; }

	[ProtoMember(34, Name = "custom_ornaments")]
	public List<Ornament> customOrnaments { get; } = new List<Ornament>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCreatetm(uint createtm)
	{
		if (!ProtoPoolBase.CheckDefault(createtm))
		{
			this.createtm = createtm;
		}
	}

	public bool ShouldSerializeCreatetm()
	{
		return __pbn__createtm.HasValue;
	}

	public void ResetCreatetm()
	{
		__pbn__createtm = null;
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

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetFetch(bool fetch)
	{
		if (!ProtoPoolBase.CheckDefault(fetch))
		{
			this.fetch = fetch;
		}
	}

	public bool ShouldSerializeFetch()
	{
		return __pbn__fetch.HasValue;
	}

	public void ResetFetch()
	{
		__pbn__fetch = null;
	}

	public void SetEffecttm(uint effecttm)
	{
		if (!ProtoPoolBase.CheckDefault(effecttm))
		{
			this.effecttm = effecttm;
		}
	}

	public bool ShouldSerializeEffecttm()
	{
		return __pbn__effecttm.HasValue;
	}

	public void ResetEffecttm()
	{
		__pbn__effecttm = null;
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

	public void SetCollect(bool collect)
	{
		if (!ProtoPoolBase.CheckDefault(collect))
		{
			this.collect = collect;
		}
	}

	public bool ShouldSerializeCollect()
	{
		return __pbn__collect.HasValue;
	}

	public void ResetCollect()
	{
		__pbn__collect = null;
	}

	public void SetIsAuto(bool isAuto)
	{
		if (!ProtoPoolBase.CheckDefault(isAuto))
		{
			this.isAuto = isAuto;
		}
	}

	public bool ShouldSerializeIsAuto()
	{
		return __pbn__isAuto.HasValue;
	}

	public void ResetIsAuto()
	{
		__pbn__isAuto = null;
	}

	public void SetConditionType(uint conditionType)
	{
		if (!ProtoPoolBase.CheckDefault(conditionType))
		{
			this.conditionType = conditionType;
		}
	}

	public bool ShouldSerializeConditionType()
	{
		return __pbn__conditionType.HasValue;
	}

	public void ResetConditionType()
	{
		__pbn__conditionType = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetOpen(bool open)
	{
		if (!ProtoPoolBase.CheckDefault(open))
		{
			this.open = open;
		}
	}

	public bool ShouldSerializeOpen()
	{
		return __pbn__open.HasValue;
	}

	public void ResetOpen()
	{
		__pbn__open = null;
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

	public void SetIsGlobal(bool isGlobal)
	{
		if (!ProtoPoolBase.CheckDefault(isGlobal))
		{
			this.isGlobal = isGlobal;
		}
	}

	public bool ShouldSerializeIsGlobal()
	{
		return __pbn__isGlobal.HasValue;
	}

	public void ResetIsGlobal()
	{
		__pbn__isGlobal = null;
	}

	public void SetIsUnique(bool isUnique)
	{
		if (!ProtoPoolBase.CheckDefault(isUnique))
		{
			this.isUnique = isUnique;
		}
	}

	public bool ShouldSerializeIsUnique()
	{
		return __pbn__isUnique.HasValue;
	}

	public void ResetIsUnique()
	{
		__pbn__isUnique = null;
	}

	public void SetIsDelete(bool isDelete)
	{
		if (!ProtoPoolBase.CheckDefault(isDelete))
		{
			this.isDelete = isDelete;
		}
	}

	public bool ShouldSerializeIsDelete()
	{
		return __pbn__isDelete.HasValue;
	}

	public void ResetIsDelete()
	{
		__pbn__isDelete = null;
	}

	public void SetDeleteReason(uint deleteReason)
	{
		if (!ProtoPoolBase.CheckDefault(deleteReason))
		{
			this.deleteReason = deleteReason;
		}
	}

	public bool ShouldSerializeDeleteReason()
	{
		return __pbn__deleteReason.HasValue;
	}

	public void ResetDeleteReason()
	{
		__pbn__deleteReason = null;
	}

	public void SetGlobalId(ulong globalId)
	{
		if (!ProtoPoolBase.CheckDefault(globalId))
		{
			this.globalId = globalId;
		}
	}

	public bool ShouldSerializeGlobalId()
	{
		return __pbn__globalId.HasValue;
	}

	public void ResetGlobalId()
	{
		__pbn__globalId = null;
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

	public void SetEffectStartTime(uint effectStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(effectStartTime))
		{
			this.effectStartTime = effectStartTime;
		}
	}

	public bool ShouldSerializeEffectStartTime()
	{
		return __pbn__effectStartTime.HasValue;
	}

	public void ResetEffectStartTime()
	{
		__pbn__effectStartTime = null;
	}

	public void SetEffectEndTime(uint effectEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(effectEndTime))
		{
			this.effectEndTime = effectEndTime;
		}
	}

	public bool ShouldSerializeEffectEndTime()
	{
		return __pbn__effectEndTime.HasValue;
	}

	public void ResetEffectEndTime()
	{
		__pbn__effectEndTime = null;
	}

	public void SetIsMall(bool isMall)
	{
		if (!ProtoPoolBase.CheckDefault(isMall))
		{
			this.isMall = isMall;
		}
	}

	public bool ShouldSerializeIsMall()
	{
		return __pbn__isMall.HasValue;
	}

	public void ResetIsMall()
	{
		__pbn__isMall = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCreatetm();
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
		foreach (Condition limit in limits)
		{
			if (limit != null)
			{
				ProtoFactory.Recycle(limit);
			}
		}
		limits.Clear();
		ResetGuid();
		ResetFetch();
		ResetEffecttm();
		ResetRead();
		ResetCollect();
		ResetIsAuto();
		ResetConditionType();
		blackPids = null;
		ResetType();
		ResetOpen();
		ResetStatus();
		ResetIsGlobal();
		ResetIsUnique();
		ResetIsDelete();
		ResetDeleteReason();
		ResetGlobalId();
		ResetGmId();
		ResetEffectStartTime();
		ResetEffectEndTime();
		ResetIsMall();
		foreach (Channel channelLimit in channelLimits)
		{
			if (channelLimit != null)
			{
				ProtoFactory.Recycle(channelLimit);
			}
		}
		channelLimits.Clear();
		if (customPet != null)
		{
			ProtoFactory.Recycle(customPet);
			customPet = null;
		}
		foreach (Ornament customOrnament in customOrnaments)
		{
			if (customOrnament != null)
			{
				ProtoFactory.Recycle(customOrnament);
			}
		}
		customOrnaments.Clear();
	}
}
