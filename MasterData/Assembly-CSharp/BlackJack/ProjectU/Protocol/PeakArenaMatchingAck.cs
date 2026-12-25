using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaMatchingAck : IMessage<PeakArenaMatchingAck>, IMessage, IEquatable<PeakArenaMatchingAck>, IDeepCloneable<PeakArenaMatchingAck>
{
	private static readonly MessageParser<PeakArenaMatchingAck> _parser = new MessageParser<PeakArenaMatchingAck>(() => new PeakArenaMatchingAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UnbannedMinutesFieldNumber = 4;

	private int UnbannedMinutes_;

	public const int UseProtectItemTypeFieldNumber = 5;

	private int UseProtectItemType_;

	public const int BattleTypeFieldNumber = 6;

	private int BattleType_;

	public const int BattleTypeExtFieldNumber = 7;

	private int BattleTypeExt_;

	public const int MatchInfosFieldNumber = 8;

	private static readonly FieldCodec<ProBattleTypeMatchingStatus> _repeated_MatchInfos_codec = FieldCodec.ForMessage(66u, ProBattleTypeMatchingStatus.Parser);

	private readonly RepeatedField<ProBattleTypeMatchingStatus> MatchInfos_ = new RepeatedField<ProBattleTypeMatchingStatus>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaMatchingAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(15);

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
	public int UnbannedMinutes
	{
		get
		{
			return UnbannedMinutes_;
		}
		set
		{
			UnbannedMinutes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseProtectItemType
	{
		get
		{
			return UseProtectItemType_;
		}
		set
		{
			UseProtectItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleTypeExt
	{
		get
		{
			return BattleTypeExt_;
		}
		set
		{
			BattleTypeExt_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleTypeMatchingStatus> MatchInfos => MatchInfos_;

	[DebuggerNonUserCode]
	public PeakArenaMatchingAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaMatchingAck(PeakArenaMatchingAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UnbannedMinutes_ = p1.UnbannedMinutes_;
		UseProtectItemType_ = p1.UseProtectItemType_;
		BattleType_ = p1.BattleType_;
		BattleTypeExt_ = p1.BattleTypeExt_;
		MatchInfos_ = p1.MatchInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaMatchingAck Clone()
	{
		return new PeakArenaMatchingAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaMatchingAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaMatchingAck p1)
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
		if (UnbannedMinutes != p1.UnbannedMinutes)
		{
			return false;
		}
		if (UseProtectItemType != p1.UseProtectItemType)
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleTypeExt != p1.BattleTypeExt)
		{
			return false;
		}
		if (!MatchInfos_.Equals(p1.MatchInfos_))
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
		if (UnbannedMinutes != 0)
		{
			num ^= UnbannedMinutes.GetHashCode();
		}
		if (UseProtectItemType != 0)
		{
			num ^= UseProtectItemType.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleTypeExt != 0)
		{
			num ^= BattleTypeExt.GetHashCode();
		}
		num ^= MatchInfos_.GetHashCode();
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
		if (UnbannedMinutes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnbannedMinutes);
		}
		if (UseProtectItemType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UseProtectItemType);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleType);
		}
		if (BattleTypeExt != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleTypeExt);
		}
		MatchInfos_.WriteTo(p1, _repeated_MatchInfos_codec);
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
		if (UnbannedMinutes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnbannedMinutes);
		}
		if (UseProtectItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseProtectItemType);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleTypeExt != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTypeExt);
		}
		num += MatchInfos_.CalculateSize(_repeated_MatchInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaMatchingAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.UnbannedMinutes != 0)
			{
				UnbannedMinutes = p1.UnbannedMinutes;
			}
			if (p1.UseProtectItemType != 0)
			{
				UseProtectItemType = p1.UseProtectItemType;
			}
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.BattleTypeExt != 0)
			{
				BattleTypeExt = p1.BattleTypeExt;
			}
			MatchInfos_.Add(p1.MatchInfos_);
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
			case 32u:
				UnbannedMinutes = p1.ReadInt32();
				break;
			case 40u:
				UseProtectItemType = p1.ReadInt32();
				break;
			case 48u:
				BattleType = p1.ReadInt32();
				break;
			case 56u:
				BattleTypeExt = p1.ReadInt32();
				break;
			case 66u:
				MatchInfos_.AddEntriesFrom(p1, _repeated_MatchInfos_codec);
				break;
			}
		}
	}
}
