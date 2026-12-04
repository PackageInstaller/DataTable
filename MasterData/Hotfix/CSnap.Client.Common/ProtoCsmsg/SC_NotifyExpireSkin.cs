using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyExpireSkin : IMessage<SC_NotifyExpireSkin>, IMessage, IEquatable<SC_NotifyExpireSkin>, IDeepCloneable<SC_NotifyExpireSkin>
{
	private static readonly MessageParser<SC_NotifyExpireSkin> _parser = new MessageParser<SC_NotifyExpireSkin>(() => new SC_NotifyExpireSkin());

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roleSkinIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roleSkinIds_ = new RepeatedField<int>();

	public const int WeaponSkinIdsFieldNumber = 2;

	private static readonly FieldCodec<WeaponSkinWithVariant> _repeated_weaponSkinIds_codec = FieldCodec.ForMessage(18u, WeaponSkinWithVariant.Parser);

	private readonly RepeatedField<WeaponSkinWithVariant> weaponSkinIds_ = new RepeatedField<WeaponSkinWithVariant>();

	public const int TrailingEffectIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_trailingEffectIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> trailingEffectIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyExpireSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoleSkinIds => roleSkinIds_;

	[DebuggerNonUserCode]
	public RepeatedField<WeaponSkinWithVariant> WeaponSkinIds => weaponSkinIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TrailingEffectIds => trailingEffectIds_;

	[DebuggerNonUserCode]
	public SC_NotifyExpireSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireSkin(SC_NotifyExpireSkin other)
		: this()
	{
		roleSkinIds_ = other.roleSkinIds_.Clone();
		weaponSkinIds_ = other.weaponSkinIds_.Clone();
		trailingEffectIds_ = other.trailingEffectIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireSkin Clone()
	{
		return new SC_NotifyExpireSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyExpireSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyExpireSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleSkinIds_.Equals(other.roleSkinIds_))
		{
			return false;
		}
		if (!weaponSkinIds_.Equals(other.weaponSkinIds_))
		{
			return false;
		}
		if (!trailingEffectIds_.Equals(other.trailingEffectIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roleSkinIds_.GetHashCode();
		num ^= weaponSkinIds_.GetHashCode();
		num ^= trailingEffectIds_.GetHashCode();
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
		roleSkinIds_.WriteTo(output, _repeated_roleSkinIds_codec);
		weaponSkinIds_.WriteTo(output, _repeated_weaponSkinIds_codec);
		trailingEffectIds_.WriteTo(output, _repeated_trailingEffectIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roleSkinIds_.CalculateSize(_repeated_roleSkinIds_codec);
		num += weaponSkinIds_.CalculateSize(_repeated_weaponSkinIds_codec);
		num += trailingEffectIds_.CalculateSize(_repeated_trailingEffectIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyExpireSkin other)
	{
		if (other != null)
		{
			roleSkinIds_.Add(other.roleSkinIds_);
			weaponSkinIds_.Add(other.weaponSkinIds_);
			trailingEffectIds_.Add(other.trailingEffectIds_);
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
			case 10u:
				roleSkinIds_.AddEntriesFrom(input, _repeated_roleSkinIds_codec);
				break;
			case 18u:
				weaponSkinIds_.AddEntriesFrom(input, _repeated_weaponSkinIds_codec);
				break;
			case 24u:
			case 26u:
				trailingEffectIds_.AddEntriesFrom(input, _repeated_trailingEffectIds_codec);
				break;
			}
		}
	}
}
