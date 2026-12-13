using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenTrainingInfo : IMessage<ProFengShenTrainingInfo>, IMessage, IEquatable<ProFengShenTrainingInfo>, IDeepCloneable<ProFengShenTrainingInfo>
{
	private static readonly MessageParser<ProFengShenTrainingInfo> _parser = new MessageParser<ProFengShenTrainingInfo>(() => new ProFengShenTrainingInfo());

	private UnknownFieldSet _unknownFields;

	public const int PropertiesFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_Properties_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> Properties_ = new MapField<int, int>();

	public const int InstructionInfosFieldNumber = 2;

	private static readonly FieldCodec<ProFengShenTrainingInstructionInfo> _repeated_InstructionInfos_codec = FieldCodec.ForMessage(18u, ProFengShenTrainingInstructionInfo.Parser);

	private readonly RepeatedField<ProFengShenTrainingInstructionInfo> InstructionInfos_ = new RepeatedField<ProFengShenTrainingInstructionInfo>();

	public const int ExecInstructionInfosFieldNumber = 3;

	private static readonly FieldCodec<ProFengShenTrainingExecInstructionInfo> _repeated_ExecInstructionInfos_codec = FieldCodec.ForMessage(26u, ProFengShenTrainingExecInstructionInfo.Parser);

	private readonly RepeatedField<ProFengShenTrainingExecInstructionInfo> ExecInstructionInfos_ = new RepeatedField<ProFengShenTrainingExecInstructionInfo>();

	public const int TrainingBufIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TrainingBufIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> TrainingBufIds_ = new RepeatedField<int>();

	public const int UsedTrainingBufIdFieldNumber = 5;

	private int UsedTrainingBufId_;

	public const int EventBufsFieldNumber = 6;

	private static readonly FieldCodec<ProFengShenTrainingBufInfo> _repeated_EventBufs_codec = FieldCodec.ForMessage(50u, ProFengShenTrainingBufInfo.Parser);

	private readonly RepeatedField<ProFengShenTrainingBufInfo> EventBufs_ = new RepeatedField<ProFengShenTrainingBufInfo>();

	public const int TrainingEventCDFieldNumber = 7;

	private int TrainingEventCD_;

	public const int PropertiesDailyBaseFieldNumber = 8;

	private static readonly MapField<int, int>.Codec _map_PropertiesDailyBase_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 66u);

	private readonly MapField<int, int> PropertiesDailyBase_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenTrainingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Properties => Properties_;

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenTrainingInstructionInfo> InstructionInfos => InstructionInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenTrainingExecInstructionInfo> ExecInstructionInfos => ExecInstructionInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TrainingBufIds => TrainingBufIds_;

	[DebuggerNonUserCode]
	public int UsedTrainingBufId
	{
		get
		{
			return UsedTrainingBufId_;
		}
		set
		{
			UsedTrainingBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenTrainingBufInfo> EventBufs => EventBufs_;

	[DebuggerNonUserCode]
	public int TrainingEventCD
	{
		get
		{
			return TrainingEventCD_;
		}
		set
		{
			TrainingEventCD_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> PropertiesDailyBase => PropertiesDailyBase_;

	[DebuggerNonUserCode]
	public ProFengShenTrainingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingInfo(ProFengShenTrainingInfo _1)
		: this()
	{
		Properties_ = _1.Properties_.Clone();
		InstructionInfos_ = _1.InstructionInfos_.Clone();
		ExecInstructionInfos_ = _1.ExecInstructionInfos_.Clone();
		TrainingBufIds_ = _1.TrainingBufIds_.Clone();
		UsedTrainingBufId_ = _1.UsedTrainingBufId_;
		EventBufs_ = _1.EventBufs_.Clone();
		TrainingEventCD_ = _1.TrainingEventCD_;
		PropertiesDailyBase_ = _1.PropertiesDailyBase_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingInfo Clone()
	{
		return new ProFengShenTrainingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFengShenTrainingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenTrainingInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Properties.Equals(_1.Properties))
		{
			return false;
		}
		if (!InstructionInfos_.Equals(_1.InstructionInfos_))
		{
			return false;
		}
		if (!ExecInstructionInfos_.Equals(_1.ExecInstructionInfos_))
		{
			return false;
		}
		if (!TrainingBufIds_.Equals(_1.TrainingBufIds_))
		{
			return false;
		}
		if (UsedTrainingBufId != _1.UsedTrainingBufId)
		{
			return false;
		}
		if (!EventBufs_.Equals(_1.EventBufs_))
		{
			return false;
		}
		if (TrainingEventCD != _1.TrainingEventCD)
		{
			return false;
		}
		if (!PropertiesDailyBase.Equals(_1.PropertiesDailyBase))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Properties.GetHashCode();
		num ^= InstructionInfos_.GetHashCode();
		num ^= ExecInstructionInfos_.GetHashCode();
		num ^= TrainingBufIds_.GetHashCode();
		if (UsedTrainingBufId != 0)
		{
			num ^= UsedTrainingBufId.GetHashCode();
		}
		num ^= EventBufs_.GetHashCode();
		if (TrainingEventCD != 0)
		{
			num ^= TrainingEventCD.GetHashCode();
		}
		num ^= PropertiesDailyBase.GetHashCode();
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
		Properties_.WriteTo(_1, _map_Properties_codec);
		InstructionInfos_.WriteTo(_1, _repeated_InstructionInfos_codec);
		ExecInstructionInfos_.WriteTo(_1, _repeated_ExecInstructionInfos_codec);
		TrainingBufIds_.WriteTo(_1, _repeated_TrainingBufIds_codec);
		if (UsedTrainingBufId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UsedTrainingBufId);
		}
		EventBufs_.WriteTo(_1, _repeated_EventBufs_codec);
		if (TrainingEventCD != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TrainingEventCD);
		}
		PropertiesDailyBase_.WriteTo(_1, _map_PropertiesDailyBase_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Properties_.CalculateSize(_map_Properties_codec);
		num += InstructionInfos_.CalculateSize(_repeated_InstructionInfos_codec);
		num += ExecInstructionInfos_.CalculateSize(_repeated_ExecInstructionInfos_codec);
		num += TrainingBufIds_.CalculateSize(_repeated_TrainingBufIds_codec);
		if (UsedTrainingBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedTrainingBufId);
		}
		num += EventBufs_.CalculateSize(_repeated_EventBufs_codec);
		if (TrainingEventCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingEventCD);
		}
		num += PropertiesDailyBase_.CalculateSize(_map_PropertiesDailyBase_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenTrainingInfo _1)
	{
		if (_1 != null)
		{
			Properties_.Add(_1.Properties_);
			InstructionInfos_.Add(_1.InstructionInfos_);
			ExecInstructionInfos_.Add(_1.ExecInstructionInfos_);
			TrainingBufIds_.Add(_1.TrainingBufIds_);
			if (_1.UsedTrainingBufId != 0)
			{
				UsedTrainingBufId = _1.UsedTrainingBufId;
			}
			EventBufs_.Add(_1.EventBufs_);
			if (_1.TrainingEventCD != 0)
			{
				TrainingEventCD = _1.TrainingEventCD;
			}
			PropertiesDailyBase_.Add(_1.PropertiesDailyBase_);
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
			case 10u:
				Properties_.AddEntriesFrom(_1, _map_Properties_codec);
				break;
			case 18u:
				InstructionInfos_.AddEntriesFrom(_1, _repeated_InstructionInfos_codec);
				break;
			case 26u:
				ExecInstructionInfos_.AddEntriesFrom(_1, _repeated_ExecInstructionInfos_codec);
				break;
			case 32u:
			case 34u:
				TrainingBufIds_.AddEntriesFrom(_1, _repeated_TrainingBufIds_codec);
				break;
			case 40u:
				UsedTrainingBufId = _1.ReadInt32();
				break;
			case 50u:
				EventBufs_.AddEntriesFrom(_1, _repeated_EventBufs_codec);
				break;
			case 56u:
				TrainingEventCD = _1.ReadInt32();
				break;
			case 66u:
				PropertiesDailyBase_.AddEntriesFrom(_1, _map_PropertiesDailyBase_codec);
				break;
			}
		}
	}
}
