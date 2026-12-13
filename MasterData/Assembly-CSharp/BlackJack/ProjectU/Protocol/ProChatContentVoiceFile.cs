using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatContentVoiceFile : IMessage<ProChatContentVoiceFile>, IMessage, IEquatable<ProChatContentVoiceFile>, IDeepCloneable<ProChatContentVoiceFile>
{
	private static readonly MessageParser<ProChatContentVoiceFile> _parser = new MessageParser<ProChatContentVoiceFile>(() => new ProChatContentVoiceFile());

	private UnknownFieldSet _unknownFields;

	public const int TextFieldNumber = 1;

	private string Text_ = "";

	public const int FileUrlFieldNumber = 2;

	private string FileUrl_ = "";

	public const int DurationFieldNumber = 3;

	private int Duration_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatContentVoiceFile> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Text
	{
		get
		{
			return Text_;
		}
		set
		{
			Text_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FileUrl
	{
		get
		{
			return FileUrl_;
		}
		set
		{
			FileUrl_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Duration
	{
		get
		{
			return Duration_;
		}
		set
		{
			Duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentVoiceFile()
	{
	}

	[DebuggerNonUserCode]
	public ProChatContentVoiceFile(ProChatContentVoiceFile _1)
		: this()
	{
		Text_ = _1.Text_;
		FileUrl_ = _1.FileUrl_;
		Duration_ = _1.Duration_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentVoiceFile Clone()
	{
		return new ProChatContentVoiceFile(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatContentVoiceFile);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentVoiceFile _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Text != _1.Text)
		{
			return false;
		}
		if (FileUrl != _1.FileUrl)
		{
			return false;
		}
		if (Duration != _1.Duration)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Text.Length != 0)
		{
			num ^= Text.GetHashCode();
		}
		if (FileUrl.Length != 0)
		{
			num ^= FileUrl.GetHashCode();
		}
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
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
		if (Text.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Text);
		}
		if (FileUrl.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(FileUrl);
		}
		if (Duration != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Duration);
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
		if (Text.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Text);
		}
		if (FileUrl.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FileUrl);
		}
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatContentVoiceFile _1)
	{
		if (_1 != null)
		{
			if (_1.Text.Length != 0)
			{
				Text = _1.Text;
			}
			if (_1.FileUrl.Length != 0)
			{
				FileUrl = _1.FileUrl;
			}
			if (_1.Duration != 0)
			{
				Duration = _1.Duration;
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
			case 10u:
				Text = _1.ReadString();
				break;
			case 18u:
				FileUrl = _1.ReadString();
				break;
			case 24u:
				Duration = _1.ReadInt32();
				break;
			}
		}
	}
}
