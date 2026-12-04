using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_PublishTeam : IMessage<CS_PublishTeam>, IMessage, IEquatable<CS_PublishTeam>, IDeepCloneable<CS_PublishTeam>
{
	private static readonly MessageParser<CS_PublishTeam> _parser = new MessageParser<CS_PublishTeam>(() => new CS_PublishTeam());

	private UnknownFieldSet _unknownFields;

	public const int JoinCondFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_joinCond_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> joinCond_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_PublishTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> JoinCond => joinCond_;

	[DebuggerNonUserCode]
	public CS_PublishTeam()
	{
	}

	[DebuggerNonUserCode]
	public CS_PublishTeam(CS_PublishTeam other)
		: this()
	{
		joinCond_ = other.joinCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_PublishTeam Clone()
	{
		return new CS_PublishTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_PublishTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_PublishTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!JoinCond.Equals(other.JoinCond))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JoinCond.GetHashCode();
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
		joinCond_.WriteTo(output, _map_joinCond_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += joinCond_.CalculateSize(_map_joinCond_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_PublishTeam other)
	{
		if (other != null)
		{
			joinCond_.Add(other.joinCond_);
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
				joinCond_.AddEntriesFrom(input, _map_joinCond_codec);
			}
		}
	}
}
