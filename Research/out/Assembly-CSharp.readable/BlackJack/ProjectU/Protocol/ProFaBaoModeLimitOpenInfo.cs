using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoModeLimitOpenInfo : IMessage<ProFaBaoModeLimitOpenInfo>, IMessage, IEquatable<ProFaBaoModeLimitOpenInfo>, IDeepCloneable<ProFaBaoModeLimitOpenInfo>
{
	private static readonly MessageParser<ProFaBaoModeLimitOpenInfo> _parser = new MessageParser<ProFaBaoModeLimitOpenInfo>(() => new ProFaBaoModeLimitOpenInfo());

	private UnknownFieldSet _unknownFields;

	public const int LimitModeIdFieldNumber = 1;

	private int LimitModeId_;

	public const int StartDateFieldNumber = 2;

	private long StartDate_;

	public const int EndDateFieldNumber = 3;

	private long EndDate_;

	public const int SourceFromFieldNumber = 4;

	private int SourceFrom_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoModeLimitOpenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LimitModeId
	{
		get
		{
			return LimitModeId_;
		}
		set
		{
			LimitModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartDate
	{
		get
		{
			return StartDate_;
		}
		set
		{
			StartDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndDate
	{
		get
		{
			return EndDate_;
		}
		set
		{
			EndDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SourceFrom
	{
		get
		{
			return SourceFrom_;
		}
		set
		{
			SourceFrom_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoModeLimitOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoModeLimitOpenInfo(ProFaBaoModeLimitOpenInfo p1)
		: this()
	{
		LimitModeId_ = p1.LimitModeId_;
		StartDate_ = p1.StartDate_;
		EndDate_ = p1.EndDate_;
		SourceFrom_ = p1.SourceFrom_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoModeLimitOpenInfo Clone()
	{
		return new ProFaBaoModeLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoModeLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoModeLimitOpenInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LimitModeId != p1.LimitModeId)
		{
			return false;
		}
		if (StartDate != p1.StartDate)
		{
			return false;
		}
		if (EndDate != p1.EndDate)
		{
			return false;
		}
		if (SourceFrom != p1.SourceFrom)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LimitModeId != 0)
		{
			num ^= LimitModeId.GetHashCode();
		}
		if (StartDate != 0L)
		{
			num ^= StartDate.GetHashCode();
		}
		if (EndDate != 0L)
		{
			num ^= EndDate.GetHashCode();
		}
		if (SourceFrom != 0)
		{
			num ^= SourceFrom.GetHashCode();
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
		if (LimitModeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LimitModeId);
		}
		if (StartDate != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartDate);
		}
		if (EndDate != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(EndDate);
		}
		if (SourceFrom != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SourceFrom);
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
		if (LimitModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitModeId);
		}
		if (StartDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartDate);
		}
		if (EndDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndDate);
		}
		if (SourceFrom != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceFrom);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoModeLimitOpenInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LimitModeId != 0)
			{
				LimitModeId = p1.LimitModeId;
			}
			if (p1.StartDate != 0L)
			{
				StartDate = p1.StartDate;
			}
			if (p1.EndDate != 0L)
			{
				EndDate = p1.EndDate;
			}
			if (p1.SourceFrom != 0)
			{
				SourceFrom = p1.SourceFrom;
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
				LimitModeId = p1.ReadInt32();
				break;
			case 16u:
				StartDate = p1.ReadInt64();
				break;
			case 24u:
				EndDate = p1.ReadInt64();
				break;
			case 32u:
				SourceFrom = p1.ReadInt32();
				break;
			}
		}
	}
}
