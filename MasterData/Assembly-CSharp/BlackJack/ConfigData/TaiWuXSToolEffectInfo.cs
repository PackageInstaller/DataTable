using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TaiWuXSToolEffectInfo : IMessage<TaiWuXSToolEffectInfo>, IMessage, IEquatable<TaiWuXSToolEffectInfo>, IDeepCloneable<TaiWuXSToolEffectInfo>
{
	private static readonly MessageParser<TaiWuXSToolEffectInfo> _parser = new MessageParser<TaiWuXSToolEffectInfo>(() => new TaiWuXSToolEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int ToolTypeFieldNumber = 1;

	private TaiWuXiShuaiToolType ToolType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	public const int P3FieldNumber = 4;

	private int P3_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXSToolEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(222);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TaiWuXiShuaiToolType ToolType
	{
		get
		{
			return ToolType_;
		}
		set
		{
			ToolType_ = value;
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
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXSToolEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXSToolEffectInfo(TaiWuXSToolEffectInfo p1)
		: this()
	{
		ToolType_ = p1.ToolType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXSToolEffectInfo Clone()
	{
		return new TaiWuXSToolEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXSToolEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXSToolEffectInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ToolType != p1.ToolType)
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
		if (P3 != p1.P3)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ToolType != TaiWuXiShuaiToolType.TaiWuXiShuaiToolType_Unknow)
		{
			num ^= ToolType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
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
		if (ToolType != TaiWuXiShuaiToolType.TaiWuXiShuaiToolType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)ToolType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P3);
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
		if (ToolType != TaiWuXiShuaiToolType.TaiWuXiShuaiToolType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ToolType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXSToolEffectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ToolType != TaiWuXiShuaiToolType.TaiWuXiShuaiToolType_Unknow)
			{
				ToolType = p1.ToolType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
			}
			if (p1.P3 != 0)
			{
				P3 = p1.P3;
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
				ToolType_ = (TaiWuXiShuaiToolType)p1.ReadEnum();
				break;
			case 16u:
				P1 = p1.ReadInt32();
				break;
			case 24u:
				P2 = p1.ReadInt32();
				break;
			case 32u:
				P3 = p1.ReadInt32();
				break;
			}
		}
	}
}
