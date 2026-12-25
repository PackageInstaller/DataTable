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
	public CSPropCondInfo(CSPropCondInfo p1)
		: this()
	{
		Prop_ = p1.Prop_;
		MinVal_ = p1.MinVal_;
		MaxVal_ = p1.MaxVal_;
		IsOr_ = p1.IsOr_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSPropCondInfo Clone()
	{
		return new CSPropCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CSPropCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSPropCondInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Prop != p1.Prop)
		{
			return false;
		}
		if (MinVal != p1.MinVal)
		{
			return false;
		}
		if (MaxVal != p1.MaxVal)
		{
			return false;
		}
		if (IsOr != p1.IsOr)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Prop);
		}
		if (MinVal != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MinVal);
		}
		if (MaxVal != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaxVal);
		}
		if (IsOr)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsOr);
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
	public void MergeFrom(CSPropCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
			{
				Prop = p1.Prop;
			}
			if (p1.MinVal != 0)
			{
				MinVal = p1.MinVal;
			}
			if (p1.MaxVal != 0)
			{
				MaxVal = p1.MaxVal;
			}
			if (p1.IsOr)
			{
				IsOr = p1.IsOr;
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
				Prop_ = (CelebrifyStoryOriginPropType)p1.ReadEnum();
				break;
			case 16u:
				MinVal = p1.ReadInt32();
				break;
			case 24u:
				MaxVal = p1.ReadInt32();
				break;
			case 32u:
				IsOr = p1.ReadBool();
				break;
			}
		}
	}
}
