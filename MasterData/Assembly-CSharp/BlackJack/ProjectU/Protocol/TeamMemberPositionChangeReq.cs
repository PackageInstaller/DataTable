using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamMemberPositionChangeReq : IMessage<TeamMemberPositionChangeReq>, IMessage, IEquatable<TeamMemberPositionChangeReq>, IDeepCloneable<TeamMemberPositionChangeReq>
{
	private static readonly MessageParser<TeamMemberPositionChangeReq> _parser = new MessageParser<TeamMemberPositionChangeReq>(() => new TeamMemberPositionChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int PositionInfosFieldNumber = 1;

	private static readonly FieldCodec<ProTeamMemberPositionInfo> _repeated_PositionInfos_codec = FieldCodec.ForMessage(10u, ProTeamMemberPositionInfo.Parser);

	private readonly RepeatedField<ProTeamMemberPositionInfo> PositionInfos_ = new RepeatedField<ProTeamMemberPositionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TeamMemberPositionChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTeamMemberPositionInfo> PositionInfos => PositionInfos_;

	[DebuggerNonUserCode]
	public TeamMemberPositionChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamMemberPositionChangeReq(TeamMemberPositionChangeReq _1)
		: this()
	{
		PositionInfos_ = _1.PositionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberPositionChangeReq Clone()
	{
		return new TeamMemberPositionChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamMemberPositionChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberPositionChangeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!PositionInfos_.Equals(_1.PositionInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PositionInfos_.GetHashCode();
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
		PositionInfos_.WriteTo(_1, _repeated_PositionInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PositionInfos_.CalculateSize(_repeated_PositionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamMemberPositionChangeReq _1)
	{
		if (_1 != null)
		{
			PositionInfos_.Add(_1.PositionInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				PositionInfos_.AddEntriesFrom(_1, _repeated_PositionInfos_codec);
			}
		}
	}
}
