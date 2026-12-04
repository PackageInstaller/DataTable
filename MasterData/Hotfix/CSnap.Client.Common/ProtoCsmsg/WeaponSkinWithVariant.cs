using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class WeaponSkinWithVariant : IMessage<WeaponSkinWithVariant>, IMessage, IEquatable<WeaponSkinWithVariant>, IDeepCloneable<WeaponSkinWithVariant>
{
	private static readonly MessageParser<WeaponSkinWithVariant> _parser = new MessageParser<WeaponSkinWithVariant>(() => new WeaponSkinWithVariant());

	private UnknownFieldSet _unknownFields;

	public const int GuidFieldNumber = 1;

	private ulong guid_;

	public const int WeaponIdFieldNumber = 2;

	private int weaponId_;

	public const int VariantIdFieldNumber = 3;

	private int variantId_;

	[DebuggerNonUserCode]
	public static MessageParser<WeaponSkinWithVariant> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(18);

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
	public int VariantId
	{
		get
		{
			return variantId_;
		}
		set
		{
			variantId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WeaponSkinWithVariant()
	{
	}

	[DebuggerNonUserCode]
	public WeaponSkinWithVariant(WeaponSkinWithVariant other)
		: this()
	{
		guid_ = other.guid_;
		weaponId_ = other.weaponId_;
		variantId_ = other.variantId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WeaponSkinWithVariant Clone()
	{
		return new WeaponSkinWithVariant(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponSkinWithVariant);
	}

	[DebuggerNonUserCode]
	public bool Equals(WeaponSkinWithVariant other)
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
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (VariantId != other.VariantId)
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
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (VariantId != 0)
		{
			num ^= VariantId.GetHashCode();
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
		if (WeaponId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(WeaponId);
		}
		if (VariantId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(VariantId);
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
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (VariantId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VariantId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WeaponSkinWithVariant other)
	{
		if (other != null)
		{
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
			}
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.VariantId != 0)
			{
				VariantId = other.VariantId;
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
				WeaponId = input.ReadInt32();
				break;
			case 24u:
				VariantId = input.ReadInt32();
				break;
			}
		}
	}
}
