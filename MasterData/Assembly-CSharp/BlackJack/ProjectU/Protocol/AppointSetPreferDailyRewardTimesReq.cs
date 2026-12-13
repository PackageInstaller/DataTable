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
	public AppointSetPreferDailyRewardTimesReq(AppointSetPreferDailyRewardTimesReq _1)
		: this()
	{
		FunctionType_ = _1.FunctionType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointSetPreferDailyRewardTimesReq Clone()
	{
		return new AppointSetPreferDailyRewardTimesReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointSetPreferDailyRewardTimesReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointSetPreferDailyRewardTimesReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FunctionType != _1.FunctionType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (FunctionType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(FunctionType);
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
	public void MergeFrom(AppointSetPreferDailyRewardTimesReq _1)
	{
		if (_1 != null)
		{
			if (_1.FunctionType != 0)
			{
				FunctionType = _1.FunctionType;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				FunctionType = _1.ReadInt32();
			}
		}
	}
}
