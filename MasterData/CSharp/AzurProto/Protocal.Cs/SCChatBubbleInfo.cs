using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatBubbleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__useBubble;

	[ProtoMember(1, Name = "use_bubble")]
	public uint useBubble
	{
		get
		{
			return __pbn__useBubble.GetValueOrDefault();
		}
		set
		{
			__pbn__useBubble = value;
		}
	}

	[ProtoMember(2, Name = "unlock_bubble")]
	public uint[] unlockBubbles { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUseBubble(uint useBubble)
	{
		if (!ProtoPoolBase.CheckDefault(useBubble))
		{
			this.useBubble = useBubble;
		}
	}

	public bool ShouldSerializeUseBubble()
	{
		return __pbn__useBubble.HasValue;
	}

	public void ResetUseBubble()
	{
		__pbn__useBubble = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUseBubble();
		unlockBubbles = null;
	}
}
