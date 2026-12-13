using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeTravelStartReq : IMessage<HomeTravelStartReq>, IMessage, IEquatable<HomeTravelStartReq>, IDeepCloneable<HomeTravelStartReq>
{
	private static readonly MessageParser<HomeTravelStartReq> _parser = new MessageParser<HomeTravelStartReq>(() => new HomeTravelStartReq());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int FoodIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_FoodIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> FoodIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeTravelStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FoodIds => FoodIds_;

	[DebuggerNonUserCode]
	public HomeTravelStartReq()
	{
	}

	[DebuggerNonUserCode]
	public HomeTravelStartReq(HomeTravelStartReq _1)
		: this()
	{
		CityId_ = _1.CityId_;
		Characters_ = _1.Characters_.Clone();
		FoodIds_ = _1.FoodIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelStartReq Clone()
	{
		return new HomeTravelStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeTravelStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (!FoodIds_.Equals(_1.FoodIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		num ^= FoodIds_.GetHashCode();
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
		if (CityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CityId);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		FoodIds_.WriteTo(_1, _repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		num += FoodIds_.CalculateSize(_repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeTravelStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.CityId != 0)
			{
				CityId = _1.CityId;
			}
			Characters_.Add(_1.Characters_);
			FoodIds_.Add(_1.FoodIds_);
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
				CityId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 24u:
			case 26u:
				FoodIds_.AddEntriesFrom(_1, _repeated_FoodIds_codec);
				break;
			}
		}
	}
}
