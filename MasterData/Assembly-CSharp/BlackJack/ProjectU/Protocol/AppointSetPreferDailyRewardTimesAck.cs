using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointSetPreferDailyRewardTimesAck : IMessage<AppointSetPreferDailyRewardTimesAck>, IMessage, IEquatable<AppointSetPreferDailyRewardTimesAck>, IDeepCloneable<AppointSetPreferDailyRewardTimesAck>
{
	private static readonly MessageParser<AppointSetPreferDailyRewardTimesAck> _parser = new MessageParser<AppointSetPreferDailyRewardTimesAck>(() => new AppointSetPreferDailyRewardTimesAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FunctionTypeFieldNumber = 2;

	private int FunctionType_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointSetPreferDailyRewardTimesAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FunctionType
	{
		get
		{
			return FunctionType_;
		}
		set
		{
			FunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointSetPreferDailyRewardTimesAck()
	{
	}

	[DebuggerNonUserCode]
	public AppointSetPreferDailyRewardTimesAck(AppointSetPreferDailyRewardTimesAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FunctionType_ = p1.FunctionType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointSetPreferDailyRewardTimesAck Clone()
	{
		return new AppointSetPreferDailyRewardTimesAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointSetPreferDailyRewardTimesAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointSetPreferDailyRewardTimesAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (FunctionType != p1.FunctionType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (FunctionType != 0)
		{
			num ^= FunctionType.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (FunctionType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FunctionType);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (FunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FunctionType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointSetPreferDailyRewardTimesAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FunctionType != 0)
			{
				FunctionType = p1.FunctionType;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				FunctionType = p1.ReadInt32();
				break;
			}
		}
	}
}
