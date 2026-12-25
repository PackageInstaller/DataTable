using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AutoCookingFoodAck : IMessage<AutoCookingFoodAck>, IMessage, IEquatable<AutoCookingFoodAck>, IDeepCloneable<AutoCookingFoodAck>
{
	private static readonly MessageParser<AutoCookingFoodAck> _parser = new MessageParser<AutoCookingFoodAck>(() => new AutoCookingFoodAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int ProductsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Products_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Products_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<AutoCookingFoodAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(14);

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
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Products => Products_;

	[DebuggerNonUserCode]
	public AutoCookingFoodAck()
	{
	}

	[DebuggerNonUserCode]
	public AutoCookingFoodAck(AutoCookingFoodAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Id_ = p1.Id_;
		Count_ = p1.Count_;
		Products_ = p1.Products_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AutoCookingFoodAck Clone()
	{
		return new AutoCookingFoodAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AutoCookingFoodAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AutoCookingFoodAck p1)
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
		if (Id != p1.Id)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (!Products_.Equals(p1.Products_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= Products_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Count);
		}
		Products_.WriteTo(p1, _repeated_Products_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += Products_.CalculateSize(_repeated_Products_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AutoCookingFoodAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			Products_.Add(p1.Products_);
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
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 24u:
				Count = p1.ReadInt32();
				break;
			case 42u:
				Products_.AddEntriesFrom(p1, _repeated_Products_codec);
				break;
			}
		}
	}
}
