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
	public ProDelegateMissionPermanentInfo(ProDelegateMissionPermanentInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		IsFirst_ = p1.IsFirst_;
		DailyCompleteTimes_ = p1.DailyCompleteTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionPermanentInfo Clone()
	{
		return new ProDelegateMissionPermanentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDelegateMissionPermanentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDelegateMissionPermanentInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsFirst != p1.IsFirst)
		{
			return false;
		}
		if (DailyCompleteTimes != p1.DailyCompleteTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (IsFirst)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsFirst);
		}
		if (DailyCompleteTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DailyCompleteTimes);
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
	public void MergeFrom(ProDelegateMissionPermanentInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsFirst)
			{
				IsFirst = p1.IsFirst;
			}
			if (p1.DailyCompleteTimes != 0)
			{
				DailyCompleteTimes = p1.DailyCompleteTimes;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				IsFirst = p1.ReadBool();
				break;
			case 24u:
				DailyCompleteTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
