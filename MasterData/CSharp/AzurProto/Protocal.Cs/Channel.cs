using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Channel : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__channelCode;

	[ProtoMember(1, Name = "channel_code")]
	[DefaultValue("")]
	public string channelCode
	{
		get
		{
			return __pbn__channelCode ?? "";
		}
		set
		{
			__pbn__channelCode = value;
		}
	}

	[ProtoMember(2, Name = "sub_channels")]
	public List<string> subChannels { get; } = new List<string>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetChannelCode(string channelCode)
	{
		if (!ProtoPoolBase.CheckDefault(channelCode))
		{
			this.channelCode = channelCode;
		}
	}

	public bool ShouldSerializeChannelCode()
	{
		return __pbn__channelCode != null;
	}

	public void ResetChannelCode()
	{
		__pbn__channelCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChannelCode();
		subChannels.Clear();
	}
}
