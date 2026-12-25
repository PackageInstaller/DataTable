using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildExpeditionTeamDSInfo : IMessage<ProGuildExpeditionTeamDSInfo>, IMessage, IEquatable<ProGuildExpeditionTeamDSInfo>, IDeepCloneable<ProGuildExpeditionTeamDSInfo>
{
	private static readonly MessageParser<ProGuildExpeditionTeamDSInfo> _parser = new MessageParser<ProGuildExpeditionTeamDSInfo>(() => new ProGuildExpeditionTeamDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int TeamInfosFieldNumber = 1;

	private static readonly FieldCodec<ProGuildMemberExpeditionTeamInfo> _repeated_TeamInfos_codec = FieldCodec.ForMessage(10u, ProGuildMemberExpeditionTeamInfo.Parser);

	private readonly RepeatedField<ProGuildMemberExpeditionTeamInfo> TeamInfos_ = new RepeatedField<ProGuildMemberExpeditionTeamInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildExpeditionTeamDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildMemberExpeditionTeamInfo> TeamInfos => TeamInfos_;

	[DebuggerNonUserCode]
	public ProGuildExpeditionTeamDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionTeamDSInfo(ProGuildExpeditionTeamDSInfo p1)
		: this()
	{
		TeamInfos_ = p1.TeamInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionTeamDSInfo Clone()
	{
		return new ProGuildExpeditionTeamDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildExpeditionTeamDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildExpeditionTeamDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!TeamInfos_.Equals(p1.TeamInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= TeamInfos_.GetHashCode();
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
		TeamInfos_.WriteTo(p1, _repeated_TeamInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += TeamInfos_.CalculateSize(_repeated_TeamInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildExpeditionTeamDSInfo p1)
	{
		if (p1 != null)
		{
			TeamInfos_.Add(p1.TeamInfos_);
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
				TeamInfos_.AddEntriesFrom(p1, _repeated_TeamInfos_codec);
			}
		}
	}
}
