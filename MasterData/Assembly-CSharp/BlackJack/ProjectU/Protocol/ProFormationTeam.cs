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
	public ProFormationTeam(ProFormationTeam _1)
		: this()
	{
		TeamId_ = _1.TeamId_;
		Characters_ = _1.Characters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFormationTeam Clone()
	{
		return new ProFormationTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFormationTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFormationTeam _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TeamId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TeamId);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProFormationTeam _1)
	{
		if (_1 != null)
		{
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
			}
			Characters_.Add(_1.Characters_);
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
				TeamId = _1.ReadInt32();
				break;
			case 18u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			}
		}
	}
}
