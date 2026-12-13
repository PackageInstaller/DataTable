using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointSetUseDailyRewardTimesReq : IMessage<AppointSetUseDailyRewardTimesReq>, IMessage, IEquatable<AppointSetUseDailyRewardTimesReq>, IDeepCloneable<AppointSetUseDailyRewardTimesReq>
{
	private static readonly MessageParser<AppointSetUseDailyRewardTimesReq> _parser = new MessageParser<AppointSetUseDailyRewardTimesReq>(() => new AppointSetUseDailyRewardTimesReq());

	private UnknownFieldSet _unknownFields;

	public const int FunctionTypeFieldNumber = 1;

	private int FunctionType_;

	public const int CanUseFieldNumber = 2;

	private bool CanUse_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointSetUseDailyRewardTimesReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(5);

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
	public AppointSetUseDailyRewardTimesReq()
	{
	}

	[DebuggerNonUserCode]
	public AppointSetUseDailyRewardTimesReq(AppointSetUseDailyRewardTimesReq _1)
		: this()
	{
		FunctionType_ = _1.FunctionType_;
		CanUse_ = _1.CanUse_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointSetUseDailyRewardTimesReq Clone()
	{
		return new AppointSetUseDailyRewardTimesReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointSetUseDailyRewardTimesReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointSetUseDailyRewardTimesReq _1)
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
		if (CanUse != _1.CanUse)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (FunctionType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(FunctionType);
		}
		if (CanUse)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(CanUse);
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
	public void MergeFrom(AppointSetUseDailyRewardTimesReq _1)
	{
		if (_1 != null)
		{
			if (_1.FunctionType != 0)
			{
				FunctionType = _1.FunctionType;
			}
			if (_1.CanUse)
			{
				CanUse = _1.CanUse;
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
			case 8u:
				FunctionType = _1.ReadInt32();
				break;
			case 16u:
				CanUse = _1.ReadBool();
				break;
			}
		}
	}
}
