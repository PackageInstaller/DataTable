using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamMemberPositionChangeNtf : IMessage<TeamMemberPositionChangeNtf>, IMessage, IEquatable<TeamMemberPositionChangeNtf>, IDeepCloneable<TeamMemberPositionChangeNtf>
{
	private static readonly MessageParser<TeamMemberPositionChangeNtf> _parser = new MessageParser<TeamMemberPositionChangeNtf>(() => new TeamMemberPositionChangeNtf());

	private UnknownFieldSet _unknownFields;

	public const int PositionInfosFieldNumber = 1;

	private static readonly FieldCodec<ProTeamMemberPositionInfo> _repeated_PositionInfos_codec = FieldCodec.ForMessage(10u, ProTeamMemberPositionInfo.Parser);

	private readonly RepeatedField<ProTeamMemberPositionInfo> PositionInfos_ = new RepeatedField<ProTeamMemberPositionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TeamMemberPositionChangeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTeamMemberPositionInfo> PositionInfos => PositionInfos_;

	[DebuggerNonUserCode]
	public TeamMemberPositionChangeNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamMemberPositionChangeNtf(TeamMemberPositionChangeNtf p1)
		: this()
	{
		PositionInfos_ = p1.PositionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberPositionChangeNtf Clone()
	{
		return new TeamMemberPositionChangeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamMemberPositionChangeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberPositionChangeNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PositionInfos_.Equals(p1.PositionInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		PositionInfos_.WriteTo(p1, _repeated_PositionInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(TeamMemberPositionChangeNtf p1)
	{
		if (p1 != null)
		{
			PositionInfos_.Add(p1.PositionInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PositionInfos_.AddEntriesFrom(p1, _repeated_PositionInfos_codec);
			}
		}
	}
}
