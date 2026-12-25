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
	public HomeTravelStartReq(HomeTravelStartReq p1)
		: this()
	{
		CityId_ = p1.CityId_;
		Characters_ = p1.Characters_.Clone();
		FoodIds_ = p1.FoodIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelStartReq Clone()
	{
		return new HomeTravelStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeTravelStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (!FoodIds_.Equals(p1.FoodIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CityId);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		FoodIds_.WriteTo(p1, _repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(HomeTravelStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.CityId != 0)
			{
				CityId = p1.CityId;
			}
			Characters_.Add(p1.Characters_);
			FoodIds_.Add(p1.FoodIds_);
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
				CityId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 24u:
			case 26u:
				FoodIds_.AddEntriesFrom(p1, _repeated_FoodIds_codec);
				break;
			}
		}
	}
}
