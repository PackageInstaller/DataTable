using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class WeaponSkinShow : IMessage<WeaponSkinShow>, IMessage, IEquatable<WeaponSkinShow>, IDeepCloneable<WeaponSkinShow>
{
	private static readonly MessageParser<WeaponSkinShow> _parser = new MessageParser<WeaponSkinShow>(() => new WeaponSkinShow());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int VariantTypeFieldNumber = 2;

	private int variantType_;

	public const int VariantIdxFieldNumber = 3;

	private int variantIdx_;

	public const int FixVariantListFieldNumber = 4;

	private static readonly FieldCodec<WeaponSkinVariantShow> _repeated_fixVariantList_codec = FieldCodec.ForMessage(34u, WeaponSkinVariantShow.Parser);

	private readonly RepeatedField<WeaponSkinVariantShow> fixVariantList_ = new RepeatedField<WeaponSkinVariantShow>();

	public const int RandomVariantListFieldNumber = 5;

	private static readonly FieldCodec<WeaponSkinVariantShow> _repeated_randomVariantList_codec = FieldCodec.ForMessage(42u, WeaponSkinVariantShow.Parser);

	private readonly RepeatedField<WeaponSkinVariantShow> randomVariantList_ = new RepeatedField<WeaponSkinVariantShow>();

	[DebuggerNonUserCode]
	public static MessageParser<WeaponSkinShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VariantType
	{
		get
		{
			return variantType_;
		}
		set
		{
			variantType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VariantIdx
	{
		get
		{
			return variantIdx_;
		}
		set
		{
			variantIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkinVariantShow> FixVariantList => fixVariantList_;

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkinVariantShow> RandomVariantList => randomVariantList_;

	[DebuggerNonUserCode]
	public WeaponSkinShow()
	{
	}

	[DebuggerNonUserCode]
	public WeaponSkinShow(WeaponSkinShow other)
		: this()
	{
		id_ = other.id_;
		variantType_ = other.variantType_;
		variantIdx_ = other.variantIdx_;
		fixVariantList_ = other.fixVariantList_.Clone();
		randomVariantList_ = other.randomVariantList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WeaponSkinShow Clone()
	{
		return new WeaponSkinShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponSkinShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(WeaponSkinShow other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (VariantType != other.VariantType)
		{
			return false;
		}
		if (VariantIdx != other.VariantIdx)
		{
			return false;
		}
		if (!fixVariantList_.Equals(other.fixVariantList_))
		{
			return false;
		}
		if (!randomVariantList_.Equals(other.randomVariantList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (VariantType != 0)
		{
			num ^= VariantType.GetHashCode();
		}
		if (VariantIdx != 0)
		{
			num ^= VariantIdx.GetHashCode();
		}
		num ^= fixVariantList_.GetHashCode();
		num ^= randomVariantList_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		if (VariantType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(VariantType);
		}
		if (VariantIdx != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(VariantIdx);
		}
		fixVariantList_.WriteTo(output, _repeated_fixVariantList_codec);
		randomVariantList_.WriteTo(output, _repeated_randomVariantList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (VariantType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VariantType);
		}
		if (VariantIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VariantIdx);
		}
		num += fixVariantList_.CalculateSize(_repeated_fixVariantList_codec);
		num += randomVariantList_.CalculateSize(_repeated_randomVariantList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WeaponSkinShow other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.VariantType != 0)
			{
				VariantType = other.VariantType;
			}
			if (other.VariantIdx != 0)
			{
				VariantIdx = other.VariantIdx;
			}
			fixVariantList_.Add(other.fixVariantList_);
			randomVariantList_.Add(other.randomVariantList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				VariantType = input.ReadInt32();
				break;
			case 24u:
				VariantIdx = input.ReadInt32();
				break;
			case 34u:
				fixVariantList_.AddEntriesFrom(input, _repeated_fixVariantList_codec);
				break;
			case 42u:
				randomVariantList_.AddEntriesFrom(input, _repeated_randomVariantList_codec);
				break;
			}
		}
	}
}
