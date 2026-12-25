using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFormationTeam : IMessage<ProFormationTeam>, IMessage, IEquatable<ProFormationTeam>, IDeepCloneable<ProFormationTeam>
{
	private static readonly MessageParser<ProFormationTeam> _parser = new MessageParser<ProFormationTeam>(() => new ProFormationTeam());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private int TeamId_;

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<ProFormationCharacter> _repeated_Characters_codec = FieldCodec.ForMessage(18u, ProFormationCharacter.Parser);

	private readonly RepeatedField<ProFormationCharacter> Characters_ = new RepeatedField<ProFormationCharacter>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFormationTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFormationCharacter> Characters => Characters_;

	[DebuggerNonUserCode]
	public ProFormationTeam()
	{
	}

	[DebuggerNonUserCode]
	public ProFormationTeam(ProFormationTeam p1)
		: this()
	{
		TeamId_ = p1.TeamId_;
		Characters_ = p1.Characters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFormationTeam Clone()
	{
		return new ProFormationTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFormationTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFormationTeam p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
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
		if (TeamId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TeamId);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFormationTeam p1)
	{
		if (p1 != null)
		{
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			Characters_.Add(p1.Characters_);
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
				TeamId = p1.ReadInt32();
				break;
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			}
		}
	}
}
