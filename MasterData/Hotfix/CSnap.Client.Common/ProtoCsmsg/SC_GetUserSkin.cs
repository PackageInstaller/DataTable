using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_GetUserSkin : IMessage<SC_GetUserSkin>, IMessage, IEquatable<SC_GetUserSkin>, IDeepCloneable<SC_GetUserSkin>
{
	private static readonly MessageParser<SC_GetUserSkin> _parser = new MessageParser<SC_GetUserSkin>(() => new SC_GetUserSkin());

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinsFieldNumber = 1;

	private static readonly FieldCodec<RoleSkin> _repeated_roleSkins_codec = FieldCodec.ForMessage(10u, RoleSkin.Parser);

	private readonly RepeatedField<RoleSkin> roleSkins_ = new RepeatedField<RoleSkin>();

	public const int WeaponSkinsFieldNumber = 2;

	private static readonly FieldCodec<WeaponSkin> _repeated_weaponSkins_codec = FieldCodec.ForMessage(18u, WeaponSkin.Parser);

	private readonly RepeatedField<WeaponSkin> weaponSkins_ = new RepeatedField<WeaponSkin>();

	public const int WeaponVariantTempListFieldNumber = 3;

	private static readonly FieldCodec<WeaponSkinVariant> _repeated_weaponVariantTempList_codec = FieldCodec.ForMessage(26u, WeaponSkinVariant.Parser);

	private readonly RepeatedField<WeaponSkinVariant> weaponVariantTempList_ = new RepeatedField<WeaponSkinVariant>();

	public const int TrailingEffectsFieldNumber = 4;

	private static readonly FieldCodec<TrailingEffect> _repeated_trailingEffects_codec = FieldCodec.ForMessage(34u, TrailingEffect.Parser);

	private readonly RepeatedField<TrailingEffect> trailingEffects_ = new RepeatedField<TrailingEffect>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetUserSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<RoleSkin> RoleSkins => roleSkins_;

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkin> WeaponSkins => weaponSkins_;

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkinVariant> WeaponVariantTempList => weaponVariantTempList_;

	[DebuggerNonUserCode]
	public RepeatedField<TrailingEffect> TrailingEffects => trailingEffects_;

	[DebuggerNonUserCode]
	public SC_GetUserSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetUserSkin(SC_GetUserSkin other)
		: this()
	{
		roleSkins_ = other.roleSkins_.Clone();
		weaponSkins_ = other.weaponSkins_.Clone();
		weaponVariantTempList_ = other.weaponVariantTempList_.Clone();
		trailingEffects_ = other.trailingEffects_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetUserSkin Clone()
	{
		return new SC_GetUserSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetUserSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetUserSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleSkins_.Equals(other.roleSkins_))
		{
			return false;
		}
		if (!weaponSkins_.Equals(other.weaponSkins_))
		{
			return false;
		}
		if (!weaponVariantTempList_.Equals(other.weaponVariantTempList_))
		{
			return false;
		}
		if (!trailingEffects_.Equals(other.trailingEffects_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roleSkins_.GetHashCode();
		num ^= weaponSkins_.GetHashCode();
		num ^= weaponVariantTempList_.GetHashCode();
		num ^= trailingEffects_.GetHashCode();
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
		roleSkins_.WriteTo(output, _repeated_roleSkins_codec);
		weaponSkins_.WriteTo(output, _repeated_weaponSkins_codec);
		weaponVariantTempList_.WriteTo(output, _repeated_weaponVariantTempList_codec);
		trailingEffects_.WriteTo(output, _repeated_trailingEffects_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roleSkins_.CalculateSize(_repeated_roleSkins_codec);
		num += weaponSkins_.CalculateSize(_repeated_weaponSkins_codec);
		num += weaponVariantTempList_.CalculateSize(_repeated_weaponVariantTempList_codec);
		num += trailingEffects_.CalculateSize(_repeated_trailingEffects_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetUserSkin other)
	{
		if (other != null)
		{
			roleSkins_.Add(other.roleSkins_);
			weaponSkins_.Add(other.weaponSkins_);
			weaponVariantTempList_.Add(other.weaponVariantTempList_);
			trailingEffects_.Add(other.trailingEffects_);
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
			case 10u:
				roleSkins_.AddEntriesFrom(input, _repeated_roleSkins_codec);
				break;
			case 18u:
				weaponSkins_.AddEntriesFrom(input, _repeated_weaponSkins_codec);
				break;
			case 26u:
				weaponVariantTempList_.AddEntriesFrom(input, _repeated_weaponVariantTempList_codec);
				break;
			case 34u:
				trailingEffects_.AddEntriesFrom(input, _repeated_trailingEffects_codec);
				break;
			}
		}
	}
}
