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
	public ProHomeAutoData(ProHomeAutoData p1)
		: this()
	{
		IsAuto_ = p1.IsAuto_;
		StartTime_ = p1.StartTime_;
		FoodId_ = p1.FoodId_;
		TravelDatas_ = p1.TravelDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeAutoData Clone()
	{
		return new ProHomeAutoData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeAutoData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeAutoData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsAuto != p1.IsAuto)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (FoodId != p1.FoodId)
		{
			return false;
		}
		if (!TravelDatas_.Equals(p1.TravelDatas_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (IsAuto)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsAuto);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartTime);
		}
		if (FoodId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FoodId);
		}
		TravelDatas_.WriteTo(p1, _repeated_TravelDatas_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProHomeAutoData p1)
	{
		if (p1 != null)
		{
			if (p1.IsAuto)
			{
				IsAuto = p1.IsAuto;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.FoodId != 0)
			{
				FoodId = p1.FoodId;
			}
			TravelDatas_.Add(p1.TravelDatas_);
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
				IsAuto = p1.ReadBool();
				break;
			case 16u:
				StartTime = p1.ReadInt64();
				break;
			case 24u:
				FoodId = p1.ReadInt32();
				break;
			case 34u:
				TravelDatas_.AddEntriesFrom(p1, _repeated_TravelDatas_codec);
				break;
			}
		}
	}
}
