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
	public AutoFormationInfo(AutoFormationInfo p1)
		: this()
	{
		Type_ = p1.Type_;
		X_ = p1.X_;
		Y_ = p1.Y_;
		ParamValue_ = p1.ParamValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AutoFormationInfo Clone()
	{
		return new AutoFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AutoFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(AutoFormationInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (X != p1.X)
		{
			return false;
		}
		if (Y != p1.Y)
		{
			return false;
		}
		if (ParamValue != p1.ParamValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Type != SBSectAutoFormationType.SBSectAutoFormationType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Type);
		}
		if (X != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(X);
		}
		if (Y != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Y);
		}
		if (ParamValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ParamValue);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(AutoFormationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Type != SBSectAutoFormationType.SBSectAutoFormationType_None)
			{
				Type = p1.Type;
			}
			if (p1.X != 0)
			{
				X = p1.X;
			}
			if (p1.Y != 0)
			{
				Y = p1.Y;
			}
			if (p1.ParamValue != 0)
			{
				ParamValue = p1.ParamValue;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Type_ = (SBSectAutoFormationType)p1.ReadEnum();
				break;
			case 16u:
				X = p1.ReadInt32();
				break;
			case 24u:
				Y = p1.ReadInt32();
				break;
			case 32u:
				ParamValue = p1.ReadInt32();
				break;
			}
		}
	}
}
