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
	public ProGuildExpeditionFightInfo(ProGuildExpeditionFightInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		Characters_ = p1.Characters_.Clone();
		Fight_ = p1.Fight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionFightInfo Clone()
	{
		return new ProGuildExpeditionFightInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildExpeditionFightInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildExpeditionFightInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (Fight != p1.Fight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (Fight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Fight);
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
	public void MergeFrom(ProGuildExpeditionFightInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			Characters_.Add(p1.Characters_);
			if (p1.Fight != 0)
			{
				Fight = p1.Fight;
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
				UserId = p1.ReadString();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 24u:
				Fight = p1.ReadInt32();
				break;
			}
		}
	}
}
