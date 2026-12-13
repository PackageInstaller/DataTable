using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeAutoData : IMessage<ProHomeAutoData>, IMessage, IEquatable<ProHomeAutoData>, IDeepCloneable<ProHomeAutoData>
{
	private static readonly MessageParser<ProHomeAutoData> _parser = new MessageParser<ProHomeAutoData>(() => new ProHomeAutoData());

	private UnknownFieldSet _unknownFields;

	public const int IsAutoFieldNumber = 1;

	private bool IsAuto_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	public const int FoodIdFieldNumber = 3;

	private int FoodId_;

	public const int TravelDatasFieldNumber = 4;

	private static readonly FieldCodec<ProHomeAutoTravelData> _repeated_TravelDatas_codec = FieldCodec.ForMessage(34u, ProHomeAutoTravelData.Parser);

	private readonly RepeatedField<ProHomeAutoTravelData> TravelDatas_ = new RepeatedField<ProHomeAutoTravelData>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeAutoData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(294);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsAuto
	{
		get
		{
			return IsAuto_;
		}
		set
		{
			IsAuto_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FoodId
	{
		get
		{
			return FoodId_;
		}
		set
		{
			FoodId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeAutoTravelData> TravelDatas => TravelDatas_;

	[DebuggerNonUserCode]
	public ProHomeAutoData()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeAutoData(ProHomeAutoData _1)
		: this()
	{
		IsAuto_ = _1.IsAuto_;
		StartTime_ = _1.StartTime_;
		FoodId_ = _1.FoodId_;
		TravelDatas_ = _1.TravelDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeAutoData Clone()
	{
		return new ProHomeAutoData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeAutoData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeAutoData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsAuto != _1.IsAuto)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (FoodId != _1.FoodId)
		{
			return false;
		}
		if (!TravelDatas_.Equals(_1.TravelDatas_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsAuto)
		{
			num ^= IsAuto.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (FoodId != 0)
		{
			num ^= FoodId.GetHashCode();
		}
		num ^= TravelDatas_.GetHashCode();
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
		if (IsAuto)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsAuto);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
		}
		if (FoodId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FoodId);
		}
		TravelDatas_.WriteTo(_1, _repeated_TravelDatas_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IsAuto)
		{
			num += 2;
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (FoodId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FoodId);
		}
		num += TravelDatas_.CalculateSize(_repeated_TravelDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeAutoData _1)
	{
		if (_1 != null)
		{
			if (_1.IsAuto)
			{
				IsAuto = _1.IsAuto;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.FoodId != 0)
			{
				FoodId = _1.FoodId;
			}
			TravelDatas_.Add(_1.TravelDatas_);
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
				IsAuto = _1.ReadBool();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			case 24u:
				FoodId = _1.ReadInt32();
				break;
			case 34u:
				TravelDatas_.AddEntriesFrom(_1, _repeated_TravelDatas_codec);
				break;
			}
		}
	}
}
