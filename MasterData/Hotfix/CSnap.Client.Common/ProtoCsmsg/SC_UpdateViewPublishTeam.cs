using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateViewPublishTeam : IMessage<SC_UpdateViewPublishTeam>, IMessage, IEquatable<SC_UpdateViewPublishTeam>, IDeepCloneable<SC_UpdateViewPublishTeam>
{
	private static readonly MessageParser<SC_UpdateViewPublishTeam> _parser = new MessageParser<SC_UpdateViewPublishTeam>(() => new SC_UpdateViewPublishTeam());

	private UnknownFieldSet _unknownFields;

	public const int TeamListFieldNumber = 3;

	private static readonly FieldCodec<GameBattleTeamView> _repeated_teamList_codec = FieldCodec.ForMessage(26u, GameBattleTeamView.Parser);

	private readonly RepeatedField<GameBattleTeamView> teamList_ = new RepeatedField<GameBattleTeamView>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateViewPublishTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<GameBattleTeamView> TeamList => teamList_;

	[DebuggerNonUserCode]
	public SC_UpdateViewPublishTeam()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateViewPublishTeam(SC_UpdateViewPublishTeam other)
		: this()
	{
		teamList_ = other.teamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateViewPublishTeam Clone()
	{
		return new SC_UpdateViewPublishTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateViewPublishTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateViewPublishTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!teamList_.Equals(other.teamList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= teamList_.GetHashCode();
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
		teamList_.WriteTo(output, _repeated_teamList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += teamList_.CalculateSize(_repeated_teamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateViewPublishTeam other)
	{
		if (other != null)
		{
			teamList_.Add(other.teamList_);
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
				teamList_.AddEntriesFrom(input, _repeated_teamList_codec);
			}
		}
	}
}
