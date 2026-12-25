using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenIntoNextDayAck : IMessage<FengShenIntoNextDayAck>, IMessage, IEquatable<FengShenIntoNextDayAck>, IDeepCloneable<FengShenIntoNextDayAck>
{
	private static readonly MessageParser<FengShenIntoNextDayAck> _parser = new MessageParser<FengShenIntoNextDayAck>(() => new FengShenIntoNextDayAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TrainingInfoFieldNumber = 2;

	private ProFengShenTrainingInfo TrainingInfo_;

	public const int MapEventInfosFieldNumber = 3;

	private static readonly FieldCodec<ProFengShenMapEventInfo> _repeated_MapEventInfos_codec = FieldCodec.ForMessage(26u, ProFengShenMapEventInfo.Parser);

	private readonly RepeatedField<ProFengShenMapEventInfo> MapEventInfos_ = new RepeatedField<ProFengShenMapEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FengShenIntoNextDayAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(24);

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
	public ProFengShenTrainingInfo TrainingInfo
	{
		get
		{
			return TrainingInfo_;
		}
		set
		{
			TrainingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenMapEventInfo> MapEventInfos => MapEventInfos_;

	[DebuggerNonUserCode]
	public FengShenIntoNextDayAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenIntoNextDayAck(FengShenIntoNextDayAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TrainingInfo_ = ((p1.TrainingInfo_ != null) ? p1.TrainingInfo_.Clone() : null);
		MapEventInfos_ = p1.MapEventInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenIntoNextDayAck Clone()
	{
		return new FengShenIntoNextDayAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenIntoNextDayAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenIntoNextDayAck p1)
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
		if (!object.Equals(TrainingInfo, p1.TrainingInfo))
		{
			return false;
		}
		if (!MapEventInfos_.Equals(p1.MapEventInfos_))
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
		if (TrainingInfo_ != null)
		{
			num ^= TrainingInfo.GetHashCode();
		}
		num ^= MapEventInfos_.GetHashCode();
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
		if (TrainingInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(TrainingInfo);
		}
		MapEventInfos_.WriteTo(p1, _repeated_MapEventInfos_codec);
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
		if (TrainingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TrainingInfo);
		}
		num += MapEventInfos_.CalculateSize(_repeated_MapEventInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenIntoNextDayAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TrainingInfo_ != null)
		{
			if (TrainingInfo_ == null)
			{
				TrainingInfo_ = new ProFengShenTrainingInfo();
			}
			TrainingInfo.MergeFrom(p1.TrainingInfo);
		}
		MapEventInfos_.Add(p1.MapEventInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (TrainingInfo_ == null)
				{
					TrainingInfo_ = new ProFengShenTrainingInfo();
				}
				p1.ReadMessage(TrainingInfo_);
				break;
			case 26u:
				MapEventInfos_.AddEntriesFrom(p1, _repeated_MapEventInfos_codec);
				break;
			}
		}
	}
}
