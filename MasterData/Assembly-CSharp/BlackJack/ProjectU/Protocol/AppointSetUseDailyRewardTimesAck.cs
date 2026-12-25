using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointSetUseDailyRewardTimesAck : IMessage<AppointSetUseDailyRewardTimesAck>, IMessage, IEquatable<AppointSetUseDailyRewardTimesAck>, IDeepCloneable<AppointSetUseDailyRewardTimesAck>
{
	private static readonly MessageParser<AppointSetUseDailyRewardTimesAck> _parser = new MessageParser<AppointSetUseDailyRewardTimesAck>(() => new AppointSetUseDailyRewardTimesAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FunctionTypeFieldNumber = 2;

	private int FunctionType_;

	public const int CanUseFieldNumber = 3;

	private bool CanUse_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointSetUseDailyRewardTimesAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(6);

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
	public bool CanUse
	{
		get
		{
			return CanUse_;
		}
		set
		{
			CanUse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointSetUseDailyRewardTimesAck()
	{
	}

	[DebuggerNonUserCode]
	public AppointSetUseDailyRewardTimesAck(AppointSetUseDailyRewardTimesAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FunctionType_ = p1.FunctionType_;
		CanUse_ = p1.CanUse_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointSetUseDailyRewardTimesAck Clone()
	{
		return new AppointSetUseDailyRewardTimesAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointSetUseDailyRewardTimesAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointSetUseDailyRewardTimesAck p1)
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
		if (CanUse != p1.CanUse)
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
		if (CanUse)
		{
			num ^= CanUse.GetHashCode();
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
		if (CanUse)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(CanUse);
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
		if (CanUse)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointSetUseDailyRewardTimesAck p1)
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
			if (p1.CanUse)
			{
				CanUse = p1.CanUse;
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
			case 24u:
				CanUse = p1.ReadBool();
				break;
			}
		}
	}
}
