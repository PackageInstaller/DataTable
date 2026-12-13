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
	public GuildAssistOneClickAck(GuildAssistOneClickAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SuccessCooperateMissions_ = _1.SuccessCooperateMissions_.Clone();
		SuccessSharedMissions_ = _1.SuccessSharedMissions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAssistOneClickAck Clone()
	{
		return new GuildAssistOneClickAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildAssistOneClickAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAssistOneClickAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!SuccessCooperateMissions_.Equals(_1.SuccessCooperateMissions_))
		{
			return false;
		}
		if (!SuccessSharedMissions_.Equals(_1.SuccessSharedMissions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		SuccessCooperateMissions_.WriteTo(_1, _repeated_SuccessCooperateMissions_codec);
		SuccessSharedMissions_.WriteTo(_1, _repeated_SuccessSharedMissions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GuildAssistOneClickAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			SuccessCooperateMissions_.Add(_1.SuccessCooperateMissions_);
			SuccessSharedMissions_.Add(_1.SuccessSharedMissions_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				SuccessCooperateMissions_.AddEntriesFrom(_1, _repeated_SuccessCooperateMissions_codec);
				break;
			case 24u:
			case 26u:
				SuccessSharedMissions_.AddEntriesFrom(_1, _repeated_SuccessSharedMissions_codec);
				break;
			}
		}
	}
}
