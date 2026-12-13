using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatContentText : IMessage<ProChatContentText>, IMessage, IEquatable<ProChatContentText>, IDeepCloneable<ProChatContentText>
{
	private static readonly MessageParser<ProChatContentText> _parser = new MessageParser<ProChatContentText>(() => new ProChatContentText());

	private UnknownFieldSet _unknownFields;

	public const int TextFieldNumber = 1;

	private string Text_ = "";

	public const int StringIdFieldNumber = 2;

	private int StringId_;

	public const int FormatStrParamListFieldNumber = 3;

	private static readonly FieldCodec<ProFormatStringParamInfo> _repeated_FormatStrParamList_codec = FieldCodec.ForMessage(26u, ProFormatStringParamInfo.Parser);

	private readonly RepeatedField<ProFormatStringParamInfo> FormatStrParamList_ = new RepeatedField<ProFormatStringParamInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProChatContentText> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int StringId
	{
		get
		{
			return StringId_;
		}
		set
		{
			StringId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFormatStringParamInfo> FormatStrParamList => FormatStrParamList_;

	[DebuggerNonUserCode]
	public ProChatContentText()
	{
	}

	[DebuggerNonUserCode]
	public ProChatContentText(ProChatContentText _1)
		: this()
	{
		Text_ = _1.Text_;
		StringId_ = _1.StringId_;
		FormatStrParamList_ = _1.FormatStrParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentText Clone()
	{
		return new ProChatContentText(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatContentText);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentText _1)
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
		if (StringId != _1.StringId)
		{
			return false;
		}
		if (!FormatStrParamList_.Equals(_1.FormatStrParamList_))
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
		if (StringId != 0)
		{
			num ^= StringId.GetHashCode();
		}
		num ^= FormatStrParamList_.GetHashCode();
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
		if (StringId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StringId);
		}
		FormatStrParamList_.WriteTo(_1, _repeated_FormatStrParamList_codec);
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
		if (StringId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StringId);
		}
		num += FormatStrParamList_.CalculateSize(_repeated_FormatStrParamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatContentText _1)
	{
		if (_1 != null)
		{
			if (_1.Text.Length != 0)
			{
				Text = _1.Text;
			}
			if (_1.StringId != 0)
			{
				StringId = _1.StringId;
			}
			FormatStrParamList_.Add(_1.FormatStrParamList_);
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
			case 16u:
				StringId = _1.ReadInt32();
				break;
			case 26u:
				FormatStrParamList_.AddEntriesFrom(_1, _repeated_FormatStrParamList_codec);
				break;
			}
		}
	}
}
