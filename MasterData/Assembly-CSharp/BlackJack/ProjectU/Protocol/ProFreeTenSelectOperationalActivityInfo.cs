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
	public ProFreeTenSelectOperationalActivityInfo(ProFreeTenSelectOperationalActivityInfo _1)
		: this()
	{
		LastSelectDateTime_ = _1.LastSelectDateTime_;
		SelectedTimes_ = _1.SelectedTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFreeTenSelectOperationalActivityInfo Clone()
	{
		return new ProFreeTenSelectOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFreeTenSelectOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFreeTenSelectOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LastSelectDateTime != _1.LastSelectDateTime)
		{
			return false;
		}
		if (SelectedTimes != _1.SelectedTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LastSelectDateTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(LastSelectDateTime);
		}
		if (SelectedTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SelectedTimes);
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
	public void MergeFrom(ProFreeTenSelectOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LastSelectDateTime != 0L)
			{
				LastSelectDateTime = _1.LastSelectDateTime;
			}
			if (_1.SelectedTimes != 0)
			{
				SelectedTimes = _1.SelectedTimes;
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
				LastSelectDateTime = _1.ReadInt64();
				break;
			case 16u:
				SelectedTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
