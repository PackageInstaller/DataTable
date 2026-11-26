using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSCheckChatDecorReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__fromGate;

	private uint? __pbn__pid;

	private uint? __pbn__bubbleId;

	private uint? __pbn__emojiId;

	[ProtoMember(1, Name = "from_gate")]
	[DefaultValue("")]
	public string fromGate
	{
		get
		{
			return __pbn__fromGate ?? "";
		}
		set
		{
			__pbn__fromGate = value;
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

	[ProtoMember(3, Name = "bubble_id")]
	public uint bubbleId
	{
		get
		{
			return __pbn__bubbleId.GetValueOrDefault();
		}
		set
		{
			__pbn__bubbleId = value;
		}
	}

	[ProtoMember(4, Name = "emoji_id")]
	public uint emojiId
	{
		get
		{
			return __pbn__emojiId.GetValueOrDefault();
		}
		set
		{
			__pbn__emojiId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFromGate(string fromGate)
	{
		if (!ProtoPoolBase.CheckDefault(fromGate))
		{
			this.fromGate = fromGate;
		}
	}

	public bool ShouldSerializeFromGate()
	{
		return __pbn__fromGate != null;
	}

	public void ResetFromGate()
	{
		__pbn__fromGate = null;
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

	public void SetBubbleId(uint bubbleId)
	{
		if (!ProtoPoolBase.CheckDefault(bubbleId))
		{
			this.bubbleId = bubbleId;
		}
	}

	public bool ShouldSerializeBubbleId()
	{
		return __pbn__bubbleId.HasValue;
	}

	public void ResetBubbleId()
	{
		__pbn__bubbleId = null;
	}

	public void SetEmojiId(uint emojiId)
	{
		if (!ProtoPoolBase.CheckDefault(emojiId))
		{
			this.emojiId = emojiId;
		}
	}

	public bool ShouldSerializeEmojiId()
	{
		return __pbn__emojiId.HasValue;
	}

	public void ResetEmojiId()
	{
		__pbn__emojiId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFromGate();
		ResetPid();
		ResetBubbleId();
		ResetEmojiId();
	}
}
