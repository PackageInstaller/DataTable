using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ChangeNickname : IMessage<CS_ChangeNickname>, IMessage, IEquatable<CS_ChangeNickname>, IDeepCloneable<CS_ChangeNickname>
{
	private static readonly MessageParser<CS_ChangeNickname> _parser = new MessageParser<CS_ChangeNickname>(() => new CS_ChangeNickname());

	private UnknownFieldSet _unknownFields;

	public const int NicknameFieldNumber = 1;

	private string nickname_ = "";

	public const int NameCfgIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_nameCfgIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> nameCfgIds_ = new RepeatedField<int>();

	public const int NameLanguageFieldNumber = 3;

	private int nameLanguage_;

	public const int InvalidParseCodeFieldNumber = 5;

	private ErrorCode invalidParseCode_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ChangeNickname> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Nickname
	{
		get
		{
			return nickname_;
		}
		set
		{
			nickname_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NameCfgIds => nameCfgIds_;

	[DebuggerNonUserCode]
	public int NameLanguage
	{
		get
		{
			return nameLanguage_;
		}
		set
		{
			nameLanguage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ErrorCode InvalidParseCode
	{
		get
		{
			return invalidParseCode_;
		}
		set
		{
			invalidParseCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ChangeNickname()
	{
	}

	[DebuggerNonUserCode]
	public CS_ChangeNickname(CS_ChangeNickname other)
		: this()
	{
		nickname_ = other.nickname_;
		nameCfgIds_ = other.nameCfgIds_.Clone();
		nameLanguage_ = other.nameLanguage_;
		invalidParseCode_ = other.invalidParseCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ChangeNickname Clone()
	{
		return new CS_ChangeNickname(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ChangeNickname);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ChangeNickname other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Nickname != other.Nickname)
		{
			return false;
		}
		if (!nameCfgIds_.Equals(other.nameCfgIds_))
		{
			return false;
		}
		if (NameLanguage != other.NameLanguage)
		{
			return false;
		}
		if (InvalidParseCode != other.InvalidParseCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Nickname.Length != 0)
		{
			num ^= Nickname.GetHashCode();
		}
		num ^= nameCfgIds_.GetHashCode();
		if (NameLanguage != 0)
		{
			num ^= NameLanguage.GetHashCode();
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num ^= InvalidParseCode.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Nickname.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Nickname);
		}
		nameCfgIds_.WriteTo(output, _repeated_nameCfgIds_codec);
		if (NameLanguage != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(NameLanguage);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			output.WriteRawTag(40);
			output.WriteEnum((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Nickname.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Nickname);
		}
		num += nameCfgIds_.CalculateSize(_repeated_nameCfgIds_codec);
		if (NameLanguage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameLanguage);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ChangeNickname other)
	{
		if (other != null)
		{
			if (other.Nickname.Length != 0)
			{
				Nickname = other.Nickname;
			}
			nameCfgIds_.Add(other.nameCfgIds_);
			if (other.NameLanguage != 0)
			{
				NameLanguage = other.NameLanguage;
			}
			if (other.InvalidParseCode != ErrorCode.Success)
			{
				InvalidParseCode = other.InvalidParseCode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				Nickname = input.ReadString();
				break;
			case 16u:
			case 18u:
				nameCfgIds_.AddEntriesFrom(input, _repeated_nameCfgIds_codec);
				break;
			case 24u:
				NameLanguage = input.ReadInt32();
				break;
			case 40u:
				InvalidParseCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
