using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class WeaponSkinVariant : IMessage<WeaponSkinVariant>, IMessage, IEquatable<WeaponSkinVariant>, IDeepCloneable<WeaponSkinVariant>
{
	private static readonly MessageParser<WeaponSkinVariant> _parser = new MessageParser<WeaponSkinVariant>(() => new WeaponSkinVariant());

	private UnknownFieldSet _unknownFields;

	public const int GuidFieldNumber = 1;

	private ulong guid_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int VariantTypeFieldNumber = 3;

	private int variantType_;

	public const int WeaponIdFieldNumber = 4;

	private int weaponId_;

	public const int ItemIdFieldNumber = 5;

	private int itemId_;

	public const int CodeListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_codeList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> codeList_ = new RepeatedField<int>();

	public const int ExpireTimeFieldNumber = 7;

	private long expireTime_;

	public const int LastAddTimeFieldNumber = 8;

	private int lastAddTime_;

	public const int ExperienceCardIdFieldNumber = 9;

	private int experienceCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<WeaponSkinVariant> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Guid
	{
		get
		{
			return guid_;
		}
		set
		{
			guid_ = value;
		}
	}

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
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CodeList => codeList_;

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
	public WeaponSkinVariant()
	{
	}

	[DebuggerNonUserCode]
	public WeaponSkinVariant(WeaponSkinVariant other)
		: this()
	{
		guid_ = other.guid_;
		id_ = other.id_;
		variantType_ = other.variantType_;
		weaponId_ = other.weaponId_;
		itemId_ = other.itemId_;
		codeList_ = other.codeList_.Clone();
		expireTime_ = other.expireTime_;
		lastAddTime_ = other.lastAddTime_;
		experienceCardId_ = other.experienceCardId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WeaponSkinVariant Clone()
	{
		return new WeaponSkinVariant(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponSkinVariant);
	}

	[DebuggerNonUserCode]
	public bool Equals(WeaponSkinVariant other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Guid != other.Guid)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (VariantType != other.VariantType)
		{
			return false;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (!codeList_.Equals(other.codeList_))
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
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (VariantType != 0)
		{
			num ^= VariantType.GetHashCode();
		}
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		num ^= codeList_.GetHashCode();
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
		if (Guid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Guid);
		}
		if (Id != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Id);
		}
		if (VariantType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(VariantType);
		}
		if (WeaponId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(WeaponId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ItemId);
		}
		codeList_.WriteTo(output, _repeated_codeList_codec);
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
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (VariantType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VariantType);
		}
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		num += codeList_.CalculateSize(_repeated_codeList_codec);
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
	public void MergeFrom(WeaponSkinVariant other)
	{
		if (other != null)
		{
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.VariantType != 0)
			{
				VariantType = other.VariantType;
			}
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			codeList_.Add(other.codeList_);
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
				Guid = input.ReadUInt64();
				break;
			case 16u:
				Id = input.ReadInt32();
				break;
			case 24u:
				VariantType = input.ReadInt32();
				break;
			case 32u:
				WeaponId = input.ReadInt32();
				break;
			case 40u:
				ItemId = input.ReadInt32();
				break;
			case 48u:
			case 50u:
				codeList_.AddEntriesFrom(input, _repeated_codeList_codec);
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
