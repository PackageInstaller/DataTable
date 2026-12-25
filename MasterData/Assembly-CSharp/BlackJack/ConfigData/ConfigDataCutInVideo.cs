using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCutInVideo : IMessage<ConfigDataCutInVideo>, IMessage, IEquatable<ConfigDataCutInVideo>, IDeepCloneable<ConfigDataCutInVideo>
{
	private static readonly MessageParser<ConfigDataCutInVideo> _parser = new MessageParser<ConfigDataCutInVideo>(() => new ConfigDataCutInVideo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VideoAfterFieldNumber = 3;

	private string VideoAfter_ = "";

	public const int AudioAfterFieldNumber = 4;

	private string AudioAfter_ = "";

	public const int PreviewFieldNumber = 5;

	private string Preview_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCutInVideo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCutInVideoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string VideoAfter
	{
		get
		{
			return VideoAfter_;
		}
		set
		{
			VideoAfter_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AudioAfter
	{
		get
		{
			return AudioAfter_;
		}
		set
		{
			AudioAfter_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Preview
	{
		get
		{
			return Preview_;
		}
		set
		{
			Preview_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCutInVideo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCutInVideo(ConfigDataCutInVideo p1)
		: this()
	{
		ID_ = p1.ID_;
		VideoAfter_ = p1.VideoAfter_;
		AudioAfter_ = p1.AudioAfter_;
		Preview_ = p1.Preview_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCutInVideo Clone()
	{
		return new ConfigDataCutInVideo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCutInVideo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCutInVideo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (VideoAfter != p1.VideoAfter)
		{
			return false;
		}
		if (AudioAfter != p1.AudioAfter)
		{
			return false;
		}
		if (Preview != p1.Preview)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (VideoAfter.Length != 0)
		{
			num ^= VideoAfter.GetHashCode();
		}
		if (AudioAfter.Length != 0)
		{
			num ^= AudioAfter.GetHashCode();
		}
		if (Preview.Length != 0)
		{
			num ^= Preview.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (VideoAfter.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(VideoAfter);
		}
		if (AudioAfter.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(AudioAfter);
		}
		if (Preview.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Preview);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (VideoAfter.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VideoAfter);
		}
		if (AudioAfter.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AudioAfter);
		}
		if (Preview.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Preview);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCutInVideo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.VideoAfter.Length != 0)
			{
				VideoAfter = p1.VideoAfter;
			}
			if (p1.AudioAfter.Length != 0)
			{
				AudioAfter = p1.AudioAfter;
			}
			if (p1.Preview.Length != 0)
			{
				Preview = p1.Preview;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				VideoAfter = string.Intern(p1.ReadString());
				break;
			case 34u:
				AudioAfter = string.Intern(p1.ReadString());
				break;
			case 42u:
				Preview = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
