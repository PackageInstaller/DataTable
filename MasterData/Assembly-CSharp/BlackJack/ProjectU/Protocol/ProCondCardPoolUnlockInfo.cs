using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCondCardPoolUnlockInfo : IMessage<ProCondCardPoolUnlockInfo>, IMessage, IEquatable<ProCondCardPoolUnlockInfo>, IDeepCloneable<ProCondCardPoolUnlockInfo>
{
	private static readonly MessageParser<ProCondCardPoolUnlockInfo> _parser = new MessageParser<ProCondCardPoolUnlockInfo>(() => new ProCondCardPoolUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int StartTimeFieldNumber = 1;

	private long StartTime_;

	public const int EndTimeFieldNumber = 2;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCondCardPoolUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(326);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCondCardPoolUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCondCardPoolUnlockInfo(ProCondCardPoolUnlockInfo p1)
		: this()
	{
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCondCardPoolUnlockInfo Clone()
	{
		return new ProCondCardPoolUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCondCardPoolUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCondCardPoolUnlockInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (StartTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(EndTime);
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
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCondCardPoolUnlockInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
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
				StartTime = p1.ReadInt64();
				break;
			case 16u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
