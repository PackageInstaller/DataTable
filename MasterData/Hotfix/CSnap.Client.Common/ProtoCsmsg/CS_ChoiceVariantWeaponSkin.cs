using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ChoiceVariantWeaponSkin : IMessage<CS_ChoiceVariantWeaponSkin>, IMessage, IEquatable<CS_ChoiceVariantWeaponSkin>, IDeepCloneable<CS_ChoiceVariantWeaponSkin>
{
	private static readonly MessageParser<CS_ChoiceVariantWeaponSkin> _parser = new MessageParser<CS_ChoiceVariantWeaponSkin>(() => new CS_ChoiceVariantWeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int IsReplaceFieldNumber = 2;

	private bool isReplace_;

	public const int ReplacesIdxFieldNumber = 3;

	private int replacesIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ChoiceVariantWeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsReplace
	{
		get
		{
			return isReplace_;
		}
		set
		{
			isReplace_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReplacesIdx
	{
		get
		{
			return replacesIdx_;
		}
		set
		{
			replacesIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ChoiceVariantWeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public CS_ChoiceVariantWeaponSkin(CS_ChoiceVariantWeaponSkin other)
		: this()
	{
		index_ = other.index_;
		isReplace_ = other.isReplace_;
		replacesIdx_ = other.replacesIdx_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ChoiceVariantWeaponSkin Clone()
	{
		return new CS_ChoiceVariantWeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ChoiceVariantWeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ChoiceVariantWeaponSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (IsReplace != other.IsReplace)
		{
			return false;
		}
		if (ReplacesIdx != other.ReplacesIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (IsReplace)
		{
			num ^= IsReplace.GetHashCode();
		}
		if (ReplacesIdx != 0)
		{
			num ^= ReplacesIdx.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Index);
		}
		if (IsReplace)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsReplace);
		}
		if (ReplacesIdx != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ReplacesIdx);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (IsReplace)
		{
			num += 2;
		}
		if (ReplacesIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplacesIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ChoiceVariantWeaponSkin other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.IsReplace)
			{
				IsReplace = other.IsReplace;
			}
			if (other.ReplacesIdx != 0)
			{
				ReplacesIdx = other.ReplacesIdx;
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
				Index = input.ReadInt32();
				break;
			case 16u:
				IsReplace = input.ReadBool();
				break;
			case 24u:
				ReplacesIdx = input.ReadInt32();
				break;
			}
		}
	}
}
