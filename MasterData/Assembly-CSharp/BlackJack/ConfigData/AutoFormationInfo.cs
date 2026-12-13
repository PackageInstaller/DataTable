using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class AutoFormationInfo : IMessage<AutoFormationInfo>, IMessage, IEquatable<AutoFormationInfo>, IDeepCloneable<AutoFormationInfo>
{
	private static readonly MessageParser<AutoFormationInfo> _parser = new MessageParser<AutoFormationInfo>(() => new AutoFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private SBSectAutoFormationType Type_;

	public const int XFieldNumber = 2;

	private int X_;

	public const int YFieldNumber = 3;

	private int Y_;

	public const int ParamValueFieldNumber = 4;

	private int ParamValue_;

	[DebuggerNonUserCode]
	public static MessageParser<AutoFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public SBSectAutoFormationType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParamValue
	{
		get
		{
			return ParamValue_;
		}
		set
		{
			ParamValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AutoFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public AutoFormationInfo(AutoFormationInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		X_ = _1.X_;
		Y_ = _1.Y_;
		ParamValue_ = _1.ParamValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AutoFormationInfo Clone()
	{
		return new AutoFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AutoFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(AutoFormationInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (X != _1.X)
		{
			return false;
		}
		if (Y != _1.Y)
		{
			return false;
		}
		if (ParamValue != _1.ParamValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != SBSectAutoFormationType.SBSectAutoFormationType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (ParamValue != 0)
		{
			num ^= ParamValue.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Type != SBSectAutoFormationType.SBSectAutoFormationType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Type);
		}
		if (X != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(X);
		}
		if (Y != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Y);
		}
		if (ParamValue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ParamValue);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Type != SBSectAutoFormationType.SBSectAutoFormationType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (ParamValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AutoFormationInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != SBSectAutoFormationType.SBSectAutoFormationType_None)
			{
				Type = _1.Type;
			}
			if (_1.X != 0)
			{
				X = _1.X;
			}
			if (_1.Y != 0)
			{
				Y = _1.Y;
			}
			if (_1.ParamValue != 0)
			{
				ParamValue = _1.ParamValue;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Type_ = (SBSectAutoFormationType)_1.ReadEnum();
				break;
			case 16u:
				X = _1.ReadInt32();
				break;
			case 24u:
				Y = _1.ReadInt32();
				break;
			case 32u:
				ParamValue = _1.ReadInt32();
				break;
			}
		}
	}
}
