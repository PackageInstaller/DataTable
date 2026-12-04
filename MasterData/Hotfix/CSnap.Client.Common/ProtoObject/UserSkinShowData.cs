using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserSkinShowData : IMessage<UserSkinShowData>, IMessage, IEquatable<UserSkinShowData>, IDeepCloneable<UserSkinShowData>
{
	private static readonly MessageParser<UserSkinShowData> _parser = new MessageParser<UserSkinShowData>(() => new UserSkinShowData());

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdFieldNumber = 1;

	private int roleSkinId_;

	public const int LoadingBorderIdFieldNumber = 2;

	private int loadingBorderId_;

	public const int IsBrokenFieldNumber = 3;

	private bool isBroken_;

	public const int WeaponSkinIdFieldNumber = 4;

	private int weaponSkinId_;

	public const int WeaponVariantSkinIdFieldNumber = 5;

	private int weaponVariantSkinId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserSkinShowData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadingBorderId
	{
		get
		{
			return loadingBorderId_;
		}
		set
		{
			loadingBorderId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBroken
	{
		get
		{
			return isBroken_;
		}
		set
		{
			isBroken_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponSkinId
	{
		get
		{
			return weaponSkinId_;
		}
		set
		{
			weaponSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponVariantSkinId
	{
		get
		{
			return weaponVariantSkinId_;
		}
		set
		{
			weaponVariantSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSkinShowData()
	{
	}

	[DebuggerNonUserCode]
	public UserSkinShowData(UserSkinShowData other)
		: this()
	{
		roleSkinId_ = other.roleSkinId_;
		loadingBorderId_ = other.loadingBorderId_;
		isBroken_ = other.isBroken_;
		weaponSkinId_ = other.weaponSkinId_;
		weaponVariantSkinId_ = other.weaponVariantSkinId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSkinShowData Clone()
	{
		return new UserSkinShowData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSkinShowData);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSkinShowData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (LoadingBorderId != other.LoadingBorderId)
		{
			return false;
		}
		if (IsBroken != other.IsBroken)
		{
			return false;
		}
		if (WeaponSkinId != other.WeaponSkinId)
		{
			return false;
		}
		if (WeaponVariantSkinId != other.WeaponVariantSkinId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (LoadingBorderId != 0)
		{
			num ^= LoadingBorderId.GetHashCode();
		}
		if (IsBroken)
		{
			num ^= IsBroken.GetHashCode();
		}
		if (WeaponSkinId != 0)
		{
			num ^= WeaponSkinId.GetHashCode();
		}
		if (WeaponVariantSkinId != 0)
		{
			num ^= WeaponVariantSkinId.GetHashCode();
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
		if (RoleSkinId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoleSkinId);
		}
		if (LoadingBorderId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LoadingBorderId);
		}
		if (IsBroken)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsBroken);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(WeaponSkinId);
		}
		if (WeaponVariantSkinId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(WeaponVariantSkinId);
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
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (LoadingBorderId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadingBorderId);
		}
		if (IsBroken)
		{
			num += 2;
		}
		if (WeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponSkinId);
		}
		if (WeaponVariantSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponVariantSkinId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSkinShowData other)
	{
		if (other != null)
		{
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			if (other.LoadingBorderId != 0)
			{
				LoadingBorderId = other.LoadingBorderId;
			}
			if (other.IsBroken)
			{
				IsBroken = other.IsBroken;
			}
			if (other.WeaponSkinId != 0)
			{
				WeaponSkinId = other.WeaponSkinId;
			}
			if (other.WeaponVariantSkinId != 0)
			{
				WeaponVariantSkinId = other.WeaponVariantSkinId;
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
				RoleSkinId = input.ReadInt32();
				break;
			case 16u:
				LoadingBorderId = input.ReadInt32();
				break;
			case 24u:
				IsBroken = input.ReadBool();
				break;
			case 32u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 40u:
				WeaponVariantSkinId = input.ReadInt32();
				break;
			}
		}
	}
}
