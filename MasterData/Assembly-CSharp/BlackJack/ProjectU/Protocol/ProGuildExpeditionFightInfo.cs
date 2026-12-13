using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildExpeditionFightInfo : IMessage<ProGuildExpeditionFightInfo>, IMessage, IEquatable<ProGuildExpeditionFightInfo>, IDeepCloneable<ProGuildExpeditionFightInfo>
{
	private static readonly MessageParser<ProGuildExpeditionFightInfo> _parser = new MessageParser<ProGuildExpeditionFightInfo>(() => new ProGuildExpeditionFightInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int FightFieldNumber = 3;

	private int Fight_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildExpeditionFightInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public int Fight
	{
		get
		{
			return Fight_;
		}
		set
		{
			Fight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionFightInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionFightInfo(ProGuildExpeditionFightInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		Characters_ = _1.Characters_.Clone();
		Fight_ = _1.Fight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionFightInfo Clone()
	{
		return new ProGuildExpeditionFightInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildExpeditionFightInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildExpeditionFightInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (Fight != _1.Fight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (Fight != 0)
		{
			num ^= Fight.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (Fight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Fight);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (Fight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildExpeditionFightInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			Characters_.Add(_1.Characters_);
			if (_1.Fight != 0)
			{
				Fight = _1.Fight;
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
				UserId = _1.ReadString();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 24u:
				Fight = _1.ReadInt32();
				break;
			}
		}
	}
}
