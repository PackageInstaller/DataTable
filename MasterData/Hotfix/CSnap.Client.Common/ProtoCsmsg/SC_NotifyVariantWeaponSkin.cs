using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyVariantWeaponSkin : IMessage<SC_NotifyVariantWeaponSkin>, IMessage, IEquatable<SC_NotifyVariantWeaponSkin>, IDeepCloneable<SC_NotifyVariantWeaponSkin>
{
	private static readonly MessageParser<SC_NotifyVariantWeaponSkin> _parser = new MessageParser<SC_NotifyVariantWeaponSkin>(() => new SC_NotifyVariantWeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int SkinIdFieldNumber = 1;

	private int skinId_;

	public const int IsReplaceFieldNumber = 2;

	private bool isReplace_;

	public const int VariantFieldNumber = 3;

	private WeaponSkinVariant variant_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyVariantWeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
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
	public WeaponSkinVariant Variant
	{
		get
		{
			return variant_;
		}
		set
		{
			variant_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyVariantWeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyVariantWeaponSkin(SC_NotifyVariantWeaponSkin other)
		: this()
	{
		skinId_ = other.skinId_;
		isReplace_ = other.isReplace_;
		variant_ = ((other.variant_ != null) ? other.variant_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyVariantWeaponSkin Clone()
	{
		return new SC_NotifyVariantWeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyVariantWeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyVariantWeaponSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (IsReplace != other.IsReplace)
		{
			return false;
		}
		if (!object.Equals(Variant, other.Variant))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (IsReplace)
		{
			num ^= IsReplace.GetHashCode();
		}
		if (variant_ != null)
		{
			num ^= Variant.GetHashCode();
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
		if (SkinId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SkinId);
		}
		if (IsReplace)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsReplace);
		}
		if (variant_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Variant);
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
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (IsReplace)
		{
			num += 2;
		}
		if (variant_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Variant);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyVariantWeaponSkin other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SkinId != 0)
		{
			SkinId = other.SkinId;
		}
		if (other.IsReplace)
		{
			IsReplace = other.IsReplace;
		}
		if (other.variant_ != null)
		{
			if (variant_ == null)
			{
				Variant = new WeaponSkinVariant();
			}
			Variant.MergeFrom(other.Variant);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				SkinId = input.ReadInt32();
				break;
			case 16u:
				IsReplace = input.ReadBool();
				break;
			case 26u:
				if (variant_ == null)
				{
					Variant = new WeaponSkinVariant();
				}
				input.ReadMessage(Variant);
				break;
			}
		}
	}
}
