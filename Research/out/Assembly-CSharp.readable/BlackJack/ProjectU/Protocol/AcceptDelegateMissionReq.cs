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
	public AcceptDelegateMissionReq(AcceptDelegateMissionReq p1)
		: this()
	{
		Id_ = p1.Id_;
		Characters_ = p1.Characters_.Clone();
		IsSharedGuild_ = p1.IsSharedGuild_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AcceptDelegateMissionReq Clone()
	{
		return new AcceptDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AcceptDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AcceptDelegateMissionReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (IsSharedGuild != p1.IsSharedGuild)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (IsSharedGuild)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsSharedGuild);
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
	public void MergeFrom(AcceptDelegateMissionReq p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			Characters_.Add(p1.Characters_);
			if (p1.IsSharedGuild)
			{
				IsSharedGuild = p1.IsSharedGuild;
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
			case 8u:
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 24u:
				IsSharedGuild = p1.ReadBool();
				break;
			}
		}
	}
}
