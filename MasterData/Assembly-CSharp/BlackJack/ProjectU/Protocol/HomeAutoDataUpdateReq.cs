using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeAutoDataUpdateReq : IMessage<HomeAutoDataUpdateReq>, IMessage, IEquatable<HomeAutoDataUpdateReq>, IDeepCloneable<HomeAutoDataUpdateReq>
{
	private static readonly MessageParser<HomeAutoDataUpdateReq> _parser = new MessageParser<HomeAutoDataUpdateReq>(() => new HomeAutoDataUpdateReq());

	private UnknownFieldSet _unknownFields;

	public const int FoodIdFieldNumber = 1;

	private int FoodId_;

	public const int TravelDatasFieldNumber = 2;

	private static readonly FieldCodec<ProHomeAutoTravelData> _repeated_TravelDatas_codec = FieldCodec.ForMessage(18u, ProHomeAutoTravelData.Parser);

	private readonly RepeatedField<ProHomeAutoTravelData> TravelDatas_ = new RepeatedField<ProHomeAutoTravelData>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeAutoDataUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(74);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public HomeAutoDataUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public HomeAutoDataUpdateReq(HomeAutoDataUpdateReq _1)
		: this()
	{
		FoodId_ = _1.FoodId_;
		TravelDatas_ = _1.TravelDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeAutoDataUpdateReq Clone()
	{
		return new HomeAutoDataUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeAutoDataUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeAutoDataUpdateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (FoodId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(HomeAutoDataUpdateReq _1)
	{
		if (_1 != null)
		{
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
				FoodId = _1.ReadInt32();
				break;
			case 18u:
				TravelDatas_.AddEntriesFrom(_1, _repeated_TravelDatas_codec);
				break;
			}
		}
	}
}
