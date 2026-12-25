using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDistrictPrestigeInfo : IMessage<ProDistrictPrestigeInfo>, IMessage, IEquatable<ProDistrictPrestigeInfo>, IDeepCloneable<ProDistrictPrestigeInfo>
{
	private static readonly MessageParser<ProDistrictPrestigeInfo> _parser = new MessageParser<ProDistrictPrestigeInfo>(() => new ProDistrictPrestigeInfo());

	private UnknownFieldSet _unknownFields;

	public const int DistrictTypeFieldNumber = 1;

	private int DistrictType_;

	public const int ExpFieldNumber = 2;

	private int Exp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDistrictPrestigeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(98);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DistrictType
	{
		get
		{
			return DistrictType_;
		}
		set
		{
			DistrictType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDistrictPrestigeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDistrictPrestigeInfo(ProDistrictPrestigeInfo p1)
		: this()
	{
		DistrictType_ = p1.DistrictType_;
		Exp_ = p1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDistrictPrestigeInfo Clone()
	{
		return new ProDistrictPrestigeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDistrictPrestigeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDistrictPrestigeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DistrictType != p1.DistrictType)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DistrictType != 0)
		{
			num ^= DistrictType.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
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
		if (DistrictType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DistrictType);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Exp);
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
		if (DistrictType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DistrictType);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDistrictPrestigeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.DistrictType != 0)
			{
				DistrictType = p1.DistrictType;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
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
				DistrictType = p1.ReadInt32();
				break;
			case 16u:
				Exp = p1.ReadInt32();
				break;
			}
		}
	}
}
