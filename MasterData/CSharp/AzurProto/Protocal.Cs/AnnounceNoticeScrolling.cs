using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AnnounceNoticeScrolling : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__publishTime;

	private uint? __pbn__orderId;

	private uint? __pbn__tabId;

	private long? __pbn__endTime;

	private uint? __pbn__id;

	private uint? __pbn__type;

	private string __pbn__jumpId;

	private bool? __pbn__hide;

	private uint? __pbn__showPosition;

	private uint? __pbn__priority;

	private uint? __pbn__showPositionScrolling;

	[ProtoMember(1, Name = "meta")]
	public List<NoticeMeta> metas { get; } = new List<NoticeMeta>();

	[ProtoMember(2, Name = "publish_time")]
	public long publishTime
	{
		get
		{
			return __pbn__publishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__publishTime = value;
		}
	}

	[ProtoMember(3, Name = "order_id")]
	public uint orderId
	{
		get
		{
			return __pbn__orderId.GetValueOrDefault();
		}
		set
		{
			__pbn__orderId = value;
		}
	}

	[ProtoMember(4, Name = "tab_id")]
	public uint tabId
	{
		get
		{
			return __pbn__tabId.GetValueOrDefault();
		}
		set
		{
			__pbn__tabId = value;
		}
	}

	[ProtoMember(5, Name = "end_time")]
	public long endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(6, Name = "id")]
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

	[ProtoMember(7, Name = "type")]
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

	[ProtoMember(8, Name = "jump_id")]
	[DefaultValue("")]
	public string jumpId
	{
		get
		{
			return __pbn__jumpId ?? "";
		}
		set
		{
			__pbn__jumpId = value;
		}
	}

	[ProtoMember(9, Name = "hide")]
	public bool hide
	{
		get
		{
			return __pbn__hide == true;
		}
		set
		{
			__pbn__hide = value;
		}
	}

	[ProtoMember(10)]
	public uint showPosition
	{
		get
		{
			return __pbn__showPosition.GetValueOrDefault();
		}
		set
		{
			__pbn__showPosition = value;
		}
	}

	[ProtoMember(11, Name = "device_type")]
	public uint[] deviceTypes { get; set; }

	[ProtoMember(12, Name = "priority")]
	public uint priority
	{
		get
		{
			return __pbn__priority.GetValueOrDefault();
		}
		set
		{
			__pbn__priority = value;
		}
	}

	[ProtoMember(13)]
	public uint showPositionScrolling
	{
		get
		{
			return __pbn__showPositionScrolling.GetValueOrDefault();
		}
		set
		{
			__pbn__showPositionScrolling = value;
		}
	}

	[ProtoMember(14, Name = "channels")]
	public List<AnnounceChannel> channels { get; } = new List<AnnounceChannel>();

	[ProtoMember(15, Name = "build_pipe")]
	public uint[] buildPipes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPublishTime(long publishTime)
	{
		if (!ProtoPoolBase.CheckDefault(publishTime))
		{
			this.publishTime = publishTime;
		}
	}

	public bool ShouldSerializePublishTime()
	{
		return __pbn__publishTime.HasValue;
	}

	public void ResetPublishTime()
	{
		__pbn__publishTime = null;
	}

	public void SetOrderId(uint orderId)
	{
		if (!ProtoPoolBase.CheckDefault(orderId))
		{
			this.orderId = orderId;
		}
	}

	public bool ShouldSerializeOrderId()
	{
		return __pbn__orderId.HasValue;
	}

	public void ResetOrderId()
	{
		__pbn__orderId = null;
	}

	public void SetTabId(uint tabId)
	{
		if (!ProtoPoolBase.CheckDefault(tabId))
		{
			this.tabId = tabId;
		}
	}

	public bool ShouldSerializeTabId()
	{
		return __pbn__tabId.HasValue;
	}

	public void ResetTabId()
	{
		__pbn__tabId = null;
	}

	public void SetEndTime(long endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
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

	public void SetJumpId(string jumpId)
	{
		if (!ProtoPoolBase.CheckDefault(jumpId))
		{
			this.jumpId = jumpId;
		}
	}

	public bool ShouldSerializeJumpId()
	{
		return __pbn__jumpId != null;
	}

	public void ResetJumpId()
	{
		__pbn__jumpId = null;
	}

	public void SetHide(bool hide)
	{
		if (!ProtoPoolBase.CheckDefault(hide))
		{
			this.hide = hide;
		}
	}

	public bool ShouldSerializeHide()
	{
		return __pbn__hide.HasValue;
	}

	public void ResetHide()
	{
		__pbn__hide = null;
	}

	public void SetShowPosition(uint showPosition)
	{
		if (!ProtoPoolBase.CheckDefault(showPosition))
		{
			this.showPosition = showPosition;
		}
	}

	public bool ShouldSerializeShowPosition()
	{
		return __pbn__showPosition.HasValue;
	}

	public void ResetShowPosition()
	{
		__pbn__showPosition = null;
	}

	public void SetPriority(uint priority)
	{
		if (!ProtoPoolBase.CheckDefault(priority))
		{
			this.priority = priority;
		}
	}

	public bool ShouldSerializePriority()
	{
		return __pbn__priority.HasValue;
	}

	public void ResetPriority()
	{
		__pbn__priority = null;
	}

	public void SetShowPositionScrolling(uint showPositionScrolling)
	{
		if (!ProtoPoolBase.CheckDefault(showPositionScrolling))
		{
			this.showPositionScrolling = showPositionScrolling;
		}
	}

	public bool ShouldSerializeShowPositionScrolling()
	{
		return __pbn__showPositionScrolling.HasValue;
	}

	public void ResetShowPositionScrolling()
	{
		__pbn__showPositionScrolling = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NoticeMeta meta in metas)
		{
			if (meta != null)
			{
				ProtoFactory.Recycle(meta);
			}
		}
		metas.Clear();
		ResetPublishTime();
		ResetOrderId();
		ResetTabId();
		ResetEndTime();
		ResetId();
		ResetType();
		ResetJumpId();
		ResetHide();
		ResetShowPosition();
		deviceTypes = null;
		ResetPriority();
		ResetShowPositionScrolling();
		foreach (AnnounceChannel channel in channels)
		{
			if (channel != null)
			{
				ProtoFactory.Recycle(channel);
			}
		}
		channels.Clear();
		buildPipes = null;
	}
}
