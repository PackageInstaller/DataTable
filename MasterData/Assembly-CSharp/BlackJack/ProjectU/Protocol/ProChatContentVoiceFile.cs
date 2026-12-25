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
	public ProChatContentVoiceFile(ProChatContentVoiceFile p1)
		: this()
	{
		Text_ = p1.Text_;
		FileUrl_ = p1.FileUrl_;
		Duration_ = p1.Duration_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentVoiceFile Clone()
	{
		return new ProChatContentVoiceFile(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatContentVoiceFile);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentVoiceFile p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Text != p1.Text)
		{
			return false;
		}
		if (FileUrl != p1.FileUrl)
		{
			return false;
		}
		if (Duration != p1.Duration)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Text.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Text);
		}
		if (FileUrl.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(FileUrl);
		}
		if (Duration != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Duration);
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
	public void MergeFrom(ProChatContentVoiceFile p1)
	{
		if (p1 != null)
		{
			if (p1.Text.Length != 0)
			{
				Text = p1.Text;
			}
			if (p1.FileUrl.Length != 0)
			{
				FileUrl = p1.FileUrl;
			}
			if (p1.Duration != 0)
			{
				Duration = p1.Duration;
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
			case 10u:
				Text = p1.ReadString();
				break;
			case 18u:
				FileUrl = p1.ReadString();
				break;
			case 24u:
				Duration = p1.ReadInt32();
				break;
			}
		}
	}
}
