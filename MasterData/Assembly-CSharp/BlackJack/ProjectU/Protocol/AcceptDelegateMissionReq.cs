using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AcceptDelegateMissionReq : IMessage<AcceptDelegateMissionReq>, IMessage, IEquatable<AcceptDelegateMissionReq>, IDeepCloneable<AcceptDelegateMissionReq>
{
	private static readonly MessageParser<AcceptDelegateMissionReq> _parser = new MessageParser<AcceptDelegateMissionReq>(() => new AcceptDelegateMissionReq());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int IsSharedGuildFieldNumber = 3;

	private bool IsSharedGuild_;

	[DebuggerNonUserCode]
	public static MessageParser<AcceptDelegateMissionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public bool IsSharedGuild
	{
		get
		{
			return IsSharedGuild_;
		}
		set
		{
			IsSharedGuild_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionReq()
	{
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionReq(AcceptDelegateMissionReq _1)
		: this()
	{
		Id_ = _1.Id_;
		Characters_ = _1.Characters_.Clone();
		IsSharedGuild_ = _1.IsSharedGuild_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionReq Clone()
	{
		return new AcceptDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AcceptDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AcceptDelegateMissionReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (IsSharedGuild != _1.IsSharedGuild)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (IsSharedGuild)
		{
			num ^= IsSharedGuild.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (IsSharedGuild)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsSharedGuild);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (IsSharedGuild)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AcceptDelegateMissionReq _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			Characters_.Add(_1.Characters_);
			if (_1.IsSharedGuild)
			{
				IsSharedGuild = _1.IsSharedGuild;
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
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 24u:
				IsSharedGuild = _1.ReadBool();
				break;
			}
		}
	}
}
