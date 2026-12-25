using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildAssistOneClickReq : IMessage<GuildAssistOneClickReq>, IMessage, IEquatable<GuildAssistOneClickReq>, IDeepCloneable<GuildAssistOneClickReq>
{
	private static readonly MessageParser<GuildAssistOneClickReq> _parser = new MessageParser<GuildAssistOneClickReq>(() => new GuildAssistOneClickReq());

	private UnknownFieldSet _unknownFields;

	public const int CooperateMissionsFieldNumber = 1;

	private static readonly FieldCodec<ProGuildAssistCooperateDelegateMissionReq> _repeated_CooperateMissions_codec = FieldCodec.ForMessage(10u, ProGuildAssistCooperateDelegateMissionReq.Parser);

	private readonly RepeatedField<ProGuildAssistCooperateDelegateMissionReq> CooperateMissions_ = new RepeatedField<ProGuildAssistCooperateDelegateMissionReq>();

	public const int SharedMissionsFieldNumber = 2;

	private static readonly FieldCodec<ProGuildAssistSharedDelegateMissionReq> _repeated_SharedMissions_codec = FieldCodec.ForMessage(18u, ProGuildAssistSharedDelegateMissionReq.Parser);

	private readonly RepeatedField<ProGuildAssistSharedDelegateMissionReq> SharedMissions_ = new RepeatedField<ProGuildAssistSharedDelegateMissionReq>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildAssistOneClickReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(113);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildAssistCooperateDelegateMissionReq> CooperateMissions => CooperateMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildAssistSharedDelegateMissionReq> SharedMissions => SharedMissions_;

	[DebuggerNonUserCode]
	public GuildAssistOneClickReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildAssistOneClickReq(GuildAssistOneClickReq p1)
		: this()
	{
		CooperateMissions_ = p1.CooperateMissions_.Clone();
		SharedMissions_ = p1.SharedMissions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAssistOneClickReq Clone()
	{
		return new GuildAssistOneClickReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildAssistOneClickReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAssistOneClickReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CooperateMissions_.Equals(p1.CooperateMissions_))
		{
			return false;
		}
		if (!SharedMissions_.Equals(p1.SharedMissions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CooperateMissions_.GetHashCode();
		num ^= SharedMissions_.GetHashCode();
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
		CooperateMissions_.WriteTo(p1, _repeated_CooperateMissions_codec);
		SharedMissions_.WriteTo(p1, _repeated_SharedMissions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CooperateMissions_.CalculateSize(_repeated_CooperateMissions_codec);
		num += SharedMissions_.CalculateSize(_repeated_SharedMissions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildAssistOneClickReq p1)
	{
		if (p1 != null)
		{
			CooperateMissions_.Add(p1.CooperateMissions_);
			SharedMissions_.Add(p1.SharedMissions_);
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
			case 10u:
				CooperateMissions_.AddEntriesFrom(p1, _repeated_CooperateMissions_codec);
				break;
			case 18u:
				SharedMissions_.AddEntriesFrom(p1, _repeated_SharedMissions_codec);
				break;
			}
		}
	}
}
