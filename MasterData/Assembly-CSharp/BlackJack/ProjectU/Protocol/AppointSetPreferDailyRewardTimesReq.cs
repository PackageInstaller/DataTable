using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointSetPreferDailyRewardTimesReq : IMessage<AppointSetPreferDailyRewardTimesReq>, IMessage, IEquatable<AppointSetPreferDailyRewardTimesReq>, IDeepCloneable<AppointSetPreferDailyRewardTimesReq>
{
	private static readonly MessageParser<AppointSetPreferDailyRewardTimesReq> _parser = new MessageParser<AppointSetPreferDailyRewardTimesReq>(() => new AppointSetPreferDailyRewardTimesReq());

	private UnknownFieldSet _unknownFields;

	public const int FunctionTypeFieldNumber = 1;

	private int FunctionType_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointSetPreferDailyRewardTimesReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public AppointSetPreferDailyRewardTimesReq()
	{
	}

	[DebuggerNonUserCode]
	public AppointSetPreferDailyRewardTimesReq(AppointSetPreferDailyRewardTimesReq p1)
		: this()
	{
		FunctionType_ = p1.FunctionType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointSetPreferDailyRewardTimesReq Clone()
	{
		return new AppointSetPreferDailyRewardTimesReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointSetPreferDailyRewardTimesReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointSetPreferDailyRewardTimesReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (FunctionType != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(AppointSetPreferDailyRewardTimesReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				FunctionType = p1.ReadInt32();
			}
		}
	}
}
