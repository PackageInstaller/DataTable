using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_UseVariantWeaponSkin : IMessage<CS_UseVariantWeaponSkin>, IMessage, IEquatable<CS_UseVariantWeaponSkin>, IDeepCloneable<CS_UseVariantWeaponSkin>
{
	private static readonly MessageParser<CS_UseVariantWeaponSkin> _parser = new MessageParser<CS_UseVariantWeaponSkin>(() => new CS_UseVariantWeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int VariantTypeFieldNumber = 2;

	private int variantType_;

	public const int VariantIdxFieldNumber = 3;

	private int variantIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_UseVariantWeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_UseVariantWeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public CS_UseVariantWeaponSkin(CS_UseVariantWeaponSkin other)
		: this()
	{
		weaponId_ = other.weaponId_;
		variantType_ = other.variantType_;
		variantIdx_ = other.variantIdx_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_UseVariantWeaponSkin Clone()
	{
		return new CS_UseVariantWeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_UseVariantWeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_UseVariantWeaponSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponId != other.WeaponId)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (VariantType != 0)
		{
			num ^= VariantType.GetHashCode();
		}
		if (VariantIdx != 0)
		{
			num ^= VariantIdx.GetHashCode();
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
		if (WeaponId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(WeaponId);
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (VariantType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VariantType);
		}
		if (VariantIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VariantIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_UseVariantWeaponSkin other)
	{
		if (other != null)
		{
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.VariantType != 0)
			{
				VariantType = other.VariantType;
			}
			if (other.VariantIdx != 0)
			{
				VariantIdx = other.VariantIdx;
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
				WeaponId = input.ReadInt32();
				break;
			case 16u:
				VariantType = input.ReadInt32();
				break;
			case 24u:
				VariantIdx = input.ReadInt32();
				break;
			}
		}
	}
}
