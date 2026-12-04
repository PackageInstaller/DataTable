using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UseVariantWeaponSkin : IMessage<SC_UseVariantWeaponSkin>, IMessage, IEquatable<SC_UseVariantWeaponSkin>, IDeepCloneable<SC_UseVariantWeaponSkin>
{
	private static readonly MessageParser<SC_UseVariantWeaponSkin> _parser = new MessageParser<SC_UseVariantWeaponSkin>(() => new SC_UseVariantWeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int VariantTypeFieldNumber = 2;

	private int variantType_;

	public const int VariantIdxFieldNumber = 3;

	private int variantIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UseVariantWeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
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
	public SC_UseVariantWeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_UseVariantWeaponSkin(SC_UseVariantWeaponSkin other)
		: this()
	{
		errorCode_ = other.errorCode_;
		variantType_ = other.variantType_;
		variantIdx_ = other.variantIdx_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UseVariantWeaponSkin Clone()
	{
		return new SC_UseVariantWeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UseVariantWeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UseVariantWeaponSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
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
	public void MergeFrom(SC_UseVariantWeaponSkin other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ErrorCode = input.ReadInt32();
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
