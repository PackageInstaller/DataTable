using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class WeaponSkin : IMessage<WeaponSkin>, IMessage, IEquatable<WeaponSkin>, IDeepCloneable<WeaponSkin>
{
	private static readonly MessageParser<WeaponSkin> _parser = new MessageParser<WeaponSkin>(() => new WeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int IsNewFieldNumber = 2;

	private bool isNew_;

	public const int VariantTypeFieldNumber = 3;

	private int variantType_;

	public const int VariantIdxFieldNumber = 4;

	private int variantIdx_;

	public const int FixVariantListFieldNumber = 5;

	private static readonly FieldCodec<WeaponSkinVariant> _repeated_fixVariantList_codec = FieldCodec.ForMessage(42u, WeaponSkinVariant.Parser);

	private readonly RepeatedField<WeaponSkinVariant> fixVariantList_ = new RepeatedField<WeaponSkinVariant>();

	public const int RandomVariantListFieldNumber = 6;

	private static readonly FieldCodec<WeaponSkinVariant> _repeated_randomVariantList_codec = FieldCodec.ForMessage(50u, WeaponSkinVariant.Parser);

	private readonly RepeatedField<WeaponSkinVariant> randomVariantList_ = new RepeatedField<WeaponSkinVariant>();

	public const int ExpireTimeFieldNumber = 7;

	private long expireTime_;

	public const int LastAddTimeFieldNumber = 8;

	private int lastAddTime_;

	public const int ExperienceCardIdFieldNumber = 9;

	private int experienceCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<WeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(4);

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
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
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
	public RepeatedField<WeaponSkinVariant> FixVariantList => fixVariantList_;

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkinVariant> RandomVariantList => randomVariantList_;

	[DebuggerNonUserCode]
	public long ExpireTime
	{
		get
		{
			return expireTime_;
		}
		set
		{
			expireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastAddTime
	{
		get
		{
			return lastAddTime_;
		}
		set
		{
			lastAddTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExperienceCardId
	{
		get
		{
			return experienceCardId_;
		}
		set
		{
			experienceCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public WeaponSkin(WeaponSkin other)
		: this()
	{
		id_ = other.id_;
		isNew_ = other.isNew_;
		variantType_ = other.variantType_;
		variantIdx_ = other.variantIdx_;
		fixVariantList_ = other.fixVariantList_.Clone();
		randomVariantList_ = other.randomVariantList_.Clone();
		expireTime_ = other.expireTime_;
		lastAddTime_ = other.lastAddTime_;
		experienceCardId_ = other.experienceCardId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WeaponSkin Clone()
	{
		return new WeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(WeaponSkin other)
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
		if (IsNew != other.IsNew)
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
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		if (LastAddTime != other.LastAddTime)
		{
			return false;
		}
		if (ExperienceCardId != other.ExperienceCardId)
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
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		if (ExpireTime != 0L)
		{
			num ^= ExpireTime.GetHashCode();
		}
		if (LastAddTime != 0)
		{
			num ^= LastAddTime.GetHashCode();
		}
		if (ExperienceCardId != 0)
		{
			num ^= ExperienceCardId.GetHashCode();
		}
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
		if (IsNew)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsNew);
		}
		if (VariantType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(VariantType);
		}
		if (VariantIdx != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(VariantIdx);
		}
		fixVariantList_.WriteTo(output, _repeated_fixVariantList_codec);
		randomVariantList_.WriteTo(output, _repeated_randomVariantList_codec);
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(ExperienceCardId);
		}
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
		if (IsNew)
		{
			num += 2;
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
		if (ExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExperienceCardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WeaponSkin other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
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
			if (other.ExpireTime != 0L)
			{
				ExpireTime = other.ExpireTime;
			}
			if (other.LastAddTime != 0)
			{
				LastAddTime = other.LastAddTime;
			}
			if (other.ExperienceCardId != 0)
			{
				ExperienceCardId = other.ExperienceCardId;
			}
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
				IsNew = input.ReadBool();
				break;
			case 24u:
				VariantType = input.ReadInt32();
				break;
			case 32u:
				VariantIdx = input.ReadInt32();
				break;
			case 42u:
				fixVariantList_.AddEntriesFrom(input, _repeated_fixVariantList_codec);
				break;
			case 50u:
				randomVariantList_.AddEntriesFrom(input, _repeated_randomVariantList_codec);
				break;
			case 56u:
				ExpireTime = input.ReadInt64();
				break;
			case 64u:
				LastAddTime = input.ReadInt32();
				break;
			case 72u:
				ExperienceCardId = input.ReadInt32();
				break;
			}
		}
	}
}
