using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_TakeOnRoleSkinShow : IMessage<CS_TakeOnRoleSkinShow>, IMessage, IEquatable<CS_TakeOnRoleSkinShow>, IDeepCloneable<CS_TakeOnRoleSkinShow>
{
	private static readonly MessageParser<CS_TakeOnRoleSkinShow> _parser = new MessageParser<CS_TakeOnRoleSkinShow>(() => new CS_TakeOnRoleSkinShow());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int RoleSkinIdFieldNumber = 2;

	private int roleSkinId_;

	public const int LoadingBorderIdFieldNumber = 3;

	private int loadingBorderId_;

	public const int IsBrokenFieldNumber = 4;

	private bool isBroken_;

	public const int WeaponSkinIdFieldNumber = 5;

	private int weaponSkinId_;

	public const int WeaponVariantSkinIdFieldNumber = 6;

	private int weaponVariantSkinId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_TakeOnRoleSkinShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(8);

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
	public CS_TakeOnRoleSkinShow()
	{
	}

	[DebuggerNonUserCode]
	public CS_TakeOnRoleSkinShow(CS_TakeOnRoleSkinShow other)
		: this()
	{
		index_ = other.index_;
		roleSkinId_ = other.roleSkinId_;
		loadingBorderId_ = other.loadingBorderId_;
		isBroken_ = other.isBroken_;
		weaponSkinId_ = other.weaponSkinId_;
		weaponVariantSkinId_ = other.weaponVariantSkinId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_TakeOnRoleSkinShow Clone()
	{
		return new CS_TakeOnRoleSkinShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_TakeOnRoleSkinShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_TakeOnRoleSkinShow other)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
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
		if (Index != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Index);
		}
		if (RoleSkinId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoleSkinId);
		}
		if (LoadingBorderId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(LoadingBorderId);
		}
		if (IsBroken)
		{
			output.WriteRawTag(32);
			output.WriteBool(IsBroken);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(WeaponSkinId);
		}
		if (WeaponVariantSkinId != 0)
		{
			output.WriteRawTag(48);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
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
	public void MergeFrom(CS_TakeOnRoleSkinShow other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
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
				Index = input.ReadInt32();
				break;
			case 16u:
				RoleSkinId = input.ReadInt32();
				break;
			case 24u:
				LoadingBorderId = input.ReadInt32();
				break;
			case 32u:
				IsBroken = input.ReadBool();
				break;
			case 40u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 48u:
				WeaponVariantSkinId = input.ReadInt32();
				break;
			}
		}
	}
}
