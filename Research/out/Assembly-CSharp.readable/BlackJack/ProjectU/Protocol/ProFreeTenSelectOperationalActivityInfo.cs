using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFreeTenSelectOperationalActivityInfo : IMessage<ProFreeTenSelectOperationalActivityInfo>, IMessage, IEquatable<ProFreeTenSelectOperationalActivityInfo>, IDeepCloneable<ProFreeTenSelectOperationalActivityInfo>
{
	private static readonly MessageParser<ProFreeTenSelectOperationalActivityInfo> _parser = new MessageParser<ProFreeTenSelectOperationalActivityInfo>(() => new ProFreeTenSelectOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int LastSelectDateTimeFieldNumber = 1;

	private long LastSelectDateTime_;

	public const int SelectedTimesFieldNumber = 2;

	private int SelectedTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFreeTenSelectOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(163);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastSelectDateTime
	{
		get
		{
			return LastSelectDateTime_;
		}
		set
		{
			LastSelectDateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectedTimes
	{
		get
		{
			return SelectedTimes_;
		}
		set
		{
			SelectedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFreeTenSelectOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFreeTenSelectOperationalActivityInfo(ProFreeTenSelectOperationalActivityInfo p1)
		: this()
	{
		LastSelectDateTime_ = p1.LastSelectDateTime_;
		SelectedTimes_ = p1.SelectedTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFreeTenSelectOperationalActivityInfo Clone()
	{
		return new ProFreeTenSelectOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFreeTenSelectOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFreeTenSelectOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LastSelectDateTime != p1.LastSelectDateTime)
		{
			return false;
		}
		if (SelectedTimes != p1.SelectedTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastSelectDateTime != 0L)
		{
			num ^= LastSelectDateTime.GetHashCode();
		}
		if (SelectedTimes != 0)
		{
			num ^= SelectedTimes.GetHashCode();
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
		if (LastSelectDateTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(LastSelectDateTime);
		}
		if (SelectedTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelectedTimes);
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
		if (LastSelectDateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSelectDateTime);
		}
		if (SelectedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFreeTenSelectOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LastSelectDateTime != 0L)
			{
				LastSelectDateTime = p1.LastSelectDateTime;
			}
			if (p1.SelectedTimes != 0)
			{
				SelectedTimes = p1.SelectedTimes;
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
				LastSelectDateTime = p1.ReadInt64();
				break;
			case 16u:
				SelectedTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
