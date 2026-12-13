using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBoxSelectAck : IMessage<PeakArenaBoxSelectAck>, IMessage, IEquatable<PeakArenaBoxSelectAck>, IDeepCloneable<PeakArenaBoxSelectAck>
{
	private static readonly MessageParser<PeakArenaBoxSelectAck> _parser = new MessageParser<PeakArenaBoxSelectAck>(() => new PeakArenaBoxSelectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SelectedSelfCharInfosFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectedSelfCharInfos_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectedSelfCharInfos_ = new RepeatedField<int>();

	public const int SelectedPublicCharInfosFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SelectedPublicCharInfos_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SelectedPublicCharInfos_ = new RepeatedField<int>();

	public const int SelectedPreparedCharInfosFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SelectedPreparedCharInfos_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> SelectedPreparedCharInfos_ = new RepeatedField<int>();

	public const int BattleTypeFieldNumber = 5;

	private int BattleType_;

	public const int SelectedReInforceIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SelectedReInforceIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> SelectedReInforceIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBoxSelectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(37);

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
	public RepeatedField<int> SelectedSelfCharInfos => SelectedSelfCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPublicCharInfos => SelectedPublicCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPreparedCharInfos => SelectedPreparedCharInfos_;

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
	public RepeatedField<int> SelectedReInforceIds => SelectedReInforceIds_;

	[DebuggerNonUserCode]
	public PeakArenaBoxSelectAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBoxSelectAck(PeakArenaBoxSelectAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SelectedSelfCharInfos_ = _1.SelectedSelfCharInfos_.Clone();
		SelectedPublicCharInfos_ = _1.SelectedPublicCharInfos_.Clone();
		SelectedPreparedCharInfos_ = _1.SelectedPreparedCharInfos_.Clone();
		BattleType_ = _1.BattleType_;
		SelectedReInforceIds_ = _1.SelectedReInforceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBoxSelectAck Clone()
	{
		return new PeakArenaBoxSelectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBoxSelectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBoxSelectAck _1)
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
		if (!SelectedSelfCharInfos_.Equals(_1.SelectedSelfCharInfos_))
		{
			return false;
		}
		if (!SelectedPublicCharInfos_.Equals(_1.SelectedPublicCharInfos_))
		{
			return false;
		}
		if (!SelectedPreparedCharInfos_.Equals(_1.SelectedPreparedCharInfos_))
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (!SelectedReInforceIds_.Equals(_1.SelectedReInforceIds_))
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
		num ^= SelectedSelfCharInfos_.GetHashCode();
		num ^= SelectedPublicCharInfos_.GetHashCode();
		num ^= SelectedPreparedCharInfos_.GetHashCode();
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		num ^= SelectedReInforceIds_.GetHashCode();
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
		SelectedSelfCharInfos_.WriteTo(_1, _repeated_SelectedSelfCharInfos_codec);
		SelectedPublicCharInfos_.WriteTo(_1, _repeated_SelectedPublicCharInfos_codec);
		SelectedPreparedCharInfos_.WriteTo(_1, _repeated_SelectedPreparedCharInfos_codec);
		if (BattleType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleType);
		}
		SelectedReInforceIds_.WriteTo(_1, _repeated_SelectedReInforceIds_codec);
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
		num += SelectedSelfCharInfos_.CalculateSize(_repeated_SelectedSelfCharInfos_codec);
		num += SelectedPublicCharInfos_.CalculateSize(_repeated_SelectedPublicCharInfos_codec);
		num += SelectedPreparedCharInfos_.CalculateSize(_repeated_SelectedPreparedCharInfos_codec);
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		num += SelectedReInforceIds_.CalculateSize(_repeated_SelectedReInforceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBoxSelectAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			SelectedSelfCharInfos_.Add(_1.SelectedSelfCharInfos_);
			SelectedPublicCharInfos_.Add(_1.SelectedPublicCharInfos_);
			SelectedPreparedCharInfos_.Add(_1.SelectedPreparedCharInfos_);
			if (_1.BattleType != 0)
			{
				BattleType = _1.BattleType;
			}
			SelectedReInforceIds_.Add(_1.SelectedReInforceIds_);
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
			case 16u:
			case 18u:
				SelectedSelfCharInfos_.AddEntriesFrom(_1, _repeated_SelectedSelfCharInfos_codec);
				break;
			case 24u:
			case 26u:
				SelectedPublicCharInfos_.AddEntriesFrom(_1, _repeated_SelectedPublicCharInfos_codec);
				break;
			case 32u:
			case 34u:
				SelectedPreparedCharInfos_.AddEntriesFrom(_1, _repeated_SelectedPreparedCharInfos_codec);
				break;
			case 40u:
				BattleType = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				SelectedReInforceIds_.AddEntriesFrom(_1, _repeated_SelectedReInforceIds_codec);
				break;
			}
		}
	}
}
