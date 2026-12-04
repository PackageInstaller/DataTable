using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_WeaponSkinSynthesis : IMessage<SC_WeaponSkinSynthesis>, IMessage, IEquatable<SC_WeaponSkinSynthesis>, IDeepCloneable<SC_WeaponSkinSynthesis>
{
	private static readonly MessageParser<SC_WeaponSkinSynthesis> _parser = new MessageParser<SC_WeaponSkinSynthesis>(() => new SC_WeaponSkinSynthesis());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int WeaponSkinFieldNumber = 2;

	private WeaponSkin weaponSkin_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_WeaponSkinSynthesis> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(17);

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
	public SC_WeaponSkinSynthesis()
	{
	}

	[DebuggerNonUserCode]
	public SC_WeaponSkinSynthesis(SC_WeaponSkinSynthesis other)
		: this()
	{
		errorCode_ = other.errorCode_;
		weaponSkin_ = ((other.weaponSkin_ != null) ? other.weaponSkin_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_WeaponSkinSynthesis Clone()
	{
		return new SC_WeaponSkinSynthesis(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_WeaponSkinSynthesis);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_WeaponSkinSynthesis other)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (weaponSkin_ != null)
		{
			output.WriteRawTag(18);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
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
	public void MergeFrom(SC_WeaponSkinSynthesis other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 18u:
				if (weaponSkin_ == null)
				{
					WeaponSkin = new WeaponSkin();
				}
				input.ReadMessage(WeaponSkin);
				break;
			}
		}
	}
}
