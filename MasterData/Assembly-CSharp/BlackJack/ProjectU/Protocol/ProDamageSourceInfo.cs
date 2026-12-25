using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDamageSourceInfo : IMessage<ProDamageSourceInfo>, IMessage, IEquatable<ProDamageSourceInfo>, IDeepCloneable<ProDamageSourceInfo>
{
	private static readonly MessageParser<ProDamageSourceInfo> _parser = new MessageParser<ProDamageSourceInfo>(() => new ProDamageSourceInfo());

	private UnknownFieldSet _unknownFields;

	public const int SrcTypeFieldNumber = 1;

	private int SrcType_;

	public const int SrcParam1FieldNumber = 2;

	private int SrcParam1_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDamageSourceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(195);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SrcType
	{
		get
		{
			return SrcType_;
		}
		set
		{
			SrcType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SrcParam1
	{
		get
		{
			return SrcParam1_;
		}
		set
		{
			SrcParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDamageSourceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDamageSourceInfo(ProDamageSourceInfo p1)
		: this()
	{
		SrcType_ = p1.SrcType_;
		SrcParam1_ = p1.SrcParam1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDamageSourceInfo Clone()
	{
		return new ProDamageSourceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDamageSourceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDamageSourceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SrcType != p1.SrcType)
		{
			return false;
		}
		if (SrcParam1 != p1.SrcParam1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SrcType != 0)
		{
			num ^= SrcType.GetHashCode();
		}
		if (SrcParam1 != 0)
		{
			num ^= SrcParam1.GetHashCode();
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
		if (SrcType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SrcType);
		}
		if (SrcParam1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SrcParam1);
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
		if (SrcType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SrcType);
		}
		if (SrcParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SrcParam1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDamageSourceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SrcType != 0)
			{
				SrcType = p1.SrcType;
			}
			if (p1.SrcParam1 != 0)
			{
				SrcParam1 = p1.SrcParam1;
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
				SrcType = p1.ReadInt32();
				break;
			case 16u:
				SrcParam1 = p1.ReadInt32();
				break;
			}
		}
	}
}
