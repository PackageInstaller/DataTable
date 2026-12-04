using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ChangeNickname : IMessage<SC_ChangeNickname>, IMessage, IEquatable<SC_ChangeNickname>, IDeepCloneable<SC_ChangeNickname>
{
	private static readonly MessageParser<SC_ChangeNickname> _parser = new MessageParser<SC_ChangeNickname>(() => new SC_ChangeNickname());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int NicknameFieldNumber = 2;

	private string nickname_ = "";

	public const int NameCfgIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_nameCfgIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> nameCfgIds_ = new RepeatedField<int>();

	public const int NameLanguageFieldNumber = 4;

	private int nameLanguage_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ChangeNickname> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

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
	public SC_ChangeNickname()
	{
	}

	[DebuggerNonUserCode]
	public SC_ChangeNickname(SC_ChangeNickname other)
		: this()
	{
		errCode_ = other.errCode_;
		nickname_ = other.nickname_;
		nameCfgIds_ = other.nameCfgIds_.Clone();
		nameLanguage_ = other.nameLanguage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ChangeNickname Clone()
	{
		return new SC_ChangeNickname(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ChangeNickname);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ChangeNickname other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (Nickname.Length != 0)
		{
			num ^= Nickname.GetHashCode();
		}
		num ^= nameCfgIds_.GetHashCode();
		if (NameLanguage != 0)
		{
			num ^= NameLanguage.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		if (Nickname.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Nickname);
		}
		nameCfgIds_.WriteTo(output, _repeated_nameCfgIds_codec);
		if (NameLanguage != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(NameLanguage);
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
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		if (Nickname.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Nickname);
		}
		num += nameCfgIds_.CalculateSize(_repeated_nameCfgIds_codec);
		if (NameLanguage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameLanguage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ChangeNickname other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			if (other.Nickname.Length != 0)
			{
				Nickname = other.Nickname;
			}
			nameCfgIds_.Add(other.nameCfgIds_);
			if (other.NameLanguage != 0)
			{
				NameLanguage = other.NameLanguage;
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
			case 8u:
				ErrCode = input.ReadInt32();
				break;
			case 18u:
				Nickname = input.ReadString();
				break;
			case 24u:
			case 26u:
				nameCfgIds_.AddEntriesFrom(input, _repeated_nameCfgIds_codec);
				break;
			case 32u:
				NameLanguage = input.ReadInt32();
				break;
			}
		}
	}
}
