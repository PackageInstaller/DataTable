using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBoxSelectReq : IMessage<PeakArenaBoxSelectReq>, IMessage, IEquatable<PeakArenaBoxSelectReq>, IDeepCloneable<PeakArenaBoxSelectReq>
{
	private static readonly MessageParser<PeakArenaBoxSelectReq> _parser = new MessageParser<PeakArenaBoxSelectReq>(() => new PeakArenaBoxSelectReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectedSelfCharInfosFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_SelectedSelfCharInfos_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> SelectedSelfCharInfos_ = new RepeatedField<int>();

	public const int SelectedPublicCharInfosFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectedPublicCharInfos_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectedPublicCharInfos_ = new RepeatedField<int>();

	public const int SelectedPreparedCharInfosFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SelectedPreparedCharInfos_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SelectedPreparedCharInfos_ = new RepeatedField<int>();

	public const int BattleTypeFieldNumber = 4;

	private int BattleType_;

	public const int SelectedReInforceIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_SelectedReInforceIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> SelectedReInforceIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBoxSelectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public PeakArenaBoxSelectReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBoxSelectReq(PeakArenaBoxSelectReq _1)
		: this()
	{
		SelectedSelfCharInfos_ = _1.SelectedSelfCharInfos_.Clone();
		SelectedPublicCharInfos_ = _1.SelectedPublicCharInfos_.Clone();
		SelectedPreparedCharInfos_ = _1.SelectedPreparedCharInfos_.Clone();
		BattleType_ = _1.BattleType_;
		SelectedReInforceIds_ = _1.SelectedReInforceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBoxSelectReq Clone()
	{
		return new PeakArenaBoxSelectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBoxSelectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBoxSelectReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		SelectedSelfCharInfos_.WriteTo(_1, _repeated_SelectedSelfCharInfos_codec);
		SelectedPublicCharInfos_.WriteTo(_1, _repeated_SelectedPublicCharInfos_codec);
		SelectedPreparedCharInfos_.WriteTo(_1, _repeated_SelectedPreparedCharInfos_codec);
		if (BattleType != 0)
		{
			_1.WriteRawTag(32);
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
	public void MergeFrom(PeakArenaBoxSelectReq _1)
	{
		if (_1 != null)
		{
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
			case 10u:
				SelectedSelfCharInfos_.AddEntriesFrom(_1, _repeated_SelectedSelfCharInfos_codec);
				break;
			case 16u:
			case 18u:
				SelectedPublicCharInfos_.AddEntriesFrom(_1, _repeated_SelectedPublicCharInfos_codec);
				break;
			case 24u:
			case 26u:
				SelectedPreparedCharInfos_.AddEntriesFrom(_1, _repeated_SelectedPreparedCharInfos_codec);
				break;
			case 32u:
				BattleType = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				SelectedReInforceIds_.AddEntriesFrom(_1, _repeated_SelectedReInforceIds_codec);
				break;
			}
		}
	}
}
