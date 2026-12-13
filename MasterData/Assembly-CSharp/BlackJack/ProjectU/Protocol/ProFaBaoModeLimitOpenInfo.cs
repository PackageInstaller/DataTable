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
	public ProFaBaoModeLimitOpenInfo(ProFaBaoModeLimitOpenInfo _1)
		: this()
	{
		LimitModeId_ = _1.LimitModeId_;
		StartDate_ = _1.StartDate_;
		EndDate_ = _1.EndDate_;
		SourceFrom_ = _1.SourceFrom_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoModeLimitOpenInfo Clone()
	{
		return new ProFaBaoModeLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFaBaoModeLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoModeLimitOpenInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LimitModeId != _1.LimitModeId)
		{
			return false;
		}
		if (StartDate != _1.StartDate)
		{
			return false;
		}
		if (EndDate != _1.EndDate)
		{
			return false;
		}
		if (SourceFrom != _1.SourceFrom)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LimitModeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LimitModeId);
		}
		if (StartDate != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartDate);
		}
		if (EndDate != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(EndDate);
		}
		if (SourceFrom != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SourceFrom);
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
	public void MergeFrom(ProFaBaoModeLimitOpenInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LimitModeId != 0)
			{
				LimitModeId = _1.LimitModeId;
			}
			if (_1.StartDate != 0L)
			{
				StartDate = _1.StartDate;
			}
			if (_1.EndDate != 0L)
			{
				EndDate = _1.EndDate;
			}
			if (_1.SourceFrom != 0)
			{
				SourceFrom = _1.SourceFrom;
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
				LimitModeId = _1.ReadInt32();
				break;
			case 16u:
				StartDate = _1.ReadInt64();
				break;
			case 24u:
				EndDate = _1.ReadInt64();
				break;
			case 32u:
				SourceFrom = _1.ReadInt32();
				break;
			}
		}
	}
}
