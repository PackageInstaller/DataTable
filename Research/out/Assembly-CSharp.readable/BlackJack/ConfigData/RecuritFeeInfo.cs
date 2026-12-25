using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RecuritFeeInfo : IMessage<RecuritFeeInfo>, IMessage, IEquatable<RecuritFeeInfo>, IDeepCloneable<RecuritFeeInfo>
{
	private static readonly MessageParser<RecuritFeeInfo> _parser = new MessageParser<RecuritFeeInfo>(() => new RecuritFeeInfo());

	private UnknownFieldSet _unknownFields;

	public const int TimesFieldNumber = 1;

	private int Times_;

	public const int InComeFieldNumber = 2;

	private int InCome_;

	[DebuggerNonUserCode]
	public static MessageParser<RecuritFeeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(172);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Times
	{
		get
		{
			return Times_;
		}
		set
		{
			Times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InCome
	{
		get
		{
			return InCome_;
		}
		set
		{
			InCome_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RecuritFeeInfo()
	{
	}

	[DebuggerNonUserCode]
	public RecuritFeeInfo(RecuritFeeInfo p1)
		: this()
	{
		Times_ = p1.Times_;
		InCome_ = p1.InCome_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RecuritFeeInfo Clone()
	{
		return new RecuritFeeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RecuritFeeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RecuritFeeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Times != p1.Times)
		{
			return false;
		}
		if (InCome != p1.InCome)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		if (InCome != 0)
		{
			num ^= InCome.GetHashCode();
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
		if (Times != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Times);
		}
		if (InCome != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(InCome);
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
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (InCome != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InCome);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RecuritFeeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Times != 0)
			{
				Times = p1.Times;
			}
			if (p1.InCome != 0)
			{
				InCome = p1.InCome;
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
				Times = p1.ReadInt32();
				break;
			case 16u:
				InCome = p1.ReadInt32();
				break;
			}
		}
	}
}
