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
	public ConfigDataCutInVideo(ConfigDataCutInVideo _1)
		: this()
	{
		ID_ = _1.ID_;
		VideoAfter_ = _1.VideoAfter_;
		AudioAfter_ = _1.AudioAfter_;
		Preview_ = _1.Preview_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCutInVideo Clone()
	{
		return new ConfigDataCutInVideo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCutInVideo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCutInVideo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (VideoAfter != _1.VideoAfter)
		{
			return false;
		}
		if (AudioAfter != _1.AudioAfter)
		{
			return false;
		}
		if (Preview != _1.Preview)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VideoAfter.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(VideoAfter);
		}
		if (AudioAfter.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(AudioAfter);
		}
		if (Preview.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Preview);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ConfigDataCutInVideo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.VideoAfter.Length != 0)
			{
				VideoAfter = _1.VideoAfter;
			}
			if (_1.AudioAfter.Length != 0)
			{
				AudioAfter = _1.AudioAfter;
			}
			if (_1.Preview.Length != 0)
			{
				Preview = _1.Preview;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				VideoAfter = string.Intern(_1.ReadString());
				break;
			case 34u:
				AudioAfter = string.Intern(_1.ReadString());
				break;
			case 42u:
				Preview = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
