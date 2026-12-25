using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CSEffectExtRateInfo : IMessage<CSEffectExtRateInfo>, IMessage, IEquatable<CSEffectExtRateInfo>, IDeepCloneable<CSEffectExtRateInfo>
{
	private static readonly MessageParser<CSEffectExtRateInfo> _parser = new MessageParser<CSEffectExtRateInfo>(() => new CSEffectExtRateInfo());

	private UnknownFieldSet _unknownFields;

	public const int CondIDFieldNumber = 1;

	private int CondID_;

	public const int PropFieldNumber = 2;

	private CelebrifyStoryOriginPropType Prop_;

	public const int P1FieldNumber = 3;

	private int P1_;

	public const int P2FieldNumber = 4;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<CSEffectExtRateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(65);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CondID
	{
		get
		{
			return CondID_;
		}
		set
		{
			CondID_ = value;
		}
	}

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
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CSEffectExtRateInfo()
	{
	}

	[DebuggerNonUserCode]
	public CSEffectExtRateInfo(CSEffectExtRateInfo p1)
		: this()
	{
		CondID_ = p1.CondID_;
		Prop_ = p1.Prop_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSEffectExtRateInfo Clone()
	{
		return new CSEffectExtRateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CSEffectExtRateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSEffectExtRateInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CondID != p1.CondID)
		{
			return false;
		}
		if (Prop != p1.Prop)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CondID != 0)
		{
			num ^= CondID.GetHashCode();
		}
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			num ^= Prop.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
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
		if (CondID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CondID);
		}
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			p1.WriteRawTag(16);
			p1.WriteEnum((int)Prop);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P2);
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
		if (CondID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondID);
		}
		if (Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Prop);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CSEffectExtRateInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CondID != 0)
			{
				CondID = p1.CondID;
			}
			if (p1.Prop != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
			{
				Prop = p1.Prop;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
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
				CondID = p1.ReadInt32();
				break;
			case 16u:
				Prop_ = (CelebrifyStoryOriginPropType)p1.ReadEnum();
				break;
			case 24u:
				P1 = p1.ReadInt32();
				break;
			case 32u:
				P2 = p1.ReadInt32();
				break;
			}
		}
	}
}
