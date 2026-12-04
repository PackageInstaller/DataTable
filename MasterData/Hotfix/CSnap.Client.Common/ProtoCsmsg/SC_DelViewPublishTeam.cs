using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_DelViewPublishTeam : IMessage<SC_DelViewPublishTeam>, IMessage, IEquatable<SC_DelViewPublishTeam>, IDeepCloneable<SC_DelViewPublishTeam>
{
	private static readonly MessageParser<SC_DelViewPublishTeam> _parser = new MessageParser<SC_DelViewPublishTeam>(() => new SC_DelViewPublishTeam());

	private UnknownFieldSet _unknownFields;

	public const int TeamId2CodeFieldNumber = 3;

	private static readonly MapField<ulong, int>.Codec _map_teamId2Code_codec = new MapField<ulong, int>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<ulong, int> teamId2Code_ = new MapField<ulong, int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_DelViewPublishTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<ulong, int> TeamId2Code => teamId2Code_;

	[DebuggerNonUserCode]
	public SC_DelViewPublishTeam()
	{
	}

	[DebuggerNonUserCode]
	public SC_DelViewPublishTeam(SC_DelViewPublishTeam other)
		: this()
	{
		teamId2Code_ = other.teamId2Code_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DelViewPublishTeam Clone()
	{
		return new SC_DelViewPublishTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DelViewPublishTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DelViewPublishTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!TeamId2Code.Equals(other.TeamId2Code))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= TeamId2Code.GetHashCode();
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
		teamId2Code_.WriteTo(output, _map_teamId2Code_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += teamId2Code_.CalculateSize(_map_teamId2Code_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_DelViewPublishTeam other)
	{
		if (other != null)
		{
			teamId2Code_.Add(other.teamId2Code_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				teamId2Code_.AddEntriesFrom(input, _map_teamId2Code_codec);
			}
		}
	}
}
