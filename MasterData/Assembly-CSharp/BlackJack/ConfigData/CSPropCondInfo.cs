using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CSPropCondInfo : IMessage<CSPropCondInfo>, IMessage, IEquatable<CSPropCondInfo>, IDeepCloneable<CSPropCondInfo>
{
	private static readonly MessageParser<CSPropCondInfo> _parser = new MessageParser<CSPropCondInfo>(() => new CSPropCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int PropFieldNumber = 1;

	private CelebrifyStoryOriginPropType Prop_;

	public const int MinValFieldNumber = 2;

	private int MinVal_;

	public const int MaxValFieldNumber = 3;

	private int MaxVal_;

	public const int IsOrFieldNumber = 4;

	private bool IsOr_;

	[DebuggerNonUserCode]
	public static MessageParser<CSPropCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public CelebrifyStoryOriginPropType Prop
	{
		get
		{
			return Prop_;
		}
		set
		{
			Prop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinVal
	{
		get
		{
			return MinVal_;
		}
		set
		{
			MinVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxVal
	{
		get
		{
			return MaxVal_;
		}
		set
		{
			MaxVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOr
	{
		get
		{
			return IsOr_;
		}
		set
		{
			IsOr_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CSPropCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public CSPropCondInfo(CSPropCondInfo _1)
		: this()
	{
		Prop_ = _1.Prop_;
		MinVal_ = _1.MinVal_;
		MaxVal_ = _1.MaxVal_;
		IsOr_ = _1.IsOr_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSPropCondInfo Clone()
	{
		return new CSPropCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CSPropCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSPropCondInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Prop != _1.Prop)
		{
			return false;
		}
		if (MinVal != _1.MinVal)
		{
			return false;
		}
		if (MaxVal != _1.MaxVal)
		{
			return false;
		}
		if (IsOr != _1.IsOr)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			num ^= Prop.GetHashCode();
		}
		if (MinVal != 0)
		{
			num ^= MinVal.GetHashCode();
		}
		if (MaxVal != 0)
		{
			num ^= MaxVal.GetHashCode();
		}
		if (IsOr)
		{
			num ^= IsOr.GetHashCode();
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
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Prop);
		}
		if (MinVal != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MinVal);
		}
		if (MaxVal != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaxVal);
		}
		if (IsOr)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsOr);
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
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Prop);
		}
		if (MinVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinVal);
		}
		if (MaxVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxVal);
		}
		if (IsOr)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CSPropCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
			{
				Prop = _1.Prop;
			}
			if (_1.MinVal != 0)
			{
				MinVal = _1.MinVal;
			}
			if (_1.MaxVal != 0)
			{
				MaxVal = _1.MaxVal;
			}
			if (_1.IsOr)
			{
				IsOr = _1.IsOr;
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
				Prop_ = (CelebrifyStoryOriginPropType)_1.ReadEnum();
				break;
			case 16u:
				MinVal = _1.ReadInt32();
				break;
			case 24u:
				MaxVal = _1.ReadInt32();
				break;
			case 32u:
				IsOr = _1.ReadBool();
				break;
			}
		}
	}
}
