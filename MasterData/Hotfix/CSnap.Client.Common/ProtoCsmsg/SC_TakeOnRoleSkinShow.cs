using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_TakeOnRoleSkinShow : IMessage<SC_TakeOnRoleSkinShow>, IMessage, IEquatable<SC_TakeOnRoleSkinShow>, IDeepCloneable<SC_TakeOnRoleSkinShow>
{
	private static readonly MessageParser<SC_TakeOnRoleSkinShow> _parser = new MessageParser<SC_TakeOnRoleSkinShow>(() => new SC_TakeOnRoleSkinShow());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int RoleSkinIdFieldNumber = 2;

	private int roleSkinId_;

	public const int LoadingBorderIdFieldNumber = 3;

	private int loadingBorderId_;

	public const int ErrorCodeFieldNumber = 4;

	private int errorCode_;

	public const int IsBrokenFieldNumber = 5;

	private bool isBroken_;

	public const int WeaponSkinIdFieldNumber = 6;

	private int weaponSkinId_;

	public const int WeaponVariantSkinIdFieldNumber = 7;

	private int weaponVariantSkinId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_TakeOnRoleSkinShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(9);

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
	public SC_TakeOnRoleSkinShow()
	{
	}

	[DebuggerNonUserCode]
	public SC_TakeOnRoleSkinShow(SC_TakeOnRoleSkinShow other)
		: this()
	{
		index_ = other.index_;
		roleSkinId_ = other.roleSkinId_;
		loadingBorderId_ = other.loadingBorderId_;
		errorCode_ = other.errorCode_;
		isBroken_ = other.isBroken_;
		weaponSkinId_ = other.weaponSkinId_;
		weaponVariantSkinId_ = other.weaponVariantSkinId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_TakeOnRoleSkinShow Clone()
	{
		return new SC_TakeOnRoleSkinShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_TakeOnRoleSkinShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_TakeOnRoleSkinShow other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ErrorCode);
		}
		if (IsBroken)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsBroken);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(WeaponSkinId);
		}
		if (WeaponVariantSkinId != 0)
		{
			output.WriteRawTag(56);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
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
	public void MergeFrom(SC_TakeOnRoleSkinShow other)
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
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ErrorCode = input.ReadInt32();
				break;
			case 40u:
				IsBroken = input.ReadBool();
				break;
			case 48u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 56u:
				WeaponVariantSkinId = input.ReadInt32();
				break;
			}
		}
	}
}
