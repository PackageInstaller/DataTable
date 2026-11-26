using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PamiMailLetterContent : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class LetterReply : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__textId;

		private uint? __pbn__record;

		private uint? __pbn__timestamp;

		private uint? __pbn__replyTimestamp;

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

		[ProtoMember(4, Name = "reply_timestamp")]
		public uint replyTimestamp
		{
			get
			{
				return __pbn__replyTimestamp.GetValueOrDefault();
			}
			set
			{
				__pbn__replyTimestamp = value;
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

		public void SetReplyTimestamp(uint replyTimestamp)
		{
			if (!ProtoPoolBase.CheckDefault(replyTimestamp))
			{
				this.replyTimestamp = replyTimestamp;
			}
		}

		public bool ShouldSerializeReplyTimestamp()
		{
			return __pbn__replyTimestamp.HasValue;
		}

		public void ResetReplyTimestamp()
		{
			__pbn__replyTimestamp = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetTextId();
			ResetRecord();
			ResetTimestamp();
			ResetReplyTimestamp();
		}
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__mailId;

	private ulong? __pbn__heroId;

	private bool? __pbn__latestRead;

	private uint? __pbn__timestamp;

	[ProtoMember(1, Name = "mail_id")]
	public uint mailId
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

	[ProtoMember(2, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(3, Name = "reply")]
	public List<LetterReply> replies { get; } = new List<LetterReply>();

	[ProtoMember(4, Name = "latest_read")]
	public bool latestRead
	{
		get
		{
			return __pbn__latestRead == true;
		}
		set
		{
			__pbn__latestRead = value;
		}
	}

	[ProtoMember(5, Name = "timestamp")]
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

	[ProtoMember(6, Name = "reward")]
	public uint[] rewards { get; set; }

	[ProtoMember(7, Name = "args")]
	public List<ExtraInfo> args { get; } = new List<ExtraInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailId(uint mailId)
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

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetLatestRead(bool latestRead)
	{
		if (!ProtoPoolBase.CheckDefault(latestRead))
		{
			this.latestRead = latestRead;
		}
	}

	public bool ShouldSerializeLatestRead()
	{
		return __pbn__latestRead.HasValue;
	}

	public void ResetLatestRead()
	{
		__pbn__latestRead = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetHeroId();
		foreach (LetterReply reply in replies)
		{
			if (reply != null)
			{
				ProtoFactory.Recycle(reply);
			}
		}
		replies.Clear();
		ResetLatestRead();
		ResetTimestamp();
		rewards = null;
		foreach (ExtraInfo arg in args)
		{
			if (arg != null)
			{
				ProtoFactory.Recycle(arg);
			}
		}
		args.Clear();
	}
}
