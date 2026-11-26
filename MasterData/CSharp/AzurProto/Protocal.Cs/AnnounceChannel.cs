using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AnnounceChannel : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__channel;

	[ProtoMember(1, Name = "channel")]
	[DefaultValue("")]
	public string channel
	{
		get
		{
			return __pbn__channel ?? "";
		}
		set
		{
			__pbn__channel = value;
		}
	}

	[ProtoMember(2, Name = "sub_channel")]
	public List<string> subChannels { get; } = new List<string>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetChannel(string channel)
	{
		if (!ProtoPoolBase.CheckDefault(channel))
		{
			this.channel = channel;
		}
	}

	public bool ShouldSerializeChannel()
	{
		return __pbn__channel != null;
	}

	public void ResetChannel()
	{
		__pbn__channel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChannel();
		subChannels.Clear();
	}
}
