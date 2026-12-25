using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDecorateHouseInfo : IMessage<ProDecorateHouseInfo>, IMessage, IEquatable<ProDecorateHouseInfo>, IDeepCloneable<ProDecorateHouseInfo>
{
	private static readonly MessageParser<ProDecorateHouseInfo> _parser = new MessageParser<ProDecorateHouseInfo>(() => new ProDecorateHouseInfo());

	private UnknownFieldSet _unknownFields;

	public const int FestiveValueFieldNumber = 1;

	private int FestiveValue_;

	public const int FestiveLevelFieldNumber = 2;

	private int FestiveLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDecorateHouseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(159);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FestiveValue
	{
		get
		{
			return FestiveValue_;
		}
		set
		{
			FestiveValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FestiveLevel
	{
		get
		{
			return FestiveLevel_;
		}
		set
		{
			FestiveLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo(ProDecorateHouseInfo p1)
		: this()
	{
		FestiveValue_ = p1.FestiveValue_;
		FestiveLevel_ = p1.FestiveLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo Clone()
	{
		return new ProDecorateHouseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDecorateHouseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDecorateHouseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FestiveValue != p1.FestiveValue)
		{
			return false;
		}
		if (FestiveLevel != p1.FestiveLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FestiveValue != 0)
		{
			num ^= FestiveValue.GetHashCode();
		}
		if (FestiveLevel != 0)
		{
			num ^= FestiveLevel.GetHashCode();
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
		if (FestiveValue != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FestiveValue);
		}
		if (FestiveLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FestiveLevel);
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
		if (FestiveValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FestiveValue);
		}
		if (FestiveLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FestiveLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDecorateHouseInfo p1)
	{
		if (p1 != null)
		{
			if (p1.FestiveValue != 0)
			{
				FestiveValue = p1.FestiveValue;
			}
			if (p1.FestiveLevel != 0)
			{
				FestiveLevel = p1.FestiveLevel;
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
				FestiveValue = p1.ReadInt32();
				break;
			case 16u:
				FestiveLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
