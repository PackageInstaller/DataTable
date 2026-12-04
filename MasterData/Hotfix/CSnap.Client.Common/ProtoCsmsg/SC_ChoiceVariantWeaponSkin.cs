using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ChoiceVariantWeaponSkin : IMessage<SC_ChoiceVariantWeaponSkin>, IMessage, IEquatable<SC_ChoiceVariantWeaponSkin>, IDeepCloneable<SC_ChoiceVariantWeaponSkin>
{
	private static readonly MessageParser<SC_ChoiceVariantWeaponSkin> _parser = new MessageParser<SC_ChoiceVariantWeaponSkin>(() => new SC_ChoiceVariantWeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int ItemMapFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int WeaponVariantTempListFieldNumber = 4;

	private static readonly FieldCodec<WeaponSkinVariant> _repeated_weaponVariantTempList_codec = FieldCodec.ForMessage(34u, WeaponSkinVariant.Parser);

	private readonly RepeatedField<WeaponSkinVariant> weaponVariantTempList_ = new RepeatedField<WeaponSkinVariant>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ChoiceVariantWeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(13);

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
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkinVariant> WeaponVariantTempList => weaponVariantTempList_;

	[DebuggerNonUserCode]
	public SC_ChoiceVariantWeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_ChoiceVariantWeaponSkin(SC_ChoiceVariantWeaponSkin other)
		: this()
	{
		errorCode_ = other.errorCode_;
		itemMap_ = other.itemMap_.Clone();
		weaponVariantTempList_ = other.weaponVariantTempList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ChoiceVariantWeaponSkin Clone()
	{
		return new SC_ChoiceVariantWeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ChoiceVariantWeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ChoiceVariantWeaponSkin other)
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
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (!weaponVariantTempList_.Equals(other.weaponVariantTempList_))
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
		num ^= ItemMap.GetHashCode();
		num ^= weaponVariantTempList_.GetHashCode();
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
		itemMap_.WriteTo(output, _map_itemMap_codec);
		weaponVariantTempList_.WriteTo(output, _repeated_weaponVariantTempList_codec);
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
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		num += weaponVariantTempList_.CalculateSize(_repeated_weaponVariantTempList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ChoiceVariantWeaponSkin other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			itemMap_.Add(other.itemMap_);
			weaponVariantTempList_.Add(other.weaponVariantTempList_);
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
			case 26u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 34u:
				weaponVariantTempList_.AddEntriesFrom(input, _repeated_weaponVariantTempList_codec);
				break;
			}
		}
	}
}
