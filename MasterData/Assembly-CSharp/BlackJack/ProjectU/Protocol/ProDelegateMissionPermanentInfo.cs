using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDelegateMissionPermanentInfo : IMessage<ProDelegateMissionPermanentInfo>, IMessage, IEquatable<ProDelegateMissionPermanentInfo>, IDeepCloneable<ProDelegateMissionPermanentInfo>
{
	private static readonly MessageParser<ProDelegateMissionPermanentInfo> _parser = new MessageParser<ProDelegateMissionPermanentInfo>(() => new ProDelegateMissionPermanentInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int IsFirstFieldNumber = 2;

	private bool IsFirst_;

	public const int DailyCompleteTimesFieldNumber = 3;

	private int DailyCompleteTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDelegateMissionPermanentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(92);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFirst
	{
		get
		{
			return IsFirst_;
		}
		set
		{
			IsFirst_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyCompleteTimes
	{
		get
		{
			return DailyCompleteTimes_;
		}
		set
		{
			DailyCompleteTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionPermanentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionPermanentInfo(ProDelegateMissionPermanentInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		IsFirst_ = _1.IsFirst_;
		DailyCompleteTimes_ = _1.DailyCompleteTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionPermanentInfo Clone()
	{
		return new ProDelegateMissionPermanentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDelegateMissionPermanentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDelegateMissionPermanentInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (IsFirst != _1.IsFirst)
		{
			return false;
		}
		if (DailyCompleteTimes != _1.DailyCompleteTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsFirst)
		{
			num ^= IsFirst.GetHashCode();
		}
		if (DailyCompleteTimes != 0)
		{
			num ^= DailyCompleteTimes.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (IsFirst)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsFirst);
		}
		if (DailyCompleteTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DailyCompleteTimes);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsFirst)
		{
			num += 2;
		}
		if (DailyCompleteTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyCompleteTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDelegateMissionPermanentInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.IsFirst)
			{
				IsFirst = _1.IsFirst;
			}
			if (_1.DailyCompleteTimes != 0)
			{
				DailyCompleteTimes = _1.DailyCompleteTimes;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				IsFirst = _1.ReadBool();
				break;
			case 24u:
				DailyCompleteTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
