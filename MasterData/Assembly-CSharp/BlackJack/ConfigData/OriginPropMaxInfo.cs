using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class OriginPropMaxInfo : IMessage<OriginPropMaxInfo>, IMessage, IEquatable<OriginPropMaxInfo>, IDeepCloneable<OriginPropMaxInfo>
{
	private static readonly MessageParser<OriginPropMaxInfo> _parser = new MessageParser<OriginPropMaxInfo>(() => new OriginPropMaxInfo());

	private UnknownFieldSet _unknownFields;

	public const int PropFieldNumber = 1;

	private CelebrifyStoryOriginPropType Prop_;

	public const int MaxValFieldNumber = 2;

	private int MaxVal_;

	[DebuggerNonUserCode]
	public static MessageParser<OriginPropMaxInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(164);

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
	public OriginPropMaxInfo()
	{
	}

	[DebuggerNonUserCode]
	public OriginPropMaxInfo(OriginPropMaxInfo p1)
		: this()
	{
		Prop_ = p1.Prop_;
		MaxVal_ = p1.MaxVal_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OriginPropMaxInfo Clone()
	{
		return new OriginPropMaxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OriginPropMaxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(OriginPropMaxInfo p1)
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
		if (MaxVal != p1.MaxVal)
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
		if (MaxVal != 0)
		{
			num ^= MaxVal.GetHashCode();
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
		if (MaxVal != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MaxVal);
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
		if (MaxVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxVal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OriginPropMaxInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
			{
				Prop = p1.Prop;
			}
			if (p1.MaxVal != 0)
			{
				MaxVal = p1.MaxVal;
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
				MaxVal = p1.ReadInt32();
				break;
			}
		}
	}
}
