using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PamiMailLetterText : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__textId;

	private uint? __pbn__record;

	private uint? __pbn__timestamp;

	private bool? __pbn__reward;

	private bool? __pbn__isRead;

	private uint? __pbn__replytimestamp;

	[ProtoMember(1, Name = "text_id")]
	public uint textId
	{
		get
		{
			return __pbn__textId.GetValueOrDefault();
		}
		set
		{
			__pbn__textId = value;
		}
	}

	[ProtoMember(2, Name = "record")]
	public uint record
	{
		get
		{
			return __pbn__record.GetValueOrDefault();
		}
		set
		{
			__pbn__record = value;
		}
	}

	[ProtoMember(3, Name = "timestamp")]
	public uint timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	[ProtoMember(4, Name = "reward")]
	public bool reward
	{
		get
		{
			return __pbn__reward == true;
		}
		set
		{
			__pbn__reward = value;
		}
	}

	[ProtoMember(5, Name = "is_read")]
	public bool isRead
	{
		get
		{
			return __pbn__isRead == true;
		}
		set
		{
			__pbn__isRead = value;
		}
	}

	[ProtoMember(6, Name = "args")]
	public List<ExtraInfo> args { get; } = new List<ExtraInfo>();

	[ProtoMember(7, Name = "replytimestamp")]
	public uint replytimestamp
	{
		get
		{
			return __pbn__replytimestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__replytimestamp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTextId(uint textId)
	{
		if (!ProtoPoolBase.CheckDefault(textId))
		{
			this.textId = textId;
		}
	}

	public bool ShouldSerializeTextId()
	{
		return __pbn__textId.HasValue;
	}

	public void ResetTextId()
	{
		__pbn__textId = null;
	}

	public void SetRecord(uint record)
	{
		if (!ProtoPoolBase.CheckDefault(record))
		{
			this.record = record;
		}
	}

	public bool ShouldSerializeRecord()
	{
		return __pbn__record.HasValue;
	}

	public void ResetRecord()
	{
		__pbn__record = null;
	}

	public void SetTimestamp(uint timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public void SetReward(bool reward)
	{
		if (!ProtoPoolBase.CheckDefault(reward))
		{
			this.reward = reward;
		}
	}

	public bool ShouldSerializeReward()
	{
		return __pbn__reward.HasValue;
	}

	public void ResetReward()
	{
		__pbn__reward = null;
	}

	public void SetIsRead(bool isRead)
	{
		if (!ProtoPoolBase.CheckDefault(isRead))
		{
			this.isRead = isRead;
		}
	}

	public bool ShouldSerializeIsRead()
	{
		return __pbn__isRead.HasValue;
	}

	public void ResetIsRead()
	{
		__pbn__isRead = null;
	}

	public void SetReplytimestamp(uint replytimestamp)
	{
		if (!ProtoPoolBase.CheckDefault(replytimestamp))
		{
			this.replytimestamp = replytimestamp;
		}
	}

	public bool ShouldSerializeReplytimestamp()
	{
		return __pbn__replytimestamp.HasValue;
	}

	public void ResetReplytimestamp()
	{
		__pbn__replytimestamp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTextId();
		ResetRecord();
		ResetTimestamp();
		ResetReward();
		ResetIsRead();
		foreach (ExtraInfo arg in args)
		{
			if (arg != null)
			{
				ProtoFactory.Recycle(arg);
			}
		}
		args.Clear();
		ResetReplytimestamp();
	}
}
