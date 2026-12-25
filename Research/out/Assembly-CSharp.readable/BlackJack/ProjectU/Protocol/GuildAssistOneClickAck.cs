using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildAssistOneClickAck : IMessage<GuildAssistOneClickAck>, IMessage, IEquatable<GuildAssistOneClickAck>, IDeepCloneable<GuildAssistOneClickAck>
{
	private static readonly MessageParser<GuildAssistOneClickAck> _parser = new MessageParser<GuildAssistOneClickAck>(() => new GuildAssistOneClickAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SuccessCooperateMissionsFieldNumber = 2;

	private static readonly FieldCodec<ProGuildAssistCooperateDelegateMissionAck> _repeated_SuccessCooperateMissions_codec = FieldCodec.ForMessage(18u, ProGuildAssistCooperateDelegateMissionAck.Parser);

	private readonly RepeatedField<ProGuildAssistCooperateDelegateMissionAck> SuccessCooperateMissions_ = new RepeatedField<ProGuildAssistCooperateDelegateMissionAck>();

	public const int SuccessSharedMissionsFieldNumber = 3;

	private static readonly FieldCodec<ulong> _repeated_SuccessSharedMissions_codec = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> SuccessSharedMissions_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildAssistOneClickAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(114);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildAssistCooperateDelegateMissionAck> SuccessCooperateMissions => SuccessCooperateMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> SuccessSharedMissions => SuccessSharedMissions_;

	[DebuggerNonUserCode]
	public GuildAssistOneClickAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildAssistOneClickAck(GuildAssistOneClickAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SuccessCooperateMissions_ = p1.SuccessCooperateMissions_.Clone();
		SuccessSharedMissions_ = p1.SuccessSharedMissions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAssistOneClickAck Clone()
	{
		return new GuildAssistOneClickAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildAssistOneClickAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAssistOneClickAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!SuccessCooperateMissions_.Equals(p1.SuccessCooperateMissions_))
		{
			return false;
		}
		if (!SuccessSharedMissions_.Equals(p1.SuccessSharedMissions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= SuccessCooperateMissions_.GetHashCode();
		num ^= SuccessSharedMissions_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		SuccessCooperateMissions_.WriteTo(p1, _repeated_SuccessCooperateMissions_codec);
		SuccessSharedMissions_.WriteTo(p1, _repeated_SuccessSharedMissions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += SuccessCooperateMissions_.CalculateSize(_repeated_SuccessCooperateMissions_codec);
		num += SuccessSharedMissions_.CalculateSize(_repeated_SuccessSharedMissions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildAssistOneClickAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			SuccessCooperateMissions_.Add(p1.SuccessCooperateMissions_);
			SuccessSharedMissions_.Add(p1.SuccessSharedMissions_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				SuccessCooperateMissions_.AddEntriesFrom(p1, _repeated_SuccessCooperateMissions_codec);
				break;
			case 24u:
			case 26u:
				SuccessSharedMissions_.AddEntriesFrom(p1, _repeated_SuccessSharedMissions_codec);
				break;
			}
		}
	}
}
