using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CStoryAgeRangeInfo : IMessage<CStoryAgeRangeInfo>, IMessage, IEquatable<CStoryAgeRangeInfo>, IDeepCloneable<CStoryAgeRangeInfo>
{
	private static readonly MessageParser<CStoryAgeRangeInfo> _parser = new MessageParser<CStoryAgeRangeInfo>(() => new CStoryAgeRangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int MinAgeFieldNumber = 1;

	private int MinAge_;

	public const int MaxAgeFieldNumber = 2;

	private int MaxAge_;

	[DebuggerNonUserCode]
	public static MessageParser<CStoryAgeRangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MinAge
	{
		get
		{
			return MinAge_;
		}
		set
		{
			MinAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxAge
	{
		get
		{
			return MaxAge_;
		}
		set
		{
			MaxAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CStoryAgeRangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public CStoryAgeRangeInfo(CStoryAgeRangeInfo p1)
		: this()
	{
		MinAge_ = p1.MinAge_;
		MaxAge_ = p1.MaxAge_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CStoryAgeRangeInfo Clone()
	{
		return new CStoryAgeRangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CStoryAgeRangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CStoryAgeRangeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MinAge != p1.MinAge)
		{
			return false;
		}
		if (MaxAge != p1.MaxAge)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MinAge != 0)
		{
			num ^= MinAge.GetHashCode();
		}
		if (MaxAge != 0)
		{
			num ^= MaxAge.GetHashCode();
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
		if (MinAge != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MinAge);
		}
		if (MaxAge != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MaxAge);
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
		if (MinAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinAge);
		}
		if (MaxAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxAge);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CStoryAgeRangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MinAge != 0)
			{
				MinAge = p1.MinAge;
			}
			if (p1.MaxAge != 0)
			{
				MaxAge = p1.MaxAge;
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
				MinAge = p1.ReadInt32();
				break;
			case 16u:
				MaxAge = p1.ReadInt32();
				break;
			}
		}
	}
}
