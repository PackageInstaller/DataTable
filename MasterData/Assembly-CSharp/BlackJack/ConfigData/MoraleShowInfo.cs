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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(152);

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
	public MoraleShowInfo(MoraleShowInfo _1)
		: this()
	{
		Color_ = _1.Color_;
		Min_ = _1.Min_;
		Max_ = _1.Max_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MoraleShowInfo Clone()
	{
		return new MoraleShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MoraleShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MoraleShowInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Color != _1.Color)
		{
			return false;
		}
		if (Min != _1.Min)
		{
			return false;
		}
		if (Max != _1.Max)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Color.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Color);
		}
		if (Min != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Min);
		}
		if (Max != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Max);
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
	public void MergeFrom(MoraleShowInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Color.Length != 0)
			{
				Color = _1.Color;
			}
			if (_1.Min != 0)
			{
				Min = _1.Min;
			}
			if (_1.Max != 0)
			{
				Max = _1.Max;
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
			case 10u:
				Color = string.Intern(_1.ReadString());
				break;
			case 16u:
				Min = _1.ReadInt32();
				break;
			case 24u:
				Max = _1.ReadInt32();
				break;
			}
		}
	}
}
