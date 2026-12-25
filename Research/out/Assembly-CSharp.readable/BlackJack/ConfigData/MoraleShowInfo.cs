using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MoraleShowInfo : IMessage<MoraleShowInfo>, IMessage, IEquatable<MoraleShowInfo>, IDeepCloneable<MoraleShowInfo>
{
	private static readonly MessageParser<MoraleShowInfo> _parser = new MessageParser<MoraleShowInfo>(() => new MoraleShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int ColorFieldNumber = 1;

	private string Color_ = "";

	public const int MinFieldNumber = 2;

	private int Min_;

	public const int MaxFieldNumber = 3;

	private int Max_;

	[DebuggerNonUserCode]
	public static MessageParser<MoraleShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(155);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Color
	{
		get
		{
			return Color_;
		}
		set
		{
			Color_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Min
	{
		get
		{
			return Min_;
		}
		set
		{
			Min_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Max
	{
		get
		{
			return Max_;
		}
		set
		{
			Max_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MoraleShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public MoraleShowInfo(MoraleShowInfo p1)
		: this()
	{
		Color_ = p1.Color_;
		Min_ = p1.Min_;
		Max_ = p1.Max_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MoraleShowInfo Clone()
	{
		return new MoraleShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MoraleShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MoraleShowInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Color != p1.Color)
		{
			return false;
		}
		if (Min != p1.Min)
		{
			return false;
		}
		if (Max != p1.Max)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Color.Length != 0)
		{
			num ^= Color.GetHashCode();
		}
		if (Min != 0)
		{
			num ^= Min.GetHashCode();
		}
		if (Max != 0)
		{
			num ^= Max.GetHashCode();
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
		if (Color.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Color);
		}
		if (Min != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Min);
		}
		if (Max != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Max);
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
		if (Color.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Color);
		}
		if (Min != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Min);
		}
		if (Max != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Max);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MoraleShowInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Color.Length != 0)
			{
				Color = p1.Color;
			}
			if (p1.Min != 0)
			{
				Min = p1.Min;
			}
			if (p1.Max != 0)
			{
				Max = p1.Max;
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
			case 10u:
				Color = string.Intern(p1.ReadString());
				break;
			case 16u:
				Min = p1.ReadInt32();
				break;
			case 24u:
				Max = p1.ReadInt32();
				break;
			}
		}
	}
}
