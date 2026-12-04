using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyWeaponSkin : IMessage<SC_NotifyWeaponSkin>, IMessage, IEquatable<SC_NotifyWeaponSkin>, IDeepCloneable<SC_NotifyWeaponSkin>
{
	private static readonly MessageParser<SC_NotifyWeaponSkin> _parser = new MessageParser<SC_NotifyWeaponSkin>(() => new SC_NotifyWeaponSkin());

	private UnknownFieldSet _unknownFields;

	public const int WeaponSkinFieldNumber = 1;

	private WeaponSkin weaponSkin_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyWeaponSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public WeaponSkin WeaponSkin
	{
		get
		{
			return weaponSkin_;
		}
		set
		{
			weaponSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyWeaponSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyWeaponSkin(SC_NotifyWeaponSkin other)
		: this()
	{
		weaponSkin_ = ((other.weaponSkin_ != null) ? other.weaponSkin_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyWeaponSkin Clone()
	{
		return new SC_NotifyWeaponSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyWeaponSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyWeaponSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(WeaponSkin, other.WeaponSkin))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (weaponSkin_ != null)
		{
			num ^= WeaponSkin.GetHashCode();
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
		if (weaponSkin_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(WeaponSkin);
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
		if (weaponSkin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WeaponSkin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyWeaponSkin other)
	{
		if (other == null)
		{
			return;
		}
		if (other.weaponSkin_ != null)
		{
			if (weaponSkin_ == null)
			{
				WeaponSkin = new WeaponSkin();
			}
			WeaponSkin.MergeFrom(other.WeaponSkin);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (weaponSkin_ == null)
			{
				WeaponSkin = new WeaponSkin();
			}
			input.ReadMessage(WeaponSkin);
		}
	}
}
